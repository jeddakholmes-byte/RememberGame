using UnityEngine;

namespace RememberMe
{
    public sealed class ActorView : MonoBehaviour
    {
        public SpriteRenderer Renderer;
        public Sprite[] Idle;
        public Sprite[] Walk;
        public Sprite[] WalkDiagonal;
        public Sprite[] Run;
        public Sprite[] Crouch;
        public Sprite[] Cry;
        public Sprite[] CarryPoses;
        public bool HoldingPlate;
        public bool Crying { get; private set; }
        float phase;
        int facing;
        int walkSector = -1;
        int previousRow = -1;
        Sprite[,] grandmaPoses;
        Vector3 grandmaScale;
        public int Facing => facing;
        public Vector2 Forward => facing switch { 1 => Vector2.left, 2 => Vector2.right, 3 => Vector2.up, _ => Vector2.down };

        public void Face(Vector2 direction) => facing = Direction(direction, facing);
        public void Look(Vector2 direction)
        {
            Face(direction);
            Pose(Vector2.zero, false, false, 0);
        }

        public void SetCrying(bool crying)
        {
            Crying = crying;
            Pose(Vector2.zero, false, false, 0);
        }

        internal void UseGrandmaWalk()
        {
            if (grandmaPoses != null) return;
            var atlas = Resources.Load<Texture2D>("KitchenChapter/Art/GrandmaFourStep");
            if (!atlas) return;
            grandmaScale = transform.localScale;
            grandmaPoses = new Sprite[3, 4];
            int[] centers = { 213, 545, 875, 1207 };
            int[,] soles = { { 335, 333, 335, 331 }, { 691, 691, 691, 691 }, { 1059, 1053, 1059, 1059 } };
            float pixelScale = atlas.width / 1448f;
            float ppu = 316 * pixelScale / Idle[0].bounds.size.y;
            for (int row = 0; row < 3; row++)
            for (int frame = 0; frame < 4; frame++)
            {
                var crop = new Rect((centers[frame] - 83) * pixelScale,
                    atlas.height - (soles[row, frame] + 3) * pixelScale, 166 * pixelScale, 327 * pixelScale);
                grandmaPoses[row, frame] = Sprite.Create(atlas, crop, new Vector2(.5f, .009f), ppu, 0, SpriteMeshType.FullRect);
            }
        }

        internal void SetRoomScale(Vector3 scale)
        {
            transform.localScale=scale;
            if(grandmaPoses!=null)grandmaScale=scale;
        }

