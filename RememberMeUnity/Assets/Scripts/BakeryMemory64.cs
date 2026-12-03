using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Vector2Int[] BakeryRounds =
        {
            new(2, 2), new(3, 2), new(4, 3), new(4, 3), new(4, 4), new(4, 4)
        };
        static readonly float[] BakeryPairSeconds = { 9, 15, 34, 39, 52, 58 };
        static readonly int[] PairIngredients65 = { 0, 1, 2, 3, 5, 6, 7, 9 };
        int[] bakeryDeck = Array.Empty<int>();
        Text bakeryMemoryClock;
        Image bakeryMemoryBar;
        readonly List<RawImage> bakeryLidArt = new();
        int bakeryFirstLid, bakerySecondLid, bakeryMatches, bakeryHints, bakeryRetries;
        int bakeryHintFirst, bakeryHintSecond;
        bool BakeryBetweenGames => Bakery.bakeryRound == BakeryRounds.Length && !Bakery.bakeryShopOpened66 && Bakery.bakeryOrder65 == 0 && !Bakery.bakeryServed65;
        float bakeryMemoryTime, bakeryTimeLimit, bakeryRevealTime, bakeryFirstLiftAt, bakerySecondLiftAt;
        bool bakeryClockStarted, bakeryMemoryApology;
        string bakeryMemoryNote;
        bool BakeryMemoryWon => bakeryMatches == bakeryDeck.Length / 2;
        int bakeryFoundLids;
        bool BakeryLidMatched(int i) => (bakeryFoundLids & (1 << i)) != 0;

        void ResetBakeryRound(bool retry = false)
        {
            if (Bakery.bakeryRound >= BakeryRounds.Length) return;
            bakeryRetries = retry ? bakeryRetries + 1 : 0;
            var size = BakeryRounds[Bakery.bakeryRound];
            int length = size.x * size.y;
            bakeryDeck = new int[length];
            for (int i = 0; i < length; i++) bakeryDeck[i] = i / 2;
            var random = new System.Random(6129 + Bakery.bakeryRound * 77);
            for (int i = length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (bakeryDeck[i], bakeryDeck[j]) = (bakeryDeck[j], bakeryDeck[i]);
            }
            bakeryFirstLid = bakerySecondLid = -1;
            bakeryMatches = bakeryHints = bakeryFoundLids = 0;
            bakeryClockStarted = bakeryMemoryApology = false;
            bakeryRevealTime = 0;
            bakeryTimeLimit = bakeryMemoryTime = BakeryPairSeconds[Bakery.bakeryRound] * (1 + .25f * Math.Min(4, bakeryRetries));
            AssignBakeryHint65();
        }

        string BakeryCoordinate(int index)
        {
            int width = BakeryRounds[Bakery.bakeryRound].x;
            return ((char)('A' + index % width)).ToString() + (1 + index / width);
        }

        void AssignBakeryHint65()
        {
            bakeryHintFirst = bakeryHintSecond = -1;
            var remaining = new List<int>();
            for (int i = 0; i < bakeryDeck.Length; i++)
                if (!BakeryLidMatched(i)) remaining.Add(i);
            if (remaining.Count < 2) return;
            bakeryHintFirst = remaining[(bakeryHints + Bakery.bakeryRound * 3) % remaining.Count];
            int pattern = (bakeryHints++ + Bakery.bakeryRound * 2) % 5;
            bool mistaken = remaining.Count > 2 && (pattern == 1 || pattern == 3);
            bakeryHintSecond = remaining.Find(i => i != bakeryHintFirst &&
                (bakeryDeck[i] == bakeryDeck[bakeryHintFirst]) != mistaken);
            bakeryMemoryNote = "Grandma: Try " + BakeryCoordinate(bakeryHintFirst) + " and " + BakeryCoordinate(bakeryHintSecond) +
                ". I think I set those together.";
        }

        void PaintBakeryMemory()
        {
            var size = BakeryRounds[Bakery.bakeryRound];
            BakeryText(bakeryPage, new Rect(548, 9, 420, 51), (Bakery.bakeryRound + 1) + " / 6 trays",
                23, BakeryCream, TextAnchor.MiddleRight);
            BakeryShadow(601, 397, 80);
            BakeryPerson(bakeryPage, bakeryMemoryApology ? "GrandmaSorry67" : "Grandma", 601, 397, 230);
            var notes = BakeryPanel("Grandma’s pantry card", new Rect(773, 102, 351, 430), BakeryPaper);
            BakeryText(notes, new Rect(19, 13, 311, 40), "Match the ingredients", 27, BakeryInk, bold: true);
            string dimensions = Bakery.bakeryRound == 1 ? "2 × 3" : size.x + " × " + size.y;
            BakeryText(notes, new Rect(19, 55, 311, 28),
                dimensions + " tray  ·  " + bakeryMatches + " / " + bakeryDeck.Length / 2 + " pairs", 19, BakeryInk);
            BakeryText(notes, new Rect(19, 86, 311, 42), "Click two tins, or choose with arrows and E.", 17, BakeryInk);
            const float pitchX = 139, pitchY = 55;
            float x0 = 369 - (size.x - 1) * pitchX / 2;
            float y0 = 623 - (size.y - 1) * pitchY;
            var crocks = LoadTexture("PantryCrocks");
            bakeryLidArt.Clear();
            for (int i = 0; i < bakeryDeck.Length; i++)
            {
                int index = i;
                bool showing = BakeryLidMatched(i) || i == bakeryFirstLid || i == bakerySecondLid;
                int row = i / size.x;
                float x = x0 + i % size.x * pitchX;
                float baseY = y0 + row * pitchY;
                float artSize = 52 + row * 3;
                var area = new Rect(x - artSize * .48f, baseY - artSize + 5, artSize + 8, artSize - 5);
                KitchenOvalShape(bakeryPage, "Tin contact shadow", new Rect(x - artSize * .36f, baseY - 6, artSize * .78f, 11),
                    new Color(.19f, .11f, .07f, .07f), new Color(.19f, .11f, .07f, .42f));
                var tile = BakeryButton(bakeryPage, area, "Tin " + BakeryCoordinate(i),
                    () => RevealBakeryLid(index), Color.clear, false);
                tile.interactable = !showing && bakeryMemoryTime > 0 && !BakeryMemoryWon && !bakeryMemoryApology;
                var frame = (RectTransform)tile.transform;
                var art = new Rect(-2, -5, artSize, artSize);
                RawImage lifting = null;
                if (showing)
                {
                    int ingredient = PairIngredients65[bakeryDeck[i]];
                    var body = new Rect(art.x, art.y + art.height * .44f, art.width, art.height * .56f);
                    PantryImage(frame, "Porcelain tin body", body, crocks).uvRect = new Rect(0, .5f, 1f / 3, .28f);
                    KitchenOvalShape(frame, "Open tin", new Rect(body.x + artSize * .145f, body.y - 5, artSize * .70f, 12),
                        BakeryCream, BakeryWood, .16f);
                    BakeryFood(frame, IngredientFood65(ingredient), new Rect(art.x, 0, artSize, artSize * .72f));
                    if (!BakeryLidMatched(i))
                    {
                        lifting = PantryImage(frame, "Lifting porcelain lid", art, crocks);
                        lifting.uvRect = CrockCell(4);
                    }
                    BakeryObjectLabel(tile, new Rect(artSize - 4, area.height - 20, 74, 19),
                        BakeryFoods[ingredient], 12);
                }
                else
                {
                    PantryImage(frame, "Painted porcelain tin", art, crocks).uvRect = CrockCell(0);
                    BakeryObjectLabel(tile, new Rect(artSize - 30, area.height - 19, 28, 17), BakeryCoordinate(i), 13);
                }
                bakeryLidArt.Add(lifting);
            }

            bakeryMemoryClock = KitchenText(notes, "Countdown", new Rect(19, 131, 311, 30), "", 18,
                BakeryInk, TextAnchor.MiddleLeft, true);
            KitchenFill(notes, "Timer rail", new Rect(20, 165, 309, 8), new Color(.61f, .49f, .33f));
            bakeryMemoryBar = KitchenFill(notes, "Timer fill", new Rect(20, 165, 309, 8), BakeryGreen);
            BakeryText(notes, new Rect(19, 184, 311, 99),
                BakeryMemoryWon ? "Grandma: These are all ready for our bakery." :
                bakeryMemoryTime <= 0 ? "Try the same tray again with more time, or go on to the next tray." :
                bakeryMemoryNote, 19, BakeryInk);
            if (BakeryMemoryWon)
                BakeryButton(notes, new Rect(19, 288, 311, 48), Bakery.bakeryRound + 1 == BakeryRounds.Length ?
                    "Put the tins away" : "Next tray", AdvanceBakeryMemory, BakeryGreen);
            else if (bakeryMemoryApology)
                BakeryButton(notes, new Rect(19, 288, 311, 48), "Try another pair", () =>
                {
                    bakeryMemoryApology = false;
                    AssignBakeryHint65();
                    PaintBakery();
                }, BakeryGreen);
            else if (bakeryMemoryTime <= 0)
                BakeryButton(notes, new Rect(19, 288, 311, 48), "Retry with more time", () =>
                {
                    ResetBakeryRound(true);
                    bakeryFocus = 0;
                    PaintBakery();
                }, BakeryRose);
            if (!BakeryMemoryWon)
                BakeryButton(notes, new Rect(19, 354, 311, 41), "Skip this tray", AdvanceBakeryMemory, BakeryWood);
            if (BakeryMemoryWon || bakeryMemoryApology || bakeryMemoryTime <= 0)
                bakeryFocus = bakeryDeck.Length;
            else if (bakeryFocus >= bakeryDeck.Length || !bakeryButtons[bakeryFocus].interactable)
            {
                int next = bakeryButtons.FindIndex(button => button.interactable);
                if (next >= 0) bakeryFocus = next;
            }
        }

        void RevealBakeryLid(int index)
        {
            if (bakeryMemoryTime <= 0 || BakeryLidMatched(index) || index == bakeryFirstLid ||
                bakerySecondLid >= 0 || BakeryMemoryWon || bakeryMemoryApology) return;
            bakeryClockStarted = true;
            if (bakeryFirstLid < 0)
            {
                bakeryFirstLid = index;
                bakeryFirstLiftAt = Time.unscaledTime;
            }
            else
            {
                bakerySecondLid = index;
                bakeryRevealTime = .78f;
                bakerySecondLiftAt = Time.unscaledTime;
            }
            Play("RM_StoryTap", .22f);
            PaintBakery();
        }

        void AdvanceBakeryMemory()
        {
            Bakery.bakeryRound++;
            bakeryFocus = 0;
            ResetBakeryRound();
            if (BakeryBetweenGames) Play("RM_StoryTap", .24f);
            SaveKeepsake();
            PaintBakery();
        }

        void TickBakeryMemory(float dt)
        {
            if (bakerySecondLid >= 0)
            {
                bakeryRevealTime -= dt;
                if (bakeryRevealTime <= 0)
                {
                    bool followedHint = bakeryHintFirst == bakeryFirstLid && bakeryHintSecond == bakerySecondLid ||
                        bakeryHintSecond == bakeryFirstLid && bakeryHintFirst == bakerySecondLid;
                    if (bakeryDeck[bakeryFirstLid] == bakeryDeck[bakerySecondLid])
                    {
                        bakeryFoundLids |= (1 << bakeryFirstLid) | (1 << bakerySecondLid);
                        bakeryMatches++;
                        AssignBakeryHint65();
                        Play("RM_Chime", .22f);
                    }
                    else if (followedHint)
                    {
                        bakeryMemoryApology = true;
                        bakeryMemoryNote = "Grandma: I got those two mixed up. I should have remembered where I put them. We can look together.";
                    }
                    else AssignBakeryHint65();
                    bakeryFirstLid = bakerySecondLid = -1;
                    PaintBakery();
                }
            }
            else if (bakeryClockStarted && !BakeryMemoryWon && bakeryMemoryTime > 0 && !bakeryMemoryApology)
            {
                bakeryMemoryTime = Mathf.Max(0, bakeryMemoryTime - dt);
                if (bakeryMemoryTime <= 0) PaintBakery();
            }
            if (!bakeryMemoryClock) return;
            bakeryMemoryClock.text = bakeryMemoryApology ? "Take a moment together" :
                !bakeryClockStarted ? "Timer starts when you lift a tin" : Mathf.CeilToInt(bakeryMemoryTime) + " seconds left";
            bakeryMemoryBar.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 309 * bakeryMemoryTime / bakeryTimeLimit);
            AnimateBakeryLid(bakeryFirstLid, bakeryFirstLiftAt);
            AnimateBakeryLid(bakerySecondLid, bakerySecondLiftAt);
        }

        void AnimateBakeryLid(int index, float started)
        {
            if (index < 0 || !bakeryLidArt[index]) return;
            var lid = bakeryLidArt[index];
            float t = Mathf.SmoothStep(0, 1, Mathf.Clamp01((Time.unscaledTime - started) * 3.5f));
            lid.color = new Color(1, 1, 1, 1 - t);
            lid.rectTransform.localEulerAngles = new Vector3(0, 0, -18 * t);
            lid.rectTransform.localScale = new Vector3(1 + t * .12f, 1 - t * .34f, 1);
        }
    }
}
