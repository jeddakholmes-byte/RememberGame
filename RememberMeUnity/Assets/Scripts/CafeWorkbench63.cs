using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        RectTransform cafeBoard63;
        readonly List<Button> cafeTools63 = new List<Button>();
        int workFocus63, workFrame63;
        bool CafeWorkbenchOpen63 => cafeBoard63 && cafeBoard63.gameObject.activeSelf;

        void OpenCafeWorkbench63()
        {
            if(Order63.interruptionPending) { ResumeBaking63(); return; }
            if(string.IsNullOrEmpty(Order63.helperRole))
            {
                Say("Grandma",new[]{"Leave the folding to me, will you? That’s my good corner. You press the biscuits."},AssignBaking63);
                return;
            }
            if(!kitchenCanvas) CreateKitchenCanvas();
            CloseCafeWorkbench63();
            cafeBoard63=KitchenFrame(kitchenCanvas,"Café worktop",new Rect(123,118,906,602),true);
            motor.SetInput(Vector2.zero,false,false); motor.CanMove=false;
            workFocus63=0;workFrame63=Time.frameCount;
            PaintWorkbench63();
        }

        void CloseCafeWorkbench63()
        {
            if(!cafeBoard63) return;
            cafeBoard63.gameObject.SetActive(false);
            Destroy(cafeBoard63.gameObject);cafeBoard63=null;
            cafeTools63.Clear();
        }

        void AssignBaking63()
        {
            Offer("Whose hands do what?",new[]{"Slide Grandma the paper","Hold the corner for her","Ask her to steady the stamp"},i=>{
                Order63.helperRole=i==0?"Grandma folds":i==1?"Fold together":"Grandma steadies";
                SaveKeepsake();
                Say("Grandma",new[]{i==0?"Watch the crease. One good fold and it’ll stand up by itself.":
                    i==1?"Put your thumb here. Good. Now I can get that fold nice and tight.":
                    "That I can do. Hold the bottom of the stamp, love. The dough won’t tear when you lift it."},OpenCafeWorkbench63);
            });
        }

        void ResumeBaking63()
        {
            Say("Grandpa",new[]{"What time do you open? I’ve found my good buttons."},()=>
            Say("Grandma",new[]{"As soon as they smell like biscuits! Now. Where were we?"},()=>
            Required("The tray has one star on it.",new[]{"Place the next piece by her hand","Point to the one-step card","Tell her where we stopped"},i=>{
                Order63.interruptionPending=false;Order63.interruptionDone=true;SaveKeepsake();
                Say("Grandma",new[]{i==0?"There we are. A bit of flour underneath so it lifts cleanly.":
                    i==1?"Press, then lift. Hold the bottom as well, love. I’ll show you.":
                    "One on the tray. Plenty of room for the next. Give that stamp its little dusting."},OpenCafeWorkbench63);
            })));
        }

        void PaintWorkbench63()
        {
            if(!CafeWorkbenchOpen63) return;
            var c=Order63;
            for(int i=cafeBoard63.childCount-1;i>=0;i--)
            {
                var child=cafeBoard63.GetChild(i);
                if(child.name!="Worktop contents") continue;
                child.gameObject.SetActive(false); Destroy(child.gameObject);
            }
            var pane=KitchenRect(cafeBoard63,"Worktop contents",new Rect(0,0,906,602));
            cafeTools63.Clear();
            KitchenText(pane,"Shop name",new Rect(35,20,837,45),c.signName,31,FolioInk,TextAnchor.MiddleLeft,true);
            string hint=c.portions==3?"Three on the tray. The crooked star is Dad’s. Carry it to the oven.":
                c.portions==2?"Dad’s piece. Leave the bent point where he can see it.":
                c.doughStep==0?"Tear off a piece. You can make this one any size.":
                c.doughStep==1?"Press the floured stamp. How will you leave the star?":"Lift it onto the tray, or roll it smooth and try again.";
            KitchenText(pane,"Instruction",new Rect(36,68,834,48),hint,20,FolioInk,TextAnchor.MiddleLeft);
            BoardArt63(pane,3,new Rect(34,138,539,228));
            for(int i=0;i<c.portions;i++)
            {
                int size=i==2?112:(c.largePieces&(1<<i))!=0?94:64;
                BoardArt63(pane,(c.crookedPieces&(1<<i))!=0?2:1,new Rect(105+i*82-size*.15f,245-i*20-size*.2f,size,size));
            }
            if(c.portions<3)
            {
                int size=c.doughLarge?130:90;
                BoardArt63(pane,c.doughStep<2?0:c.doughCrooked?2:1,new Rect(650-size/2,195-size/3,size,c.doughStep==0?size:size*.83f));
            }
            bool grandmaFolds=c.helperRole!="Grandma steadies";
            BoardArt63(pane,grandmaFolds?7:11,new Rect(724,150,115,110));
            KitchenText(pane,"Division of labour",new Rect(581,276,290,66),grandmaFolds?
                (c.helperRole=="Fold together"?"Your thumb on the paper. Her fold.":"Grandma’s folded wrappers."):"Grandma holds the stamp steady.",
                18,FolioMuted);
            KitchenText(pane,"Tray count",new Rect(50,348,520,29),c.portions+" / 3 on the tray",19,FolioMuted);
            void Tool(string label,Action use)
            {
                int k=cafeTools63.Count;
                var button=KitchenButton(pane,label,new Rect(36+(k%2)*424,383+(k/2)*62,407,53),()=>{
                    if(workFrame63==Time.frameCount) return;
                    workFrame63=Time.frameCount; use();
                });
                KitchenText((RectTransform)button.transform,"Label",new Rect(5,0,397,53),label,20,FolioPaper);
                cafeTools63.Add(button);
            }
            if(c.portions<3)
            {
                if(c.doughStep==0)
                {
                    if(c.portions<2) Tool("Tear a small piece",()=>PrepDough63(false));
                    Tool(c.portions==2?"Reserve Dad’s largest piece":"Tear a larger piece",()=>PrepDough63(true));
                }
                else if(c.doughStep==1)
                {
                    if(c.portions<2) Tool("Press a centred star",()=>StampDough63(false));
                    Tool("Press a crooked star",()=>StampDough63(true));
                }
                else
                {
                    Tool("Lift onto the tray",TrayDough63);
                    Tool("Roll it smooth again",()=>{c.doughStep=0;c.doughLarge=c.doughCrooked=false;UpdateDough63();});
                }
            }
            Tool("Change our jobs",()=>{CloseCafeWorkbench63();AssignBaking63();});
            Tool("Step away",CloseCafeWorkbench63);
            KitchenText(pane,"Controls",new Rect(36,531,836,40),"Arrows to choose · E to use · Esc to leave everything here",17,FolioMuted);
            workFocus63=Mathf.Clamp(workFocus63,0,cafeTools63.Count-1); HighlightWork63();
        }

        void PrepDough63(bool large){Order63.doughLarge=large;Order63.doughStep=1;UpdateDough63();}
        void StampDough63(bool crooked){Order63.doughCrooked=crooked;Order63.doughStep=2;Play("RM_StoryTap",.45f);UpdateDough63();}
        void UpdateDough63(){workFocus63=0;SaveKeepsake();PaintWorkbench63();}
        void TrayDough63()
        {
            var c=Order63;
            if(c.doughStep!=2 || c.portions>=3) return;
            if(c.doughLarge)c.largePieces|=1<<c.portions;
            if(c.doughCrooked)c.crookedPieces|=1<<c.portions;
            c.portions++;c.doughStep=0;c.doughLarge=c.doughCrooked=false;
            Play("RM_StoryTap",.42f);
            if(c.portions==1 && !c.interruptionDone)
            {
                c.interruptionPending=true;
                CloseCafeWorkbench63();RefreshOrder63();ResumeBaking63();
            }
            else
            {
                ConfigureStoryRoom();
                UpdateDough63();
            }
        }
        void HighlightWork63()
        {
            for(int i=0;i<cafeTools63.Count;i++)
                cafeTools63[i].GetComponent<Image>().color=i==workFocus63?new Color(.32f,.42f,.45f):FolioEdge;
        }
        bool TickCafeWorkbench63()
        {
            if(!CafeWorkbenchOpen63) return false;
            if(workFrame63==Time.frameCount) return true;
            if(Input.GetKeyDown(KeyCode.Escape)){CloseCafeWorkbench63();return true;}
            int delta=0;
            if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))delta=-1;
            if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D))delta=1;
            if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W))delta=-2;
            if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))delta=2;
            if(delta!=0){workFocus63=Mathf.Clamp(workFocus63+delta,0,cafeTools63.Count-1);HighlightWork63();}
            if(StoryInput.Consume(StoryInput.ConfirmPressed))cafeTools63[workFocus63].onClick.Invoke();
            return true;
        }
    }
}