        public static int Direction(Vector2 input, int fallback)
        {
            if (input.sqrMagnitude < 0.0001f) return fallback;
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y)) return input.x < 0 ? 1 : 2;
            return input.y > 0 ? 3 : 0;
        }

        public void Pose(Vector2 movement, bool fast, bool low, float delta, Vector2? facingIntent = null,
            float strideRate = 1, float traveled = -1, int firstStep = -1)
        {
            bool moving = movement.sqrMagnitude > 0.000004f;
            Face(facingIntent ?? movement);
            int row = low ? 3 : moving ? (fast ? 2 : 1) : 0;
            bool sharedStride = (row == 1 || row == 2) && (previousRow == 1 || previousRow == 2);
            if (row != previousRow && !sharedStride) phase = 1;
            if (moving)
            {
                if (firstStep >= 0) phase = firstStep;
                float stride = fast ? 1.64f : low ? .74f : 1.24f;
                float advance = traveled >= 0 ? 4 * traveled / stride : delta * strideRate * (fast ? 11 : low ? 7 : 7.2f);
                phase = Mathf.Repeat(phase + advance, 4);
            }
            previousRow = row;
            Sprite[] pose = Crying && !moving && Cry != null && Cry.Length == 4 ? Cry :
                row == 3 ? Crouch : row == 2 ? Run : row == 1 ? Walk : Idle;
            int poseFacing = facing;
            // Select the walking pose from traveled heading and hold it near a sector boundary.
            if (row == 1 && WalkDiagonal != null && WalkDiagonal.Length == 12)
            {
                float heading = Mathf.Atan2(movement.x, -movement.y) * Mathf.Rad2Deg;
                if (walkSector < 0 || Mathf.Abs(Mathf.DeltaAngle(walkSector * 45f, heading)) > 27f)
                    walkSector = (Mathf.RoundToInt(heading / 45f) + 8) % 8;
                if ((walkSector & 1) == 1)
                {
                    pose = WalkDiagonal;
                    poseFacing = walkSector switch { 1 => 1, 3 => 3, 5 => 2, _ => 0 };
                }
                else
                {
                    poseFacing = walkSector switch { 2 => 2, 4 => 3, 6 => 1, _ => 0 };
                }
            }
            else walkSector = -1;
            if (pose == null || pose.Length < 4) pose = Idle;
            if (pose != null && pose.Length >= 4)
            {
                int frame = pose.Length >= 12 ? (moving && (int)phase != 3 ? (int)phase : 1) : 0;
                Renderer.sprite = pose[poseFacing * (pose.Length >= 12 ? 3 : 1) + frame];
            }
            Renderer.flipX=false;
            if (grandmaPoses != null)
            {
                float stride = phase * Mathf.PI * .5f;
                if (row == 1)
                {
                    int view = facing == 3 ? 2 : facing == 0 ? 0 : 1;
                    Renderer.sprite = grandmaPoses[view, (int)phase];
                    Renderer.flipX = facing == 2;
                    transform.localScale = Vector3.Scale(grandmaScale, new Vector3(1, 1 + .008f * Mathf.Cos(stride * 2), 1));
                    transform.localRotation = Quaternion.Euler(0, 0, .7f * Mathf.Sin(stride));
                }
                else
                {
                    transform.localScale = grandmaScale;
                    transform.localRotation = Quaternion.identity;
                }
            }
            if(HoldingPlate && CarryPoses!=null){
                int sector=walkSector>=0?walkSector:facing==1?6:facing==2?2:facing==3?4:0;
                int heading=sector>4?8-sector:sector;
                int step=moving && (int)phase!=3?(int)phase:1;
                Renderer.sprite=CarryPoses[heading*3+step];
                Renderer.flipX=sector>0 && sector<4;
            }
            Renderer.sortingOrder = Depth(transform.position.y);
        }

        // Ground the illustrated figures at their shared foot pivot, not the bounding
        // box of each stride. The volumetric kitchen actor already has its own shadow.
        static Sprite sole;
        SpriteRenderer contact;
        float contactSpan;
        void Start()
        {
            if (!Renderer || Idle == null || Idle.Length == 0 || !Idle[0] || GetComponentInChildren<GrandmaFigure>()) return;
            if (!sole)
            {
                const int w = 96, h = 32;
                var tex = new Texture2D(w,h,TextureFormat.RGBA32,false) { wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < h; ++y)
                for (int x = 0; x < w; ++x)
                {
                    float u = (x + .5f) * (2f/w) - 1, v = (y + .5f) * (2f/h) - 1;
                    float core = 1f - Mathf.Clamp01(2.5f*u*u + 4*v*v);
                    float rim = 1f - Mathf.Clamp01(u*u + v*v);
                    tex.SetPixel(x,y,new Color(.085f,.056f,.062f,.24f*core*core + .32f*rim*rim));
                }
                tex.Apply(false,true);
                sole = Sprite.Create(tex,new Rect(0,0,w,h),new Vector2(.5f,.5f),w,0,SpriteMeshType.FullRect);
            }
            contact = new GameObject("Foot contact") { layer = gameObject.layer }.AddComponent<SpriteRenderer>();
            contact.transform.SetParent(transform,false);
            contact.sprite = sole;
            contactSpan = Idle[0].bounds.size.y;
            contact.transform.localPosition = new Vector3(0,.014f * contactSpan,0);
        }

        void LateUpdate()
        {
            if (!contact) return;
            contact.enabled = Renderer && Renderer.enabled && !Renderer.forceRenderingOff && Renderer.sprite;
            if (!contact.enabled) return;
            contact.sortingLayerID = Renderer.sortingLayerID;
            contact.sortingOrder = Renderer.sortingOrder - 1;
            contact.color = new Color(1,1,1,Renderer.color.a);
            float width = facing == 1 || facing == 2 ? .37f : .43f;
            if (previousRow == 3) width += .08f;
            contact.transform.localScale = new Vector3(contactSpan * width, contactSpan * .32f, 1);
        }

        void OnDisable()
        {
            if (contact) contact.enabled = false;
        }

        public static int Depth(float groundY) => 2000 - Mathf.RoundToInt(groundY * 100);

        void OnDestroy()
        {
            if (grandmaPoses != null) foreach (var sprite in grandmaPoses) Destroy(sprite);
        }
    }
}
