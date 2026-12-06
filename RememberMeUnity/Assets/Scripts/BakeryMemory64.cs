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
        Image bakeryHintBubble;
        readonly RawImage[] bakeryHintHands = new RawImage[2];
        readonly Vector2[] bakeryHintDestinations = new Vector2[2];
        static readonly Vector2 BakeryHintOrigin = new(697, -232);
        float bakeryHintAt;
        bool BakeryMemoryWon => bakeryMatches == bakeryDeck.Length / 2;
        bool BakeryGrandmaTurn => Bakery.bakeryRound < 2 && !BakeryHas(Bakery.bakeryTinStories70, Bakery.bakeryRound);
        int bakeryFoundLids;
        int bakeryNewPair;
        float bakeryPairAt;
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
            bakeryMatches = bakeryHints = bakeryFoundLids = bakeryNewPair = 0;
            bakeryClockStarted = bakeryMemoryApology = false;
            bakeryHintAt = Time.unscaledTime;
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
            if (BakeryGrandmaTurn && bakeryFoundLids == 0)
            {
                // The dialogue names these ingredients, so Grandma selects them on both trays.
                bakeryHintFirst = System.Array.IndexOf(bakeryDeck, 0);
                bakeryHintSecond = System.Array.IndexOf(bakeryDeck, 1);
                bakeryHints++;
                return;
            }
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
            bakeryHintAt = Time.unscaledTime;
        }

        void PaintBakeryMemory()
        {
            var size = BakeryRounds[Bakery.bakeryRound];
            bool guiding = !BakeryMemoryWon && !bakeryMemoryApology && bakeryMemoryTime > 0;
            BakeryText(bakeryPage, new Rect(548, 9, 420, 51), StoryText.Format("{0} / {1} trays", Bakery.bakeryRound + 1, BakeryRounds.Length),
                23, BakeryCream, TextAnchor.MiddleRight);
            var tray = BakeryPanel("Covered pantry tray", new Rect(23, 166, 711, 538), new Color(.23f,.26f,.19f));
            var notes = BakeryPanel("Grandma’s pantry card", new Rect(753, 166, 375, 538), BakeryPaper);
            BakeryText(tray, new Rect(20, 9, 668, 45), "Grandma’s covered tins", 30, BakeryCream, bold: true);
            string dimensions = Bakery.bakeryRound == 1 ? "2 × 3" : size.x + " × " + size.y;
            BakeryText(tray, new Rect(20, 58, 668, 26),
                StoryText.Format("{0} tray  ·  {1} / {2} pairs", dimensions, bakeryMatches, bakeryDeck.Length / 2), 20, BakeryGold);
            float pitchX = Mathf.Min(165, 650f / size.x), pitchY = Mathf.Min(139, 409f / size.y);
            float x0 = (710 - size.x * pitchX) / 2f;
            float y0 = 108 + (409 - size.y * pitchY) / 2f;
            var crocks = LoadTexture("PantryCrocks");
            bakeryLidArt.Clear();
            for (int i = 0; i < bakeryDeck.Length; i++)
            {
                int index = i;
                bool showing = BakeryLidMatched(i) || i == bakeryFirstLid || i == bakerySecondLid;
                var area = new Rect(x0 + i % size.x * pitchX + 5, y0 + i / size.x * pitchY + 4, pitchX - 10, pitchY - 8);
                var tile = BakeryButton(tray, area, "Tin " + BakeryCoordinate(i), () => RevealBakeryLid(index),
                    showing ? BakeryLidMatched(i) ? BakeryGreen : BakeryRose : new Color(.34f,.29f,.20f), false);
                tile.interactable = !showing && bakeryMemoryTime > 0 && !BakeryMemoryWon && !bakeryMemoryApology;
                var frame = (RectTransform)tile.transform;
                float artSize = Mathf.Min(area.width - 27, area.height - 26);
                if (showing)
                {
                    int ingredient = PairIngredients65[bakeryDeck[i]];
                    BakeryFood(frame, IngredientFood65(ingredient),
                        new Rect((area.width - artSize * 1.30f) / 2, 1, artSize * 1.30f, artSize));
                    BakeryText(frame, new Rect(1, area.height - 24, area.width - 2, 23), BakeryFoods[ingredient],
                        16, BakeryCream, TextAnchor.MiddleCenter, true);
                }
                else
                {
                    var lid = PantryImage(frame, "Painted porcelain tin", new Rect((area.width - artSize) / 2, 2, artSize, artSize), crocks);
                    lid.uvRect = CrockCell(0);
                    BakeryText(frame, new Rect(0, area.height - 24, area.width, 23), BakeryCoordinate(i),
                        16, BakeryCream, TextAnchor.MiddleCenter);
                }
                RawImage lifting = null;
                if (showing && !BakeryLidMatched(i))
                {
                    lifting = PantryImage(frame, "Lifting porcelain lid",
                        new Rect((area.width - artSize) / 2, 2, artSize, artSize), crocks);
                    lifting.uvRect = CrockCell(4);
                }
                bakeryLidArt.Add(lifting);
            }

            string portrait = bakeryMemoryApology ? "GrandmaSorryBust" : "GrandmaBust";
            BakeryPerson(notes, portrait, 187, 243, 161);
            BakeryText(notes, new Rect(20, 11, 333, 43), "Match the ingredients", 28, BakeryInk, bold: true);
            BakeryText(notes, new Rect(20, 55, 333, 37), "Lift two tins with the same picture.", 18, BakeryInk);
            bakeryMemoryClock = KitchenText(notes, "Countdown", new Rect(20, 255, 333, 32), "", 20,
                BakeryInk, TextAnchor.MiddleLeft, true);
            KitchenFill(notes, "Timer rail", new Rect(21, 294, 330, 8), new Color(.61f, .49f, .33f));
            bakeryMemoryBar = KitchenFill(notes, "Timer fill", new Rect(21, 294, 330, 8), BakeryGreen);
            string caption = BakeryMemoryWon ? "Grandma: These are all ready for our bakery." :
                bakeryMemoryTime <= 0 ? "Try the same tray again with more time, or go on to the next tray." :
                guiding ? string.Format(StoryText.Display("Lift {0} and {1}, love. I think I put a pair there."),
                    BakeryCoordinate(bakeryHintFirst), BakeryCoordinate(bakeryHintSecond)) : bakeryMemoryNote;
            var tail = KitchenFill(bakeryPage, "Speech bubble tail", new Rect(692, 203, 27, 27), new Color(.97f,.89f,.75f));
            tail.rectTransform.pivot = new Vector2(.5f, .5f);
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            var bubble = BakeryDialogue(guiding ? StoryText.Display("Grandma") +
                (StoryText.Chinese ? "：" : ": ") + caption : caption,
                new Rect(54, 174, 646, 78), record: !guiding);
            bakeryHintBubble = bubble;
            for (int slot = 0; slot < bakeryHintHands.Length; slot++)
            {
                int index = slot == 0 ? bakeryHintFirst : bakeryHintSecond;
                bakeryHintHands[slot] = null;
                if (!guiding || index < 0 || index == bakeryFirstLid || index == bakerySecondLid) continue;
                float x = 24 + x0 + index % size.x * pitchX + pitchX * .5f - 19;
                float y = 167 + y0 + index / size.x * pitchY - 10;
                bakeryHintDestinations[slot] = new Vector2(x, -y);
                bakeryHintHands[slot] = BakeryPicture(bakeryPage, "PointToTin", new Rect(x, y, 38, 38));
            }
            if (BakeryMemoryWon)
                BakeryButton(notes, new Rect(20, 345, 333, 48), Bakery.bakeryRound + 1 == BakeryRounds.Length ?
                    "Put the tins away" : "Next tray", AdvanceBakeryMemory, BakeryGreen);
            else if (bakeryMemoryApology)
                BakeryButton(notes, new Rect(20, 345, 333, 48), "Try another pair", () =>
                {
                    if (BakeryGrandmaTurn)
                    {
                        Bakery.bakeryTinStories70 |= 1 << Bakery.bakeryRound;
                        SaveKeepsake();
                    }
                    bakeryMemoryApology = false;
                    bakeryFirstLid = bakerySecondLid = -1;
                    AssignBakeryHint65();
                    PaintBakery();
                }, BakeryGreen);
            else if (bakeryMemoryTime <= 0)
                BakeryButton(notes, new Rect(20, 345, 333, 48), "Retry with more time", () =>
                {
                    ResetBakeryRound(true);
                    bakeryFocus = 0;
                    PaintBakery();
                }, BakeryRose);
            if (!BakeryMemoryWon && !BakeryGrandmaTurn)
                BakeryButton(notes, new Rect(20, 421, 333, 41), "Skip this tray", AdvanceBakeryMemory, BakeryWood);
            BakeryText(notes, new Rect(20, 479, 333, 45), "Click a tin, or choose it with arrows and E.", 17, BakeryInk);
            if (BakeryMemoryWon || bakeryMemoryApology || bakeryMemoryTime <= 0)
                bakeryFocus = bakeryDeck.Length;
            else if (bakeryFocus >= bakeryDeck.Length || !bakeryButtons[bakeryFocus].interactable)
                bakeryFocus = bakeryButtons.FindIndex(button => button.interactable);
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
            if (bakerySecondLid >= 0 && !bakeryMemoryApology)
            {
                bakeryRevealTime -= dt;
                if (bakeryRevealTime <= 0)
                {
                    bool followedHint = bakeryHintFirst == bakeryFirstLid && bakeryHintSecond == bakerySecondLid ||
                        bakeryHintSecond == bakeryFirstLid && bakeryHintFirst == bakerySecondLid;
                    if (bakeryDeck[bakeryFirstLid] == bakeryDeck[bakerySecondLid])
                    {
                        bakeryNewPair = (1 << bakeryFirstLid) | (1 << bakerySecondLid);
                        bakeryFoundLids |= bakeryNewPair;
                        bakeryPairAt = Time.unscaledTime;
                        bakeryMatches++;
                        AssignBakeryHint65();
                        Play("RM_Chime", .22f);
                    }
                    else if (followedHint)
                    {
                        bakeryMemoryApology = true;
                        bakeryMemoryNote = BakeryGrandmaTurn && Bakery.bakeryRound == 0 ?
                            "Grandma: That’s sugar. I did the same thing at the market. I paid for the flour, then gave the shopkeeper the money all over again.\nGrace: Let’s leave the flour tin open so we can see it." :
                            BakeryGrandmaTurn ? "Grandma: Flour and… what’s the word? I get so flustered when this happens. The doctor said I could talk to someone about it.\nGrace: Butter. Here it is. We can leave this tin open." :
                            "Grandma: I’ve mixed them up. Leave the lids off a moment, love. We can look together.";
                    }
                    else AssignBakeryHint65();
                    if (!bakeryMemoryApology) bakeryFirstLid = bakerySecondLid = -1;
                    PaintBakery();
                }
            }
            else if (bakeryClockStarted && !BakeryMemoryWon && bakeryMemoryTime > 0 && !bakeryMemoryApology && !BakeryGrandmaTurn)
            {
                bakeryMemoryTime = Mathf.Max(0, bakeryMemoryTime - dt);
                if (bakeryMemoryTime <= 0) PaintBakery();
            }
            if (!bakeryMemoryClock) return;
            bakeryMemoryClock.text = bakeryMemoryApology || BakeryGrandmaTurn ? StoryText.Display("Clock paused") :
                !bakeryClockStarted ? StoryText.Display("Timer starts when you lift a tin") : StoryText.Countdown(Mathf.CeilToInt(bakeryMemoryTime));
            bakeryMemoryBar.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 330 * bakeryMemoryTime / bakeryTimeLimit);
            float hintAge = Mathf.Max(0, Time.unscaledTime - bakeryHintAt);
            float pulse = .5f + .5f * Mathf.Sin(hintAge * 3.8f);
            if (!BakeryMemoryWon && !bakeryMemoryApology && bakeryMemoryTime > 0)
                bakeryHintBubble.color = Color.Lerp(new Color(.96f,.88f,.74f), new Color(1f,.97f,.87f), pulse);
            for (int slot = 0; slot < bakeryHintHands.Length; slot++)
                if (bakeryHintHands[slot] is { } hand && hand)
                {
                    float travel = Mathf.SmoothStep(0, 1, Mathf.Clamp01((hintAge - slot * .12f) / .48f));
                    hand.rectTransform.anchoredPosition = Vector2.Lerp(BakeryHintOrigin, bakeryHintDestinations[slot] + Vector2.up * (5 * pulse), travel);
                    hand.color = new Color(1, 1, 1, Mathf.Clamp01(hintAge * 2.6f) * (.67f + .33f * pulse));
                }
            AnimateBakeryLid(bakeryFirstLid, bakeryFirstLiftAt);
            AnimateBakeryLid(bakerySecondLid, bakerySecondLiftAt);
            float matchGlow = 1 - Mathf.Clamp01((Time.unscaledTime - bakeryPairAt) / .42f);
            for (int i = 0; i < bakeryDeck.Length; i++)
                if (BakeryHas(bakeryNewPair, i))
                    bakeryButtons[i].GetComponent<Image>().color = Color.Lerp(BakeryGreen, BakeryGold, matchGlow * .65f);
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
