using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        Sprite[] goodbyePoses;

        void WaveGoodbyeFromKitchen()
        {
            if (goodbyePoses == null)
            {
                var atlas = Resources.Load<Texture2D>("KitchenChapter/Art/FamilyMotion57");
                int width = atlas.width / 4, height = atlas.height / 3;
                float ppu = height * .94f / grandma.View.Idle[0].bounds.size.y;
                goodbyePoses = new Sprite[4];
                for (int i = 0; i < 4; i++)
                {
                    goodbyePoses[i] = Sprite.Create(atlas, new Rect(i * width, 0, width, height),
                        new Vector2(.5f, .025f), ppu, 0, SpriteMeshType.FullRect);
                    roomPropSprites.Add(goodbyePoses[i]);
                }
            }
            grace.View.Look(World(grandma.Feet - grace.Feet));
            PauseBeat(1.7f, () =>
                Say("Grandma", Expression.Warm, new[]{"Walk slowly now—mind the crooked star."}, () =>
                {
                    storyDemo.step = Beat.ToStudy;
                    Cross(Room.Dining);
                    Say("Grace", Expression.Warm, new[]{"Okay! I won’t drop it!"});
                }), t =>
                {
                    int frame = t < .18f ? 0 : t < .40f ? 1 : t < .64f ? 2 : t < .82f ? 1 : 3;
                    grandma.Renderer.sprite = goodbyePoses[frame];
                });
        }
    }
}
