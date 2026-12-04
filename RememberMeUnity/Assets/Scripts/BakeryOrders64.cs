using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Vector2[] BakeryGuestFeet =
        {
            new(435, 406), new(554, 398), new(671, 402), new(788, 393), new(901, 403)
        };
        static readonly int[][] OrderRecipes65 =
        {
            new[]{0,1,2}, new[]{0,1,3}, new[]{0,1,5}, new[]{0,1,2}, new[]{0,1,5,9},
            new[]{0,1,2,4}, new[]{0,3,6,10}, new[]{0,1,5,8,11}, new[]{0,1,2,6,7}, new[]{0,1,5,9,10}
        };
        const int BakeryOrderCount = 10;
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
        int BakeryCardStoryIndex => Bakery.bakeryOrder65 switch { 4 => 0, 7 => 1, _ => -1 };
        bool BakeryCardStory => BakeryCardStoryIndex >= 0 && !Bakery.bakeryServed65 &&
            Bakery.bakerySelected65 != 0 && !BakeryHas(Bakery.bakeryShopStories70, BakeryCardStoryIndex);
        static readonly string[] DadBakeryLines =
        {
            "Grandma: Apple pie. You always took the corner with the most crust when you were little.",
            "Grace: He asked for a blueberry scone. You said he used to pick the apples out—",
            "Dad: Thanks for thinking of me, Mum. You always saved me a good bit of crust. Will you share this with me?"
        };
        float bakeryOrderSeconds, bakeryServedAt65;
        bool bakeryApology;
        string bakeryApologyText;
        Text bakeryOrderClockLabel;
        Image bakeryOrderClockBar;
        RawImage bakeryHappyArt, bakerySelectedArt, bakeryServedDish;
        Vector2 bakeryHappyRest, bakeryDishRest;
        float bakeryIngredientAt;
        int bakeryLastIngredient = -1;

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
            bakeryApology = false;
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
            BakeryText(bakeryPage, new Rect(595, 11, 376, 49), "Order " + (Bakery.bakeryOrder65 + 1) + " / " + BakeryOrderCount,
                23, BakeryCream, TextAnchor.MiddleLeft);
            DrawBakeryFamily65(210, 402, "Grace", 132);
            DrawBakeryFamily65(317, 394, bakeryApology || BakeryCardStory || BakeryDadStory && Bakery.bakeryDadLine70 == 1 ?
                "GrandmaSorry67" : "Grandma", 161, "Grandma");
            for (int i = 0; i < BakeryGuests.Length; i++)
            {
                var feet = BakeryGuestFeet[i];
                float height = BakeryGuestHeights[i] * .80f;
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
                    BakeryNameTag(feet.x, feet.y, BakeryGuests[i]);
                }
                else DrawBakeryFamily65(feet.x, feet.y, BakeryGuests[i], height);
                if (i != guest) continue;
                float ticketBottom = feet.y - height - 13;
                var ticket = BakeryPanel("Family request", new Rect(feet.x - 70, ticketBottom - 75, 140, 75),
                    served ? BakeryGreen : BakeryRose);
                BakeryFood(ticket, OrderDish65 + 6, new Rect(29, 1, 80, 52));
                BakeryText(ticket, new Rect(3, 48, 132, 24), served ? "Thank you!" : BakeryRecipes[OrderDish65],
                    16, BakeryCream, TextAnchor.MiddleCenter, true);
                KitchenFill(bakeryPage, "Order bubble tail", new Rect(feet.x - 2, ticketBottom, 4, 9),
                    served ? BakeryGreen : BakeryGold);
            }
            PaintChoiceIngredients65();
            PaintOrderCard65();
        }

        void DrawBakeryFamily65(float x, float floor, string key, float height, string label = null)
        {
            BakeryShadow(x, floor, 62);
            BakeryPerson(bakeryPage, key, x, floor, height);
            BakeryNameTag(x, floor, label ?? key);
        }

        void BakeryNameTag(float x, float floor, string name)
        {
            var label = new Rect(x - 38, floor + 5, 76, 19);
            KitchenFill(bakeryPage, "Name backing", label, BakeryWood);
            BakeryText(bakeryPage, label, name, 14, BakeryCream, TextAnchor.MiddleCenter);
        }

        void PaintChoiceIngredients65()
        {
            var pantry = BakeryPanel("Pantry", new Rect(20, 443, 560, 256), BakeryWood);
            BakeryText(pantry, new Rect(14, 5, 530, 37), "Choose the ingredients", 25, BakeryCream, bold: true);
            for (int i = 0; i < BakeryFoods.Length; i++)
            {
                int ingredient = Bakery.bakeryPantry66[i];
                bool selected = BakeryHas(Bakery.bakerySelected65, ingredient);
                var rect = new Rect(12 + i % 6 * 90, 48 + i / 6 * 98, 84, 88);
                var button = BakeryButton(pantry, rect, BakeryFoods[ingredient], () => ToggleBakeryFood(ingredient),
                    selected ? BakeryGreen : new Color(.37f, .25f, .18f), false);
                button.interactable = !Bakery.bakeryServed65 && !bakeryApology && !BakeryCardStory;
                var slot = (RectTransform)button.transform;
                var food = BakeryFood(slot, IngredientFood65(ingredient), new Rect(4, 2, 76, 59));
                if (selected && ingredient == bakeryLastIngredient) bakerySelectedArt = food;
                if (selected) BakeryText(slot, new Rect(59, 1, 23, 19), "✓", 17, BakeryCream, TextAnchor.MiddleCenter, true);
                BakeryText(slot, new Rect(1, 62, 82, 24), BakeryFoods[ingredient], 14, BakeryCream, TextAnchor.MiddleCenter);
            }
        }

        void PaintOrderCard65()
        {
            var pane = BakeryPanel("Grandma’s picture card", new Rect(596, 443, 536, 256), BakeryPaper);
            bool served = Bakery.bakeryServed65;
            string name = BakeryGuests[OrderGuest65];
            BakeryText(pane, new Rect(16, 4, 502, 37),
                served ? "A plate for " + name : "Grandma’s card for " + name, 25, BakeryInk, bold: true);
            if (served)
            {
                bakeryServedDish = BakeryFood(pane, OrderDish65 + 6, new Rect(15, 52, 165, 124));
                bakeryDishRest = bakeryServedDish.rectTransform.anchoredPosition;
                if (BakeryDadStory)
                {
                    BakeryText(pane, new Rect(183, 52, 330, 120), DadBakeryLines[Bakery.bakeryDadLine70], 20, BakeryInk);
                    BakeryButton(pane, new Rect(20, 196, 494, 43), "Continue", () =>
                    {
                        Bakery.bakeryDadLine70++;
                        SaveKeepsake();
                        PaintBakery();
                    }, BakeryGreen);
                    bakeryFocus = bakeryButtons.Count - 1;
                    return;
                }
                BakeryText(pane, new Rect(183, 52, 330, 120), GuestReplies65[OrderGuest65], 20, BakeryInk);
                BakeryButton(pane, new Rect(20, 196, 494, 43), Bakery.bakeryOrder65 == BakeryOrderCount - 1 ?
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
                var rect = new Rect(17 + slot++ * 99, 47, 89, 72);
                KitchenFill(pane, "Picture card", rect, new Color(.87f, .75f, .55f));
                BakeryFood(pane, IngredientFood65(i), new Rect(rect.x + 6, rect.y + 1, 77, 53));
                BakeryText(pane, new Rect(rect.x, rect.y + 51, rect.width, 20), BakeryFoods[i], 14, BakeryInk, TextAnchor.MiddleCenter);
            }
            string instruction = bakeryApology ? bakeryApologyText : BakeryCardStory ?
                (BakeryCardStoryIndex == 0 ?
                    "Grandma: What did James ask for? I had it a moment ago.\nGrace: Here’s his card. Let’s leave it by the plate." :
                    "Grandma: Flour, then… I’ve lost my place.\nGrace: Flour first. Then we’ll look at the next card.") : Bakery.bakeryCorrected65 ?
                "Grandma: That’s the right card. We can look together." :
                "Grandma: These are the pictures I remember. Find each one in the pantry.";
            if (BakeryCardStory || bakeryApology)
                KitchenFill(pane, "Grandma’s dialogue backing", new Rect(12, 120, 512, 68), new Color(.95f, .88f, .73f));
            BakeryText(pane, new Rect(20, 124, 501, 64), instruction, 19, BakeryInk);
            if (BakeryCardStory)
            {
                BakeryButton(pane, new Rect(20, 195, 494, 44), "Keep the card here", () =>
                {
                    Bakery.bakeryShopStories70 |= 1 << BakeryCardStoryIndex;
                    SaveKeepsake();
                    PaintBakery();
                }, BakeryGreen);
                bakeryFocus = bakeryButtons.Count - 1;
                return;
            }
            if (bakeryApology)
            {
                BakeryButton(pane, new Rect(20, 195, 494, 44), "Try the corrected card", AcknowledgeBakery65, BakeryGreen);
                bakeryFocus = bakeryButtons.Count - 1;
                return;
            }
            BakeryButton(pane, new Rect(19, 195, 242, 44), "Check and serve", SubmitBakery65, BakeryGreen);
            bakeryOrderClockLabel = KitchenText(pane, "Order time", new Rect(274, 192, 242, 27), "", 17, BakeryInk, TextAnchor.MiddleLeft);
            KitchenFill(pane, "Order clock rail", new Rect(274, 227, 238, 8), new Color(.59f, .43f, .30f));
            bakeryOrderClockBar = KitchenFill(pane, "Order clock fill", new Rect(274, 227, 238, 8), BakeryGreen);
            if (!OrderTimed65) bakeryOrderClockLabel.text = Bakery.bakeryTimeRelief65 ? "Take your time" : "No timer · " + count + " ingredients";
        }

        void ToggleBakeryFood(int ingredient)
        {
            if (bakeryApology || Bakery.bakeryServed65 || BakeryCardStory) return;
            Bakery.bakerySelected65 ^= 1 << ingredient;
            bakeryLastIngredient = ingredient;
            bakeryIngredientAt = Time.unscaledTime;
            Play("RM_StoryTap", .22f);
            PaintBakery();
        }

        void SubmitBakery65()
        {
            if (bakeryApology || Bakery.bakeryServed65 || BakeryCardStory) return;
            if (Bakery.bakerySelected65 != RecipeMask65(false))
            {
                if (!Bakery.bakeryCorrected65 && RecipeMask65(true) != RecipeMask65(false))
                    BakeryApology65("Grandma: Oh, I forgot what " + BakeryGuests[OrderGuest65] + " asked for. I should have checked my card. Here’s the right one.");
                else BakeryApology65("Grandma: We missed a picture. I’m sorry, love. I should have laid them out so we could see them together.");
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
            Bakery.bakeryCorrected65 = true;
            bakeryApologyText = text;
            SaveKeepsake();
            PaintBakery();
        }

        void AcknowledgeBakery65()
        {
            bakeryApology = false;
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
            if (!OrderTimed65 || Bakery.bakeryServed65 || bakeryApology || BakeryCardStory) return;
            bakeryOrderSeconds = Mathf.Max(0, bakeryOrderSeconds - dt);
            if (bakeryOrderSeconds == 0)
            {
                Bakery.bakeryTimeRelief65 = true;
                BakeryApology65("Grandma: I’m sorry I rushed us. I’ll put the clock aside while we finish this order.");
            }
            else if (bakeryOrderClockLabel)
            {
                bakeryOrderClockLabel.text = Mathf.CeilToInt(bakeryOrderSeconds) + " seconds left";
                bakeryOrderClockBar.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 238 * bakeryOrderSeconds / Mathf.Max(Bakery.bakeryOrderLimit66, bakeryOrderSeconds));
            }
        }
    }
}
