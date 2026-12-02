using UnityEngine;
using System.Collections.Generic;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Vector2 GardenRest63=new(940,628);
        Vector2 ShopTable63 => Seat63(ShopRoom63)+new Vector2(105,45);
        Vector2 ShopTop63 => ShopTable63+new Vector2(0,-71);

        void SetReunionRoom63(List<Target> list)
        {
            var c=House63;
            bool packing=c.stage==CafeStage63.Reopen;
            bool changingChair=packing && c.escortStep<2;
            if(currentRoom==Room.Dining)
            {
                if(!c.signTaken63)CafeProp63(9,DiningTable63+new Vector2(-35,6),90,33);
                AddCafeDisplay63(DiningTable63,!c.signTaken63,!c.trayTaken63);
                if(!c.signTaken63 || !c.trayTaken63)
                    list.Add(At63(DiningTable63+new Vector2(0,37),"Collect your café things",CollectThings63));
            }
            if(changingChair)
            {
                Room stop=c.escortStep==0?WaitingRoom63:Room.Garden;
                if(currentRoom==stop)
                {
                    Vector2 at=c.escortStep==0?Seat63(stop):GardenRest63;
                    if(c.escortStep==0)GrandmaChair63(stop,false);else StandingEleanor63(at);
                    list.Add(At63(at+new Vector2(0,24),"Walk the next stretch together",MoveChair63,Reach.Character));
                }
            }
            bool atShop=currentRoom==ShopRoom63;
            if(atShop)
            {
                var place=ShopTable63;
                Furnish63("TeaTable",place,182,101);
                if(!changingChair && (packing || c.escortStep==0))GrandmaChair63(currentRoom,false);
                if(c.signSet63)CafeProp63(9,ShopTop63+new Vector2(-14,11),101,33);
                AddCafeDisplay63(ShopTop63,c.signSet63,c.traySet63);
                var pot=Token63(c.teaCovered?5:4,c.teaCovered?"Grandma's teapot with its blue cosy":"Mom's hot teapot",ShopTop63+new Vector2(37,-12),43);
                if(pot)pot.sortingOrder=ActorView.Depth(World(place).y)+3;
                if(!c.teaCovered)
                {
                    var cosy=Token63(0,"The cosy waiting for Eleanor's hand",ShopTop63+new Vector2(9,-15),31);
                    if(cosy)cosy.sortingOrder=ActorView.Depth(World(place).y)+4;
                }
                if(c.plateReturned)
                {
                    var plateAt=ShopTop63+new Vector2(56,4);
                    CafeProp63(4,plateAt,46,20);
                    if(!c.shopOpen)CafeProp63(2,plateAt-new Vector2(0,6),22,16);
                }
                Vector2 dadFeet=place+new Vector2(104,-9);
                if(c.shopOpen)
                {
                    var tex=CafeTexture63("DadSeated63.png");
                    if(tex)PlaceHouse63("Dad seated, eating Grace's biscuit",OrderSprite63("Dad seated at the cafe",tex,new Rect(0,0,tex.width,tex.height)),dadFeet,101);
                }
                else if(!changingChair)HouseDad63(dadFeet);
                CafePerson63("Mom",place+new Vector2(110,85),106);
                if(packing)
                {
                    if((c.trayTaken63&&!c.traySet63)||(c.signTaken63&&!c.signSet63))
                        list.Add(At63(place+new Vector2(0,33),"Set the café things down",SetThings63));
                    if(!changingChair)
                    {
                        list.Add(At63(Seat63(currentRoom)+new Vector2(0,23),c.shopOpen?"Last orders at our café":"Open the café with Grandma",ShopOrders63,Reach.Character));
                        list.Add(At63(dadFeet+new Vector2(0,21),"Talk to Dad by the tea table",DadPlate63,Reach.Character));
                    }
                }
                else
                {
                    list.Add(At63(place+new Vector2(0,33),"Go back to Mom and Dad",()=>{
                        TellHouse63("Mom","I can take the cups. Look, he even stacked the saucers by size.",()=>TellHouse63("Dad","Leave the sign up a little longer. The tea was lovely."));
                    }));
                    if(c.escortStep==0)
                        list.Add(At63(Seat63(currentRoom)+new Vector2(0,23),"Walk with Grandma to the garden gate",WalkToPears63,Reach.Character));
                }
            }
            if(!packing && c.escortStep==1 && currentRoom==Room.Garden)
            {
                StandingEleanor63(GardenRest63);
                list.Add(At63(GardenRest63+new Vector2(0,23),"Follow Grandma to the pear tree",WalkToPears63,Reach.Character));
            }
        }

        void CollectThings63()
        {
            var c=House63;var options=new List<string>();
            if(!c.trayTaken63)options.Add("Carry the biscuit tray");
            if(!c.signTaken63)options.Add("Fold the cloth around our sign");
            Offer("At the dining table",options.ToArray(),i=>{
                if(options[i].StartsWith("Carry"))c.trayTaken63=true;else c.signTaken63=true;
                Play("RM_StoryTap",.24f);CommitHouse63();
                Notice(null,c.trayTaken63&&c.signTaken63?"The biscuits and café sign are ready to carry.":"The other part of the shop can come too.",2.1f);
            });
        }

        void SetThings63()
        {
            var c=House63;var options=new List<string>();
            if(c.trayTaken63&&!c.traySet63)options.Add("Put out our biscuit tray");
            if(c.signTaken63&&!c.signSet63)options.Add("Spread the cloth and hang our sign");
            Offer("At the sheltered tea table",options.ToArray(),i=>{
                if(options[i].StartsWith("Put"))c.traySet63=true;else c.signSet63=true;
                Play("RM_StoryTap",.24f);CommitHouse63();
                Notice(null,"Ready for business.",1.7f);
            });
        }

        void DadPlate63()
        {
            var c=House63;
            if(c.plateReturned){TellHouse63("Dad",c.shopOpen?"I saved the funny edge for last. It's the crispiest bit.":"I saved it to have with you.");return;}
            TellHouse63("Grace","Dad, did you leave your plate in the study?",()=>
                TellHouse63("Dad","I brought it. The crooked one. Been holding it level all the way here.",()=>{
                    c.plateReturned=true;CommitHouse63();
                }));
        }

        void ShopOrders63()
        {
            var c=House63;
            if(!c.traySet63 || !c.signSet63)
            {
                TellHouse63("Grandma","Bring our sign and the tray from the dining table. I'll save you a place.");return;
            }
            if(!c.shopOpen)
            {
                Offer("Grandma has the blue cosy ready.",new[]{"Ask Grandma to cover the tea and open the café","Give Dad his turn to set out the plate"},i=>{
                    if(i==1){DadPlate63();return;}
                    c.plateReturned=c.teaCovered=c.shopOpen=true;CommitHouse63();Play("RM_StoryTap",.23f);
                    TellHouse63("Grandma","That's the spout through. Come a little closer; my arm won't pour all the way over there.",()=>
                        TellHouse63("Dad","I brought the plate back. Mine's the one with your thumbmark.",()=>TellHouse63("Grace","He pulls in his chair and sits. When he sets the blue plate down again, only the crumbs are left.")));
                });return;
            }
            Offer(c.signName,new[]{"Count the buttons","Stay for another cup","Turn the café sign to CLOSED"},i=>{
                if(i==0){c.buttonsCounted=true;SaveKeepsake();TellHouse63("Grace",c.buttons+" buttons. She nudges the biggest one back across the cloth: tomorrow's first customer.");return;}
                if(i==1){Play("RM_StoryTap",.17f);TellHouse63("Grandma","You can take your time over one cup. That's what chairs are for.");return;}
                c.stage=CafeStage63.PearWalk;c.escortStep=0;CommitHouse63();
                TellHouse63("Grandma","Hear that? The rain's stopped. Let's take the box and see how our pears are getting on.");
            });
        }

        void StandingEleanor63(Vector2 feet)
        {
            cafeEleanor63=PlaceHouse63("Eleanor waiting for Grace",grandmaIdle[0],feet,RoomLayout59.GrandmaHeight);
        }

        void ShortWalk63(Vector2 start,Vector2 direction,System.Action arrived)
        {
            Vector2 next=start+direction;
            if(cafeEleanor63)cafeEleanor63.enabled=false;
            StandingEleanor63(start);
            var walker=cafeEleanor63;
            Vector2 first=grace.Feet;
            // Keep both routes on the same patch of walkable boards before crossing the gate.
            Vector2 last=first+direction;
            bool step1=false,step2=false;
            PauseBeat(1.24f,arrived,t=>{
                var amount=Mathf.SmoothStep(0,1,t);
                Vector2 feet=Vector2.Lerp(start,next,amount);
                if(walker)
                {
                    walker.transform.position=World(feet);
                    walker.sortingOrder=ActorView.Depth(walker.transform.position.y);
                    if(grandmaWalk!=null && grandmaWalk.Length>=3)walker.sprite=grandmaWalk[Mathf.FloorToInt(t*5)%3];
                    walker.flipX=direction.x<0;
                }
                var move=Vector2.Lerp(first,last,amount);
                grace.Feet=move; motor.Place(World(move));
                motor.View.Pose(World(last)-World(first),false,false,amount*1.6f);
                if(!step1&&t>.22f){step1=true;PlayWoodStep();}
                if(!step2&&t>.66f){step2=true;PlayWoodStep();}
            },true);
        }

        void MoveChair63()
        {
            var c=House63;
            if(c.escortStep==0)
            {
                TellHouse63("Grandma","See the dry strip along the rail? Let's go as far as the garden gate.",()=>
                    ShortWalk63(Seat63(currentRoom),new Vector2(38,11),()=>{
                        c.escortStep=1;c.entryFrom=(int)currentRoom;
                        Enter(Room.Garden,GardenRest63+new Vector2(42,26));SaveKeepsake();
                    }));return;
            }
            TellHouse63("Grandma","From here it's a few boards to the "+SeatName63(c.familySeat)+". The roof goes right over that chair.",()=>
                ShortWalk63(GardenRest63,new Vector2(-40,7),()=>{
                    c.escortStep=2;c.entryFrom=(int)Room.Garden;
                    Enter(ShopRoom63,Seat63(ShopRoom63)+new Vector2(35,57));SaveKeepsake();
                }));
        }

        void WalkToPears63()
        {
            var c=House63;
            if(c.escortStep==0)
            {
                TellHouse63("Grandma","Just to the gate first. Mind the loose board at this end.",()=>
                    ShortWalk63(Seat63(currentRoom),new Vector2(36,13),()=>{
                        c.escortStep=1;c.entryFrom=(int)currentRoom;
                        Enter(Room.Garden,GardenRest63+new Vector2(42,26));SaveKeepsake();
                    }));return;
            }
            TellHouse63("Grandma","There. Past the birdbath. The bench will be dry on the side under the tree.",()=>
                ShortWalk63(GardenRest63,new Vector2(-42,-5),EnterCafeGarden63));
        }
    }
}
