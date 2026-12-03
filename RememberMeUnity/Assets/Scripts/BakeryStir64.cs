using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        const int BakeryFoldCount = 6;
        static readonly float[] BakeryBeatCenters = { .29f, .70f, .47f, .79f, .25f, .60f };
        RawImage bakeryBowlArt;
        Image bakeryBeatMarker;
        Text bakeryStirFeedback, bakeryStirClock;
        float bakeryStirTime, bakeryStirRemaining, bakeryLastFoldAt = -10;
        int bakeryMisses, bakeryStirRetries;
        bool bakeryStirRunning;
        const float BakeryRail = 590;
        float BakeryMarkerPosition => Mathf.PingPong(bakeryStirTime * .68f, 1f);
        float BakeryBeatCenter => BakeryBeatCenters[Mathf.Min(Bakery.bakeryFolds, BakeryFoldCount - 1)];
        float BakeryHalfWindow => Mathf.Min(.18f, (Bakery.bakeryFolds < 2 ? .118f : .078f) + bakeryMisses * .016f);

        void PaintBakeryStir()
        {
            bool done = Bakery.bakeryFolds >= BakeryFoldCount;
            var stage = BakeryPanel("Mixing counter", new Rect(24, 96, 739, 593), BakeryWood);
            var card = BakeryPanel("Recipe card", new Rect(780, 96, 347, 593), BakeryPaper);
            BakeryText(bakeryPage, new Rect(538, 10, 432, 50), Bakery.bakeryFolds + " / " + BakeryFoldCount + " folds",
                23, BakeryCream, TextAnchor.MiddleRight);
            BakeryText(stage, new Rect(33, 15, 673, 44), done ? "The last batch is ready" : "Fold the dough with Grandma",
                29, BakeryCream, TextAnchor.MiddleCenter, true);
            var worktop = new Rect(33, 71, 671, 320);
            BakeryPicture(stage, "Kitchen", worktop, new Rect(.36f, .215f, .28f, .145f));
            KitchenOvalShape(stage, "Bowl shadow", new Rect(252, 339, 236, 31),
                new Color(.19f, .11f, .07f, .04f), new Color(.19f, .11f, .07f, .46f));
            bakeryBowlArt = BakeryPicture(stage, "Stir", new Rect(248, 63, 241, 321), new Rect(0, 0, .25f, 1));
            var rail = new Rect(73, 420, BakeryRail, 39);
            KitchenFill(stage, "Beat rail", rail, new Color(.43f, .31f, .22f));
            if (!done)
            {
                float width = BakeryHalfWindow * 2 * BakeryRail;
                var target = new Rect(rail.x + BakeryBeatCenter * BakeryRail - width / 2, rail.y, width, rail.height);
                KitchenFill(stage, "Green zone", target, BakeryGreen);
                BakeryText(stage, target, "STIR", 17, BakeryCream, TextAnchor.MiddleCenter, true);
                var button = BakeryButton(stage, rail, "Timing track", TryBakeryStir, Color.clear, false);
                button.transition = Selectable.Transition.None;
                bakeryBeatMarker = KitchenFill(stage, "Timing marker", new Rect(rail.x, rail.y - 8, 6, rail.height + 16), BakeryGold);
                if (bakeryStirRunning)
                    BakeryButton(stage, new Rect(200, 483, 336, 51), "Stir  ·  E", TryBakeryStir, BakeryGreen);
                else
                    BakeryButton(stage, new Rect(200, 483, 336, 51),
                        bakeryStirRetries == 0 ? "Start  ·  E" : "Continue with more time", TryBakeryStir, BakeryGreen);
                bakeryStirClock = KitchenText(stage, "Mixing countdown", new Rect(73, 542, 590, 30), "", 21,
                    BakeryCream);
                UpdateBakeryStirClock();
            }
            else
                BakeryButton(stage, new Rect(200, 483, 336, 51),
                    "Set the bowl down", FinishBakery64, BakeryGreen);
            BakeryText(card, new Rect(22, 21, 301, 43), "The last batch", 28, BakeryInk, bold: true);
            if (!done) BakeryText(card, new Rect(22, 86, 301, 111),
                "Press E, or click Stir, when the gold marker is inside the green zone. Each hit folds the dough once.", 21, BakeryInk);
            if (!done) BakeryText(card, new Rect(22, 211, 301, 80),
                "The green zone moves after every fold. If time runs out, keep your folds and take another turn.", 20, BakeryInk);
            for (int i = 0; i < BakeryFoldCount; i++)
                KitchenOvalShape(card, "Fold " + (i + 1), new Rect(23 + 50 * i, 315, 35, 35),
                    BakeryRose, i < Bakery.bakeryFolds ? BakeryGreen : BakeryPaper, .12f);
            bakeryStirFeedback = KitchenText(card, "Grandma’s feedback", new Rect(22, 373, 300, 139),
                done ? "Grandma: There. Let’s give the dough a moment to rest." :
                    !bakeryStirRunning && bakeryStirRetries > 0 ? "Grandma: Let’s switch hands. Your folds are still there." :
                    "Grandma: I’ll steady the bowl.",
                22, BakeryInk, TextAnchor.MiddleLeft);
            bakeryFocus = done ? bakeryButtons.Count - 1 : 0;
        }

        void TryBakeryStir()
        {
            if (Bakery.bakeryFolds >= BakeryFoldCount) return;
            if (!bakeryStirRunning)
            {
                bakeryStirRunning = true;
                bakeryStirTime = 0;
                bakeryStirRemaining = 4 + 2.6f * (BakeryFoldCount - Bakery.bakeryFolds) + 3 * Mathf.Min(3, bakeryStirRetries);
                PaintBakery();
                return;
            }
            if (Time.unscaledTime - bakeryLastFoldAt < .36f) return;
            if (Mathf.Abs(BakeryMarkerPosition - BakeryBeatCenter) > BakeryHalfWindow)
            {
                bakeryMisses++;
                if (bakeryMisses == 3) bakeryStirRemaining += 1.5f;
                PaintBakery();
                bakeryStirFeedback.text = "Grandma: Take your time. Wait until the marker is inside the green.";
                return;
            }
            Bakery.bakeryFolds++;
            bakeryMisses = 0;
            bakeryLastFoldAt = Time.unscaledTime;
            Play("RM_StoryTap", .22f);
            SaveKeepsake();
            PaintBakery();
            if (Bakery.bakeryFolds < BakeryFoldCount)
                bakeryStirFeedback.text = "Grandma: There it goes. Watch for the next green zone.";
        }

        void UpdateBakeryStirClock()
        {
            if (!bakeryStirClock) return;
            bakeryStirClock.text = bakeryStirRunning ? Mathf.CeilToInt(bakeryStirRemaining) + " seconds left" :
                bakeryStirRetries == 0 ? "Timer starts when you’re ready" : "Time is up · folds kept";
            bakeryStirClock.color = bakeryStirRunning && bakeryStirRemaining <= 4 ? BakeryGold : BakeryCream;
        }

        void TickBakeryStir(float dt)
        {
            if (bakeryStirRunning && Bakery.bakeryFolds < BakeryFoldCount)
            {
                // Advance both the marker and its clock on the same capped tick.
                float tick = Mathf.Min(dt, .05f);
                bakeryStirTime += tick;
                bakeryStirRemaining = Mathf.Max(0, bakeryStirRemaining - tick);
                if (bakeryStirRemaining == 0)
                {
                    bakeryStirRunning = false;
                    bakeryStirRetries++;
                    PaintBakery();
                }
                UpdateBakeryStirClock();
            }
            if (bakeryBeatMarker)
                bakeryBeatMarker.rectTransform.anchoredPosition = new Vector2(70 + BakeryRail * BakeryMarkerPosition, -412);
            if (!bakeryBowlArt) return;
            var atlas = BakeryTexture("Stir");
            if (!atlas) return;
            float elapsed = Time.unscaledTime - bakeryLastFoldAt;
            int frame = elapsed >= .40f ? 0 : Mathf.Clamp(1 + (int)(elapsed / .10f), 1, 3);
            bakeryBowlArt.uvRect = new Rect(frame * .25f, 0, .25f, 1);
        }
    }
}
