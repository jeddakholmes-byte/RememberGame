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
            new(2, 2), new(3, 2), new(4, 3), new(4, 3), new(4, 4)
        };
        static readonly float[] BakeryPairSeconds = { 9, 15, 39, 34, 52 };
        static readonly int[] PairIngredients65 = { 0, 1, 2, 3, 5, 6, 7, 9 };
        int[] bakeryDeck = Array.Empty<int>();
        Text bakeryMemoryClock;
        Image bakeryMemoryBar;
        readonly List<RawImage> bakeryLidArt = new();
        int bakeryFirstLid, bakerySecondLid, bakeryMatches, bakeryMissedPairs, bakeryRetries;
        int bakeryHintFirst, bakeryHintSecond;
        bool BakeryBetweenGames => Bakery.bakeryRound == BakeryRounds.Length && !Bakery.bakeryShopOpened66 && Bakery.bakeryOrder65 == 0 && !Bakery.bakeryServed65;
        float bakeryMemoryTime, bakeryTimeLimit, bakeryRevealTime, bakeryFirstLiftAt, bakerySecondLiftAt;
        bool bakeryClockStarted, bakeryMemoryApology;
        string bakeryMemoryNote;
        Image bakeryHintBubble;
        readonly RawImage[] bakeryHintHands = new RawImage[2];
        readonly Vector2[] bakeryHintDestinations = new Vector2[2];
        static readonly Vector2 BakeryHintOrigin = new(768, -406);
        const float BakeryHintAccuracy = .10f;
        float bakeryHintAt;
        bool BakeryMemoryWon => bakeryMatches == bakeryDeck.Length / 2;
        bool BakeryTraySkippable => Bakery.bakeryRound >= 2;
        bool BakeryHintVisible => bakeryMissedPairs >= 2 && bakeryHintFirst >= 0 && bakeryHintSecond >= 0;
        bool PantryStoryPending => Bakery.bakeryRound < PantryMemories.Length &&
            !BakeryHas(Bakery.bakeryTinStories70, Bakery.bakeryRound);
        static readonly string[] PantryMemories =
        {
            "Grandma: Which tin was the flour in again? I paid for it twice at the market. The shopkeeper had to give me my money back.\nGrace: Let’s look for the flour together. We’ll leave its lid off when we find it.",
            "Grandma: The yellow one, the… oh. When the words won’t come, I get all tangled up. The doctor said I could talk it through with a counselor. I think I’ll go back.\nGrace: Butter. We’ll leave it where we can both see it.",
            "Grandma: I thought someone took my sugar. I’d moved it to the shelf myself.\nGrace: Shall we look together? You can tell me where you usually keep it."
        };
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
            bakeryMatches = bakeryMissedPairs = bakeryFoundLids = bakeryNewPair = 0;
            bakeryClockStarted = bakeryMemoryApology = false;
            bakeryHintAt = Time.unscaledTime;
            bakeryRevealTime = 0;
            bakeryTimeLimit = bakeryMemoryTime = BakeryPairSeconds[Bakery.bakeryRound] * (1 + .25f * Math.Min(4, bakeryRetries));
            bakeryHintFirst = bakeryHintSecond = -1;
            bakeryMemoryNote = null;
        }

        string BakeryCoordinate(int index)
        {
            int width = BakeryRounds[Bakery.bakeryRound].x;
            return ((char)('A' + index % width)).ToString() + (1 + index / width);
        }

        void AssignBakeryHint65(float roll)
        {
            bakeryHintFirst = bakeryHintSecond = -1;
            if (bakeryMissedPairs < 2 || BakeryMemoryWon) return;
            var covered = new List<int>();
            for (int i = 0; i < bakeryDeck.Length; i++)
                if (!BakeryLidMatched(i)) covered.Add(i);
            if (covered.Count < 4) return; // The last two tins are the only possible pair.

            bakeryHintFirst = covered[UnityEngine.Random.Range(0, covered.Count)];
            if (roll < BakeryHintAccuracy)
                bakeryHintSecond = covered.Find(i => i != bakeryHintFirst && bakeryDeck[i] == bakeryDeck[bakeryHintFirst]);
            else
            {
                covered.RemoveAll(i => bakeryDeck[i] == bakeryDeck[bakeryHintFirst]);
                bakeryHintSecond = covered[UnityEngine.Random.Range(0, covered.Count)];
            }
            bakeryHintAt = Time.unscaledTime;
        }

        void PaintBakeryMemory()
        {
            var size = BakeryRounds[Bakery.bakeryRound];
            bool guiding = BakeryHintVisible && !BakeryMemoryWon && !bakeryMemoryApology && bakeryMemoryTime > 0;
            BakeryText(bakeryPage, new Rect(548, 9, 420, 51), StoryText.Format("{0} / {1} trays", Bakery.bakeryRound + 1, BakeryRounds.Length),
                23, BakeryCream, TextAnchor.MiddleRight);
            var tray = BakeryPanel("Covered pantry tray", new Rect(23, 166, 711, 538), BakeryWood);
            // Keep the painted handles outside the same four-column play area.
            var linen = PantryImage(tray, "Blue-flowered tray liner", new Rect(0, 0, 709, 536), LoadTexture("PantryLinen41"));
            linen.uvRect = new Rect(.025f, .04f, .95f, .935f);
            var notes = BakeryPanel("Grandma’s pantry card", new Rect(753, 166, 375, 538), BakeryPaper);
            BakeryText(tray, new Rect(118, 31, 473, 38), "Grandma’s covered tins", 28, BakeryPine, TextAnchor.MiddleCenter, true);
            string dimensions = size.y + " × " + size.x;
            BakeryText(tray, new Rect(118, 71, 473, 26),
                StoryText.Format("{0} tray  ·  {1} / {2} pairs", dimensions, bakeryMatches, bakeryDeck.Length / 2), 19, BakeryInk, TextAnchor.MiddleCenter);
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
                bool paired = BakeryLidMatched(i);
                var tile = BakeryButton(tray, area, "Tin " + BakeryCoordinate(i), () => RevealBakeryLid(index),
                    paired ? BakerySage : showing ? BakeryPaper : BakeryBlue, false);
                var colors = tile.colors;
                colors.disabledColor = Color.white;
                tile.colors = colors;
                tile.interactable = !showing && bakeryMemoryTime > 0 && !BakeryMemoryWon && !bakeryMemoryApology;
                var frame = (RectTransform)tile.transform;
                float artSize = Mathf.Min((area.width - 16) / 1.30f, area.height - 30);
                if (showing)
                {
                    int ingredient = PairIngredients65[bakeryDeck[i]];
                    BakeryFood(frame, IngredientFood65(ingredient),
                        new Rect((area.width - artSize * 1.30f) / 2, 4, artSize * 1.30f, artSize));
                    BakeryText(frame, new Rect(8, area.height - 28, area.width - 16, 22), BakeryFoods[ingredient],
                        16, BakeryInk, TextAnchor.MiddleCenter, true);
                    if (paired) BakeryEdge(frame, ribbon: true);
                }
                else
                {
                    var lid = PantryImage(frame, "Painted porcelain tin", new Rect((area.width - artSize) / 2, 2, artSize, artSize), crocks);
                    lid.uvRect = CrockCell(0);
                    BakeryText(frame, new Rect(0, area.height - 28, area.width, 22), BakeryCoordinate(i),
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

            KitchenFill(notes, "Portrait mount", new Rect(106, 23, 162, 162), BakeryBrass);
            KitchenFill(notes, "Portrait paper", new Rect(107, 24, 160, 160), BakeryCream);
            var portrait = KitchenFill(notes, "Grandma portrait", new Rect(109, 26, 156, 156), Color.white);
            portrait.sprite = grandmaFaces[(int)(bakeryMemoryApology ? Act1Game.Expression.Concern : Act1Game.Expression.Warm)];
            portrait.preserveAspect = true;
            BakeryText(notes, new Rect(20, 187, 333, 31), "Match the ingredients", 23, BakeryInk, TextAnchor.MiddleCenter, true);
            BakeryText(notes, new Rect(20, 215, 333, 23), "Lift two tins with the same picture.", 17, BakeryInk, TextAnchor.MiddleCenter);
            bakeryMemoryClock = KitchenText(notes, "Countdown", new Rect(20, 405, 333, 23), "", 17,
                BakeryInk, TextAnchor.MiddleLeft, !StoryText.Chinese);
            KitchenFill(notes, "Timer rail", new Rect(21, 430, 330, 6), new Color(.81f, .73f, .60f));
            bakeryMemoryBar = KitchenFill(notes, "Timer fill", new Rect(21, 430, 330, 6), BakeryGreen);
            DrawTinClock();
            string caption = bakeryMemoryApology ? bakeryMemoryNote : BakeryMemoryWon ? "Grandma: These are all ready for our bakery." :
                bakeryMemoryTime <= 0 ? (BakeryTraySkippable ? "Try the same tray again with more time, or go on to the next tray." : "Grandma: Take your time") :
                guiding ? StoryText.Display("Grandma") + (StoryText.Chinese ? "：" : ": ") +
                    StoryText.Format("Try the tins at {0} and {1}. I think they go together.",
                        BakeryCoordinate(bakeryHintFirst), BakeryCoordinate(bakeryHintSecond)) : null;
            if (guiding || bakeryMemoryApology)
            {
                var tail = KitchenFill(bakeryPage, "Speech bubble tail", new Rect(913, 411, 12, 12), BakeryPaper);
                tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            }
            bakeryHintBubble = BakeryDialogue(caption, new Rect(766, 414, 348, 148), record: !guiding,
                emphasize: guiding || bakeryMemoryApology || BakeryMemoryWon, stacked: true);
            if (!bakeryHintBubble) DrawTinComparison(notes, crocks);
            for (int slot = 0; slot < bakeryHintHands.Length; slot++)
            {
                int index = slot == 0 ? bakeryHintFirst : bakeryHintSecond;
                bakeryHintHands[slot] = null;
                if (!guiding || index < 0 || index == bakeryFirstLid || index == bakerySecondLid) continue;
                float x = 24 + x0 + index % size.x * pitchX + pitchX * .5f - 19;
                float y = 167 + y0 + index / size.x * pitchY - 10;
                bakeryHintDestinations[slot] = new Vector2(x, -y);
                bakeryHintHands[slot] = BakeryPicture(bakeryPage, "PointToTin", new Rect(x, y, 52, 52));
            }
            if (bakeryMemoryApology)
                BakeryButton(notes, new Rect(20, 444, 333, 37), BakeryMemoryWon ? "Continue" : "Try another pair", () =>
                {
                    if (Bakery.bakeryRound < 3)
                    {
                        Bakery.bakeryTinStories70 |= 1 << Bakery.bakeryRound;
                        SaveKeepsake();
                    }
                    bakeryMemoryApology = false;
                    bakeryFirstLid = bakerySecondLid = -1;
                    if (BakeryMemoryWon) bakeryMissedPairs = 0;
                    bakeryHintAt = Time.unscaledTime;
                    PaintBakery();
                }, BakeryGreen);
            else if (BakeryMemoryWon)
                BakeryButton(notes, new Rect(20, 444, 333, 37), Bakery.bakeryRound + 1 == BakeryRounds.Length ?
                    "Put the tins away" : "Next tray", AdvanceBakeryMemory, BakeryGreen);
            else if (bakeryMemoryTime <= 0)
                BakeryButton(notes, new Rect(20, 444, 333, 37), "Retry with more time", () =>
                {
                    ResetBakeryRound(true);
                    bakeryFocus = 0;
                    PaintBakery();
                }, BakeryRose);
            if (!BakeryMemoryWon && BakeryTraySkippable && !bakeryMemoryApology)
                BakeryButton(notes, new Rect(20, 487, 333, 31), "Skip this tray", AdvanceBakeryMemory, BakeryWood);
            else if (!bakeryMemoryApology && !BakeryMemoryWon)
                BakeryText(notes, new Rect(20, 479, 333, 45), "Click a tin, or choose it with arrows and E.", 17, BakeryInk);
            if (BakeryMemoryWon || bakeryMemoryApology || bakeryMemoryTime <= 0)
                bakeryFocus = bakeryDeck.Length;
            else if (bakeryFocus < 0 || bakeryFocus >= bakeryDeck.Length || !bakeryButtons[bakeryFocus].interactable)
                bakeryFocus = Mathf.Max(0, bakeryButtons.FindIndex(0, bakeryDeck.Length, button => button.interactable));
        }

        // The note card mirrors only lifted lids. A hint or a spoken line takes
        // precedence so the two illustrations never cover dialogue controls.
        void DrawTinComparison(RectTransform notes, Texture2D crocks)
        {
            bool twoOpen = bakeryFirstLid >= 0 && bakerySecondLid >= 0;
            bool same = twoOpen && bakeryDeck[bakeryFirstLid] == bakeryDeck[bakerySecondLid];
            for (int side = 0; side < 2; side++)
            {
                float x = side == 0 ? 103 : 270;
                int index = side == 0 ? bakeryFirstLid : bakerySecondLid;
                KitchenOvalShape(notes, "Comparison saucer", new Rect(x - 58, 261, 116, 116),
                    BakeryBrass, same ? BakerySage : BakeryCream, .025f);
                if (index < 0)
                {
                    var jar = PantryImage(notes, "Unopened tin", new Rect(x - 46, 269, 92, 92), crocks);
                    jar.uvRect = CrockCell(0);
                    jar.color = new Color(1, 1, 1, .52f);
                    continue;
                }
                BakeryFood(notes, IngredientFood65(PairIngredients65[bakeryDeck[index]]), new Rect(x - 48, 276, 96, 65));
                BakeryText(notes, new Rect(x - 33, 341, 66, 23), BakeryCoordinate(index),
                    17, BakeryBlue, TextAnchor.MiddleCenter, true);
            }
            BakeryText(notes, new Rect(163, 297, 47, 44), !twoOpen ? "?" : same ? "=" : "≠",
                29, !twoOpen ? BakeryBlue : same ? BakeryGreen : BakeryRose, TextAnchor.MiddleCenter);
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
                    bool followedHint = BakeryHintVisible &&
                        (bakeryFirstLid == bakeryHintFirst && bakerySecondLid == bakeryHintSecond ||
                         bakeryFirstLid == bakeryHintSecond && bakerySecondLid == bakeryHintFirst);
                    if (bakeryDeck[bakeryFirstLid] == bakeryDeck[bakerySecondLid])
                    {
                        bakeryNewPair = (1 << bakeryFirstLid) | (1 << bakerySecondLid);
                        bakeryFoundLids |= bakeryNewPair;
                        bakeryPairAt = Time.unscaledTime;
                        bakeryMatches++;
                        bakeryMissedPairs = 0;
                        Play("RM_Chime", .22f);
                    }
                    else
                    {
                        bakeryMissedPairs++;
                        if (followedHint && PantryStoryPending)
                        {
                            bakeryMemoryApology = true;
                            bakeryMemoryNote = PantryMemories[Bakery.bakeryRound];
                        }
                    }
                    AssignBakeryHint65(UnityEngine.Random.value);
                    if (!bakeryMemoryApology) bakeryFirstLid = bakerySecondLid = -1;
                    if (BakeryMemoryWon || bakeryMemoryApology) bakeryFrame = Time.frameCount;
                    PaintBakery();
                }
            }
            else if (bakeryClockStarted && !BakeryMemoryWon && bakeryMemoryTime > 0 && !bakeryMemoryApology)
            {
                bakeryMemoryTime = Mathf.Max(0, bakeryMemoryTime - dt);
                if (bakeryMemoryTime <= 0)
                {
                    bakeryFrame = Time.frameCount;
                    PaintBakery();
                }
            }
            if (!bakeryMemoryClock) return;
            DrawTinClock();
            float hintAge = Mathf.Max(0, Time.unscaledTime - bakeryHintAt);
            float pulse = .5f + .5f * Mathf.Sin(hintAge * 3.8f);
            if (bakeryHintBubble && BakeryHintVisible && !bakeryMemoryApology && bakeryMemoryTime > 0 && hintAge > .85f)
                bakeryHintBubble.color = Color.Lerp(new Color(.96f,.88f,.74f), new Color(1f,.97f,.87f), pulse);
            for (int slot = 0; slot < bakeryHintHands.Length; slot++)
                if (bakeryHintHands[slot] is { } hand && hand)
                {
                    float travel = Mathf.SmoothStep(0, 1, Mathf.Clamp01((hintAge - slot * .19f) / .69f));
                    hand.rectTransform.anchoredPosition = Vector2.Lerp(BakeryHintOrigin, bakeryHintDestinations[slot] + Vector2.up * (5 * pulse), travel);
                    hand.color = new Color(1, 1, 1, Mathf.Clamp01(hintAge * 2.6f) * (.67f + .33f * pulse));
                }
            AnimateBakeryLid(bakeryFirstLid, bakeryFirstLiftAt);
            AnimateBakeryLid(bakerySecondLid, bakerySecondLiftAt);
            float matchGlow = 1 - Mathf.Clamp01((Time.unscaledTime - bakeryPairAt) / .42f);
            for (int i = 0; i < bakeryDeck.Length; i++)
                if (BakeryHas(bakeryNewPair, i))
                    bakeryButtons[i].GetComponent<Image>().color = Color.Lerp(BakerySage, BakeryGold, matchGlow * .65f);
        }

        void DrawTinClock()
        {
            bool paused = bakeryMemoryApology || bakerySecondLid >= 0;
            bakeryMemoryClock.text = paused ? StoryText.Display("Clock paused") :
                !bakeryClockStarted ? StoryText.Display("Timer starts when you lift a tin") : StoryText.Countdown(Mathf.CeilToInt(bakeryMemoryTime));
            float remaining = Mathf.Clamp01(bakeryMemoryTime / Mathf.Max(.01f, bakeryTimeLimit));
            bakeryMemoryBar.color = paused ? BakeryBlue : !BakeryMemoryWon && remaining <= .2f ? BakeryRose : BakeryGreen;
            bakeryMemoryBar.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 330 * remaining);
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
