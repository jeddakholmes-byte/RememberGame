using System;
using System.Collections.Generic;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    internal sealed partial class CafeState63
    {
        public bool doorOpen, doorToDining, doorWedged, doorKnown, provedFold, doorFrozen;
        public bool cupboardSeen, windowSeen, coatSeen, dadHeard, dadMet, dadCoordinated, momAsked, heldBack;
        public bool grandmaFound, namedHome, understoodRain, satBeside, momKnows, toldFear, coatDry;
        public bool agreedSeat, trayTaken63, traySet63, signTaken63, signSet63;
        public bool plateReturned, teaCovered, shopOpen, buttonsCounted, seatSet, checkedTea;
        public int familySeat, escortStep;
        public bool sawBootPrint { get => sawBoots; set => sawBoots = value; }

        internal void RestoreSearch63()
        {
            stage = CafeStage63.Search;
            doorOpen = doorToDining = doorKnown = doorWedged = provedFold = true;
        }
    }

    public sealed partial class KitchenPrototype
    {
        CafeState63 House63 => storyDemo.cafe;
        bool HouseActive63 => InCafe63 && House63.stage >= CafeStage63.FoldReturn;
        static readonly Vector2 Cupboard63 = new(371,340), Window63 = new(789,352);
        static readonly Vector2 PorchSeat63 = new(621,493), GlassSeat63 = new(465,511);
        static readonly Vector2 MotherDining63 = new(731,552);
        Room Shelter63(int number) => number == 2 ? Room.DeepRoom : Room.Porch;
        Vector2 Seat63(Room room) => room == Room.Porch ? PorchSeat63 : GlassSeat63;
        string SeatName63(int number) => number == 2 ? "glasshouse" : "porch";
        Room WaitingRoom63 => Shelter63(House63.chairChoice);
        Room ShopRoom63 => Shelter63(House63.familySeat);
        GameObject houseObjects63;
        readonly Dictionary<int, Sprite> propTiles63 = new();
        readonly Dictionary<string, Sprite> housePictures63 = new();
        SpriteRenderer cafeFather63, cafeEleanor63, foldedLeaf63;
        Vector2 fatherAt63;
        float fatherPhase63;
        bool approachingDad63;

        void ClearCafeHouse63()
        {
            if (houseObjects63) { houseObjects63.SetActive(false); Destroy(houseObjects63); }
            houseObjects63 = null;
            cafeFather63 = cafeEleanor63 = foldedLeaf63 = null;
            approachingDad63 = false;
        }

        Sprite PropTile63(int index)
        {
            if (propTiles63.TryGetValue(index, out var result)) return result;
            var tex = CafeTexture63("SearchProps63.png");
            if (!tex) return null;
            int w = tex.width/3, h = tex.height/2;
            result = Sprite.Create(tex, new Rect(index % 3*w, (1-index/3)*h, w, h),
                new Vector2(.5f,.12f), Ppu, 0, SpriteMeshType.FullRect);
            propTiles63.Add(index, result);
            roomPropSprites.Add(result);
            return result;
        }

        SpriteRenderer PlaceHouse63(string label, Sprite sprite, Vector2 feet, float height, float width=0)
        {
            if (!sprite) return null;
            if (width<=0) width=height*sprite.bounds.size.x/sprite.bounds.size.y;
            var item=Prop(label,sprite,feet,width,height);
            item.transform.SetParent(houseObjects63.transform,true);
            return item;
        }

        SpriteRenderer Furnish63(string art, Vector2 feet,float width,float height)
        {
            var item=PlaceHouse63(art,RoomLayout59.Image(art),feet,height,width);
            if (!item) return null;
            BindRoomLayer(item);
            item.transform.position-=Vector3.Scale(new Vector3(item.sprite.bounds.center.x,item.sprite.bounds.min.y,0),item.transform.localScale);
            if (art=="Chair" || art=="TeaTable")
            {
                float contact=width*(art=="Chair"?.55f:.72f);
                RoomLayout59.Solid(item,new Rect(feet.x-contact/2,feet.y-height*.19f,contact,height*.16f),Ppu,0);
            }
            return item;
        }

        SpriteRenderer Token63(int index, string label,Vector2 feet,float size)
            {
            var item=PlaceHouse63(label,PropTile63(index),feet,size);
            if(item)BindRoomLayer(item);
            return item;
        }
        Target At63(Vector2 pos,string label,Action act,Reach kind=Reach.Spot)
            // These figures have a fixed standing mark of their own and can be addressed from either side.
            => new(pos.x,pos.y,label,act,kind==Reach.Character?Reach.Spot:kind);
        void CommitHouse63() { ConfigureStoryRoom(); SaveKeepsake(); }
        void TellHouse63(string who,string words,Action then=null)
            => Say(who,who=="Grandma"?Expression.Warm:Expression.Quiet,new[]{words},then);
        void HouseDad63(Vector2 feet)
        {
            cafeFather63 = FatherFigure("Dad checking the wet steps",feet,DadHeight);
            cafeFather63.transform.SetParent(houseObjects63.transform,true);
            FatherGait.Attach(cafeFather63).Footfall += PlayDadStep;
            fatherAt63=feet;
        }

        void GrandmaChair63(Room room,bool lap)
        {
            Vector2 feet=Seat63(room);
            var chair=Furnish63("Chair",feet+new Vector2(0,-2),79,88);
            if (!gardenArt) gardenArt=Resources.Load<GardenRoomArt>("KitchenChapter/GardenRoomArt");
            if (gardenArt)
            {
                cafeEleanor63=PlaceHouse63("Eleanor in the dry chair",gardenArt.GrandmaSeated,feet,102);
                if (cafeEleanor63)
                {
                    cafeEleanor63.transform.position-=Vector3.Scale(new Vector3(cafeEleanor63.sprite.bounds.center.x,cafeEleanor63.sprite.bounds.min.y,0),cafeEleanor63.transform.localScale);
                    if(chair) chair.sortingOrder=cafeEleanor63.sortingOrder-1;
                }
            }
            if (!lap) return;
            var coat=Token63(1, "Dad's small green coat",feet+new Vector2(House63.coatDry?-42:-4,House63.coatDry?-7:-32),45);
            var packet=Token63(2,"A separate biscuit for the boy",feet+new Vector2(9,-34),24);
            if(coat&&cafeEleanor63)coat.sortingOrder=cafeEleanor63.sortingOrder+1;
            if(packet&&cafeEleanor63)packet.sortingOrder=cafeEleanor63.sortingOrder+2;
        }

        void ConfigureCafeHouse63()
        {
            houseObjects63=new GameObject("The family café — "+House63.stage);
            houseObjects63.transform.SetParent(transform,false);
            var list=new List<Target>();
            if(currentRoom==Room.DeepRoom)
            {
                Furnish63("Aspidistra",new Vector2(280,404),45,74);
                Furnish63("Aspidistra",new Vector2(335,413),64,99);
            }
            AddFoldRoutes63(list);
            if (House63.stage<=CafeStage63.Search) DrawCafeContinuity63();
            else if(currentRoom==Room.Study && !House63.plateReturned) AddCafeDadPlate63();
            if (House63.stage<=CafeStage63.Search) SetSearchRoom63(list);
            else SetReunionRoom63(list);
            targets=list.ToArray();
        }

        string CafeHouseGoal63()
        {
            var c=House63;
            switch (c.stage)
            {
                case CafeStage63.FoldReturn:
                    if(currentRoom==Room.Dining)return "Check the café table. Grandma said she would come back.";
                    if(!c.provedFold)return "Back to the dining table. The parlor door has a chalk star.";
                    return "Listen at the starred door. Close it fully to change the room, or go via the light well.";
                case CafeStage63.Search:
                    if(c.grandmaFound)return c.momKnows?"Come back to Grandma and choose where to sit.":"Sit with Grandma, or tell Mom where she is.";
                    return c.momAsked?"Mom saw the cosy by the dining window. Both sheltered chairs look out on the road.":"Where did Grandma put the tea cosy? Look around, ask Mom, or check the two sheltered chairs.";
                case CafeStage63.Reopen:
                    if(c.escortStep<2 && ShopRoom63!=WaitingRoom63)return "Meet Grandma at the next stop on the way to the "+SeatName63(c.familySeat)+".";
                    if(!c.trayTaken63||!c.signTaken63)return "Fetch your biscuit tray and folded sign from the dining table.";
                    if(!c.traySet63||!c.signSet63)return "Set your café things beside Grandma on the "+SeatName63(c.familySeat)+".";
                    if(!c.shopOpen)return "Join Grandma at the tea table and open the café.";
                    return "Spend a little longer at the café. You decide when to close.";
                default:return "Walk with Grandma, one stretch at a time, to the pear tree.";
            }
        }

        void UpdateCafeHouse63(float dt)
        {
            if(!HouseActive63 || House63.stage!=CafeStage63.Search || !approachingDad63 || !cafeFather63) return;
            if(House63.dadMet || House63.dadCoordinated || !CanExplore) return;
            fatherPhase63+=dt;
            Vector2 next=new(Mathf.Lerp(516,420,Mathf.PingPong(fatherPhase63*.32f,1)),512);
            if(Vector2.Distance(grace.Feet,next)<116) { FatherEncounter63(); return; }
            fatherAt63=next;
            cafeFather63.transform.position=World(next);
            cafeFather63.sortingOrder=ActorView.Depth(cafeFather63.transform.position.y);
        }
    }
}
