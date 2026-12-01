using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        void WaveGoodbyeFromKitchen()
        {
            grandma.View.Look(World(grace.Feet - grandma.Feet));
            grace.View.Look(World(grandma.Feet - grace.Feet));
            PauseBeat(1.7f, () =>
                Say("Grandma", Expression.Warm, new[]{"Walk slowly now—mind the crooked star."}, () =>
                {
                    storyDemo.step = Beat.ToStudy;
                    Cross(Room.Dining);
                    Say("Grace", Expression.Warm, new[]{"Okay! I won’t drop it!"});
                }));
        }
    }
}
