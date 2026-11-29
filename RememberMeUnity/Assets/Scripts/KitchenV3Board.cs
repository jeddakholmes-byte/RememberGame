using UnityEngine;
using UnityEngine.UI;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly string[] PantryNames = { "Flour", "Butter", "Eggs", "Sugar" };
        // Grandma always puts the tins back in this arrangement.
        static readonly int[] Pantry = { 2,0,3,1,0,2,1,3 };
        bool lidBoardOpen;
        int cursor,firstLid=-1,secondLid=-1;
        float revealTime;
        RectTransform lidBoard, writing;
        Text lidHint, writtenName;
        readonly RawImage[] pantryPictures=new RawImage[8];
        static readonly Rect[] PantryCrops={new Rect(0,0,.31f,1),new Rect(.48f,0,.17f,1),new Rect(.32f,0,.17f,1),new Rect(.67f,0,.33f,1)};
        readonly Text[] lidLabels = new Text[8];
        readonly Image[] lidRims = new Image[8];
        readonly Image[] lidFaces = new Image[8];

        void OpenLids()
        {
            if (!kitchenCanvas) CreateKitchenCanvas();
            if (!lidBoard)
            {
                lidBoard=KitchenFrame(kitchenCanvas,"Covered tins",new Rect(192,150,768,500),true);
                KitchenText(lidBoard,"Title",new Rect(20,20,728,52),"Grandma's pantry",33,FolioInk,TextAnchor.MiddleCenter,true);
                lidHint=KitchenText(lidBoard,"Hints",new Rect(24,75,720,42),"",21,FolioMuted);
                for(int i=0;i<8;i++)
                {
                    int tile=i, x=32+(i%4)*180,y=139+(i/4)*126;
                    var button=KitchenButton(lidBoard,"Tin "+(i+1),new Rect(x,y,162,108),()=>FlipLid(tile));
                    lidRims[i]=button.GetComponent<Image>();
                    lidFaces[i]=KitchenFill((RectTransform)button.transform,"Enamel face",new Rect(4,4,154,100),QuietTeal);
                    lidFaces[i].raycastTarget=false;
                    KitchenOvalShape(lidFaces[i].rectTransform,"Lid ring",new Rect(19,8,116,82),new Color(.71f,.63f,.44f),new Color(.19f,.30f,.27f),.035f);
                    var picture=KitchenRect((RectTransform)button.transform,"Ingredient",new Rect(51,5,60,62)).gameObject.AddComponent<RawImage>();
                    picture.texture=ingredientArtwork;picture.uvRect=PantryCrops[Pantry[i]];picture.raycastTarget=false;
                    pantryPictures[i]=picture;
                    lidLabels[i]=KitchenText((RectTransform)button.transform,"Mark",new Rect(4,8,154,90),"",25,Parchment,TextAnchor.MiddleCenter,true);
                }
                KitchenText(lidBoard,"Keys",new Rect(20,402,728,40),"Click a lid   ·   arrows and E   ·   Esc to step away",19,FolioMuted);
                var close=KitchenButton(lidBoard,"Step away",new Rect(302,448,164,36),HideLids);
                KitchenText((RectTransform)close.transform,"Caption",new Rect(0,0,164,36),"Step away",17,Parchment);
            }
            firstLid=secondLid=-1;
            cursor=0;
            lidBoardOpen=true;
            motor.CanMove=false;motor.SetInput(Vector2.zero,false,false);
            lidBoard.gameObject.SetActive(true);
            RefreshLids();
        }
        void HideLids()
        {
            lidBoardOpen=false;firstLid=secondLid=-1;revealTime=0;
            if(lidBoard) lidBoard.gameObject.SetActive(false);
        }
        void UpdateLidInput(bool cancel,bool confirm)
        {
            if(cancel){HideLids();return;}
            if(secondLid>=0)
            {
                revealTime-=Time.deltaTime;
                if(revealTime<=0) ResolveLids();
                return;
            }
            int next=cursor;
            if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))next=(cursor+7)%8;
            if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D))next=(cursor+1)%8;
            if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))next=(cursor+4)%8;
            if(next!=cursor){cursor=next;RefreshLids();}
            if(StoryInput.Consume(confirm))FlipLid(cursor);
        }
        void FlipLid(int n)
        {
            if(!lidBoardOpen || secondLid>=0 || n==firstLid || (storyDemo.matched&(1<<Pantry[n]))!=0)return;
            cursor=n;Play("RM_StoryTap",.18f);
            if(firstLid<0)firstLid=n;
            else {secondLid=n;revealTime=.92f;}
            RefreshLids();
        }
        void RefreshLids()
        {
            int count=0;
            for(int i=0;i<8;i++)
            {
                bool matched=(storyDemo.matched&(1<<Pantry[i]))!=0;
                if(matched)count++;
                bool visible=matched||i==firstLid||i==secondLid;
                lidRims[i].color=i==cursor?SoftGold:FolioEdge;
                lidFaces[i].color=matched?new Color(.39f,.46f,.29f):QuietTeal;
                pantryPictures[i].gameObject.SetActive(visible);
                lidLabels[i].rectTransform.anchoredPosition=new Vector2(4,visible?-36:-8);
                lidLabels[i].color=i==cursor?SoftGold:Parchment;
                lidLabels[i].text=visible?PantryNames[Pantry[i]]:(i+1).ToString();
            }
            lidHint.text=secondLid>=0?(Pantry[firstLid]==Pantry[secondLid]?"A pair. Set these out together.":"Different tins. The lids will close again."):
                count/2+" / 4 pairs   ·   "+(firstLid<0?"Lift two lids.":"Choose another tin.");
        }
        void ResolveLids()
        {
            if(Pantry[firstLid]==Pantry[secondLid]){storyDemo.matched|=1<<Pantry[firstLid];Play("RM_Chime",.20f);}
            firstLid=secondLid=-1;RefreshLids();
            if(storyDemo.matched!=15)return;
            HideLids();storyDemo.step=Beat.Cookies;ConfigureStoryRoom();
            Say("Grandma",Expression.Warm,new[]{"I’ll roll the dough. Can you give the tray a little shake?", "See how the big one barely fits?"},() =>
                Say("Grace",Expression.Warm,new[]{"I'll take the blue tray. You show me where to put it."}));
        }
        void BeginWriting()
        {
            if(!writing)
            {
                writing=KitchenFrame(kitchenCanvas,"Writing on the box",new Rect(250,250,652,300),true);
                KitchenText(writing,"Paper",new Rect(28,25,596,58),"On Grace's slip of paper     Grace",24,FolioMuted);
                KitchenFill(writing,"Rule",new Rect(48,102,556,1),Brass);
                KitchenText(writing,"Lid",new Rect(28,126,596,30),"On the wooden lid",19,FolioMuted);
                writtenName=KitchenText(writing,"Letters",new Rect(28,164,596,92),"",55,FolioInk,TextAnchor.MiddleCenter);
                writtenName.fontStyle=FontStyle.Italic;
            }
            writtenName.text="";writing.gameObject.SetActive(true);
        }
        void UpdateWriting(float t){writtenName.text="Grace".Substring(0,Mathf.Clamp(Mathf.FloorToInt(t*6),0,5));}
        void EndWriting(){writing.gameObject.SetActive(false);}
    }
}
