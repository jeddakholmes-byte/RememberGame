using UnityEngine;

namespace RememberMe
{
    // The same painted poses appear under the pursuit tint and on Dad in the house.
    [DefaultExecutionOrder(220)]
    public sealed class FatherGait : MonoBehaviour
    {
        SpriteRenderer body;
        ActorView actor;
        Sprite[,] poses;
        Vector2 lastFeet;
        float phase;
        int direction;
        bool moving;
        bool chase;
        bool running;
        internal event System.Action<bool> Footfall;
        public int WalkFramesSeen { get; private set; }
        public int RunFramesSeen { get; private set; }

        public static FatherGait Attach(SpriteRenderer renderer, bool pursue = false)
        {
            if (renderer.TryGetComponent<FatherGait>(out var existing)) return existing;
            var gait = renderer.gameObject.AddComponent<FatherGait>();
            gait.body = renderer;
            gait.actor = renderer.GetComponent<ActorView>();
            gait.chase = pursue;
            var sheet = Resources.Load<Texture2D>(pursue ? "KitchenChapter/Art/FatherRemembered" : "KitchenChapter/Art/FatherStride");
            int width = sheet.width / 9, height = sheet.height / 3;
            float ppu = height * renderer.sprite.pixelsPerUnit / renderer.sprite.rect.height;
            gait.poses = new Sprite[3,9];
            for (int row = 0; row < 3; row++)
            for (int col = 0; col < 9; col++)
            {
                var rect = new Rect(col * width, (2-row) * height, width, height);
                var pose = Sprite.Create(sheet, rect, new Vector2(.5f,0), ppu, 0, SpriteMeshType.FullRect);
                pose.name = $"Dad stance {row}/{col}";
                gait.poses[row,col] = pose;
            }
            gait.ResetPosition();
            return gait;
        }

        public void ResetPosition()
        {
            lastFeet = transform.position;
            direction = 0;
            moving = running = false;
            phase = 0;
            if (body && !actor) { body.sprite = poses[0,0]; body.flipX = false; }
        }

        void LateUpdate()
        {
            Vector2 feet = transform.position;
            Vector2 change = feet - lastFeet;
            lastFeet = feet;
            if (!body.enabled) { moving = false; phase = 0; return; }
            float distance = change.magnitude;
            if (distance < .00002f)
            {
                if (moving)
                {
                    if (actor) { body.flipX = false; transform.localRotation = Quaternion.identity; actor.Pose(Vector2.zero,false,false,0); }
                    else Draw(0);
                }
                moving = running = false;
                phase = 0;
                return;
            }
            float dx = Mathf.Abs(change.x), dy = Mathf.Abs(change.y);
            bool side = dx > dy * ((direction == 1 || direction == 2) ? .82f : 1.16f);
            direction = side ? (change.x < 0 ? 1 : 2) : (change.y > 0 ? 3 : 0);
            // Pursuit advances on the chapter's capped movement tick under browser load.
            float elapsed=chase?Mathf.Min(Time.deltaTime,.05f):Time.deltaTime;
            float speed = distance / Mathf.Max(elapsed,.0001f);
            running = chase && speed > (running ? 1.45f : 1.75f);
            float next = phase + distance / (running ? 1.24f : .78f);
            if (Mathf.FloorToInt(next * 2) != Mathf.FloorToInt(phase * 2)) Footfall?.Invoke(running);
            phase = Mathf.Repeat(next,1);
            int frame = Mathf.FloorToInt(phase * 4);
            if (running) RunFramesSeen |= 1 << frame; else WalkFramesSeen |= 1 << frame;
            Draw((running ? 5 : 1) + frame);
            if (actor)
            {
                float stepWeight = Mathf.Clamp01(speed / 1.15f);
                transform.localRotation = Quaternion.Euler(0, 0,
                    stepWeight * (.8f * Mathf.Sin(phase * 2 * Mathf.PI) - .4f * change.normalized.x));
            }
            moving = true;
        }

        void Draw(int column)
        {
            int row = direction == 3 ? 2 : direction == 0 ? 0 : 1;
            body.sprite = poses[row,column];
            body.flipX = direction == 2;
        }

        void OnDestroy()
        {
            if (poses != null) foreach (var sprite in poses) Destroy(sprite);
        }
    }
}
