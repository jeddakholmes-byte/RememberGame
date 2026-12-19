using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Vector2[] BakeryGuestFeet =
        {
            new(435, 414), new(554, 414), new(671, 414), new(788, 414), new(901, 414)
        };
        static readonly int[][] OrderRecipes65 =
        {
            new[]{0,1,2}, new[]{0,1,3}, new[]{0,1,5}, new[]{0,1,2,4}, new[]{0,1,5,9,10}
        };
        static readonly int BakeryOrderCount = OrderRecipes65.Length;
        static readonly string[] GuestReplies65 =
        {
            "Mom: You remembered the strawberries, love.", "Dad: That smells just like Sunday mornings.",
            "Grandpa: I’d pay an extra button for that!", "Aunt: Save me the little corner with all the fruit.",
            "James: That’s the best thing I’ve had with a cup of tea."
        };
        int OrderGuest65 => Bakery.bakeryOrder65 % BakeryGuests.Length;
        int OrderDish65 => OrderGuest65 == 0 || OrderGuest65 == 3 ? 0 : OrderGuest65 == 1 ? 1 : 2;
        bool OrderTimed65 => Bakery.bakeryOrder65 >= 2 && !Bakery.bakeryTimeRelief65;
        bool BakeryDadStory => Bakery.bakeryOrder65 == 1 && Bakery.bakeryServed65 && Bakery.bakeryDadLine70 < DadBakeryLines.Length;
        int BakeryCardStoryIndex => Bakery.bakeryOrder65 switch
        {
            0 => 6, 1 => 8, 2 => 7, 3 => 4, 4 => 5, _ => -1
        };
        string BakeryStoryAction => BakeryCardStoryIndex switch { 2 => "Slide over the plate", 3 => "Bring the chair closer", 4 => "Turn the card around",
            5 => "Move the finished picture aside", 6 => "Put the button by Mom’s card",
            7 => "Bring the bowl within reach", 8 => "Stay beside Grandma", _ => "Keep the card here" };
        bool BakeryCardStory => BakeryCardStoryIndex >= 0 && !Bakery.bakeryServed65 &&
            Bakery.bakerySelected65 != 0 && !BakeryHas(Bakery.bakeryShopStories70, BakeryCardStoryIndex);
        static readonly string[] DadBakeryLines =
        {
            "Grandma: Apple pie. You always took the corner with the most crust when you were little.",
            "Grace: But, Grandma, Dad ordered a blueberry scone. You—",
            "Dad: You remember pie day, Mum. Thank you. You always saved me a corner. Come on, let’s split this scone."
        };
        float bakeryOrderSeconds, bakeryServedAt65;
        bool bakeryApology, bakeryCardRead;
        bool BakeryCanChooseIngredients => bakeryCardRead && !Bakery.bakeryServed65 && !bakeryApology && !BakeryCardStory;
        string bakeryApologyText;
        Text bakeryOrderClockLabel;
        Image bakeryOrderClockBar;
        RawImage bakeryHappyArt, bakerySelectedArt, bakeryServedDish;
        Vector2 bakeryHappyRest, bakeryDishRest;
        float bakeryIngredientAt;
        int bakeryLastIngredient = -1;

        void RestoreBakeryProgress()
        {
            if (Bakery.bakeryFiveOrders) return;
            Bakery.bakeryFiveOrders = true;
            Bakery.bakeryRound = Mathf.Min(Bakery.bakeryRound, BakeryRounds.Length);
            int oldOrder = Bakery.bakeryOrder65;
            if (oldOrder < 3) return;
            if (oldOrder >= 9)
            {
                // The final order keeps its original recipe and guest.
                Bakery.bakeryOrder65 = Mathf.Min(oldOrder - 5, BakeryOrderCount);
                return;
            }
            Bakery.bakeryOrder65 = oldOrder == 8 ? 4 : 3;
            Bakery.bakerySelected65 = Bakery.bakeryWrongCard66 = 0;
            Bakery.bakeryOrderLimit66 = 0;
            Bakery.bakeryCorrected65 = Bakery.bakeryServed65 = Bakery.bakeryTimeRelief65 = false;
        }

        int IngredientFood65(int ingredient) => ingredient < 6 ? ingredient : ingredient + 3;

        int RecipeMask65(bool shown)
        {
            int order = Bakery.bakeryOrder65;
            var recipe = OrderRecipes65[order];
            int mask = 0;
            foreach (int ingredient in recipe) mask |= 1 << ingredient;
            return shown && !Bakery.bakeryCorrected65 && Bakery.bakeryWrongCard66 != 0
                ? Bakery.bakeryWrongCard66 : mask;
        }

        void StartBakeryOrderClock()
        {
            if (Bakery.bakeryOrder65 >= BakeryOrderCount || BakeryBetweenGames ||
                Bakery.bakeryRound < BakeryRounds.Length) return;
            if (Bakery.bakeryOrderLimit66 <= 0 || Bakery.bakeryPantry66 == null ||
                Bakery.bakeryPantry66.Length != BakeryFoods.Length)
            {
                Bakery.bakeryPantry66 = new int[BakeryFoods.Length];
                for (int i = 0; i < BakeryFoods.Length; i++) Bakery.bakeryPantry66[i] = i;
                PrepareOrder65();
            }
            bakeryOrderSeconds = Bakery.bakeryOrderLimit66;
            bakeryLastIngredient = -1;
            bakeryApology = false;
            bakeryCardRead = false;
        }

        void PrepareOrder65()
        {
            // A single cycle changes every slot without changing the ingredient identities.
            var slots = Bakery.bakeryPantry66;
            for (int i = slots.Length - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i);
                (slots[i], slots[j]) = (slots[j], slots[i]);
            }
            int correct = RecipeMask65(false), count = BakeryCount(correct);
            int order = Bakery.bakeryOrder65;
            float practice = Mathf.InverseLerp(2, BakeryOrderCount - 1, order);
            Bakery.bakeryOrderLimit66 = 18 + (count - 3) * 3 - 7 * practice + UnityEngine.Random.Range(-1f, 1f);
            float errorChance = Mathf.Lerp(.22f, .38f, order / (BakeryOrderCount - 1f));
            Bakery.bakeryWrongCard66 = UnityEngine.Random.value < errorChance ? MistakenCard65(correct, count) : 0;
        }

        static int MistakenCard65(int correct, int count)
        {
            var present = new System.Collections.Generic.List<int>();
            var absent = new System.Collections.Generic.List<int>();
            for (int i = 0; i < BakeryFoods.Length; i++)
                (BakeryHas(correct, i) ? present : absent).Add(i);

            int replacements = UnityEngine.Random.Range(1, Mathf.Min(3, count) + 1);
            int result = correct;
            for (int i = 0; i < replacements; i++)
            {
                int from = UnityEngine.Random.Range(0, present.Count);
                int to = UnityEngine.Random.Range(0, absent.Count);
                result ^= (1 << present[from]) | (1 << absent[to]);
                present.RemoveAt(from);
                absent.RemoveAt(to);
            }
            return result;
        }

        RawImage BakeryPerson(RectTransform parent, string key, float footX, float footY, float height)
        {
            var texture = BakeryTexture(key);
            float width = texture ? height * texture.width / texture.height : height * .48f;
            return BakeryPicture(parent, key, new Rect(footX - width / 2, footY - height, width, height));
        }

        void BakeryShadow(float x, float y, float width)
        {
            KitchenOvalShape(bakeryPage, "Floor shadow", new Rect(x - width / 2, y - 5, width, 13),
                new Color(.23f, .12f, .06f, .09f), new Color(.20f, .11f, .07f, .34f));
        }

        void PaintBakeryOrders()
        {
            int guest = OrderGuest65;
            bool served = Bakery.bakeryServed65;
            BakeryText(bakeryPage, new Rect(595, 11, 376, 49), StoryText.Format("Order {0} / {1}", Bakery.bakeryOrder65 + 1, BakeryOrderCount),
                23, BakeryCream, TextAnchor.MiddleLeft);
            DrawBakeryFamily65(210, 414, "Grace", 122);
            DrawBakeryFamily65(317, 414, bakeryApology || BakeryDadStory && Bakery.bakeryDadLine70 == 1 ?
                "GrandmaSorry67" : "Grandma", 151, "Grandma");
            for (int i = 0; i < BakeryGuests.Length; i++)
            {
                var feet = BakeryGuestFeet[i];
                float height = BakeryGuestHeights[i] * .72f;
                if (i == guest && served && (!BakeryDadStory || Bakery.bakeryDadLine70 == 2))
                {
                    BakeryShadow(feet.x, feet.y, 62);
                    string key = "Happy" + BakeryGuests[i];
                    if (BakeryTexture(key))
                    {
                        bakeryHappyArt = BakeryPerson(bakeryPage, key, feet.x, feet.y, height);
                        bakeryHappyRest = bakeryHappyArt.rectTransform.anchoredPosition;
                    }
                    else BakeryPerson(bakeryPage, BakeryGuests[i], feet.x, feet.y, height);
                }
                else DrawBakeryFamily65(feet.x, feet.y, BakeryGuests[i], height, showTag: i != guest);
                if (i == guest)
                {
                    var request = BakeryPanel("Current guest", new Rect(feet.x - 40, feet.y + 4, 80, 23), served ? BakeryGreen : BakeryRose);
                    BakeryText(request, new Rect(0, 0, 78, 20), BakeryGuests[i], 15, BakeryCream, TextAnchor.MiddleCenter, true);
                }
            }
            PaintChoiceIngredients65();
            PaintOrderCard65();
        }

        void DrawBakeryFamily65(float x, float floor, string key, float height, string label = null, bool showTag = true)
        {
            BakeryShadow(x, floor, 62);
            BakeryPerson(bakeryPage, key, x, floor, height);
            if (showTag) BakeryNameTag(x, floor, label ?? key);
        }

        void BakeryNameTag(float x, float floor, string name)
        {
            var label = new Rect(x - 38, floor + 5, 76, 19);
            KitchenFill(bakeryPage, "Name backing", label, BakeryWood);
            BakeryText(bakeryPage, label, name, 14, BakeryCream, TextAnchor.MiddleCenter);
        }

        void PaintChoiceIngredients65()
        {
            var pantry = BakeryPanel("Pantry", new Rect(24, 445, 1104, 254), BakeryPine);
            BakeryText(pantry, new Rect(20, 7, 735, 34), "Choose the ingredients", 24, BakeryCream, bold: true);
            int selectedCount = BakeryCount(Bakery.bakerySelected65);
            int requested = BakeryCount(RecipeMask65(true));
            BakeryText(pantry, new Rect(765, 7, 315, 34),
                selectedCount + " / " + StoryText.Format("{0} ingredients", requested), 18,
                selectedCount > requested ? new Color(1, .71f, .58f) : BakeryGold, TextAnchor.MiddleRight);
            for (int i = 0; i < BakeryFoods.Length; i++)
            {
                int ingredient = Bakery.bakeryPantry66[i];
                bool selected = BakeryHas(Bakery.bakerySelected65, ingredient);
                var rect = new Rect(16 + i % 6 * 180, 48 + i / 6 * 98, 168, 88);
                var button = BakeryButton(pantry, rect, BakeryFoods[ingredient], () => ToggleBakeryFood(ingredient),
                    selected ? BakerySage : BakeryPaper, false);
                var colors = button.colors;
                colors.disabledColor = new Color(.83f, .83f, .81f);
                button.colors = colors;
                button.interactable = BakeryCanChooseIngredients;
                var slot = (RectTransform)button.transform;
                var food = BakeryFood(slot, IngredientFood65(ingredient), new Rect(40, 4, 88, 56));
                if (selected && ingredient == bakeryLastIngredient) bakerySelectedArt = food;
                if (selected) BakeryEdge(slot, ribbon: true);
                if (i < 9 && button.interactable)
                    BakeryText(slot, new Rect(9, 8, 20, 19), (i + 1).ToString(), 15, BakeryBlue, TextAnchor.MiddleCenter, true);
                BakeryText(slot, new Rect(8, 58, 152, 22), BakeryFoods[ingredient], 18, BakeryInk, TextAnchor.MiddleCenter, selected);
            }
        }

        void PaintOrderCard65()
        {
            var pane = BakeryPanel("Grandma’s picture card", new Rect(24, 78, 610, 177), BakeryPaper);
            var dialogueBounds = new Rect(646, 78, 482, 126);
            bool served = Bakery.bakeryServed65;
            string name = BakeryGuests[OrderGuest65];
            bool nameFacingGrandma = BakeryCardStoryIndex == 4 && BakeryHas(Bakery.bakeryShopStories70, 4);
            bool setAside = BakeryCardStoryIndex == 5 && BakeryHas(Bakery.bakeryShopStories70, 5);
            BakeryText(pane, new Rect(13, 4, 356, 32),
                StoryText.Format(served ? "A plate for {0}" : "Grandma’s card for {0}", StoryText.Display(name)),
                24, nameFacingGrandma ? BakeryGreen : BakeryInk, bold: true);
            BakeryText(pane, new Rect(356, 4, 235, 32), BakeryRecipes[OrderDish65], 20, BakeryInk, TextAnchor.MiddleRight);
            if (BakeryCardStoryIndex == 6 && BakeryHas(Bakery.bakeryShopStories70, 6))
                KitchenOvalShape(pane, "Eleanor’s red order button", new Rect(564, 120, 24, 24), BakeryWood, BakeryRose, .2f);
            if (served)
            {
                bakeryServedDish = BakeryFood(pane, OrderDish65 + 6, new Rect(240, 44, 130, 125));
                bakeryDishRest = bakeryServedDish.rectTransform.anchoredPosition;
                if (BakeryDadStory)
                {
                    BakeryDialogue(DadBakeryLines[Bakery.bakeryDadLine70], dialogueBounds, emphasize: true, stacked: true);
                    BakeryButton(bakeryPage, new Rect(646, 211, 482, 42), "Continue", () =>
                    {
                        Bakery.bakeryDadLine70++;
                        SaveKeepsake();
                        PaintBakery();
                    }, BakeryGreen);
                    bakeryFocus = bakeryButtons.Count - 1;
                    return;
                }
                BakeryDialogue(GuestReplies65[OrderGuest65], dialogueBounds, emphasize: true, stacked: true);
                BakeryButton(bakeryPage, new Rect(646, 211, 482, 42), Bakery.bakeryOrder65 == BakeryOrderCount - 1 ?
                    "Go to the mixing bowl" : "Next order", NextBakeryOrder65, BakeryGreen);
                bakeryFocus = bakeryButtons.Count - 1;
                return;
            }
            int mask = RecipeMask65(true);
            int count = BakeryCount(mask);
            int slot = 0;
            for (int i = 0; i < BakeryFoods.Length; i++)
            {
                if (!BakeryHas(mask, i)) continue;
                bool done = setAside && BakeryHas(Bakery.bakerySelected65, i);
                var rect = new Rect(15 + slot++ * 116, done ? 49 : 41, 104, 91);
                var picture = KitchenFill(pane, "Picture card", rect, done ? BakerySage : new Color(.92f, .85f, .70f));
                BakeryFood(picture.rectTransform, IngredientFood65(i), new Rect(8, 3, 88, 59));
                BakeryText(picture.rectTransform, new Rect(0, 63, rect.width, 24), BakeryFoods[i], 16, BakeryInk, TextAnchor.MiddleCenter);
                if (done) BakeryEdge(picture.rectTransform, ribbon: true);
            }
            string instruction = bakeryApology ? bakeryApologyText : BakeryCardStory ? BakeryCardStoryIndex switch
            {
                0 => "Grandma: What did James ask for? I had it a moment ago.\nGrace: Here’s his card. Let’s leave it by the plate.",
                1 => "Grandma: Flour, then… I’ve lost my place.\nGrace: Flour first. Then we’ll look at the next card.",
                2 => "Grandma: Can I put the fruit on? I’d like to choose where it goes.\nGrace: Of course. I’ll slide the plate over to you.",
                3 => "Grandma: Last week I couldn’t sit still. The doctor checked my heel and found my shoe had rubbed it raw.\nGrace: Want the chair over here so we can finish together?",
                4 => "Grandma: Is this your mum’s card? I thought I’d just put hers down.\nGrace: This one’s Auntie’s. Want to turn it so you can see her name?",
                5 => "Grandma: Have we put that in already? I can’t tell which picture we’re on.\nGrace: Let’s set that picture aside. Which one would you like to do next?",
                6 => "Grandma: A red button for the strawberry order. That’s how I marked the jam jars at the market. Here, this one still has thread on it.\nGrace: I’ll put it by Mum’s card. Next order can have its own button.",
                7 => "Grandma: I nearly went over reaching for that bowl yesterday. Could you bring it down here? I can still measure from my chair.\nGrace: Here you go. You measure, and I’ll hold the bowl.",
                _ => "Grandma: I used to sing along with the radio while I baked. Lately, some days I don’t even feel like turning it on. Could you stay with me for this order?\nGrace: I’m right here. Which bit do you feel like doing?"
            } : Bakery.bakeryCorrected65 ?
                "Grandma: That’s the right card. We can look together." :
                "Grandma: These are the pictures I remember. Find each one in the pantry.";
            BakeryDialogue(instruction, dialogueBounds, emphasize: true, stacked: true);
            if (BakeryCardStory)
            {
                BakeryText(pane, new Rect(15, 137, 290, 27), "Clock paused", 17, BakeryInk);
                BakeryButton(bakeryPage, new Rect(646, 211, 482, 42), BakeryStoryAction, () =>
                {
                    Bakery.bakeryShopStories70 |= 1 << BakeryCardStoryIndex;
                    // The narrative prompt occupies the same slot as "Check and serve".
                    // Return keyboard players to the shelf after acknowledging the story.
                    bakeryFocus = Mathf.Max(0, System.Array.IndexOf(Bakery.bakeryPantry66, bakeryLastIngredient));
                    SaveKeepsake();
                    PaintBakery();
                }, BakeryGreen);
                bakeryFocus = bakeryButtons.Count - 1;
                return;
            }
            if (bakeryApology)
            {
                BakeryButton(bakeryPage, new Rect(646, 211, 482, 42), "Try the corrected card", AcknowledgeBakery65, BakeryGreen);
                bakeryFocus = bakeryButtons.Count - 1;
                return;
            }
            BakeryButton(bakeryPage, new Rect(646, 211, 482, 42), bakeryCardRead ? "Check and serve" : "I’ve read the card",
                bakeryCardRead ? SubmitBakery65 : ReadBakeryCard, BakeryGreen);
            if (!bakeryCardRead) bakeryFocus = bakeryButtons.Count - 1;
            bakeryOrderClockLabel = KitchenText(pane, "Order time", new Rect(15, 137, 290, 27), "", 17, BakeryInk, TextAnchor.MiddleLeft);
            if (!OrderTimed65) bakeryOrderClockLabel.text = Bakery.bakeryTimeRelief65 ? StoryText.Display("Take your time") :
                StoryText.Format("No timer  ·  {0}", StoryText.Format("{0} ingredients", count));
            else if (!bakeryCardRead) bakeryOrderClockLabel.text = StoryText.Display("Clock paused");
            else
            {
                KitchenFill(pane, "Order clock rail", new Rect(348, 149, 238, 8), new Color(.81f, .73f, .60f));
                bakeryOrderClockBar = KitchenFill(pane, "Order clock fill", new Rect(348, 149, 238, 8), BakeryGreen);
                DrawOrderClock();
            }
        }

        void ReadBakeryCard()
        {
            bakeryCardRead = true;
            bakeryFocus = 0;
            PaintBakery();
        }

        void ToggleBakeryFood(int ingredient)
        {
            if (!BakeryCanChooseIngredients) return;
            Bakery.bakerySelected65 ^= 1 << ingredient;
            bakeryLastIngredient = ingredient;
            bakeryIngredientAt = Time.unscaledTime;
            Play("RM_StoryTap", .22f);
            PaintBakery();
        }

        void SubmitBakery65()
        {
            if (!BakeryCanChooseIngredients) return;
            if (Bakery.bakerySelected65 != RecipeMask65(false))
            {
                if (!Bakery.bakeryCorrected65 && Bakery.bakerySelected65 == RecipeMask65(true))
                    BakeryApology65("Grandma: " + StoryText.Format("Oh, I forgot what {0} asked for. I should have checked my card. Here’s the right one.",
                        StoryText.Display(BakeryGuests[OrderGuest65])));
                else BakeryApology65("Grandma: Have another look at the card, love. We’ve got time.");
                return;
            }
            Bakery.bakeryServed65 = true;
            bakeryServedAt65 = Time.unscaledTime;
            Play("RM_Chime", .30f);
            SaveKeepsake();
            PaintBakery();
        }

        void BakeryApology65(string text)
        {
            bakeryApology = true;
            bakeryCardRead = false;
            Bakery.bakeryCorrected65 = true;
            bakeryApologyText = text;
            SaveKeepsake();
            PaintBakery();
        }

        void AcknowledgeBakery65()
        {
            bakeryApology = false;
            bakeryCardRead = true;
            bakeryOrderSeconds = Mathf.Max(bakeryOrderSeconds, 6 + BakeryCount(RecipeMask65(false) ^ Bakery.bakerySelected65));
            bakeryFocus = 0;
            PaintBakery();
        }

        void SkipBakeryOrders()
        {
            Bakery.bakeryShopOpened66 = true;
            Bakery.bakeryOrder65 = BakeryOrderCount;
            ResetBakeryOrder();
        }

        void NextBakeryOrder65()
        {
            if (!Bakery.bakeryServed65) return;
            Bakery.bakeryOrder65++;
            ResetBakeryOrder();
        }

        void ResetBakeryOrder()
        {
            bakeryApology = false;
            Bakery.bakerySelected65 = 0;
            Bakery.bakeryCorrected65 = Bakery.bakeryServed65 = Bakery.bakeryTimeRelief65 = false;
            bakeryFocus = 0;
            if (Bakery.bakeryOrder65 < BakeryOrderCount) PrepareOrder65();
            StartBakeryOrderClock();
            SaveKeepsake();
            PaintBakery();
        }

        void TickBakeryOrders(float dt)
        {
            if (bakerySelectedArt)
            {
                float lift = Mathf.Clamp01((Time.unscaledTime - bakeryIngredientAt) / .27f);
                bakerySelectedArt.rectTransform.localScale = Vector3.one * (1 + .10f * Mathf.Sin(lift * Mathf.PI));
            }
            if (bakeryServedDish)
            {
                float settle = Mathf.Clamp01((Time.unscaledTime - bakeryServedAt65) / .33f);
                bakeryServedDish.rectTransform.anchoredPosition = bakeryDishRest + Vector2.up * (10 * (1 - Mathf.SmoothStep(0, 1, settle)));
            }
            if (bakeryHappyArt)
            {
                float time = Mathf.Clamp01((Time.unscaledTime - bakeryServedAt65) / .48f);
                bakeryHappyArt.rectTransform.anchoredPosition = bakeryHappyRest + Vector2.up * (Mathf.Sin(time * Mathf.PI) * 5f);
            }
            if (!OrderTimed65 || !BakeryCanChooseIngredients) return;
            bakeryOrderSeconds = Mathf.Max(0, bakeryOrderSeconds - dt);
            if (bakeryOrderSeconds == 0)
            {
                bakeryFrame = Time.frameCount;
                Bakery.bakeryTimeRelief65 = true;
                BakeryApology65("Grandma: I’m sorry I rushed us. I’ll put the clock aside while we finish this order.");
            }
            else if (bakeryOrderClockLabel) DrawOrderClock();
        }

        void DrawOrderClock()
        {
            float remaining = Mathf.Clamp01(bakeryOrderSeconds / Mathf.Max(.01f, Bakery.bakeryOrderLimit66));
            bakeryOrderClockLabel.text = StoryText.Countdown(Mathf.CeilToInt(bakeryOrderSeconds));
            bakeryOrderClockBar.color = remaining <= .2f ? BakeryRose : BakeryGreen;
            bakeryOrderClockBar.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 238 * remaining);
        }
    }
}
