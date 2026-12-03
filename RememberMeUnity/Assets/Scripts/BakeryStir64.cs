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
        static readonly Rect BakeryRail = new(245, 665, 500, 25);
        float BakeryMarkerPosition => Mathf.PingPong(bakeryStirTime * .68f, 1f);
        float BakeryBeatCenter => BakeryBeatCenters[Mathf.Min(Bakery.bakeryFolds, BakeryFoldCount - 1)];
        float BakeryHalfWindow => Mathf.Min(.18f, (Bakery.bakeryFolds < 2 ? .118f : .078f) + bakeryMisses * .016f);

        void PaintBakeryStir()
        {
            bool done = Bakery.bakeryFolds >= BakeryFoldCount;
            var card = BakeryPanel("Recipe card", new Rect(779, 112, 345, 393), BakeryPaper);
            BakeryText(bakeryPage, new Rect(538, 10, 432, 50), Bakery.bakeryFolds + " / " + BakeryFoldCount + " folds",
                23, BakeryCream, TextAnchor.MiddleRight);
            BakeryShadow(325, 395, 82);
            BakeryPerson(bakeryPage, "Grandma", 325, 395, 223);
            KitchenOvalShape(bakeryPage, "Bowl contact shadow", new Rect(405, 573, 190, 25),
                new Color(.19f, .11f, .07f, .06f), new Color(.19f, .11f, .07f, .42f));
            bakeryBowlArt = BakeryPicture(bakeryPage, "Stir", new Rect(369, 277, 252, 336), new Rect(0, 0, .25f, 1));
            string action = done ? "Set the bowl down" : bakeryStirRunning ? "Stir  ·  E" :
                bakeryStirRetries == 0 ? "Start  ·  E" : "Continue with more time";
            var bowl = BakeryButton(bakeryPage, new Rect(377, 316, 236, 311), action,
                done ? FinishBakery64 : TryBakeryStir, Color.clear, false);
            BakeryObjectLabel(bowl, new Rect(-9, 274, 254, 37), action, 20);
            if (!done)
            {
                var rail = BakeryRail;
                KitchenFill(bakeryPage, "Beat rail", rail, BakeryWood);
                float width = BakeryHalfWindow * 2 * rail.width;
                var target = new Rect(rail.x + BakeryBeatCenter * rail.width - width / 2, rail.y, width, rail.height);
                KitchenFill(bakeryPage, "Green zone", target, BakeryGreen);
                BakeryText(bakeryPage, target, "STIR", 16, BakeryCream, TextAnchor.MiddleCenter, true);
                bakeryBeatMarker = KitchenFill(bakeryPage, "Timing marker",
                    new Rect(rail.x - 3, rail.y - 5, 6, rail.height + 10), BakeryGold);
                bakeryStirClock = KitchenText(card, "Mixing countdown", new Rect(21, 210, 301, 32), "", 19, BakeryInk);
                UpdateBakeryStirClock();
            }
            BakeryText(card, new Rect(21, 15, 301, 43), done ? "The last batch is ready" : "The last batch", 27, BakeryInk, bold: true);
            if (!done) BakeryText(card, new Rect(21, 62, 301, 108),
                "Click the bowl or press E when the gold marker reaches the green zone. Each hit folds the dough once.", 20, BakeryInk);
            if (!done) BakeryText(card, new Rect(21, 158, 301, 49),
                "You keep your folds if time runs out.", 18, BakeryInk);
            for (int i = 0; i < BakeryFoldCount; i++)
                KitchenOvalShape(card, "Fold " + (i + 1), new Rect(23 + 50 * i, 252, 35, 35),
                    BakeryRose, i < Bakery.bakeryFolds ? BakeryGreen : BakeryPaper, .12f);
            bakeryStirFeedback = KitchenText(card, "Grandma’s feedback", new Rect(21, 297, 301, 77),
                done ? "Grandma: There. Let’s give the dough a moment to rest." :
                    !bakeryStirRunning && bakeryStirRetries > 0 ? "Grandma: Let’s switch hands. Your folds are still there." :
                    "Grandma: I’ll steady the bowl.",
                22, BakeryInk, TextAnchor.MiddleLeft);
            bakeryFocus = 0;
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
            bakeryStirClock.color = bakeryStirRunning && bakeryStirRemaining <= 4 ? BakeryRose : BakeryInk;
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
                bakeryBeatMarker.rectTransform.anchoredPosition =
                    new Vector2(BakeryRail.x - 3 + BakeryRail.width * BakeryMarkerPosition, -BakeryRail.y + 5);
            if (!bakeryBowlArt) return;
            var atlas = BakeryTexture("Stir");
            if (!atlas) return;
            float elapsed = Time.unscaledTime - bakeryLastFoldAt;
            int frame = elapsed >= .40f ? 0 : Mathf.Clamp(1 + (int)(elapsed / .10f), 1, 3);
            bakeryBowlArt.uvRect = new Rect(frame * .25f, 0, .25f, 1);
        }
    }
}
