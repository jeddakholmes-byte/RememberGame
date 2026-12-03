using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        const float BakeryFloor = 399;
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
        float bakeryOrderSeconds, bakeryServedAt65;
        bool bakeryApology;
        string bakeryApologyText;
        Text bakeryOrderClockLabel;
        Image bakeryOrderClockBar;
        RawImage bakeryHappyArt;
        Vector2 bakeryHappyRest;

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
                23, BakeryCream, TextAnchor.MiddleRight);
            DrawBakeryFamily65(104, "Grace", 169);
            DrawBakeryFamily65(244, bakeryApology ? "GrandmaSorry67" : "Grandma", 203, "Grandma");
            for (int i = 0; i < BakeryGuests.Length; i++)
            {
                float x = 387 + i * 144;
                if (i == guest && served)
                {
                    BakeryShadow(x, BakeryFloor, 96);
                    string key = "Happy" + BakeryGuests[i];
                    if (BakeryTexture(key))
                    {
                        bakeryHappyArt = BakeryPerson(bakeryPage, key, x, BakeryFloor, BakeryGuestHeights[i]);
                        bakeryHappyRest = bakeryHappyArt.rectTransform.anchoredPosition;
                    }
                    else BakeryPerson(bakeryPage, BakeryGuests[i], x, BakeryFloor, BakeryGuestHeights[i]);
                    BakeryNameTag(x, BakeryGuests[i]);
                }
                else DrawBakeryFamily65(x, BakeryGuests[i], BakeryGuestHeights[i]);
                if (i != guest) continue;
                var ticket = BakeryPanel("Family request", new Rect(x - 70, 88, 140, 91), served ? BakeryGreen : BakeryRose);
                BakeryFood(ticket, OrderDish65 + 6, new Rect(18, 1, 102, 64));
                BakeryText(ticket, new Rect(3, 60, 132, 25), served ? "Thank you!" : BakeryRecipes[OrderDish65],
                    16, BakeryCream, TextAnchor.MiddleCenter, true);
                KitchenFill(bakeryPage, "Order bubble tail", new Rect(x - 3, 179, 6, 11), served ? BakeryGreen : BakeryGold);
            }
            PaintChoiceIngredients65();
            PaintOrderCard65();
        }

        void DrawBakeryFamily65(float x, string key, int height, string label = null)
        {
            BakeryShadow(x, BakeryFloor, 95);
            BakeryPerson(bakeryPage, key, x, BakeryFloor, height);
            BakeryNameTag(x, label ?? key);
        }

        void BakeryNameTag(float x, string name)
        {
            KitchenFill(bakeryPage, "Name backing", new Rect(x - 49, 410, 98, 26), BakeryWood);
            BakeryText(bakeryPage, new Rect(x - 49, 410, 98, 26), name, 16, BakeryCream, TextAnchor.MiddleCenter);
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
                button.interactable = !Bakery.bakeryServed65 && !bakeryApology;
                var slot = (RectTransform)button.transform;
                BakeryFood(slot, IngredientFood65(ingredient), new Rect(4, 2, 76, 59));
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
                BakeryFood(pane, OrderDish65 + 6, new Rect(15, 52, 165, 124));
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
            string instruction = bakeryApology ? bakeryApologyText : Bakery.bakeryCorrected65 ?
                "Grandma: That’s the right card. We can look together." :
                "Grandma: These are the pictures I remember. Find each one in the pantry.";
            BakeryText(pane, new Rect(16, 124, 507, 61), instruction, 18, BakeryInk);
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
            if (bakeryApology || Bakery.bakeryServed65) return;
            Bakery.bakerySelected65 ^= 1 << ingredient;
            Play("RM_StoryTap", .22f);
            PaintBakery();
        }

        void SubmitBakery65()
        {
            if (bakeryApology || Bakery.bakeryServed65) return;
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
            if (bakeryHappyArt)
            {
                float time = Mathf.Clamp01((Time.unscaledTime - bakeryServedAt65) / .48f);
                bakeryHappyArt.rectTransform.anchoredPosition = bakeryHappyRest + Vector2.up * (Mathf.Sin(time * Mathf.PI) * 5f);
            }
            if (!OrderTimed65 || Bakery.bakeryServed65 || bakeryApology) return;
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
