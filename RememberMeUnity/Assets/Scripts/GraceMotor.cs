using UnityEngine;

namespace RememberMe
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class GraceMotor : MonoBehaviour
    {
        public ActorView View;
        public Rigidbody2D Body;
        public CircleCollider2D Feet;
        internal const float HomeWalk = 2.05f, HomeRun = 3.25f, HomeCrouch = 1.29f;
        public float WalkSpeed = HomeWalk;
        public float RunSpeed = HomeRun;
        public float CrouchSpeed = HomeCrouch;
        public bool CanMove
        {
            get => canMove;
            set
            {
                canMove = value;
                if (!value) ClearInput();
            }
        }
        public bool Crouched { get; private set; }
        public Vector2 Motion { get; private set; }
        public bool Running { get; private set; }
        public event System.Action Footfall;
        readonly RaycastHit2D[] hits = new RaycastHit2D[8];
        const float TapStepSeconds = .075f;
        const float Acceleration = 32f;
        const float SteeringAcceleration = 52f;
        Vector2 intent;
        Vector2 velocity;
        Vector2 tapDirection;
        Vector2 gaitMotion;
        bool canMove;
        bool sprint;
        bool tapSprint;
        bool stepRequested;
        float tapRemaining;
        int firstStep = -1, nextStep;
        int scriptedFrame = -1;
        Vector2 scriptedMotion;
        float gaitDistance;

        // Scripted walking retains the gait phase. Place is reserved for room entry
        // and save recovery, since it resets movement and animation state.
        public void MoveScripted(Vector2 destination)
        {
            scriptedMotion = Resolve(destination - Body.position);
            Body.position += scriptedMotion;
            transform.position = Body.position;
            scriptedFrame = Time.frameCount;
            if (scriptedMotion.magnitude > .001f)
            {
                strideProgress += scriptedMotion.magnitude / .44f;
                if (strideProgress >= 1) { strideProgress -= 1; Footfall?.Invoke(); }
            }
        }
        float strideProgress = .55f;
        float stillFor;

        public static Vector2 ClampInput(Vector2 direction) => Vector2.ClampMagnitude(direction, 1);

        public void SetInput(Vector2 direction, bool run, bool toggle)
        {
            Vector2 input = CanMove ? ClampInput(direction) : Vector2.zero;
            if (input != Vector2.zero)
            {
                View.Face(input);
                if (intent == Vector2.zero)
                {
                    velocity = Vector2.zero;
                    tapRemaining = TapStepSeconds;
                    stepRequested = true;
                }
                if (tapRemaining > 0)
                {
                    tapDirection = input;
                    tapSprint = run;
                }
            }
            intent = input;
            sprint = run;
            if (CanMove && toggle) Crouched = !Crouched;
            if (CanMove && run) Crouched = false;
        }

        public void Place(Vector2 position)
        {
            Body.position = position;
            transform.position = position;
            Crouched = false;
            ClearInput();
            strideProgress = .55f;
            stillFor = 0;
            nextStep = 0;
            scriptedFrame = -1;
            Physics2D.SyncTransforms();
        }

        void ClearInput()
        {
            Motion = intent = velocity = gaitMotion = Vector2.zero;
            tapRemaining = gaitDistance = 0;
            Running = stepRequested = false;
            firstStep = -1;
        }

        public void LookAt(Vector2 point)
        {
            ClearInput();
            View.Face(point - Body.position);
            View.Pose(Vector2.zero, false, Crouched, 0);
        }

        void FixedUpdate()
        {
            // Keep a short press alive across the input/physics boundary.
            bool held = intent != Vector2.zero;
            Vector2 direction = held ? intent : tapRemaining > 0 ? tapDirection : Vector2.zero;
            tapRemaining = Mathf.Max(0, tapRemaining - Time.fixedDeltaTime);
            Running = !Crouched && direction != Vector2.zero && (held ? sprint : tapSprint);
            float speed = Crouched ? CrouchSpeed : Running ? RunSpeed : WalkSpeed;
            // Ease the traveled heading between key combinations.
            bool steering = velocity.sqrMagnitude > .01f && Vector2.Dot(velocity.normalized, direction) < .98f;
            float acceleration = steering ? SteeringAcceleration : Acceleration;
            velocity = direction == Vector2.zero ? Vector2.zero :
                Vector2.MoveTowards(velocity, direction * speed, acceleration * Time.fixedDeltaTime);
            Vector2 delta = velocity * Time.fixedDeltaTime;
            Vector2 before = Body.position;
            Motion = Resolve(delta);
            Body.MovePosition(before + Motion);
            float distance = Motion.magnitude;
            if (distance > .002f)
            {
                gaitMotion = Motion;
                if (stepRequested)
                {
                    firstStep = nextStep;
                    nextStep = 2 - nextStep;
                    stepRequested = false;
                }
            }
            else if (direction == Vector2.zero) stepRequested = false;
            gaitDistance += distance;
            AdvanceFootsteps(distance);
        }

        void AdvanceFootsteps(float distance)
        {
            if (distance < .0005f)
            {
                stillFor += Time.fixedDeltaTime;
                if (stillFor > .18f) strideProgress = .55f;
                return;
            }

            stillFor = 0;
            float stride = Crouched ? .65f : Running ? 1.02f : .82f;
            strideProgress += distance / stride;
            if (strideProgress < 1) return;
            strideProgress -= 1;
            Footfall?.Invoke();
        }

        public Vector2 Resolve(Vector2 delta)
        {
            float wanted = delta.magnitude;
            if (wanted < 0.00001f) return Vector2.zero;
            Vector2 direction = delta / wanted;
            Vector2 normal = Vector2.zero;
            float distance = Distance(Feet.bounds.center, direction, wanted, ref normal);
            if (distance >= wanted || normal == Vector2.zero) return direction * distance;

            Vector2 along = direction - normal * Vector2.Dot(direction, normal);
            float remaining = (wanted - distance) * along.magnitude;
            if (remaining < 0.00001f) return direction * distance;
            along.Normalize();
            Vector2 unused = Vector2.zero;
            Vector2 contact = (Vector2)Feet.bounds.center + direction * distance;
            return direction * distance + along * Distance(contact, along, remaining, ref unused);
        }

        float Distance(Vector2 origin, Vector2 direction, float length, ref Vector2 normal)
        {
            const float skin = 0.016f;
            var filter = new ContactFilter2D { useTriggers = false, useLayerMask = true };
            filter.SetLayerMask((1 << 8) | (1 << 9));
            int count = Physics2D.CircleCast(origin, Feet.bounds.extents.x, direction, filter, hits, length + skin);
            float distance = length;
            for (int index = 0; index < count; index++)
            {
                if (!BlocksSweep(hits[index], origin, direction)) continue;
                float candidate = Mathf.Max(0, hits[index].distance - skin);
                if (candidate >= distance) continue;
                distance = candidate;
                normal = hits[index].normal;
            }
            return distance;
        }

        internal bool CanSweep(Vector2 origin, Vector2 destination)
        {
            Vector2 delta = destination - origin;
            float length = delta.magnitude;
            if (length < .00001f) return true;
            Vector2 normal = Vector2.zero;
            return Distance(origin, delta / length, length, ref normal) >= length;
        }

        static bool BlocksSweep(RaycastHit2D hit, Vector2 origin, Vector2 direction)
        {
            if (hit.distance == 0)
            {
                // Initial contacts report the reverse ray as their normal.
                Vector2 outward = origin - hit.collider.ClosestPoint(origin);
                if (outward.sqrMagnitude > .0000001f)
                    return Vector2.Dot(outward, direction) < -.00001f;
            }
            return Vector2.Dot(hit.normal, direction) < -.01f;
        }

        void LateUpdate()
        {
            if (scriptedFrame == Time.frameCount)
            {
                View.Pose(scriptedMotion, false, false, 0, traveled: scriptedMotion.magnitude);
                gaitDistance = 0;
                gaitMotion = Vector2.zero;
                firstStep = -1;
                return;
            }
            Vector2 movement = gaitMotion;
            // Between physics ticks, keep the rendered pose for the current motion.
            if (movement == Vector2.zero && (intent != Vector2.zero || tapRemaining > 0)) movement = Motion;
            Vector2 facing = movement.sqrMagnitude > .000004f ? movement : intent;
            View.Pose(movement, Running, Crouched, 0, facing, traveled: gaitDistance, firstStep: firstStep);
            gaitDistance = 0;
            gaitMotion = Vector2.zero;
            firstStep = -1;
        }
    }
}
