using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        const int BakeryFoldCount = 6;
        const int BakeryRaceRounds = 3, BakeryRaceTarget = 4;
        static readonly float[] BakeryBeatCenters = { .29f, .70f, .47f, .79f };
        static readonly Rect BakeryRail = new(214, 604, 491, 24);
        RawImage bakeryBowlArt, bakeryGrandmaBowl;
        Image bakeryBeatMarker;
        Text bakeryGraceScore, bakeryGrandmaScore, bakeryStirFeedback;
        float bakeryStirTime, bakeryLastFoldAt, bakeryGrandmaNextBeat;
        float bakeryGraceStrokeAt, bakeryGrandmaStrokeAt;
        int bakeryPlayerFolds, bakeryGrandmaFolds, bakeryMisses, bakeryStirRetries, bakeryGrandmaSlips;
        bool bakeryStirRunning, bakeryRaceLost, bakeryFirstLoss, bakeryGrandmaSlip;

        float BakeryMarkerPosition => Mathf.PingPong(bakeryStirTime * .68f, 1f);
        float BakeryBeatCenter => BakeryBeatCenters[Mathf.Min(bakeryPlayerFolds, BakeryRaceTarget - 1)];
        float BakeryHalfWindow => Mathf.Min(.22f, .115f + (bakeryStirRetries + bakeryMisses) * .025f);
        bool BakeryRaceDone => Bakery.bakeryFolds >= BakeryFoldCount;
        bool BakeryOpeningHeat => Bakery.bakeryRaceWins70 == 0 && !Bakery.bakeryGrandmaWon70;

        void ResetBakeryRace()
        {
            bakeryStirRunning = bakeryRaceLost = bakeryFirstLoss = bakeryGrandmaSlip = false;
            if (Bakery.bakeryGrandmaWon70 && Bakery.bakeryRaceWins70 == 0 && !BakeryRaceDone)
                bakeryFirstLoss = bakeryRaceLost = true;
            bakeryStirTime = 0;
            bakeryLastFoldAt = bakeryGraceStrokeAt = bakeryGrandmaStrokeAt = -10;
            bakeryPlayerFolds = bakeryGrandmaFolds = bakeryMisses = 0;
            bakeryStirRetries = bakeryRaceLost ? 1 : 0;
        }

        void PaintBakeryStir()
        {
            int round = Mathf.Min(Bakery.bakeryRaceWins70 + 1, BakeryRaceRounds);
            string roundLabel = BakeryOpeningHeat || bakeryFirstLoss ? "Practice round" : StoryText.Format("Round {0} of {1}", round, BakeryRaceRounds);
            BakeryText(bakeryPage, new Rect(575, 14, 212, 42), roundLabel,
                23, BakeryCream, TextAnchor.MiddleRight);

            BakeryPerson(bakeryPage, "Grace", 325, 435, 160);
            BakeryPerson(bakeryPage, BakeryRaceDone || bakeryGrandmaSlip ? "GrandmaSorry67" : "Grandma", 593, 435, 192);
            var counter = BakeryPanel("Mixing counter", new Rect(198, 405, 523, 160), BakeryWood);
            BakeryPicture(counter, "Kitchen", new Rect(6, 5, 509, 145), new Rect(.36f, .215f, .28f, .145f));
            var leftBowl = new Rect(263, 359, 124, 165);
            var rightBowl = new Rect(531, 359, 124, 165);
            bakeryBowlArt = PaintRaceBowl(leftBowl);
            bakeryGrandmaBowl = PaintRaceBowl(rightBowl);
            var board = BakeryPanel("Race controls", new Rect(198, 588, 523, 111), BakeryWood);
            string action = BakeryRaceDone ? "Set the bowls down" : bakeryStirRunning ? "Stir  ·  E" :
                bakeryRaceLost ? "Race again" : Bakery.bakeryRaceWins70 > 0 ? "Start next round" : "Start race";
            if (bakeryStirRunning)
            {
                KitchenFill(bakeryPage, "Beat rail", BakeryRail, new Color(.13f, .10f, .08f));
                var target = new Rect(BakeryRail.x + BakeryRail.width * (BakeryBeatCenter - BakeryHalfWindow),
                    BakeryRail.y, BakeryRail.width * 2 * BakeryHalfWindow, BakeryRail.height);
                KitchenFill(bakeryPage, "Green zone", target, BakeryGreen);
                bakeryBeatMarker = KitchenFill(bakeryPage, "Timing marker",
                    new Rect(BakeryRail.x - 3, BakeryRail.y - 5, 6, BakeryRail.height + 10), BakeryGold);
                BakeryButton(bakeryPage, leftBowl, action, TryBakeryStir, Color.clear, false);
            }
            BakeryButton(board, new Rect(16, 53, 489, 43), action,
                BakeryRaceDone ? FinishBakery64 : TryBakeryStir, BakeryGreen);

            var card = BakeryPanel("Race card", new Rect(765, 224, 353, 324), BakeryPaper);
            BakeryText(card, new Rect(23, 15, 304, 35), "Four folds to win", 27, BakeryInk, bold: true);
            BakeryText(card, new Rect(23, 53, 304, 55), "Press E or click your bowl when the marker reaches green.",
                20, BakeryInk);
            bakeryGraceScore = KitchenText(card, "Grace score", new Rect(23, 119, 141, 27), "", 20, BakeryInk);
            bakeryGrandmaScore = KitchenText(card, "Grandma score", new Rect(170, 119, 157, 27), "", 20, BakeryInk);
            KitchenFill(card, "Score rule", new Rect(23, 155, 304, 1), BakeryWood);
            bakeryStirFeedback = KitchenText(card, "At the counter", new Rect(23, 167, 304, 133),
                BakeryRaceDone ? "Grandma: Drat, my hand again. The doctor said the shake was a separate thing.\nGrace: I’ll hold the bowl." :
                bakeryFirstLoss ? "Grandma: See? I’m still quick. The doctor says one day I might need someone here night and day. Today I’m doing fine. Ready to go again?" :
                bakeryRaceLost ? "Grandma: That one’s mine. Shall we go again?" :
                bakeryStirRunning ? "Grandma: Round and round, love." :
                Bakery.bakeryRaceWins70 > 0 ? "Grace: That round’s mine. Ready for another?" :
                "Grandma: Ready when you are, Gracie.", 21, BakeryInk);
            UpdateBakeryRaceScores();
            bakeryFocus = bakeryStirRunning ? 1 : 0;
        }

        RawImage PaintRaceBowl(Rect area)
        {
            KitchenOvalShape(bakeryPage, "Bowl shadow", new Rect(area.x + 20, area.y + 141, area.width - 40, 13),
                new Color(.19f, .11f, .07f, .05f), new Color(.19f, .11f, .07f, .42f));
            return BakeryPicture(bakeryPage, "Stir", area, new Rect(0, 0, .25f, 1));
        }

        void TryBakeryStir()
        {
            if (BakeryRaceDone || bakeryStirRunning && bakeryPlayerFolds >= BakeryRaceTarget) return;
            if (!bakeryStirRunning)
            {
                bakeryStirRunning = true;
                bakeryRaceLost = bakeryFirstLoss = bakeryGrandmaSlip = false;
                bakeryStirTime = 0;
                bakeryPlayerFolds = bakeryGrandmaFolds = bakeryMisses = bakeryGrandmaSlips = 0;
                bakeryLastFoldAt = bakeryGraceStrokeAt = bakeryGrandmaStrokeAt = -10;
                bakeryGrandmaNextBeat = BakeryOpeningHeat ? .30f : 1.2f;
                PaintBakery();
                return;
            }
            if (bakeryStirTime - bakeryLastFoldAt < .34f) return;
            bakeryGraceStrokeAt = Time.unscaledTime;
            if (Mathf.Abs(BakeryMarkerPosition - BakeryBeatCenter) > BakeryHalfWindow)
            {
                bakeryMisses++;
                PaintBakery();
                bakeryStirFeedback.text = StoryText.Display("Grandma: Wait till it comes round to the green.");
                return;
            }

            bakeryPlayerFolds++;
            bakeryMisses = 0;
            bakeryLastFoldAt = bakeryStirTime;
            Play("RM_StoryTap", .22f);
            if (bakeryPlayerFolds == BakeryRaceTarget)
            {
                // Give the last two slips time to play even if Grace finishes first.
                if (Bakery.bakeryRaceWins70 == BakeryRaceRounds - 1 && bakeryGrandmaSlips < 2)
                {
                    PaintBakery();
                    bakeryStirFeedback.text = StoryText.Display("Grace: I’m done. I’ll wait for Grandma.");
                    return;
                }
                EndBakeryRace(true);
            }
            else PaintBakery();
        }

        void EndBakeryRace(bool won)
        {
            bakeryStirRunning = false;
            bakeryRaceLost = !won;
            if (won)
            {
                Bakery.bakeryRaceWins70++;
                if (Bakery.bakeryRaceWins70 == BakeryRaceRounds) Bakery.bakeryFolds = BakeryFoldCount;
                bakeryStirRetries = 0;
                Play("RM_Chime", .25f);
            }
            else
            {
                bakeryFirstLoss = BakeryOpeningHeat;
                Bakery.bakeryGrandmaWon70 = true;
                bakeryStirRetries++;
            }
            SaveKeepsake();
            PaintBakery();
        }

        void UpdateBakeryRaceScores()
        {
            if (!bakeryGraceScore) return;
            bakeryGraceScore.text = StoryText.Format("{0}   {1} / {2}", StoryText.Display("Grace"), bakeryPlayerFolds, BakeryRaceTarget);
            bakeryGrandmaScore.text = StoryText.Format("{0}   {1} / {2}", StoryText.Display("Grandma"), bakeryGrandmaFolds, BakeryRaceTarget);
        }

        void TickBakeryStir(float dt)
        {
            if (bakeryStirRunning)
            {
                bakeryStirTime += Mathf.Min(dt, .05f);
                if (bakeryStirTime >= bakeryGrandmaNextBeat)
                {
                    bool finalRound = Bakery.bakeryRaceWins70 == BakeryRaceRounds - 1;
                    bakeryGrandmaStrokeAt = Time.unscaledTime;
                    if (finalRound && bakeryGrandmaFolds >= 2)
                    {
                        if (!bakeryGrandmaSlip)
                        {
                            bakeryGrandmaSlip = true;
                            PaintBakery();
                        }
                        bakeryGrandmaSlips++;
                        bakeryStirFeedback.text = StoryText.Display(bakeryGrandmaSlips == 1 ?
                            "Grandma: Oh! There goes my spoon." : "Grandma: Oh, the spoon slipped again.");
                        if (bakeryGrandmaSlips == 2) bakeryGrandmaFolds = 3;
                        bakeryGrandmaNextBeat = bakeryGrandmaSlips == 2 ? float.PositiveInfinity : bakeryGrandmaNextBeat + 1.15f;
                        if (bakeryPlayerFolds >= BakeryRaceTarget && bakeryGrandmaSlips >= 2) EndBakeryRace(true);
                    }
                    else
                    {
                        bakeryGrandmaFolds++;
                        bakeryGrandmaNextBeat += BakeryOpeningHeat ? .31f : 1.8f + bakeryStirRetries * .48f;
                        if (bakeryGrandmaFolds == BakeryRaceTarget) EndBakeryRace(false);
                    }
                    UpdateBakeryRaceScores();
                }
            }
            if (bakeryBeatMarker)
                bakeryBeatMarker.rectTransform.anchoredPosition =
                    new Vector2(BakeryRail.x - 3 + BakeryRail.width * BakeryMarkerPosition, -BakeryRail.y + 5);
            PaintBowlFrame(bakeryBowlArt, Time.unscaledTime - bakeryGraceStrokeAt, false);
            PaintBowlFrame(bakeryGrandmaBowl, Time.unscaledTime - bakeryGrandmaStrokeAt, bakeryGrandmaSlip);
        }

        void PaintBowlFrame(RawImage bowl, float elapsed, bool slipped)
        {
            if (!bowl) return;
            int frame = elapsed >= .40f ? 0 : Mathf.Clamp(1 + (int)(elapsed / .10f), 1, 3);
            bowl.uvRect = new Rect(frame * .25f, 0, .25f, 1);
            bowl.rectTransform.localEulerAngles = new Vector3(0, 0,
                slipped && elapsed < .36f ? Mathf.Sin(elapsed * 72) * 2.2f * (1 - elapsed / .36f) : 0);
        }
    }
}
