using System.Collections.Generic;
using UnityEngine;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        void SetSearchRoom63(List<Target> list)
        {
            var c=House63;
            bool search=c.stage==CafeStage63.Search;
            if(currentRoom==Room.Study)
            {
                list.Add(At63(new Vector2(534,426),"Check Dad's blue-rimmed plate",()=>TellHouse63("Grace","Mine has the crooked thumbprint. He hasn't eaten it yet.")));
                return;
            }
            if(currentRoom==Room.Dining)
            {
                if(!c.momKnows)CafePerson63("Mom",MotherDining63,110);
                if(search)
                {
                    Token63(0,"Blue cosy left on the windowsill",new Vector2(754,222),49);
                    list.Add(At63(Window63,"Look along the rain-streaked window",WindowClue63));
                }
                if(!c.momKnows)list.Add(At63(MotherDining63,"Talk to Mom",()=>{if(search)AskMother63();else BeginSearch63();},Reach.Character));
                list.Add(At63(DiningTable63+new Vector2(0,37),"Check the café table",DiningCheck63));
            }
            if(!search)return;
            if(currentRoom==Room.Kitchen)
            {
                list.Add(At63(Cupboard63,"Look in the tea cupboard",()=>{
                    c.cupboardSeen=true; CommitHouse63();
                    TellHouse63("Grace","There's the empty hook with the blue wool caught on it. She did come for the tea cosy.");
                }));
            }
            if(currentRoom==Room.Foyer)
            {
                var hook=new Vector2(163,363);
                list.Add(At63(hook,"Check the little coat hook",()=>{
                    c.coatSeen=true; CommitHouse63();
                    TellHouse63("Grace",c.sawBoots?"The little green coat from Dad's muddy-boots photograph. The nail where it hung is empty.":"Two raincoats and a small bare hook, just under them. The green coat is gone.");
                }));
                if(!c.dadCoordinated && !c.grandmaFound)
                {
                    fatherAt63=new Vector2(516,512);
                    HouseDad63(fatherAt63);
                    approachingDad63=true; fatherPhase63=0;
                    list.Add(At63(new Vector2(478,528),"Call to Dad at the steps",FatherEncounter63,Reach.Character));
                }
            }
            if(currentRoom==Room.Parlor && !c.dadCoordinated && !c.grandmaFound)
            {
                list.Add(At63(new Vector2(308,514),"Wait behind the sofa",()=>{
                    c.heldBack=true; SaveKeepsake();PlayDadStep(true);
                    TellHouse63("Grace","His shoes cross the boards, stop at the porch latch, then cross back. I can speak now, or go round him.");
                }));
                list.Add(At63(new Vector2(616,720),"Answer Dad through the door",FatherEncounter63));
            }
            if(currentRoom==WaitingRoom63)
            {
                GrandmaChair63(currentRoom,true);
                var seat=Seat63(currentRoom);
                list.Add(At63(seat+new Vector2(0,19),"Sit beside Grandma",FindGrandma63,Reach.Character));
                if(c.grandmaFound)
                {
                    HouseDad63(seat+new Vector2(123,32));
                    if(c.momKnows)CafePerson63("Mom",seat+new Vector2(-92,42),106);
                    list.Add(At63(seat+new Vector2(-62,12),"Look at the little coat and paper parcel",()=>{
                        TellHouse63("Grandma","That biscuit's for the walk back. It won't matter if the bag gets wet. The other one was for your dad at his desk.");
                    }));
                }
            }
            if(currentRoom==Shelter63(c.chairChoice==2?1:2))
            {
                var seat=Seat63(currentRoom);
                Furnish63("Chair",seat,79,88);
                list.Add(At63(seat,"Check the other sheltered chair",()=>TellHouse63("Grace","Dry boards. Nobody sitting here. The other chair looks out on the same corner.")));
                if(c.dadCoordinated && !c.grandmaFound)HouseDad63(seat+new Vector2(92,16));
            }
        }

        void DiningCheck63()
        {
            var c=House63;
            Offer("The table is just as we left it.",new[]{"Straighten Dad's chair","Test the teacup","Look for Grandma"},i=>{
                if(i==0){c.seatSet=true;SaveKeepsake();TellHouse63("Grace","There's room for his knees now. He always sits a little sideways.");}
                else if(i==1){c.checkedTea=true;SaveKeepsake();TellHouse63("Grace","Cold all the way through. She said she'd be back before the tea cooled.");}
                else if(c.stage==CafeStage63.FoldReturn)BeginSearch63();
                else AskMother63();
            });
        }

        void BeginSearch63()
        {
            var c=House63;c.stage=CafeStage63.Search;c.dadHeard=true;CommitHouse63();
            PlayDadStep(true);PlayChaseMusic();
            TellHouse63("Grace","Grandma was going for the cosy. She promised to come right back.",()=>
                TellHouse63("Dad","Those steps are wet—",()=>
                TellHouse63("Grace","His shoes again. He hasn't stopped long enough to listen.")));
        }

        void WindowClue63()
        {
            var c=House63;c.windowSeen=true;CommitHouse63();
            TellHouse63("Grace","She set the cosy here. Outside, I can see the road from two chairs: the porch under the eaves, and the glasshouse by the inner hall.");
        }

        void AskMother63()
        {
            var c=House63;
            if(c.grandmaFound)
            {
                c.momKnows=c.momAsked=true;CoordinateDad63();CommitHouse63();
                TellHouse63("Grace","She's on the "+SeatName63(c.chairChoice)+". She's keeping a coat dry for Dad.",()=>
                    TellHouse63("Mom","I'll bring the hot tea. You can go back and ask her where she'd like it."));return;
            }
            c.momAsked=true;CoordinateDad63();CommitHouse63();
            string words=c.coatSeen?"The green coat was his. He used to come home with both pockets full of worms. The cosy was on the dining windowsill.":
                "I saw the blue cosy on the dining windowsill. Then she turned to look out at the road.";
            TellHouse63("Mom",words,()=>TellHouse63("Dad","I'll check the "+SeatName63(c.chairChoice==2?1:2)+". You can take your time on the other side."));
        }

        void CoordinateDad63()
        {
            var c=House63;if(c.dadCoordinated)return;
            c.dadCoordinated=true;PlayRelaxMusic();
        }

        void FatherEncounter63()
        {
            var c=House63;
            if(c.dadCoordinated){TellHouse63("Dad","I'll stay here. Call me when you need another pair of hands.");return;}
            c.dadMet=true;approachingDad63=false;SaveKeepsake();
            TellHouse63("Dad","Grace. Did she go outside? Were the steps wet? Did she have her coat?",()=>{
                var options=new List<string>{"Dad. One thing at a time.","You're shouting."};
                if(c.coatSeen || c.windowSeen || c.cupboardSeen)options.Add(c.coatSeen?"Her little green coat is gone.":c.windowSeen?"The cosy's on the sill.":"The cupboard hook is empty.");
                options.Add("Let me find Mom first.");
                Offer("His shoes stop several boards away.",options.ToArray(),i=>{
                    if(i==options.Count-1)
                    {
                        c.heldBack=true;CommitHouse63();
                        TellHouse63("Dad","Okay. I'll wait by the steps. Mum might have seen her inside.");return;
                    }
                    if(i==1)c.toldFear=true;
                    CoordinateDad63();CommitHouse63();
                    TellHouse63("Dad",i==1?"I was. I'm sorry, love. I'll stand back.":i==0?"One thing. Right. I'll take the wet steps. You take the dry way.":"I hear you. I'll check the other chair. You can tell me the rest when you're ready.");
                });
            });
        }

        void FindGrandma63()
        {
            var c=House63;
            if(!c.grandmaFound)
            {
                c.grandmaFound=c.doorFrozen=true;CommitHouse63();
                TellHouse63("Grandma","You can see the corner from here. He'll come round it soaking wet.",RespondGrandma63);
            }
            else RespondGrandma63();
        }

        void RespondGrandma63()
        {
            var c=House63;
            var opts=new List<string>{"Dad's home.","Are you worried he'll get wet?","Sit a while beside her","Tell Mom where you found her"};
            if(c.namedHome || c.understoodRain || c.satBeside || c.momKnows)opts.Add("Ask where we should put the tea table");
            Offer("A little green coat across her knees.",opts.ToArray(),i=>{
                if(i==0)
                {
                    c.namedHome=true;CommitHouse63();
                    TellHouse63("Grandma","I know that walk. He drags the left heel when his boots fill up.",RespondGrandma63);return;
                }
                if(i==1)
                {
                    c.understoodRain=c.coatDry=true;CommitHouse63();
                    TellHouse63("Grandma","Here, help me get his sleeve out of that little drip. There. That's something we can do.",RespondGrandma63);return;
                }
                if(i==2)
                {
                    c.satBeside=true;CommitHouse63();
                    TellHouse63("Grandma","All that flour on your cuff. Hold still for a second. How many buttons did your shop make?",()=>
                        TellHouse63("Grace",c.buttons+" buttons. I kept the first one at the bottom.",RespondGrandma63));return;
                }
                if(i==3){SaveKeepsake();TellHouse63("Grace","I'll tell Mom which chair you're in. I'll come back here.");return;}
                TalkAtChair63();
            });
        }

        void TalkAtChair63()
        {
            var c=House63;
            void Apology()
            {
                CoordinateDad63();c.momKnows=true;CommitHouse63();
                TellHouse63("Dad","I shouted. I'm sorry, Mum. Would you like me to bring a chair?",()=>
                    TellHouse63("Mom","You finish talking. I'll see to the hot tea.",()=>Offer("Grandma looks along the dry boards.",new[]{
                        "Bring the table to this chair","Walk together to the other sheltered chair"},i=>{
                        c.familySeat=i==0?c.chairChoice:(c.chairChoice==2?1:2);
                        c.agreedSeat=true;c.escortStep=i==0?2:0;c.stage=CafeStage63.Reopen;CommitHouse63();
                        TellHouse63("Grandma",i==0?"I can see the corner from here. Bring the shop to me, will you?":
                            "Let's try the other chair. Show me where the dry boards end and we'll do a little stretch at a time.");
                    })));
            }
            if(c.dadCoordinated){TellHouse63("Dad","Mum, come ins— Sorry. You were speaking.",Apology);return;}
            TellHouse63("Dad","Mum! Come in before you slip. Grace, get her—",()=>
                Offer("His hand is already on the latch.",new[]{"You're scaring me.","One thing at a time.","Step back and call Mom."},i=>{
                    c.toldFear|=i==0;SaveKeepsake();
                    TellHouse63(i==2?"Mom":"Grace",i==2?"Take your hand off there for a moment. Let her finish.":"She picked a dry place herself.",Apology);
                }));
        }
    }
}
