using System.Collections.Generic;
using UnityEngine;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Passage FoldStudy63 = new(Room.Parlor,214,247,Room.Study,866,356);
        static readonly Passage FoldDining63 = new(Room.Parlor,214,247,Room.Dining,575,784);
        static readonly Passage Service63 = new(Room.Dining,833,303,Room.Court,851,458);
        Passage[] cafePlan63;
        int cafePlanKey63=-1;
        Vector3 closedLeafPos63;
        Passage CurrentFold63 => House63.doorToDining?FoldDining63:FoldStudy63;
        static Vector2 End63(Passage p,Room r) => r==p.a?p.atA:p.atB;
        static Room Across63(Passage p,Room r) => r==p.a?p.b:p.a;
        static bool AtEnd63(Passage p,Room r) => r==p.a || r==p.b;

        Passage[] CafeMap63()
        {
            int key=House63.doorKnown?(House63.doorToDining?2:1):0;
            if(cafePlan63!=null && key==cafePlanKey63)return cafePlan63;
            var edges=new List<Passage>(floorplan);
            edges.RemoveAll(p=>AtEnd63(p,Room.Parlor)&&AtEnd63(p,Room.Dining));
            edges.Add(Service63);
            if(key!=0)edges.Add(CurrentFold63);
            cafePlanKey63=key;
            return cafePlan63=edges.ToArray();
        }

        string FoldMapLabel63()
        {
            var c=House63;
            if(!c.doorKnown)return "Chalk star · unconfirmed";
            string end=c.doorToDining?"Dining":"Parents’ room";
            return "Star · Parlor ↔ "+end+(c.doorWedged?" · wedged":c.doorFrozen?" · settled":"");
        }

        void AddFoldRoutes63(List<Target> list)
        {
            AddCafeDoors63(list,to=>!(currentRoom==Room.Parlor && to==Room.Dining) && !(currentRoom==Room.Dining && to==Room.Parlor));
            if(AtEnd63(Service63,currentRoom))
            {
                var feet=End63(Service63,currentRoom);
                Furnish63("InteriorDoor",RoomLayout59.DoorSill(currentRoom.ToString(),feet),92,148);
                list.Add(At63(feet,"Through the service passage",()=>HouseCross63(Service63),Reach.DoorEnd));
            }
            bool marked=currentRoom==Room.Parlor || currentRoom==Room.Study || currentRoom==Room.Dining;
            if(!marked)return;
            if(currentRoom==Room.Study && !House63.leftDadAtDesk && !House63.provedFold) return;
            var physical=currentRoom==Room.Study?FoldStudy63:FoldDining63;
            Vector2 spot=End63(physical,currentRoom);
            var rect=RoomLayout59.DoorArt(currentRoom.ToString(),spot);
            if(currentRoom!=Room.Dining)
            {
                var sill=new Vector2(rect.center.x,rect.yMax);
                var frame=Furnish63("InteriorDoor",sill,rect.width,rect.height);
                if(!housePictures63.TryGetValue("Door recess",out var backing))
                {
                    var paper=Texture2D.whiteTexture;
                    backing=Sprite.Create(paper,new Rect(0,0,paper.width,paper.height),new Vector2(.5f,.5f),Ppu);
                    housePictures63["Door recess"]=backing; roomPropSprites.Add(backing);
                }
                var dark=PlaceHouse63("Room beyond the open door",backing,rect.center+new Vector2(0,2),rect.height*.92f,rect.width*.87f);
                if(dark && frame) { dark.color=new Color(.105f,.082f,.072f); dark.sortingOrder=frame.sortingOrder+1; }
                foldedLeaf63=Furnish63("InteriorDoor",sill,rect.width,rect.height);
                if(foldedLeaf63)
                {
                    if(frame)foldedLeaf63.sortingOrder=frame.sortingOrder+2;
                    closedLeafPos63=foldedLeaf63.transform.position;
                    if(House63.doorOpen && AtEnd63(CurrentFold63,currentRoom))
                    {
                        foldedLeaf63.transform.localScale=Vector3.Scale(foldedLeaf63.transform.localScale,new Vector3(.24f,1,1));
                        foldedLeaf63.transform.position=closedLeafPos63+Vector3.left*(rect.width*.37f/Ppu);
                    }
                }
            }
            var chalk=PlaceHouse63("Chalk star on the jamb",ChalkStar63(),new Vector2(rect.xMax-6,rect.yMax-65),17);
            if(chalk) { chalk.sortingOrder=10000; BindRoomLayer(chalk); }
            if(!AtEnd63(CurrentFold63,currentRoom))
            {
                list.Add(At63(spot,"Check the chalk star",()=>TellHouse63("Grace","The catch on this side has gone still. The ordinary doors are still there."),Reach.DoorEnd));
                return;
            }
            var leak=PlaceHouse63("Light along the edge of the door",GlowSprite(),new Vector2(rect.center.x,rect.yMax-3),9,rect.width*.69f);
            if(leak) { leak.sortingOrder=9998; leak.color=House63.doorToDining?new Color(.84f,.62f,.29f,.78f):new Color(.41f,.64f,.80f,.78f); }
            list.Add(At63(spot,"Door with the chalk star",UseFold63,Reach.DoorEnd));
            if(currentRoom==Room.Parlor)
            {
                var feet=new Vector2(293,280);
                Token63(3,House63.doorWedged?"Wedge under the door":"Little wooden doorstop",
                    House63.doorWedged?new Vector2(243,241):new Vector2(292,275),30);
                list.Add(At63(feet,"Wooden doorstop",Wedge63));
            }
        }

        Sprite ChalkStar63()
        {
            const string name="Chalk star";
            if(housePictures63.TryGetValue(name,out var art))return art;
            var tex=new Texture2D(40,40,TextureFormat.RGBA32,false);
            var ink=new Color32[1600];
            Vector2[] points={new(20,37),new(30,5),new(4,25),new(36,24),new(9,5),new(20,37)};
            for(int i=0;i+1<points.Length;i++)
            {
                int steps=Mathf.CeilToInt(Vector2.Distance(points[i],points[i+1])*2);
                for(int j=0;j<=steps;j++)
                {
                    Vector2 p=Vector2.Lerp(points[i],points[i+1],j/(float)steps);
                    int x=Mathf.RoundToInt(p.x),y=Mathf.RoundToInt(p.y);
                    ink[40*y+x]=new Color32(222,219,191,238);
                    ink[40*y+x+1]=new Color32(231,225,207,177);
                }
            }
            tex.SetPixels32(ink);tex.Apply(false,true);
            art=Sprite.Create(tex,new Rect(0,0,40,40),new Vector2(.5f,.5f),Ppu);
            housePictures63[name]=art; roomPropSprites.Add(art);
            return art;
        }

        void HouseCross63(Passage p)
        {
            Room from=currentRoom,to=Across63(p,from);
            Vector2 end=End63(p,to);
            Vector2 landing=end+new Vector2(0,end.y>650?-57:57);
            House63.entryFrom=(int)from;
            PlayDoor(true,.42f);
            Enter(to,landing);
            motor.View.Look(World(landing)-World(end));
            SaveKeepsake();
        }

        void UseFold63()
        {
            var c=House63;
            string beyond=c.doorToDining?"A record catches on the same three notes. Cups touch behind the door.":"A pencil scratches, stops, starts again. A strip of ruled paper stirs under the door.";
            if(!c.doorOpen)
            {
                Offer("The little chalk star",new[]{"Listen at the seam","Open the starred door"},i=>{
                    if(i==0){ ListenFold63(beyond);return; }
                    PlayDoor(true,.43f);
                    PauseBeat(.42f,()=>{c.doorOpen=true;CommitHouse63();Notice(null,"The door is open. "+beyond,2.8f);});
                });
                return;
            }
            Offer("The little chalk star",new[]{"Step through","Listen at the seam","Close the door fully"},i=>{
                if(i==1){ListenFold63(beyond);return;}
                if(i==2)
                {
                    if(c.doorWedged){TellHouse63("Grace","The wedge is in tight. The door can stay where we need it.");return;}
                    var from=foldedLeaf63?foldedLeaf63.transform.localScale:Vector3.one;
                    var full=new Vector3(from.x/.24f,from.y,1);
                    Vector3 startPos=foldedLeaf63?foldedLeaf63.transform.position:Vector3.zero;
                    PlayDoor(false,.42f);
                    PauseBeat(.64f,()=>{
                        c.doorOpen=false;
                        if(!c.doorFrozen){c.doorToDining=!c.doorToDining;c.doorKnown=false;}
                        CommitHouse63();
                        Notice(null,"The latch clicks. "+(c.doorToDining?"A record plays on the far side.":"Paper scrapes on the far side."),2.8f);
                    },t=>{
                        if(!foldedLeaf63)return;
                        foldedLeaf63.transform.localScale=Vector3.Lerp(from,full,t);
                        foldedLeaf63.transform.position=Vector3.Lerp(startPos,closedLeafPos63,t);
                    },true);
                    return;
                }
                c.doorKnown=true;
                bool proved=!c.provedFold && currentRoom==Room.Parlor && !c.doorToDining;
                if(proved)c.provedFold=true;
                HouseCross63(CurrentFold63);
                if(proved)TellHouse63("Grace","I just left that plate on Dad's desk. The star on the jamb is the same on this side.");
            });
        }

        void ListenFold63(string line)
        {
            if(House63.doorToDining)Play("RM_Chime",.31f);
            else Play("RM_StoryTap",.29f);
            TellHouse63("Grace",line);
        }

        void Wedge63()
        {
            var c=House63;
            if(c.doorWedged){TellHouse63("Grace","I could carry a full tray through here now.");return;}
            if(!c.doorToDining || !c.doorOpen){TellHouse63("Grace","I'll slide this under once the dining room is on the other side and the door is open.");return;}
            c.doorWedged=c.doorKnown=true;Play("RM_StoryTap",.35f);CommitHouse63();
            TellHouse63("Grace","There. The record's still playing. We can use this way even with our hands full.");
        }
    }
}
