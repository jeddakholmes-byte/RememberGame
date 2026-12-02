using UnityEngine;

namespace RememberMe
{
    // Painting both hands into one pose keeps their contact exact throughout the walk.
    internal sealed class FlashbackEscort : MonoBehaviour
    {
        public const int Offer = 0;
        public const int Reach = 1;
        public const int Clasp = 2;
        public const int FirstStep = 3;
        public const int Walk = 4;

        SpriteRenderer art;
        Sprite[] poses;
        public Vector2 MotherOffset { get; private set; }
        public float MotherHeight { get; private set; }
        public bool IsShowing => art.enabled;

        public static FlashbackEscort Create(Transform parent, ActorView grace)
        {
            var sheet = Resources.Load<Texture2D>("KitchenChapter/Art/FamilyEscort");
            var escort = new GameObject("Mom and Grace holding hands").AddComponent<FlashbackEscort>();
            escort.transform.SetParent(parent, false);
            escort.art = escort.gameObject.AddComponent<SpriteRenderer>();
            escort.art.sharedMaterial = grace.Renderer.sharedMaterial;
            escort.art.enabled = false;

            int width = sheet.width / 4, height = sheet.height / 2;
            float graceHeight = grace.Idle[0].bounds.size.y * grace.transform.lossyScale.y;
            float pixelScale = height / 410f;
            float pixelsPerUnit = 328 * pixelScale / graceHeight;
            // All frames share the same reference soles. The renderer follows Grace's collider.
            var pivot = new Vector2(91 * pixelScale / width, 23 * pixelScale / height);
            escort.MotherOffset = new Vector2(159, -9) * (pixelScale / pixelsPerUnit);
            escort.MotherHeight = 385 * pixelScale / pixelsPerUnit;
            escort.poses = new Sprite[8];
            for (int i = 0; i < 4; i++)
            {
                var rect = new Rect(i % 4 * width, (1 - i / 4) * height, width, height);
                escort.poses[i] = Sprite.Create(sheet, rect, pivot, pixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
            // The original bottom row shares the exact palette, proportions and hand contact.
            for (int i = 0; i < 4; i++)
            {
                var rect = new Rect(i * width, 0, width, height);
                escort.poses[Walk + i] = Sprite.Create(sheet, rect, pivot, pixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
            return escort;
        }

        public void Show(int pose, Vector2 feet)
        {
            transform.position = feet;
            art.sortingOrder = ActorView.Depth(feet.y + MotherOffset.y);
            art.sprite = poses[pose];
            art.color = Color.white;
            art.enabled = true;
        }

        public void Hide() => art.enabled = false;

        void OnDestroy()
        {
            if (poses != null) foreach (var pose in poses) Destroy(pose);
        }
    }
}
