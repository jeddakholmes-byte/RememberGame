using System;
using System.Collections.Generic;
using UnityEngine;
using Expression=RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        void GardenOrders63(List<Target> list)
        {
            var c=Order63;
            if(c.stage<CafeStage63.CafeGrandpa || c.stage>CafeStage63.CafePack) return;
            bool open=c.stage<CafeStage63.CafePack;
            bool trayHere=(c.packedGroups&1)==0, linenHere=(c.packedGroups&2)==0, chairsHere=(c.packedGroups&4)==0;
            DrawTablePiece63("TeaTable",GardenService63+new Vector2(0,54),152,105);
            if(linenHere) CafeProp63(9,GardenService63+new Vector2(-34,-3),89,31);
            AddCafeDisplay63(GardenService63,linenHere,trayHere);
            OrderGrandma63(new Vector2(651,651));
            if(chairsHere) CafeChair63(new Vector2(873,587));
            if(c.tillPosition>0) CafeProp63(10,GardenService63+new Vector2(c.tillPosition==1?-52:55,-22),32,19);
            if(c.stage==CafeStage63.CafeGrandpa || c.packingMethod=="seat")
            {
                if(c.packingMethod=="seat") CafeSeatedGrandpa63();
                else CafePerson63("Grandpa",new Vector2(841,668),101);
            }
            if(c.stage>=CafeStage63.CafeMom)
                CafePerson63("Mom",new Vector2(c.momJob=="cups"?734:c.momJob=="napkins"?646:817,c.momJob=="cups"?610:686),101);
            if(c.stage==CafeStage63.CafeGrandpa)
            {
                DrawTablePiece63("TeaTable",new Vector2(565,631),125,91);
                CafeProp63(5,new Vector2(538,567),27,36);
                if((c.tinTried&1)!=0 && !c.bakerPaid)
                    CafeProp63(1,new Vector2(538,552),21,15);
                CafeProp63(6,new Vector2(570,569),34,26);
                CafeProp63(11,new Vector2(595,566),23,12);
                if(!string.IsNullOrEmpty(c.packingMethod) && !(c.bakerPaid && c.packingMethod=="seat"))
                {
                    Vector2 packet=c.bakerPaid?(c.packingMethod=="seat"?new Vector2(868,552):new Vector2(850,629)):new Vector2(599,574);
                    CafeProp63(c.packingMethod=="tin"?6:7,packet,29,18);
                }
                list.Add(c.packingMethod=="seat"?Spot(862,607,"Take Grandpa’s order",GrandpaOrder63):
                    Spot(841,661,"Take Grandpa’s order",GrandpaOrder63));
                list.Add(Spot(518,593,"Try the paper bag",TryPaper63));
                list.Add(Spot(562,611,"Open the biscuit tin",TinOrder63));
                list.Add(Spot(609,594,"Work at the wrapping paper",PaperOrder63));
                if(c.bakerPaid)list.Add(Spot(651,646,"Place the button till",PlaceTill63));
            }
            if(c.stage==CafeStage63.CafeMom)
            {
                list.Add(Spot(c.momJob=="cups"?734:c.momJob=="napkins"?646:817,c.momJob=="cups"?619:690,"Welcome Mom to the café",MomOrder63));
                if(c.momServed)list.Add(Spot(709,590,"Set the cup by the pot",RushOrder63));
            }
            if(open) return;
            if(trayHere)list.Add(Spot(728,584,"Pack the biscuits",()=>PackOrder63(1)));
            if(linenHere)list.Add(Spot(593,583,"Pack the sign and cloth",()=>PackOrder63(2)));
            if(chairsHere)list.Add(Spot(872,603,"Choose where the chairs go",ChooseChair63));
            else list.Add(Spot(869,600,"Change the sheltered seats",ChooseChair63));
        }

        void GrandpaOrder63()
        {
            var c=Order63;
            if(!c.orderHeard)
            {
                c.orderHeard=true;SaveKeepsake();
                Say("Grandpa",new[]{"Two buttons for a biscuit? I’ll take one away. I want half with my tea this afternoon. Can you keep it whole till then?"});
                return;
            }
            if(c.bakerPaid){Say("Grandpa",new[]{"Those two blue buttons are off my old coat. Don’t let the till roll away."});return;}
            if(!string.IsNullOrEmpty(c.packingMethod))
            {
                Offer("Grandpa holds out two buttons.",new[]{"Hand him his order","Try another way"},i=>{
                    if(i!=0){c.packingMethod="";RefreshOrder63();return;}
                    if(!c.bakerPaid){c.bakerPaid=true;c.buttons+=2;RefreshOrder63();}
                    Say("Grandpa",new[]{c.packingMethod=="tin"?"Look at that. Not a single corner knocked off.":
                        c.packingMethod=="seat"?"Half here, half in my pocket. I might sit for a minute longer.":"One parcel for now and one for tea. Lovely."},()=>
                        Say("Grandma",new[]{"Where does the till go, boss?"}));
                });return;
            }
            Offer("He turns the buttons over in his hand.",new[]{"Invite him to eat half here","Ask what needs to travel","Let him look at the menu"},i=>{
                if(i==0){c.seatOffered=true;ChoosePackage63("seat");}
                else Say("Grandpa",new[]{i==1?"A little bit for now, a little bit for later. I don’t mind how it gets there.":"Mind you, I’d buy one of those stars just for the smell."});
            });
        }

        void TryPaper63()
        {
            var c=Order63;
            if(!c.orderHeard){Say("Grace",new[]{"The little bags are open and ready. I’ll see who’s first."});return;}
            if(c.bakerPaid){Say("Grace",new[]{"That order’s paid for. I’ll leave the rest of the bags here."});return;}
            Offer("Hold the paper bag open.",new[]{"Try the whole biscuit","Slip a small half inside","Put the bag back"},i=>{
                if(i==2)return;
                if(i==0){c.tinTried|=1;RefreshOrder63();Say("Grace",new[]{"Oh! The edge sticks out above the fold. It won’t close."});}
                else Say("Grandma",new[]{"That fits. At the wrapping paper you can make a second packet for later."});
            });
        }

        void TinOrder63()
        {
            var c=Order63;c.openTin=true;SaveKeepsake();
            if(!c.orderHeard || c.bakerPaid){Say("Grace",new[]{"The lid still clicks. A whole biscuit would fit flat in here."});return;}
            Offer("The old tin fits a whole biscuit.",new[]{"Lay the biscuit in the tin","Leave the tin open"},i=>{if(i==0)ChoosePackage63("tin");});
        }

        void PaperOrder63()
        {
            var c=Order63;
            if(!c.orderHeard || c.bakerPaid){Say("Grace",new[]{"Grandma’s crease stands up neatly by itself."});return;}
            if(!c.scissorsNamed)
            {
                Say("Grandma",new[]{"Pass the little… the ones that go like this."},()=>
                Offer("She opens and closes two fingers.",new[]{"Wait for her to describe them","Ask which job they do","Offer the scissors","Offer the spoon"},i=>{
                    if(i==3){Say("Grandma",new[]{"For tea, that one. I need to cut across here. You can put the spoon back."});return;}
                    c.scissorsNamed=true;SaveKeepsake();
                    Say("Grandma",new[]{i==0?"Two little blades and the black loops. Scissors. That’s them.":
                        i==1?"They cut the string. The scissors, with the loose screw.":"Yes, the scissors. Now watch how I tuck the end under."},PaperOrder63);
                }));return;
            }
            Offer("A clean fold down the middle.",new[]{"Split and wrap two halves","Change our wrapping jobs","Leave the paper here"},i=>{
                if(i==0)ChoosePackage63("paper");
                if(i==1)Offer("Who does the fold?",new[]{"Grandma folds","Fold together","Grace folds"},j=>{
                    c.helperRole=new[]{"Grandma folds","Fold together","Grace folds"}[j];RefreshOrder63();
                    Say("Grandma",new[]{j==2?"I’ll hold the string across for you.":"Hold that corner there, and I’ll bring this one over."});
                });
            });
        }

        void ChoosePackage63(string method)
        {
            var c=Order63;if(c.bakerPaid) return;
            c.packingMethod=method;RefreshOrder63();
            if(c.repeatedOrder)return;
            c.repeatedOrder=true;SaveKeepsake();
            Say("Grandma",new[]{"Now, was your grandpa sitting in or taking it away?"},()=>
            Offer("She has the last fold in her hand.",new[]{"Tell her the plan","Point to what we set out","Ask Grandpa together"},i=>{
                c.askedAgain=i==2;SaveKeepsake();
                string line=method=="seat"?"His chair’s ready. One half to eat here.":method=="tin"?"The tin goes home with him.":"Two little parcels to take away.";
                Say(i==2?"Grandpa":i==1?"Grandma":"Grace",new[]{line});
            }));
        }

        void PlaceTill63()
        {
            Offer("Where should the button dish sit?",new[]{"Beside the sign","By the teapot"},i=>{
                Order63.tillPosition=i+1;SetOrderStage63(CafeStage63.CafeMom);
                Say("Mom",new[]{"I’ve got one button. What does that buy me?"},()=>
                Say("Grandma",new[]{"A seat’s free. All the best seats are."}));
            });
        }
        void MomOrder63()
        {
            var c=Order63;
            if(c.momServed){RushOrder63();return;}
            Offer("Mom has the clean cloths under one arm.",new[]{"Serve her a star biscuit","Ask her to carry the cups","Ask her to lay the napkins"},i=>{
                c.momJob=new[]{"seat","cups","napkins"}[i];c.momHelped=i!=0;
                if(!c.momServed){c.momServed=true;c.buttons++;}
                RefreshOrder63();
                Say("Mom",new[]{i==0?"Oh, my favourite. I’ll keep my tea over here, away from your elbows.":
                    i==1?"I’ll set the cups down by the pot. My sleeve can get wet; your biscuits can’t.":"I’ll fold a napkin for each place. Yours gets the blue corner."},
                    ()=>Say("Grandma",new[]{"Here comes a drop. And who was waiting for the pot?"}));
            });
        }
        void RushOrder63()
        {
            var c=Order63;
            Offer("Rain taps the table. The pot is ready.",new[]{"Tell Mom who is waiting","Put the cup in Grandma’s sight","Invite Grandpa to pour his own"},i=>{
                c.rainManaged=true;SetOrderStage63(CafeStage63.CafePack);
                Say(i==0?"Mom":i==1?"Grandma":"Grandpa",new[]{i==0?"I’ll bring the pot across. You two rescue the sign.":
                    i==1?"There’s the cup. I can see where I’m going now.":"Certainly. I’m less likely to spill if it’s my own trousers."},()=>
                    Say("Grandma",new[]{"Let’s move the shop to the dining room. It’s a proper shop if it can survive the rain."}));
            });
        }

        void PackOrder63(int group)
        {
            var c=Order63;
            Offer(group==1?"What shall we do with the biscuit tray?":"How shall we carry the sign and cloth?",
                new[]{"Carry this bundle","Ask Mom to carry it"},i=>{
                    if(i==1)c.helpedGroups|=group;
                    c.packedGroups|=group;
                    PackProgress63();
                    Say(group==1?"Grandma":i==1?"Mom":"Grace",new[]{group==1?"Slowly, love. It’s slick under that tree.":
                        i==1?"I’ll keep the sign wrapped up until we’re inside.":"I can roll the sign up in the cloth. Look, the corners stay dry."});
                });
        }

        void ChooseChair63()
        {
            if(Order63.chairLocked)return;
            Offer("Keep a pair of chairs somewhere dry.",new[]{"Under the porch eaves","Inside the glasshouse entrance","Leave them here for now"},i=>{
                if(i==2)return;
                var c=Order63;c.chairChoice=i+1;c.packedGroups|=4;
                PackProgress63();
                Say("Grandma",new[]{i==0?"Under the eaves. I can see the bend in the path from there.":"Just inside the glasshouse. A lovely dry spot to watch the path."});
            });
        }
        void PackProgress63()
        {
            if(Order63.stage==CafeStage63.CafePack && Order63.packedGroups==7)
                SetOrderStage63(CafeStage63.CafeCarry);
            else RefreshOrder63();
        }
        void ChairInShelter63(List<Target> list)
        {
            var c=Order63;
            if(c.chairChoice<1)return;
            Room place = c.chairChoice==1?Room.Porch:Room.DeepRoom;
            if(currentRoom!=place)return;
            Vector2 feet=c.chairChoice==1?new Vector2(717,500):new Vector2(721,570);
            CafeChair63(feet);
            list.Add(Spot((int)feet.x,(int)feet.y+22,c.chairLocked?"The chairs under cover":"Check the sheltered chairs",()=>{
                if(c.chairLocked)Say("Grace",new[]{"That’s the place we picked before we split up."});
                else ChooseChair63();
            }));
        }
        void DiningOrders63(List<Target> list)
        {
            var c=Order63;
            if(c.stage<CafeStage63.CafeCarry)return;
            if(c.stage==CafeStage63.CafeCarry)
                list.Add(Spot(553,542,"Spread the garden cloth",()=>{
                    SetOrderStage63(CafeStage63.CafeSeparate);
                    Say("Grandma",new[]{"There, that looks like our café again. Dad’s plate can go by the end of the table."});
                }));
            if(c.stage>=CafeStage63.CafeSeparate)
            {
                DrawCafeContinuity63();
                CafePerson63("Mom",new Vector2(660,579),100);
                if(c.stage==CafeStage63.CafeSeparate)
                {
                    OrderGrandma63(new Vector2(616,558));
                    list.Add(Spot(513,548,"Take Dad’s blue-rimmed plate",SeparateOrder63));
                    list.Add(Spot(710,598,"Change the sheltered seats",ChooseChair63));
                }
            }
        }
        void SeparateOrder63()
        {
            var c=Order63;
            Say("Grandma",new[]{"I’m going for the old tea cosy. Back here, then. Leave our sign up."},()=>
            Say("Grace",new[]{"I’ll take the crooked star to Dad. We’ll meet back here for tea."},()=>{
                var start=grandma.Feet;var end=start+new Vector2(70,-15);
                grandma.View.Look(World(end-start));
                PauseBeat(1.15f,()=>{
                    c.pickedDadPlate=c.chairLocked=true; SetOrderStage63(CafeStage63.CafeDelivery);
                    Say("Mom",new[]{"I’ll stay and finish the table. Your dad’s desk is past the sitting room, off the clock hall."});
                },t=>MoveGrandma(Vector2.Lerp(start,end,t)));
            }));
        }
        void DeskOrders63(List<Target> list)
        {
            var c=Order63;
            dadInRoom.enabled=true;dadInRoom.transform.position=World(new Vector2(575,433));
            dadInRoom.sortingOrder=ActorView.Depth(dadInRoom.transform.position.y);
            list.Add(Spot(570,456,"Set Dad’s biscuit on the desk",()=>{
                Say("Dad",new[]{"Just a minute, love. Let me move these papers. Oh. She’s left the point bent."},()=>
                    Required("He finds a place for the blue-rimmed plate.",new[]{"Invite him to the dining room"},_=>{
                        c.biscuitDelivered=true;storyDemo.cakeDelivered=true;c.stage=CafeStage63.FoldReturn;
                        RefreshOrder63();Say("Dad",new[]{"I’ll clear this up. Save me a seat?"},()=>
                            Say("Grace",new[]{"We’ll be in the dining room, Dad. Look for our sign."}));
                    }));
            }));
            list.Add(Spot(478,426,"Read Dad’s drawing",()=>Say("Dad",new[]{"She asked for one step on each card. Took me three tries to draw a spoon that didn’t look like a shovel."},()=>
                Offer("Write a caption under the first try.",new[]{"Wooden spoon","Very small shovel"},i=>{
                    storyDemo.spoonCaption=i==0?"Wooden spoon":"Very small shovel";SaveKeepsake();
                    Say("Dad",new[]{i==0?"Thank you. Now nobody can mistake it.":"Very small shovel. I’ll remember that next time I dig the sugar."});
                }))));
            list.Add(Spot(757,470,"Look at Dad’s muddy boots photo",()=>{c.sawBootPrint=true;SaveKeepsake();Say("Dad",new[]{"See the little coat? That’s me. I left one boot stuck in the mud, so Mum carried me home."});}));
            list.Add(Spot(355,515,"Ask about the pear-tree print",()=>{c.heardBenchLocation=true;SaveKeepsake();Say("Dad",new[]{"The pear-tree bench? On the arm of the sitting-room sofa. Leave it there for me, will you?"});}));
        }
    }
}
