using System;
using System.Collections.Generic;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        // Feet coordinates at each end of the same doorway, in each room's local painting.
        struct Passage
        {
            public Room a,b;
            public Vector2 atA,atB;
            public Passage(Room a,int ax,int ay,Room b,int bx,int by)
            { this.a=a;this.b=b;atA=new Vector2(ax,ay);atB=new Vector2(bx,by); }
        }
        static readonly Passage[] floorplan={
            new Passage(Room.Kitchen,576,788, Room.Dining,145,524),
            new Passage(Room.Dining,898,618, Room.Parlor,574,246),
            new Passage(Room.Parlor,852,242, Room.Hall,145,514),
            new Passage(Room.Hall,317,347, Room.Study,576,788),
            new Passage(Room.Hall,836,346, Room.DeepRoom,150,530),
            new Passage(Room.Hall,576,788, Room.Bedroom,576,347),
            new Passage(Room.Hall,910,394, Room.Court,576,788),
            new Passage(Room.Parlor,214,242, Room.Foyer,836,346),
            new Passage(Room.Foyer,430,346, Room.Porch,1005,515),
            new Passage(Room.Porch,146,517, Room.Garden,576,582)
        };
        Vector2 DoorPoint(Room from,Room to)
        {
            if(storyDemo.step==Beat.Chase && from==Room.Parlor && to==Room.Hall)return new Vector2(1004,619);
            foreach(var edge in floorplan){
                if(edge.a==from && edge.b==to)return edge.atA;
                if(edge.b==from && edge.a==to)return edge.atB;
            }
            throw new InvalidOperationException("No door between "+from+" and "+to);
        }
        Vector2 InsideDoor(Room from,Room to)
        {
            var threshold=DoorPoint(to,from);
            if(to==Room.Parlor){
                if(from==Room.Hall)return storyDemo.step==Beat.Chase?new Vector2(983,623):new Vector2(852,298);
                if(from==Room.Foyer)return new Vector2(169,250);
                return new Vector2(574,308);
            }
            if(to==Room.Dining && from==Room.Parlor)return new Vector2(851,602);
            if(to==Room.Bedroom)return new Vector2(576,409);
            return Vector2.MoveTowards(threshold,new Vector2(574,526),48);
        }
        Target HouseDoor(Room to,string label,Action use)
        {
            var p=DoorPoint(currentRoom,to);
            return new Target(p.x,p.y,label,use,Reach.DoorEnd);
        }
        void Cross(Room to)
        {
            var feet=InsideDoor(currentRoom,to);
            Play("RM_DoorCreak",.17f);Enter(to,feet);
        }
        const string DinnerDoor="Through the dining room to the parlor";
        const string ClockHallDoor="East to the clock hall";
        const string StudyDoor="Dad’s study by the clock";
        string DeliveryHint() => currentRoom==Room.Dining?DinnerDoor:currentRoom==Room.Parlor?ClockHallDoor:
            currentRoom==Room.Court?"Back to the inner hall":StudyDoor;
        void DeliveryDoors(List<Target> list)
        {
            void Way(Room to,string label)=>list.Add(HouseDoor(to,label,()=>Cross(to)));
            switch(currentRoom){
                case Room.Dining:
                    Way(Room.Parlor,DinnerDoor);
                    list.Add(HouseDoor(Room.Kitchen,"Back to the kitchen",()=>{storyDemo.step=Beat.Cookies;Cross(Room.Kitchen);}));
                    list.Add(Spot(590,413,"The fourth place setting",()=>Say("Grace",Expression.Warm,new[]{"Grandma still sets out the little fork for me. Everyone else gets a big one."})));
                    break;
                case Room.Parlor: Way(Room.Hall,ClockHallDoor);Way(Room.Dining,"Back to the dining table");break;
                case Room.Hall:
                    list.Add(HouseDoor(Room.Study,StudyDoor,()=>{storyDemo.step=Beat.GiveCake;Cross(Room.Study);}));
                    Way(Room.Parlor,"Back to the sitting room");Way(Room.Court,"Look into the light well");break;
                case Room.Court:
                    Way(Room.Hall,"Back to the inner hall");
                    list.Add(Spot(845,451,"Listen to the rain barrel",()=>Say("Grace",Expression.Quiet,new[]{"Two drops on the lid, then one inside. I can hear it from Dad’s desk when his window is open."})));break;
            }
        }

        void FollowBetweenRooms(float dt)
        {
            var from=(Room)storyDemo.dadRoom;
            // The chase wing is a tree. Follow its actual edges, even when Grace doubles back.
            Room next;
            if(from==Room.Dining || from==Room.Foyer && currentRoom!=Room.Porch)next=Room.Parlor;
            else if(from==Room.Porch)next=Room.Foyer;
            else if(from==Room.Foyer)next=Room.Porch;
            else if(from==Room.Bedroom || from==Room.DeepRoom)next=Room.Hall;
            else if(from==Room.Parlor)next=currentRoom==Room.Porch || currentRoom==Room.Foyer?Room.Foyer:Room.Hall;
            else next=currentRoom==Room.DeepRoom || currentRoom==Room.Bedroom?currentRoom:Room.Parlor;
            var end=DoorPoint(from,next);
            storyDemo.dadPosition=Vector2.MoveTowards(storyDemo.dadPosition,end,dt*(storyDemo.photos>=2?162:194));
            if((storyDemo.dadPosition-end).sqrMagnitude>1)return;
            storyDemo.dadRoom=(int)next;storyDemo.dadPosition=InsideDoor(from,next);
            if(next!=currentRoom)return;
            shadowDad.enabled=true;PlaceShade(storyDemo.dadPosition);
            if(currentRoom==Room.DeepRoom && storyDemo.photos==2){loosePrint.sprite=Plate41(PhotoArt[2]);loosePrint.enabled=true;}
            shadowDad.GetComponent<FatherGait>().ResetPosition();shadowRoute.Clear();nextPath=0;
            lastSeenFeet=grace.Feet;lostSightTime=0;gracePeriod=.78f;
            Play("RM_DoorCreak",.34f);
        }

        void LivedInRoom(List<Target> list)
        {
            if(IsHouseMaze || storyDemo.step==Beat.Exit || currentRoom==Room.Garden)return;
            void Detail(int x,int y,string label,string memory)=>list.Add(Spot(x,y,label,()=>Say("Grace",Expression.Reflective,new[]{memory})));
            switch(currentRoom){
                case Room.Foyer: Detail(330,483,"Pencil marks on the jamb","There’s my height, then Dad’s. Grandma measured us both in our socks.");break;
                case Room.Porch: Detail(790,461,"The dry end of the bench","Only one end is dry. Grandma always left that place for me.");break;
                case Room.Bedroom:
                    if(storyDemo.step==Beat.Chase)Detail(460,519,"The patched rug","The blue patch is from Dad’s old coat. My feet make no sound here.");break;
                case Room.Parlor:
                    if(storyDemo.step==Beat.ToStudy)Detail(359,582,"The mended armrest","This is where her knitting caught. The repair is exactly the colour of her cardigan.");break;
                case Room.Hall:
                    if(storyDemo.step==Beat.ToStudy)Detail(765,453,"The clock’s missing chime","It always misses the half hour. Dad listens for the silence before he opens his door.");break;
            }
        }

        float houseShock,lanternTime,toolCooldown;
        bool IsHouseMaze=>storyDemo.step==Beat.Maze && storyDemo.houseMaze;
        void BeginHouseMaze()
        {
            storyDemo.houseMaze=true;storyDemo.step=Beat.Maze;storyDemo.cakeDelivered=true;
            Travel(Room.Hall,345,421);
            Say("Grace",Expression.Concern,new[]{"There was a door here when I carried the cake. Now I can feel the runner under my shoes, but I can hardly see the wall.","Grandma? Tap your spoon again. I’ll listen."});
        }
        void MazeDoors(List<Target> list)
        {
            void Wrong(Room to,string label){
                if((storyDemo.lostDoors & (1<<(int)to))!=0)return;
                list.Add(HouseDoor(to,label,()=>{
                    storyDemo.tintRoom=(int)to+1;storyDemo.wrongTotal++;storyDemo.assistedMaze|=storyDemo.wrongTotal>=2;
                    Cross(to);houseShock=1;Play("RM_DoorCreak",.46f);
                    Notice(null,"The floor bucks. The sound has stopped here. Get back through the same door.",3.5f);
                }));
            }
            void Return(Room to){
                list.Add(HouseDoor(to,"Retreat through the fading doorway",()=>{
                    storyDemo.lostDoors|=1<<(int)currentRoom;storyDemo.tintRoom=0;
                    Cross(to);houseShock=.75f;Play("RM_StoryTap",.42f);
                    Notice(null,"The latch drops behind you. Your hand finds a solid wall.",2.7f);
                }));
            }
            void Way(Room to,string label)=>list.Add(HouseDoor(to,label,()=>Cross(to)));
            switch(currentRoom){
                case Room.Hall:
                    Way(Room.Parlor,"Follow the worn runner");Wrong(Room.Court,"Through the dripping arch");
                    Wrong(Room.Bedroom,"Under the quilted lintel");Wrong(Room.Study,"Try the clock door");break;
                case Room.Parlor:
                    Way(Room.Dining,"Through the door with the blue ribbon");Way(Room.Hall,"Back to the clock");
                    Wrong(Room.Foyer,"Follow the draught");break;
                case Room.Dining:
                    Wrong(Room.Kitchen,"Try the silent kitchen");
                    list.Add(Spot(590,413,"Listen at Grandma’s place",()=>{
                        PlayPhrase(false);storyDemo.step=Beat.Lamp;ConfigureStoryRoom();
                        Say("Grace",Expression.Concern,new[]{"Her spoon is on the table. That sound came from behind us."});
                    }));Way(Room.Parlor,"Back along the runner");break;
                case Room.Kitchen: Return(Room.Dining);break;
                case Room.Foyer: Return(Room.Parlor);break;
                default: Return(Room.Hall);break;
            }
        }
        readonly List<SpriteRenderer> thresholdLights=new List<SpriteRenderer>();
        readonly List<Vector2> thresholdFeet=new List<Vector2>();
        void RefreshThresholdLights()
        {
            thresholdFeet.Clear();
            foreach(var item in targets){
                if(item.Kind!=Reach.DoorEnd && item.Kind!=Reach.Threshold)continue;
                thresholdFeet.Add(item.Feet);
            }
            if(!glow)glow=GlowSprite();
            while(thresholdLights.Count<thresholdFeet.Count)
                thresholdLights.Add(Prop("Light beneath threshold",glow,Vector2.zero,53,12));
            for(int i=0;i<thresholdLights.Count;i++){
                var light=thresholdLights[i];light.enabled=i<thresholdFeet.Count;
                if(!light.enabled)continue;
                light.transform.position=World(thresholdFeet[i]);light.sortingOrder=5;
                light.color=new Color(.98f,.80f,.49f,.68f);
            }
        }
        string ToolLabel(string name)
        {
            if(name=="Folded recipe card" && (IsHouseMaze || CarryingCake))return "Trace the route";
            if((name=="Grandma’s star stamp" || name=="Blue ribbon") && IsHouseMaze)return "Feel the edge";
            if(storyDemo.step==Beat.Chase && (name=="Music box & key" || name==PhotoTitles[0]))return name==PhotoTitles[0]?"Show Dad":"Play a phrase";
            return null;
        }
        void UseHouseTool(string name)
        {
            if(toolCooldown>0){Notice(null,"Give it a moment.",1.4f);return;}
            if(IsHouseMaze){
                lanternTime=7;toolCooldown=9;
                string clue=storyDemo.tintRoom!=0?"One set of footprints leads back to the door.":
                    currentRoom==Room.Hall?"The runner leads west to the parlor.":
                    currentRoom==Room.Parlor?"A blue thread catches on the dining-room latch.":"Grandma’s place is set by the runner.";
                Notice(null,clue,4);Play("RM_StoryTap",.14f);
            }else if(storyDemo.step==Beat.Chase){
                if(!shadowDad.enabled){Notice(null,"Only footsteps in the next room. Wait until he can hear you.",2.5f);return;}
                stun=3.6f;toolCooldown=12;PlayPhrase(false);
                Notice(null,name==PhotoTitles[0]?"He sees himself on her knee. His shoes come to a stop.":"He knows those first few notes. For a moment he stands still.",3);
            }else Notice(null,"Kitchen — dining table — parlor — clock hall — Dad’s desk.",4);
        }
        void PaintHouseLight()
        {
            var dt=Time.deltaTime;
            if(CanExplore){houseShock=Mathf.MoveTowards(houseShock,0,dt*.63f);
                lanternTime=Mathf.Max(0,lanternTime-dt);toolCooldown=Mathf.Max(0,toolCooldown-dt);}
            var feet=grace.Feet;
            roomMaterial.SetVector("_HouseDark", new Vector4(feet.x/Width,1-feet.y/Height,IsHouseMaze?1:0,lanternTime>0?1:0));
            roomMaterial.SetFloat("_WrongRoom",IsHouseMaze?Mathf.Max(houseShock,storyDemo.tintRoom!=0?.65f:0):0);
            if(IsHouseMaze)
                for(int i=0;i<thresholdFeet.Count;i++)
                    thresholdLights[i].enabled=Vector2.Distance(feet,thresholdFeet[i])<(lanternTime>0?395:200);
        }
    }
}
