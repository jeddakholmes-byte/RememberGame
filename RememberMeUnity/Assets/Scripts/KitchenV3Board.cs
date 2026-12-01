using UnityEngine;
using UnityEngine.UI;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Vector2Int[] PantryApproaches =
        {
            new(351, 555), new(351, 487), new(251, 518), new(457, 518)
        };
        static readonly string[] PantryNames = { "Flour", "Butter", "Eggs", "Sugar" };
        // Grandma always puts the tins back in this arrangement.
        static readonly int[] Pantry = { 0,3,1,1,0,3 };
        bool lidBoardOpen;
        int cursor,firstLid=-1,secondLid=-1;
        float revealTime;
        RectTransform lidBoard;
        Text lidHint;
        Button compareLids;
        readonly RawImage[] pantryPictures=new RawImage[6];
        static readonly Rect[] PantryCrops={new Rect(0,0,.31f,1),new Rect(.48f,0,.17f,1),new Rect(.32f,0,.17f,1),new Rect(.67f,0,.33f,1)};
        readonly Text[] lidLabels = new Text[6];
        readonly Image[] lidRims = new Image[6];
        readonly Image[] focusLines = new Image[6];
        readonly RawImage[] lids = new RawImage[6], closedPots = new RawImage[6];
        readonly float[] opening = new float[6];
        readonly SpriteRenderer[] tableCrocks = new SpriteRenderer[3];

        void ShowPantryTable(bool visible)
        {
            if (visible && !tableCrocks[0])
            {
                var texture = LoadTexture("PantryCrocks");
                var cell = CrockCell(0);
                var crop = new Rect(cell.x * texture.width, cell.y * texture.height,
                    cell.width * texture.width, cell.height * texture.height);
                var tin = Sprite.Create(texture, crop, new Vector2(.5f, 0), Ppu);
                roomPropSprites.Add(tin);
                for (int i = 0; i < tableCrocks.Length; i++)
                {
                    var crock = Prop("Covered pantry tin", tin, new Vector2(299 + i * 33, 455 - i * 3), 40, 39);
                    crock.sortingOrder = table.sortingOrder + 1 + i;
                    tableCrocks[i] = crock;
                }
            }
            foreach (var crock in tableCrocks)
                if (crock) crock.enabled = visible;
        }

        SpriteRenderer mixingBowl, woodenSpoon, ovenStamp, coolingTray;
        void ShowBakingProps(bool visible)
        {
            if (visible && !mixingBowl)
            {
                var atlas = LoadTexture("StirringAtlas");
                Sprite Crop(float x, float y, float w, float h) => InventorySprite(atlas,
                    new Rect(atlas.width*x/1536f, atlas.height*y/1024f, atlas.width*w/1536f, atlas.height*h/1024f));
                mixingBowl = Prop("Grandma’s filled mixing bowl", Crop(34,209,738,570), new Vector2(682,216), 62,41);
                woodenSpoon = Prop("Wooden mixing spoon", Crop(1078,92,221,862), new Vector2(700,193), 11,44);
                woodenSpoon.transform.rotation = Quaternion.Euler(0,0,-28);
                ovenStamp = Prop("Star stamp beside oven", Plate41("StarSeal41"), new Vector2(543,219), 34,35);
                coolingTray = Prop("Biscuits cooling on the little table", trayQuad, new Vector2(354,450), 112,53);
                coolingTray.sharedMaterial = enamel;
                coolingTray.sortingOrder = table.sortingOrder + 2;
            }
            if (!mixingBowl) return;
            int counterDepth=ActorView.Depth(World(new Vector2(0,331)).y);
            mixingBowl.sortingOrder=counterDepth+2;
            woodenSpoon.sortingOrder=counterDepth+3;
            ovenStamp.sortingOrder=counterDepth+2;
            BindRoomLayer(mixingBowl);
            BindRoomLayer(woodenSpoon);
            BindRoomLayer(ovenStamp);
            mixingBowl.enabled = woodenSpoon.enabled = visible && baking == 0;
            ovenStamp.enabled = visible && baking <= 2;
            coolingTray.enabled = visible && baking == 3;
        }

        static RawImage PantryImage(RectTransform parent,string name,Rect bounds,Texture2D texture)
        {
            var image=KitchenRect(parent,name,bounds).gameObject.AddComponent<RawImage>();
            image.texture=texture;image.raycastTarget=false;
            return image;
        }
        static Rect CrockCell(int n) => new Rect(n%3/3f,(1-n/3)*.5f,1f/3,.5f);

        void OpenLids()
        {
            if(!kitchenCanvas)CreateKitchenCanvas();
            if(!lidBoard)
            {
                lidBoard=KitchenRect(kitchenCanvas,"Grandma’s pantry tray",new Rect(156,142,840,580));
                var linen=PantryImage(lidBoard,"Embroidered tray liner",new Rect(0,0,840,580),LoadTexture("PantryLinen41"));
                linen.raycastTarget=true;
                KitchenText(lidBoard,"Title",new Rect(80,38,680,49),"Grandma’s pantry",34,FolioInk,TextAnchor.MiddleCenter,true);
                lidHint=KitchenText(lidBoard,"Hints",new Rect(72,87,696,31),"",20,FolioInk);
                var crocks=LoadTexture("PantryCrocks");
                for(int i=0;i<Pantry.Length;i++)
                {
                    int tile=i;
                    var button=KitchenButton(lidBoard,"Tin "+(i+1),new Rect(104+i%3*218,118+i/3*164,196,159),()=>FlipLid(tile));
                    var area=(RectTransform)button.transform;
                    lidRims[i]=button.GetComponent<Image>();lidRims[i].color=Color.clear;
                    var rect=new Rect(28,-5,140,140);
                    pantryPictures[i]=PantryImage(area,"Open crock",rect,crocks);
                    pantryPictures[i].uvRect=CrockCell(Pantry[i]==0?1:Pantry[i]==1?2:3);
                    closedPots[i]=PantryImage(area,"Closed crock",rect,crocks);
                    closedPots[i].uvRect=CrockCell(0);
                    lids[i]=PantryImage(area,"Porcelain lid",rect,crocks);lids[i].uvRect=CrockCell(4);
                    if ((1 << Pantry[i]) == SugarBit && cemeteryRibbon)
                    {
                        var ribbon = KitchenRect(area, "Blue ribbon", new Rect(97, 75, 42, 33)).gameObject.AddComponent<Image>();
                        ribbon.sprite = cemeteryRibbon;
                        ribbon.preserveAspect = true;
                        ribbon.raycastTarget = false;
                    }
                    lidLabels[i]=KitchenText(area,"Pantry label",new Rect(0,129,196,26),"",21,FolioInk,TextAnchor.MiddleCenter,true);
                    focusLines[i]=KitchenFill(area,"Selection underline",new Rect(61,155,74,3),FolioEdge);
                }
                KitchenText(lidBoard,"Keys",new Rect(65,459,710,34),"Click a jar, or use the arrow keys and E.",19,FolioInk);
                compareLids=KitchenButton(lidBoard,"Compare the pair",new Rect(204,504,236,38),ResolveLids);
                KitchenText((RectTransform)compareLids.transform,"Caption",new Rect(0,0,236,38),"Finish comparing  ·  E",17,Parchment);
                var close=KitchenButton(lidBoard,"Step away",new Rect(470,504,158,35),HideLids);
                KitchenText((RectTransform)close.transform,"Caption",new Rect(0,0,158,35),"Step away",17,Parchment);
            }
            firstLid=secondLid=-1;revealTime=0;
            cursor=0;
            while(cursor<5 && (storyDemo.matched & 1<<Pantry[cursor])!=0)cursor++;
            lidBoardOpen=true;
            motor.CanMove=false;motor.SetInput(Vector2.zero,false,false);
            lidBoard.gameObject.SetActive(true);
            RefreshLids();AnimateLids(true);
        }
        void AnimateLids(bool snap=false)
        {
            for(int i=0;i<Pantry.Length;i++)
            {
                bool open=(storyDemo.matched & 1<<Pantry[i])!=0 || i==firstLid || i==secondLid;
                float target=open?1:0;
                opening[i]=snap?target:Mathf.MoveTowards(opening[i],target,Time.unscaledDeltaTime*3.6f);
                float t=Mathf.SmoothStep(0,1,opening[i]);
                closedPots[i].enabled=t<.02f;
                pantryPictures[i].enabled=t>=.02f;
                lids[i].enabled=t>=.02f && t<1;
                if(!lids[i].enabled)continue;
                lids[i].rectTransform.anchoredPosition=new Vector2(28+19*t,5+24*t);
                lids[i].rectTransform.localEulerAngles=new Vector3(0,0,-10*t);
                lids[i].color=new Color(1,1,1,1-t*t);
            }
        }
        void HideLids()
        {
            lidBoardOpen=false;firstLid=secondLid=-1;revealTime=0;
            if(lidBoard) lidBoard.gameObject.SetActive(false);
        }
        void UpdateLidInput(bool cancel,bool confirm)
        {
            AnimateLids();
            if(cancel){HideLids();return;}
            if(secondLid>=0)
            {
                revealTime-=Time.deltaTime;
                compareLids.interactable = revealTime <= 0;
                if (StoryInput.Consume(confirm)) ResolveLids();
                return;
            }
            int next=cursor;
            if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))next=(cursor+5)%6;
            if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D))next=(cursor+1)%6;
            if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))next=(cursor+3)%6;
            if(next!=cursor){cursor=next;RefreshLids();}
            if(StoryInput.Consume(confirm))FlipLid(cursor);
        }
        void FlipLid(int n)
        {
            if(!lidBoardOpen || secondLid>=0 || n==firstLid || (storyDemo.matched&(1<<Pantry[n]))!=0)return;
            cursor=n;Play("RM_StoryTap",.18f);
            if(firstLid<0)firstLid=n;
            else {secondLid=n;revealTime=.42f;}
            RefreshLids();
        }
        void RefreshLids()
        {
            compareLids.gameObject.SetActive(secondLid >= 0);
            compareLids.interactable = secondLid >= 0 && revealTime <= 0;
            int count=0;
            for(int i=0;i<Pantry.Length;i++)
            {
                bool matched=(storyDemo.matched&(1<<Pantry[i]))!=0;
                if(matched)count++;
                bool visible=matched||i==firstLid||i==secondLid;
                focusLines[i].enabled=i==cursor;
                lidLabels[i].color=matched?new Color(.15f,.27f,.18f):FolioInk;
                string closedLabel = (1 << Pantry[i]) == SugarBit ? "Blue ribbon" : i == cursor ? "Lift lid" : "";
                lidLabels[i].text = visible ? PantryNames[Pantry[i]] : closedLabel;
            }
            lidHint.text=secondLid>=0?(Pantry[firstLid]==Pantry[secondLid]?"A pair. Set these out together.":((storyDemo.matched & SugarBit) == 0 ? "Grandma: Try the two with blue ribbons, love." : "Grace: I’ll remember this one and try another lid.")):
                count/2+" of 3 pairs   ·   "+(firstLid<0?"Lift two lids.":"Find its partner.");
        }
        void ResolveLids()
        {
            if (!lidBoardOpen || secondLid < 0 || revealTime > 0) return;
            bool paired = Pantry[firstLid] == Pantry[secondLid];
            string reminder = lidHint.text;
            if (paired)
            {
                storyDemo.matched|=1<<Pantry[firstLid];
                // Keep the two pair confirmations, but the completed set resolves quietly.
                if(storyDemo.matched!=11)Play("RM_Chime",.20f);
            }
            firstLid=secondLid=-1;RefreshLids();
            if (!paired) lidHint.text = reminder;
            if(storyDemo.matched!=11)return;
            HideLids();
            Story41Log.Data.kitchen_ingredients_done=true;
            storyDemo.step=Beat.Cooperate;
            ConfigureStoryRoom();
            Say("Grace", Expression.Quiet, new[]{"I found all three pairs. The bowl is on the back counter, beside the open recipe book. I’ll stir the dough there."});
        }
    }
}
