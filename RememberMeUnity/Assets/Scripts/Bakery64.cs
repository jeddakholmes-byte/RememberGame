using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RememberMe
{
    internal sealed partial class CafeState63
    {
        public int bakeryServed, bakeryReady, bakeryGrandma, bakeryAssist, bakeryRound, bakeryFolds;
        public int[] bakeryBowls = new int[5];
        public bool bakeryComplete, bakeryTinsStarted;
        public int bakeryOrder65, bakerySelected65;
        public bool bakeryCorrected65, bakeryServed65, bakeryTimeRelief65;
        public bool bakeryShopOpened66, bakeryMixingStarted67;
        public int[] bakeryPantry66;
        public int bakeryWrongCard66;
        public float bakeryOrderLimit66;
        public int bakeryTinStories70, bakeryShopStories70, bakeryDadLine70, bakeryRaceWins70;
        public bool bakeryGrandmaWon70, bakeryFiveOrders;
    }

    public sealed partial class KitchenPrototype
    {
        const float BakeryWidth = 1152, BakeryHeight = 720;
        static readonly Rect BakeryRoom = new(0, 72, BakeryWidth, 648);
        // Same painted room, framed closer over the clear center of the foreground counter.
        static readonly Rect BakeryWorktopView = new(.18f, .16f, .46f, .46f);
        static readonly string[] BakeryGuests = { "Mom", "Dad", "Grandpa", "Aunt", "James" };
        static readonly int[] BakeryGuestHeights = { 203, 218, 208, 203, 215 };
        static readonly string[] BakeryRecipes = { "Strawberry tart", "Blueberry scone", "Apple hand pie" };
        static readonly string[] BakeryFoods =
            { "Flour", "Butter", "Strawberry", "Blueberry", "Vanilla", "Apple & spice", "Egg", "Chocolate", "Oats", "Lemon", "Honey", "Walnut" };
        static readonly Color BakeryCream = new(1f, .96f, .85f);
        static readonly Color BakeryInk = new(.19f, .14f, .10f);
        static readonly Color BakeryWood = new(.21f, .15f, .12f);
        static readonly Color BakeryGold = new(.99f, .79f, .44f);
        static readonly Color BakeryBrass = new(.69f, .51f, .27f);
        static readonly Color BakeryGreen = new(.12f, .31f, .26f);
        static readonly Color BakeryPine = new(.09f, .20f, .18f);
        static readonly Color BakeryBlue = new(.16f, .30f, .42f);
        static readonly Color BakeryRose = new(.55f, .23f, .19f);
        static readonly Color BakeryPaper = new(.99f, .93f, .81f);
        static readonly Color BakerySage = new(.81f, .88f, .73f);

        RectTransform bakeryOverlay, bakeryPage;
        readonly List<Button> bakeryButtons = new();
        readonly List<Vector2> bakeryButtonCenters = new();
        readonly Dictionary<string, Texture2D> bakeryArt = new();
        int bakeryFrame, bakeryFocus;
        string bakeryPaintedPhase;
        float bakeryPhaseAt;
        CanvasGroup bakeryPageFade;
        bool bakeryPreview;
        string lastBakeryDialogue;
        Image bakerySpeakingBubble;
        float bakerySpokeAt;
        bool BakeryOpen => bakeryOverlay;
        bool BakerySetupPending => !Bakery.bakeryTinsStarted && Bakery.bakeryRound == 0;
        bool BakeryBowlPending => Bakery.bakeryOrder65 >= BakeryOrderCount &&
            Bakery.bakeryFolds == 0 && !Bakery.bakeryMixingStarted67;
        CafeState63 Bakery => Order63;

        void StartBakeryPreview()
        {
            bakeryPreview = true;
            chapterPreview = true;
            bedroomArrival = 0;
            hud.Fade(0);
            chapter = Chapter.Ingredients;
            storyDemo.step = Beat.Cafe;
            storyDemo.cafe = new CafeState63 { stage = CafeStage63.CafeBake, signName = "The Button Café" };
            Travel(Room.Kitchen, 703, 375);
            PlayBakingMusic();
            OpenBakery64();
        }

        void OpenBakery64()
        {
            if (BakeryOpen || Bakery.bakeryComplete) return;
            RestoreBakeryProgress();
            if (!kitchenCanvas) CreateKitchenCanvas();
            var go = new GameObject("Family bakery", typeof(RectTransform), typeof(Image));
            bakeryOverlay = (RectTransform)go.transform;
            // The story Canvas keeps its normal controls underneath the activity.
            bakeryOverlay.SetParent(hud.OverlayRoot, false);
            bakeryOverlay.anchorMin = Vector2.zero;
            bakeryOverlay.anchorMax = Vector2.one;
            bakeryOverlay.offsetMin = bakeryOverlay.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = BakeryWood;
            bakeryPage = KitchenRect(bakeryOverlay, "Activity layout", new Rect(0, 0, BakeryWidth, BakeryHeight));
            bakeryPage.anchorMin = bakeryPage.anchorMax = bakeryPage.pivot = new Vector2(.5f, .5f);
            bakeryPage.anchoredPosition = Vector2.zero;
            bakeryPageFade = bakeryPage.gameObject.AddComponent<CanvasGroup>();
            bakeryPaintedPhase = null;
            bakeryFocus = 0;
            ResetBakeryRound();
            StartBakeryOrderClock();
            ResetBakeryRace();
            motor.CanMove = false;
            motor.SetInput(Vector2.zero, false, false);
            hud.ShowHUD(false);
            PaintBakery();
        }

        void CloseBakery64()
        {
            if (!BakeryOpen) return;
            bakeryOverlay.gameObject.SetActive(false);
            Destroy(bakeryOverlay.gameObject);
            bakeryOverlay = bakeryPage = null;
            lastBakeryDialogue = null;
        }

        void LeaveBakery64()
        {
            if (bakeryPreview)
            {
                SceneManager.LoadScene("RememberMeAct1");
                return;
            }
            SaveKeepsake();
            CloseBakery64();
        }

        void FinishBakery64()
        {
            if (Bakery.bakeryFolds < BakeryFoldCount) return;
            Bakery.portions = 3;
            Bakery.crookedPieces |= 4;
            Bakery.largePieces |= 4;
            Bakery.interruptionDone = true;
            Bakery.helperRole = "Grandma folds";
            CloseBakery64();
            BeginBakeryHandoff66();
        }

        static bool BakeryHas(int bits, int i) => (bits & (1 << i)) != 0;

        static int BakeryCount(int bits)
        {
            int count = 0;
            for (; bits > 0; bits &= bits - 1) count++;
            return count;
        }

        Texture2D BakeryTexture(string key)
        {
            if (!bakeryArt.TryGetValue(key, out var texture))
            {
                texture = Resources.Load<Texture2D>("Bakery64/" + key);
                if (!texture) texture = Resources.Load<Texture2D>("Story65/" + key);
                bakeryArt.Add(key, texture);
            }
            return texture;
        }

        RawImage BakeryPicture(RectTransform parent, string key, Rect bounds, Rect? uv = null)
        {
            var result = PantryImage(parent, key, bounds, BakeryTexture(key));
            if (uv.HasValue) result.uvRect = uv.Value;
            return result;
        }

        RawImage BakeryFood(RectTransform parent, int index, Rect bounds)
        {
            float ratio = index < 9 ? 1.5f : 1f;
            float height = bounds.width / ratio;
            if (height > bounds.height)
            {
                float width = bounds.height * ratio;
                bounds.x += (bounds.width - width) * .5f;
                bounds.width = width;
            }
            else
            {
                bounds.y += (bounds.height - height) * .5f;
                bounds.height = height;
            }
            if (index < 9)
            {
                var uv = new Rect(index % 3 / 3f, (2 - index / 3) / 3f, 1f / 3, 1f / 3);
                // The 1536 × 1024 sheet has uneven gutters. Trim only the empty
                // sides beside close neighbours through mip 4, with the same inset
                // on the destination to preserve the original scale and centre.
                float top = index == 3 ? 4f / 1024 : 0;
                float bottom = index == 1 ? 16f / 1024 : index == 3 ? 20f / 1024 : 0;
                float right = index == 7 ? 10f / 1536 : 0;
                float heightPerUV = bounds.height / uv.height;
                bounds.yMin += top * heightPerUV;
                bounds.yMax -= bottom * heightPerUV;
                bounds.xMax -= right * bounds.width / uv.width;
                uv.yMax -= top;
                uv.yMin += bottom;
                uv.xMax -= right;
                return BakeryPicture(parent, "Food", bounds, uv);
            }
            int pantry = index - 9;
            return BakeryPicture(parent, "PantryIngredients", bounds,
                new Rect(pantry % 3 / 3f, (1 - pantry / 3) / 2f, 1f / 3, .5f));
        }

        void BakeryText(RectTransform parent, Rect rect, string value, int size, Color color,
            TextAnchor align = TextAnchor.MiddleLeft, bool bold = false)
        {
            // Synthetic bold closes up the inner strokes of Noto SC on smaller canvases.
            var label = KitchenText(parent, value, rect, value, size, color, align, bold && !StoryText.Chinese);
            if (!label.resizeTextForBestFit)
            {
                label.resizeTextForBestFit = true;
                label.resizeTextMinSize = Mathf.Max(12, size - 4);
                label.resizeTextMaxSize = size;
            }
        }

        static void BakeryEdge(RectTransform parent, bool paper = false, bool ribbon = false)
        {
            Rect bounds = parent.rect;
            var rect = ribbon ? new Rect(bounds.width - 32, 0, 22, 28) : new Rect(Vector2.zero, bounds.size);
            var trim = KitchenRect(parent, ribbon ? "Checked ribbon" : "Pressed border", rect).gameObject.AddComponent<BakeryTrim>();
            trim.raycastTarget = false;
            trim.Ribbon = ribbon;
            trim.color = ribbon ? BakeryBlue : paper ? new Color(.50f, .33f, .16f, .47f) : new Color(1, .84f, .54f, .53f);
        }

        RectTransform BakeryPanel(string name, Rect rect, Color color)
        {
            KitchenFill(bakeryPage, name + " edge", rect, BakeryBrass);
            var inner = new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2);
            var panel = KitchenFill(bakeryPage, name, inner, color).rectTransform;
            if (rect.height >= 60) BakeryEdge(panel, color == BakeryPaper);
            return panel;
        }

        Button BakeryButton(RectTransform parent, Rect rect, string label, Action action, Color face, bool caption = true)
        {
            var b = KitchenButton(parent, label, rect, () =>
            {
                if (bakeryFrame == Time.frameCount) return;
                bakeryFrame = Time.frameCount;
                action();
            });
            var area = (RectTransform)b.transform;
            var image = b.GetComponent<Image>();
            image.color = face;
            image.gameObject.AddComponent<Outline>().effectDistance = new Vector2(1, 1);
            if (face.a > 0) BakeryEdge(area, face == BakeryPaper || face == BakerySage);
            if (caption)
                BakeryText(area, new Rect(7, 0, rect.width - 14, rect.height), label,
                    rect.height < 36 ? 16 : 19, BakeryCream, TextAnchor.MiddleCenter, true);
            bakeryButtons.Add(b);
            var center = bakeryPage.InverseTransformPoint(area.TransformPoint(area.rect.center));
            bakeryButtonCenters.Add(new Vector2(center.x, -center.y));
            return b;
        }

        void PaintBakery()
        {
            for (int i = bakeryPage.childCount - 1; i >= 0; i--)
            {
                var child = bakeryPage.GetChild(i);
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            bakeryButtons.Clear();
            bakeryButtonCenters.Clear();
            bakeryOrderClockLabel = null;
            bakeryHappyArt = null;
            bakerySelectedArt = bakeryServedDish = null;
            bakeryMemoryClock = null;
            bakerySpeakingBubble = null;
            bakeryBeatMarker = null;
            bool memory = Bakery.bakeryRound < BakeryRounds.Length;
            bool orders = !memory && !BakeryBetweenGames && Bakery.bakeryOrder65 < BakeryOrderCount;
            bool closeWorktop = !memory && !orders && !BakeryBetweenGames && !BakeryBowlPending;
            var kitchen = BakeryPicture(bakeryPage, "Kitchen", BakeryRoom, closeWorktop ? BakeryWorktopView : (Rect?)null);
            if (memory && !BakerySetupPending) kitchen.color = new Color(.68f, .59f, .49f);
            KitchenFill(bakeryPage, "Header backing", new Rect(0, 0, BakeryWidth, 70), BakeryPine);
            KitchenFill(bakeryPage, "Header rule", new Rect(0, 70, BakeryWidth, 2), BakeryBrass);
            KitchenFill(bakeryPage, "Ribbon", new Rect(16, 0, 5, 70), BakeryGold);
            string phase = BakerySetupPending ? "At the worktop" : BakeryBetweenGames ? "Setting up the counter" :
                memory ? "Pantry pairs" : orders ? "Family orders" : "The stirring race";
            if (phase != bakeryPaintedPhase)
            {
                bakeryPaintedPhase = phase;
                bakeryPhaseAt = Time.unscaledTime;
            }

            bool pairing = memory && !BakerySetupPending;
            BakeryText(bakeryPage, new Rect(32, 4, 495, 43), pairing ? phase : Bakery.signName, 32, BakeryCream, bold: true);
            BakeryText(bakeryPage, new Rect(34, 43, 495, 21), pairing ? Bakery.signName : phase, 16, BakeryGold);
            if (BakerySetupPending)
                PaintBakeryScene("BakerySetup67", "Help Grandma set out the tins",
                    "Grandma: Help me pair these up before the family comes. I’ve put the same thing in two tins.",
                    "Lift the first lids", new Rect(193, 250, 376, 189),
                    () => AdvanceBakeryScene(() => Bakery.bakeryTinsStarted = true));
            else if (memory) PaintBakeryMemory();
            else if (BakeryBetweenGames) PaintBakeryInterlude();
            else if (orders) PaintBakeryOrders();
            else if (BakeryBowlPending)
                PaintBakeryScene("BowlHandoff67", "Grandma brings the mixing bowl",
                    "Grandma: I’m not leaving you to do all the work. That doctor your dad took me to said moving about in the day might help me settle at night. I still don’t much like him. Come on, race me.",
                    "Take the spoon", new Rect(297, 309, 149, 119),
                    () => AdvanceBakeryScene(() => Bakery.bakeryMixingStarted67 = true));
            else PaintBakeryStir();
            if (orders || BakeryBetweenGames)
                BakeryButton(bakeryPage, new Rect(810, 21, 171, 31), "Skip family orders", SkipBakeryOrders, BakeryWood);
            BakeryButton(bakeryPage, new Rect(994, 19, 134, 34), "Step away", LeaveBakery64, BakeryWood);
            UpdateBakeryFocus();
            UpdateBakeryVisuals();
        }

        Image BakeryDialogue(string caption, Rect? bounds = null, bool record = true, bool emphasize = false, bool stacked = false)
        {
            if (string.IsNullOrEmpty(caption)) return null;
            if (caption != lastBakeryDialogue)
            {
                lastBakeryDialogue = caption;
                bakerySpokeAt = Time.unscaledTime;
                if (record && !resumingChapter) DialogueJournal.AddCaption(caption);
            }
            var area = bounds ?? new Rect(23, 78, 1106, 81);
            var card = BakeryPanel("Bakery dialogue", area, BakeryPaper);
            float textWidth = area.width - (stacked ? 34 : 266);
            var text = KitchenText(card, "Bakery dialogue text", new Rect(17, 7, textWidth, area.height - (stacked ? 54 : 16)),
                caption, 22, BakeryInk, TextAnchor.MiddleLeft);
            StoryText.LayoutDialogue(text, text.text, stacked ? 13 : 16, StoryText.Chinese ? 21 : 22);
            hud.ActivityDialogueControls(card, area.width - 2, stacked ? 51 : area.height - 16);
            var bubble = card.GetComponent<Image>();
            if (emphasize) bakerySpeakingBubble = bubble;
            return bubble;
        }

        void PaintBakeryScene(string art, string title, string dialogue, string action, Rect prop, Action next)
        {
            BakeryPicture(bakeryPage, art, new Rect(33, 116, 686, 514));
            BakeryButton(bakeryPage, prop, action, next, Color.clear, false);
            var card = BakeryPanel(title, new Rect(740, 268, 375, 161), BakeryPaper);
            BakeryText(card, new Rect(21, 17, 331, 78), title, 28, BakeryInk, bold: true);
            BakeryDialogue(dialogue);
            BakeryButton(card, new Rect(21, 95, 331, 51), action, next, BakeryGreen).name = action + " prompt";
            bakeryFocus = 1;
        }

        void AdvanceBakeryScene(Action update)
        {
            update();
            bakeryFocus = 0;
            SaveKeepsake();
            PaintBakery();
        }

        void PaintBakeryInterlude()
        {
            DrawBakeryFamily65(371, 461, "Grandma", 161);
            DrawBakeryFamily65(244, 468, "Grace", 132);
            var card = BakeryPanel("Between activities", new Rect(748, 193, 356, 75), BakeryPaper);
            BakeryText(card, new Rect(18, 16, 318, 48), "At the kitchen counter", 26, BakeryInk, bold: true);
            BakeryDialogue("Grandma: You take the orders. I’ll leave the picture cards by the plates. Slide one back where I can see it if I lose my place.");
            var counter = BakeryPanel("Counter sign", new Rect(481, 499, 264, 70), BakeryPaper);
            BakeryButton(counter, new Rect(10, 9, 242, 50), "Open the family bakery", () =>
            {
                Bakery.bakeryShopOpened66 = true;
                StartBakeryOrderClock();
                SaveKeepsake();
                Play("RM_Chime", .23f);
                PaintBakery();
            }, BakeryGreen);
        }

        void UpdateBakeryFocus()
        {
            bakeryFocus = Mathf.Clamp(bakeryFocus, 0, bakeryButtons.Count - 1);
            for (int i = 0; i < bakeryButtons.Count; i++)
            {
                var outline = bakeryButtons[i].GetComponent<Outline>();
                bool focused = i == bakeryFocus && bakeryButtons[i].interactable && !BakeryWaiting;
                outline.effectColor = focused ? BakeryGold : new Color(.19f, .12f, .07f, .65f);
                outline.effectDistance = Vector2.one * (focused ? 3 : 1);
            }
        }

        bool TickBakery64(bool cancel, bool confirm)
        {
            if (!BakeryOpen) return false;
            if (cancel) { LeaveBakery64(); return true; }
            UpdateBakeryVisuals();
            float dt = Time.unscaledDeltaTime;
            if (bakerySpeakingBubble)
            {
                float t = Mathf.Clamp01((Time.unscaledTime - bakerySpokeAt) / .85f);
                float pulse = (1 - t) * Mathf.Abs(Mathf.Sin(t * Mathf.PI * 2));
                bakerySpeakingBubble.color = Color.Lerp(BakeryPaper, new Color(1f,.85f,.60f), pulse);
                bakerySpeakingBubble.rectTransform.localScale = Vector3.one * (1 + .018f * pulse);
            }
            bool memory = Bakery.bakeryRound < BakeryRounds.Length;
            bool orders = !memory && !BakeryBetweenGames && Bakery.bakeryOrder65 < BakeryOrderCount;
            bool stir = !memory && !orders && !BakeryBetweenGames && !BakeryBowlPending;
            if (orders) TickBakeryOrders(dt);
            else if (memory && !BakerySetupPending) TickBakeryMemory(dt);
            else if (stir) TickBakeryStir(dt);
            if (bakeryFrame == Time.frameCount) return true;
            // While the last spoon slips play, the only button is Step away.
            // A repeated stir input must not close the bakery.
            if (stir && BakeryWaiting) return true;
            if (orders && BakeryCanChooseIngredients)
                for (int i = 0; i < 9; i++)
                    if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)))
                    {
                        ToggleBakeryFood(Bakery.bakeryPantry66[i]);
                        return true;
                    }
            var move = new Vector2(
                (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D) ? 1 : 0) -
                (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A) ? 1 : 0),
                (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S) ? 1 : 0) -
                (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) ? 1 : 0));
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                int step = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? -1 : 1;
                do bakeryFocus = (bakeryFocus + step + bakeryButtons.Count) % bakeryButtons.Count;
                while (!bakeryButtons[bakeryFocus].interactable);
                UpdateBakeryFocus();
            }
            else if (move != Vector2.zero) MoveBakeryFocus(move);
            if (StoryInput.Consume(confirm))
            {
                if (bakeryButtons[bakeryFocus].interactable) bakeryButtons[bakeryFocus].onClick.Invoke();
            }
            return true;
        }

        void MoveBakeryFocus(Vector2 direction)
        {
            var origin = bakeryButtonCenters[bakeryFocus];
            float nearest = float.MaxValue;
            int next = bakeryFocus;
            for (int i = 0; i < bakeryButtons.Count; i++)
            {
                if (!bakeryButtons[i].interactable) continue;
                var delta = bakeryButtonCenters[i] - origin;
                float forward = Vector2.Dot(direction, delta);
                if (forward <= 5) continue;
                float across = Mathf.Abs(direction.x * delta.y - direction.y * delta.x);
                float score = forward + 3 * across;
                if (score >= nearest) continue;
                nearest = score;
                next = i;
            }
            bakeryFocus = next;
            UpdateBakeryFocus();
        }

        void UpdateBakeryVisuals()
        {
            var rect = bakeryOverlay.rect;
            float size = Mathf.Min(rect.width / BakeryWidth, rect.height / BakeryHeight);
            bakeryPage.localScale = Vector3.one * size;
            bakeryPageFade.alpha = Mathf.Lerp(.7f, 1, Mathf.Clamp01((Time.unscaledTime - bakeryPhaseAt) / .24f));
        }
    }
}
