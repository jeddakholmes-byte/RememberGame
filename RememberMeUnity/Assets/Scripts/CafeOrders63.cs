using System;
using System.Collections.Generic;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    internal sealed partial class CafeState63
    {
        public string signName = "", packingMethod = "", helperRole = "", momJob = "";
        public int buttons, packedGroups, chairChoice, tillPosition, portions, largePieces, crookedPieces;
        public int doughStep, tinTried, helpedGroups;
        public bool chairLocked, biscuitDelivered, bakerPaid, orderHeard, seatOffered, openTin;
        public bool doughLarge, doughCrooked, interruptionPending, interruptionDone, baked;
        public bool scissorsNamed, repeatedOrder, askedAgain, momServed, momHelped, rainManaged, sawBoots;
        public bool sawSugar, sawCard, sawDent, flourPalm, pickedDadPlate;

        internal void RestoreDeliveredOrder63()
        {
            signName = "The Button Café"; helperRole = "Grandma folds"; packingMethod = "tin";
            momJob = "cups"; chairChoice = 1; chairLocked = true;
            packedGroups = 7; portions = 3; largePieces = 4; crookedPieces = 4;
            buttons = 3; tillPosition = 1; orderHeard = bakerPaid = momServed = rainManaged = true;
            baked = interruptionDone = scissorsNamed = pickedDadPlate = biscuitDelivered = true;
        }
    }

    public sealed partial class KitchenPrototype
    {
        CafeState63 Order63 => storyDemo.cafe;
        static readonly Vector2 GardenService63 = new(706,571);
        static readonly Vector2 DiningTable63 = new(549,502);
        static readonly Vector2 KitchenGrandmaStation64 = new(602,431);
        const string Counter63 = "Open the family bakery";
        const string SugarRibbon63 = "Blue ribbon on the sugar";
        const string PictureCard63 = "Dad’s one-step picture card";

        void SetOrderStage63(CafeStage63 stage)
        {
            Order63.stage = stage;
            RefreshOrder63();
        }

        void RefreshOrder63()
        {
            ConfigureStoryRoom();
            SaveKeepsake();
        }

        string CafeOrdersGoal63()
        {
            var c = Order63;
            switch (c.stage)
            {
                case CafeStage63.CafeOpen: return "Stand the café sign on the kitchen worktop.";
                case CafeStage63.CafeBake: return c.portions == 3 ? "Carry the tray to the oven." :
                    "Open the bakery at the worktop.";
                case CafeStage63.CafeGrandpa:
                    if (!c.orderHeard) return "Open the café at the garden tea table.";
                    if (c.bakerPaid) return "Choose a place for the button till.";
                    return string.IsNullOrEmpty(c.packingMethod) ? "Find a way to pack Grandpa’s order." : "Hand Grandpa his order.";
                case CafeStage63.CafeMom: return !c.momServed ? "Welcome Mom to the garden café." : "Help the tea reach the table.";
                case CafeStage63.CafePack: return "Bring in the biscuits, sign and chairs.";
                case CafeStage63.CafeCarry: return "Walk to the dining table with Grandma.";
                case CafeStage63.CafeSeparate: return "Meet Grandma at the table, then take Dad’s plate.";
                case CafeStage63.CafeDelivery: return "Take the blue-rimmed plate to Dad’s desk.";
                default: return "";
            }
        }

        void ConfigureCafeOrders63()
        {
            var c = Order63;
            var list = new List<Target>();
            AddCafeDoors63(list);
            switch (currentRoom)
            {
                case Room.Kitchen: KitchenOrders63(list); break;
                case Room.Garden: GardenOrders63(list); break;
                case Room.Dining: DiningOrders63(list); break;
                case Room.Study:
                    if (c.stage == CafeStage63.CafeDelivery) DeskOrders63(list);
                    break;
            }
            if (c.stage == CafeStage63.CafeCarry)
            {
                if (!cafeFollowerHere63 || cafeFollowerRoom63 != currentRoom)
                {
                    var feet = currentRoom == Room.Garden ? new Vector2(668,616) : grace.Feet;
                    if (currentRoom != Room.Garden)
                    {
                        var dir = grace.Feet.x < 350 ? Vector2.right : grace.Feet.x > 800 ? Vector2.left : Vector2.up;
                        foreach (var delta in new[]{dir * 32, Vector2.right * 30, Vector2.left * 30, Vector2.up * 32, Vector2.down * 32})
                            if (motor.CanSweep(World(grace.Feet),World(grace.Feet+delta))) { feet=grace.Feet+delta; break; }
                    }
                    cafeFollowerFeet63=feet; cafeFollowerRoom63=currentRoom; cafeFollowerHere63=true;
                }
                OrderGrandma63(cafeFollowerFeet63);
            }
            else cafeFollowerHere63=false;
            ChairInShelter63(list);
            targets = list.ToArray(); nearby=null;
        }

        Room cafeFollowerRoom63;
        bool cafeFollowerHere63;
        Vector2 cafeFollowerFeet63;
        void FollowCafeCarry63(float dt)
        {
            FollowGrace(dt);
            cafeFollowerFeet63 = grandma.Feet;
        }
        void OrderGrandma63(Vector2 feet)
        {
            grandma.View.gameObject.SetActive(true);
            grandma.Renderer.enabled = grandmaShadow.enabled = true;
            grandmaFeet.enabled = false;
            PutGrandma(Mathf.RoundToInt(feet.x), Mathf.RoundToInt(feet.y));
        }

        void KitchenOrders63(List<Target> list)
        {
            var c=Order63;
            if(c.stage<=CafeStage63.CafeBake) OrderGrandma63(KitchenGrandmaStation64);
            if(c.stage==CafeStage63.CafeOpen)
            {
                CafeProp63(8,new Vector2(462,268),58,40);
                list.Add(Spot(462,370,"Put up the café sign",()=>Offer("What shall we call our shop?",
                    new[]{"The Button Café","The Crooked Star","Use our old sign"}, i=>{
                        c.signName=i==1?"The Crooked Star":"The Button Café";
                        SetOrderStage63(CafeStage63.CafeBake);
                        Say("Grandma",Expression.Warm,new[]{"We’ll play shop for the family, then bake a real batch of stars for tea. Come help me sort the tins."});
                    })));
            }
            if(c.stage==CafeStage63.CafeBake)
            {
                if(c.interruptionPending) CafePerson63("Grandpa",new Vector2(558,722),101);
                AddCafeDisplay63(new Vector2(930,266),false,true);
                if (!c.bakeryComplete)
                    list.Add(Spot(703,375,Counter63,c.portions > 0 || c.doughStep > 0 || c.interruptionPending ?
                        OpenCafeWorkbench63 : OpenBakery64));
                CafeProp63(8,new Vector2(462,268),58,40,c.signName);
                if(c.portions==3) list.Add(Spot(506,377,"Bake our biscuits",BakeOrder63));
            }
            if(c.stage>CafeStage63.CafeBake) return;
            list.Add(new Target(317,215,SugarRibbon63,()=>{c.sawSugar=true;SaveKeepsake();Say("Grandma",new[]{"I chose the blue. Your dad wanted brown. Imagine trying to find brown in this kitchen."});}));
            list.Add(new Target(613,231,PictureCard63,()=>{c.sawCard=true;SaveKeepsake();Say("Grace",new[]{"There’s just one thing on each card. This one says to press, then lift."});}));
            list.Add(new Target(930,368,"The dent in the old tray",()=>{c.sawDent=true;SaveKeepsake();Say("Grandma",new[]{"That dent? Your dad dropped the tray. Still bakes perfectly, doesn’t it?"});}));
            list.Add(Spot(487,541,"Make a flour palm print",()=>{c.flourPalm=true;SaveKeepsake();Say("Grandma",new[]{"One little print for my official taster. Shake the flour off before you shake hands."});}));
        }

        void BakeOrder63()
        {
            var c=Order63;
            if(c.portions!=3 || c.baked) return;
            Play("RM_StoryTap",.5f);
            Say("Grandma",Expression.Warm,new[]{"Use both hands on that tray. I’ll watch the edges. You’ll smell them when they’re ready."},()=>{
                BakeBiscuitInsert(()=>{
                    c.baked=true;SetOrderStage63(CafeStage63.CafeGrandpa);
                    Say("Grandma",new[]{"I cut another pair from your scraps while the oven was hot. Same little stars for the garden table."},()=>
                        Say("Grace",new[]{"See you at the garden table! Through the dining room, across the sitting room and out by the front porch. Grandpa’s got his button money ready."}));
                });
            });
        }
    }
}
