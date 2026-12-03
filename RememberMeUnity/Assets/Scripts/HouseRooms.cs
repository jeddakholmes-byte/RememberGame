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
            new Passage(Room.Kitchen,576,784, Room.Dining,114,342),
            new Passage(Room.Dining,575,784, Room.Parlor,214,247),
            new Passage(Room.Parlor,922,247, Room.Hall,575,795),
            new Passage(Room.Hall,317,351, Room.Study,576,784),
            new Passage(Room.Hall,836,351, Room.DeepRoom,576,806),
            new Passage(Room.Hall,576,351, Room.Bedroom,576,784),
            new Passage(Room.Hall,956,351, Room.Court,576,816),
            new Passage(Room.Parlor,576,784, Room.Foyer,576,835),
            new Passage(Room.Foyer,443,351, Room.Porch,936,334),
            new Passage(Room.Porch,111,404, Room.Garden,1038,650),
            new Passage(Room.DeepRoom,576,434, Room.Garden,1038,650),
            new Passage(Room.DeepRoom,882,409, Room.GrandmaBedroom,576,784)
        };
        static readonly Passage[] shortRoute = Array.FindAll(floorplan, edge =>
            (edge.a == Room.Kitchen && edge.b == Room.Dining) ||
            (edge.a == Room.Dining && edge.b == Room.Parlor) ||
            (edge.a == Room.Parlor && edge.b == Room.Hall));
        Passage[] ActiveHousePassages => !IsHouseMaze ? floorplan :
            ShiftedPassages ?? (storyDemo.shortHouse ? shortRoute : floorplan);

        Vector2 DoorPoint(Room from,Room to)
        {
            foreach(var edge in ActiveHousePassages){
                if(edge.a==from && edge.b==to)return edge.atA;
                if(edge.b==from && edge.a==to)return edge.atB;
            }
            throw new InvalidOperationException("No door between "+from+" and "+to);
        }
        Vector2 InsideDoor(Room from,Room to)
        {
            var threshold=DoorPoint(to,from);
            if(to==Room.Parlor){
                if(threshold.x > 750)return new Vector2(threshold.x,280);
                if(threshold.x < 270)return new Vector2(214,280);
                return new Vector2(576,740);
            }
            if(to==Room.Dining && threshold.y > 720)return new Vector2(575,739);
            if(to==Room.Hall && threshold.y < 400)return new Vector2(threshold.x,389);
            if(to==Room.Porch && from==Room.Foyer)return threshold+new Vector2(0,48);
            if(to==Room.Garden)return GardenEntry;
            return Vector2.MoveTowards(threshold,new Vector2(574,526),48);
        }
        Target HouseDoor(Room to,string label,Action use)
        {
            var p=DoorPoint(currentRoom,to);
            return new Target(p.x,p.y,label,use,Reach.DoorEnd);
        }
        void Cross(Room to)
        {
            Room from = currentRoom;
            bool leavingDadsDesk = InCafe63 && from == Room.Study && storyDemo.cafe.stage == CafeStage63.FoldReturn &&
                !storyDemo.cafe.leftDadAtDesk;
            if (InCafe63)
            {
                storyDemo.cafe.entryFrom = (int)from;
                if (leavingDadsDesk) storyDemo.cafe.leftDadAtDesk = true;
            }
            var feet=InsideDoor(currentRoom,to);
            if (IsHouseMaze)
            {
                toastLeft = 0;
                if (toast) toast.gameObject.SetActive(false);
            }
            SceneSounds.Door(sound, true, .23f);
            Enter(to, feet);
            closeDoorAt = Time.unscaledTime + .48f;
            Vector2 threshold = DoorPoint(to, from);
            var heading = World(feet) - World(threshold);
            motor.View.Look(heading.sqrMagnitude > .001f ? heading : Vector2.up);
            if (leavingDadsDesk) SaveKeepsake();
        }
        const string DinnerDoor="Through the dining room to the parlor";
        const string ClockHallDoor="Through the oak door to the clock hall";
        const string StudyDoor="Dad’s desk in the front bedroom";
        string DeliveryHint() => currentRoom==Room.Dining?DinnerDoor:currentRoom==Room.Parlor?ClockHallDoor:
            currentRoom==Room.Court || currentRoom==Room.DeepRoom?"Back to the inner hall":
            currentRoom==Room.GrandmaBedroom?"Back to the inner room":StudyDoor;
        void DeliveryDoors(List<Target> list)
        {
            void Way(Room to,string label)=>list.Add(HouseDoor(to,label,()=>Cross(to)));
            switch(currentRoom){
                case Room.Dining:
                    Way(Room.Parlor,DinnerDoor);
                    list.Add(HouseDoor(Room.Kitchen,"Back to the kitchen",()=>{storyDemo.step=Beat.Cookies;Cross(Room.Kitchen);}));
                    list.Add(Spot(544,495,"The fourth place setting",()=>Say("Grace",Expression.Warm,new[]{"There’s my little fork by the blue flowers. The plate still rocks. Grandma used to slip a bit of folded paper under the rim."})));
                    break;
                case Room.Parlor: Way(Room.Hall,ClockHallDoor);Way(Room.Dining,"Back to the dining table");break;
                case Room.Hall:
                    list.Add(HouseDoor(Room.Study,StudyDoor,()=>{storyDemo.step=Beat.GiveCake;Cross(Room.Study);}));
                    Way(Room.Parlor,"Back to the sitting room");Way(Room.Court,LightWellDoor);
                    Way(Room.DeepRoom,"Go into the inner room");break;
                case Room.DeepRoom:
                    Way(Room.Hall,"Back to the inner hall");
                    Way(Room.GrandmaBedroom,"Open Grandma’s bedroom door");break;
                case Room.GrandmaBedroom:
                    Way(Room.DeepRoom,"Back to the inner room");
                    list.Add(Spot(443,472,"Look at Grandma’s shawl",()=>Say("Grace",Expression.Warm,
                        new[]{"She keeps it right by her pillow. It’s always warm when she puts it around us."})));break;
                case Room.Court:
                    Way(Room.Hall,"Back to the inner hall");
                    list.Add(Spot(964,455,"Listen to the rain barrel",()=>Say("Grace",Expression.Quiet,new[]{"Two drops on the lid, then one inside. I can hear it from Dad’s desk when his window is open."})));break;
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
            storyDemo.dadPosition=Vector2.MoveTowards(storyDemo.dadPosition,end,dt*(storyDemo.photos>=2?130:151));
            if((storyDemo.dadPosition-end).sqrMagnitude>1)return;
            storyDemo.dadRoom=(int)next;storyDemo.dadPosition=InsideDoor(from,next);
            if(next!=currentRoom)return;
            shadowDad.enabled=true;PlaceShade(storyDemo.dadPosition);
            if(currentRoom==Room.DeepRoom && storyDemo.photos==2){loosePrint.sprite=Plate41(PhotoArt[2]);loosePrint.enabled=true;}
            shadowDad.GetComponent<FatherGait>().ResetPosition();shadowRoute.Clear();nextPath=0;
            lastSeenFeet=grace.Feet;lostSightTime=0;gracePeriod=.78f;
            PlayDoor(true, .32f);
        }

        void LivedInRoom(List<Target> list)
        {
            if(IsHouseMaze || storyDemo.step==Beat.Exit || currentRoom==Room.Garden)return;
            void Detail(int x,int y,string label,string memory)=>list.Add(Spot(x,y,label,()=>Say("Grace",Expression.Reflective,new[]{memory})));
            switch(currentRoom){
                case Room.Foyer: Detail(330,483,"Pencil marks on the jamb","There’s my height, then Dad’s. Grandma measured us both in our socks.");break;
                case Room.Porch: Detail(711,374,"The dry end of the bench","Only one end is dry. Grandma always left that place for me.");break;
                case Room.Bedroom:
                    if(storyDemo.step==Beat.Chase)Detail(460,519,"The patched rug","The blue patch is from Dad’s old coat. My feet make no sound here.");break;
                case Room.Parlor:
                    if(storyDemo.step==Beat.ToStudy)Detail(359,582,"The mended armrest","This is where her knitting caught. The repair is exactly the colour of her cardigan.");break;
                case Room.Hall:
                    if(storyDemo.step!=Beat.Chase){
                        list.Add(Spot(433,451,"Try the music box",()=>{
                            PlayPhrase(false);
                            Say("Grace",Expression.Warm,new[]{"It sticks on the third note. From his study Dad hums the fourth."});
                        }));
                        Detail(690,396,"The little blue scarf","Grandma always tucked the ends into my coat. One end still has my name sewn inside.");
                    }break;
            }
        }

        float houseShock,lanternTime,toolCooldown;
        bool IsHouseMaze=>storyDemo.step==Beat.Maze && storyDemo.houseMaze;
        const string LightWellDoor = "Open the glazed door to the light well";
        const string FalseLightWellDoor = "Try the glazed door";
        void BeginHouseMaze()
        {
            bool throughParlorDoor = currentRoom == Room.Hall && storyDemo.step == Beat.Window;
            storyDemo.houseMaze=true;storyDemo.shortHouse=true;storyDemo.step=Beat.Maze;storyDemo.cakeDelivered=true;
            storyDemo.houseMazePhase = 0;
            // Delivery already starts this cue. Crossing rooms must preserve its musical position.
            if (!music.Current || !music.Current.name.StartsWith("Maze-Part", StringComparison.Ordinal)) PlayMazeMusic();
            Vector2 next = DoorPoint(Room.Hall, Room.Parlor);
            if (throughParlorDoor) Cross(Room.Parlor);
            else Enter(Room.Hall, new Vector2(317,389));
            PlayLatch(throughParlorDoor ? DoorPoint(Room.Parlor, Room.Dining) : next);
            houseShock = .24f;
            Say("Grace",Expression.Concern,new[]{"It was light when I brought Dad his biscuit. I’ll follow the blue ribbon back to the kitchen."});
        }

        string HouseMazeObjective() => storyDemo.shortHouse ? currentRoom switch
        {
            Room.Hall => "Follow the runner to the sitting room.",
            Room.Parlor => "Go through the door with the blue ribbon.",
            Room.Dining when storyDemo.diningMemory == DiningMemory.None => "Listen at the west door or inspect the table settings.",
            Room.Study when storyDemo.answeredStudyDoor => "Open the door. Grandma’s on the other side.",
            Room.Study when storyDemo.heardStudyRain => "The rain keeps going. Listen at the door.",
            Room.Study => "Trace the tapping. Try the window or the door.",
            _ => "Open the kitchen door to find Grandma."
        } : storyDemo.tintRoom != 0 ? "Turn back through the entrance." :
            storyDemo.houseMazePhase > 0 ? ShiftedMazeObjective() : currentRoom switch
            {
                Room.Hall => "Follow the light by the runner.",
                Room.Parlor => "Find the door with the blue ribbon.",
                Room.Dining => "Listen at Grandma’s place.",
                _ => "Find the lit doorway."
            };
        void MazeDoors(List<Target> list)
        {
            if (storyDemo.shortHouse) { ShortHouseDoors(list); return; }
            if (ShiftedPassages != null) { ShiftedMazeTargets(list); return; }
            void Wrong(Room to,string label){
                if((storyDemo.lostDoors & (1<<(int)to))!=0)return;
                list.Add(HouseDoor(to,label,()=>{
                    storyDemo.tintRoom=(int)to+1;storyDemo.wrongTotal++;storyDemo.assistedMaze|=storyDemo.wrongTotal>=2;
                    Cross(to);houseShock=1;
                    if(storyDemo.wrongTotal==1){
                        Say("Grace",Expression.Surprise,new[]{"This is the wrong room. The floor is starting to shake. I’ll turn around and use the same door to get out, then try a different one."});
                    } else Notice(null,WrongRoomCue(to),2.9f);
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
                    Way(Room.Parlor,RunnerDoor);Wrong(Room.Court,FalseLightWellDoor);
                    Wrong(Room.Bedroom,"Under the quilted lintel");Wrong(Room.Study,"Try the clock door");break;
                case Room.Parlor:
                    Way(Room.Dining,RibbonDoor);Way(Room.Hall,"Back to the clock");
                    Wrong(Room.Foyer,"Follow the draught");break;
                case Room.Dining:
                    Wrong(Room.Kitchen,"Try the silent kitchen");
                    list.Add(Spot(544,495,TableClue,()=>FoldHouse(1,
                        "The spoon was here a moment ago. Now there’s a light under the west door.")));
                    Way(Room.Parlor,"Back along the runner");break;
                case Room.Kitchen: Return(Room.Dining);break;
                case Room.Foyer: Return(Room.Parlor);break;
                default: Return(Room.Hall);break;
            }
        }

        enum DiningMemory { None, AnsweredKnock, SteadiedPlate }
        SpriteRenderer cardAtPlace;
        string KnockPrompt => storyDemo.replyKnocks == 0 ? "Listen at the west door" :
            storyDemo.replyKnocks == 1 ? "Knock on the wood" : "Knock once more";

        void ShowDiningCard()
        {
            bool visible = IsHouseMaze && storyDemo.shortHouse && currentRoom == Room.Dining &&
                storyDemo.diningMemory == DiningMemory.SteadiedPlate;
            if (visible && !cardAtPlace)
            {
                cardAtPlace = Prop("Folded corner at Grace’s plate", Plate41("RecipeFold41"),
                    new Vector2(570,342),31,17);
                cardAtPlace.sortingOrder=ActorView.Depth(World(new Vector2(0,446)).y)+2;
                cardAtPlace.transform.rotation = Quaternion.Euler(0,0,-12);
                BindRoomLayer(cardAtPlace);
            }
            if (cardAtPlace) cardAtPlace.enabled = visible;
        }

        float lastLatchSound = float.NegativeInfinity;
        void SoundDiningLatch()
        {
            lastLatchSound = Time.time;
            PlayLatch(DoorPoint(Room.Dining,Room.Kitchen));
        }

        void ListenOrKnock()
        {
            if (storyDemo.replyKnocks == 0)
            {
                SoundDiningLatch();
                PauseBeat(.52f, () => {
                    SoundDiningLatch();
                    storyDemo.replyKnocks = 1;
                    ConfigureStoryRoom();
                    Say("Grace", Expression.Quiet, new[]{"Two soft taps, down by the latch. Grandma did that when her hands were full. I used to knock twice back."});
                });
                return;
            }
            lastLatchSound = Time.time;
            Play("RM_StoryTap", .26f);
            if (storyDemo.replyKnocks == 1)
            {
                storyDemo.replyKnocks = 2;
                ConfigureStoryRoom();
                Notice(null, "One knock. The wood trembles under my hand.", 2.4f);
                return;
            }
            RememberDiningRoom(DiningMemory.AnsweredKnock);
        }

        void ExamineRockingPlate()
        {
            Play("RM_StoryTap", .12f);
            Offer("The flowered plate rocks against the wood.", new[]{"Fold a corner from the recipe card", "Leave it for now"}, i => {
                if (i == 0) RememberDiningRoom(DiningMemory.SteadiedPlate);
            });
        }

        void RememberDiningRoom(DiningMemory memory)
        {
            storyDemo.diningMemory = memory;
            ConfigureStoryRoom();
            lanternTime = 6;
            PauseBeat(.48f, () => {
                SoundDiningLatch();
                string detail = memory == DiningMemory.SteadiedPlate
                    ? "I tuck the scrap under the rim. The plate settles. In the quiet I hear the little latch lift across the room."
                    : "Something lifts on the other side. For a second I expect to see her elbow pushing the door open.";
                Say("Grace", Expression.Quiet, new[]{detail}, SaveKeepsake);
            });
        }

        float studyHintWait;

        void ShortHouseDoors(List<Target> list)
        {
            void Way(Room to, string label) => list.Add(HouseDoor(to,label,()=>Cross(to)));
            switch (currentRoom)
            {
                case Room.Hall:
                    Way(Room.Parlor, RunnerDoor);
                    break;
                case Room.Parlor:
                    Way(Room.Hall, ClockHallDoor);
                    Way(Room.Dining, RibbonDoor);
                    break;
                case Room.Dining:
                    Way(Room.Parlor, "Back to the sitting room");
                    if (storyDemo.houseMazePhase != 0) break;
                    if (storyDemo.diningMemory == DiningMemory.None)
                    {
                        list.Add(HouseDoor(Room.Kitchen, KnockPrompt, ListenOrKnock));
                        list.Add(Spot(544,495,"Examine the flowered plate", ExamineRockingPlate));
                        list.Add(Spot(787,495,"Examine the plain plate", () =>
                            Say("Grace", Expression.Quiet, new[]{"This one sits flat. Dad’s fork is beside it. Mine was the little fork, by the flowers."})));
                        break;
                    }
                    list.Add(HouseDoor(Room.Kitchen, "Open the kitchen door", () =>
                        PauseBeat(.37f, () => {
                            storyDemo.houseMazePhase = 1;
                            Story41Log.Data.act2_wrong_door_seen=true;
                            Cross(Room.Study);
                            hud.Fade(0);
                        }, hud.Fade)));
                    break;
                case Room.Study:
                    list.Add(Spot(529, 423, "Look at the biscuit", () => Say("Grace", Expression.Concern,
                        new[] { "The star with the bent point. He was saving half for her. It’s still in one piece." })));
                    if (!storyDemo.answeredStudyDoor)
                    {
                        list.Add(Spot(385,480,WindowListen,ListenToRain));
                        list.Add(HouseDoor(Room.Dining, DoorListen, OpenDoorEcho));
                        break;
                    }
                    list.Add(HouseDoor(Room.Dining, ReturnFromEcho, () => {
                        Cross(Room.Dining);
                        storyDemo.step = Beat.Lamp;
                        ConfigureStoryRoom();
                        PlayLatch(DoorPoint(Room.Dining, Room.Parlor));
                        Say("Grandma",Expression.Concern,new[]{"Grace? Where are you... the latch won’t lift! Where did the kitchen go?!"});
                    }));
                    break;
            }
        }
        static string WrongRoomCue(Room room) => room switch {
            Room.Court => "The light well is folding inward. The way back is still open.",
            Room.Bedroom => "The quilt ripples. The wall behind it bends with the cloth.",
            Room.Study => "The shelves slip down in strips. The doorway holds.",
            Room.Kitchen => "Heat curls the tiles. Find the cool air at the threshold.",
            _ => "The floor splits along its seams. Back through the door."
        };
        readonly List<SpriteRenderer> thresholdLights=new List<SpriteRenderer>();
        readonly List<Target> thresholdTargets = new List<Target>();
        SpriteRenderer parlorRibbon, grandmaBedroomDoor;
        SpriteRenderer lightWellDoor, lightWellSill;
        void RefreshThresholdLights()
        {
            SetLightWellDoorArt();
            if (!grandmaBedroomDoor && currentRoom == Room.DeepRoom)
            {
                grandmaBedroomDoor = Prop("Grandma’s bedroom door", RoomLayout59.Image("InteriorDoor"), new Vector2(882, 280), 110, 194);
                grandmaBedroomDoor.sortingOrder = 2;
            }
            if (grandmaBedroomDoor) grandmaBedroomDoor.enabled = currentRoom == Room.DeepRoom;
            thresholdTargets.Clear();
            foreach(var item in targets){
                if(item.Kind!=Reach.DoorEnd && item.Kind!=Reach.Threshold)continue;
                thresholdTargets.Add(item);
            }
            if(!glow)glow=GlowSprite();
            while(thresholdLights.Count<thresholdTargets.Count)
                thresholdLights.Add(Prop("Light beneath threshold",glow,Vector2.zero,53,12));
            for(int i=0;i<thresholdLights.Count;i++){
                var light=thresholdLights[i];light.enabled=i<thresholdTargets.Count;
                if(!light.enabled)continue;
                var target = thresholdTargets[i];
                light.transform.position=World(RoomLayout59.DoorSill(currentRoom.ToString(),target.Feet));light.sortingOrder=5;
                bool side=(currentRoom==Room.Dining || currentRoom==Room.Porch) && target.Feet.x<140;
                light.transform.rotation=Quaternion.Euler(0,0,side?90:0);
                bool outside = target.Label == LightWellDoor || target.Label == LightWellFoldDoor ||
                    (storyDemo.step==Beat.Chase && (currentRoom==Room.Parlor || currentRoom==Room.Foyer) &&
                     target.Feet==DoorPoint(currentRoom,currentRoom==Room.Parlor?Room.Foyer:Room.Porch));
                bool intended = storyDemo.step == Beat.Displaced65 ? target.Label != QuietDisplacedDoor :
                    !IsHouseMaze || IsMazeGuide(target);
                light.color=outside?new Color(.54f,.83f,.94f,.85f):intended?
                    new Color(.98f,.80f,.49f,.86f):new Color(.55f,.60f,.67f,.36f);
            }
            if (!parlorRibbon && cemeteryRibbon)
                parlorRibbon = Prop("Blue ribbon on the dining room door", cemeteryRibbon, new Vector2(230, 207), 24, 25);
            if (parlorRibbon) parlorRibbon.enabled = IsHouseMaze && currentRoom == Room.Parlor &&
                thresholdTargets.Exists(target => target.Label == RibbonDoor);
        }

        static bool IsMazeGuide(Target target) => target.Label == RunnerDoor || target.Label == RibbonDoor ||
            target.Label == StudyFoldDoor || target.Label == ClockFoldDoor || target.Label == LightWellFoldDoor ||
            target.Label == ParlorFoldDoor || target.Label == "Listen at the west door" || target.Label == "Knock on the wood" ||
            target.Label == "Knock once more" || target.Label == "Open the kitchen door" ||
            target.Label == DoorListen || target.Label == ReturnFromEcho || target.Label.StartsWith("Retreat", StringComparison.Ordinal);

        void SetLightWellDoorArt()
        {
            if (!lightWellDoor && (currentRoom == Room.Hall || currentRoom == Room.Court))
            {
                var atlas = LoadTexture("LightWellDoorway");
                float unit = atlas.width / 1774f;
                Sprite Slice(float x, float y, float w, float h) => InventorySprite(atlas,
                    new Rect(x * unit, atlas.height - (y + h) * unit, w * unit, h * unit));
                lightWellDoor = Prop("Glazed door to the light well", Slice(157, 12, 441, 862), new Vector2(956, 209), 122, 246);
                lightWellSill = Prop("Light well stone threshold", Slice(961, 378, 666, 150), new Vector2(576, 805), 151, 34);
                lightWellDoor.sortingOrder = 2;
                lightWellSill.sortingOrder = 2;
            }
            if (lightWellDoor) lightWellDoor.enabled = currentRoom == Room.Hall;
            if (lightWellSill) lightWellSill.enabled = currentRoom == Room.Court;
        }
        bool AtFloweredPlate => IsHouseMaze && storyDemo.shortHouse && currentRoom == Room.Dining &&
            storyDemo.houseMazePhase == 0 && storyDemo.diningMemory == DiningMemory.None && Within(new Vector2(544,495),80);

        string ToolLabel(string name)
        {
            if (name == "Folded recipe card" && AtFloweredPlate) return "Steady the plate";
            if(name=="Folded recipe card" && (IsHouseMaze || CarryingCake))return "Trace the route";
            if((name=="Grandma’s star stamp" || name=="Blue ribbon") && IsHouseMaze)return "Feel the edge";
            if(storyDemo.step==Beat.Chase && (name=="Music box & key" || name==PhotoTitles[0]))return name==PhotoTitles[0]?"Show Dad":"Play a phrase";
            if (name == "Grandma’s star stamp" && AtBakingTable)
                return storyDemo.flourTicket ? "Check your palm" : "Stamp your palm";
            if (name == "Dad’s notes" && storyDemo.noteRead && !IsHouseMaze && storyDemo.step != Beat.Chase) {
                if (!string.IsNullOrEmpty(storyDemo.spoonCaption)) return "Read your caption";
                if (AtDadsDesk) return "Caption the sketch";
            }
            if (name == PhotoTitles[1] && CanFrameBench)
                return Within(BirdbathSpot, 86) ? "Line up the photo" : "Study the frame";
            return null;
        }
        void UseHouseTool(string name)
        {
            if (name == "Folded recipe card" && AtFloweredPlate) { ExamineRockingPlate(); return; }
            if (name == "Grandma’s star stamp" && AtBakingTable) { StampFlourTicket(); return; }
            if (name == "Dad’s notes" && ToolLabel(name) != null) { CaptionSpoon(); return; }
            if (name == PhotoTitles[1] && CanFrameBench) { FrameBenchPhoto(); return; }
            if(toolCooldown>0){Notice(null,"Give it a moment.",1.4f);return;}
            if(IsHouseMaze){
                lanternTime=7;toolCooldown=9;
                string clue = storyDemo.tintRoom != 0 ? "One set of footprints leads back to the door." : HouseMazeObjective();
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
            var closed=storyDemo.lostDoors;
            bool Lost(Room r)=>storyDemo.houseMazePhase == 0 && (closed & (1<<(int)r))!=0;
            roomMaterial.SetVector("_Sealed",new Vector4(Lost(Room.Study)?1:0,Lost(Room.Bedroom)?1:0,Lost(Room.Foyer)?1:0,Lost(Room.Kitchen)?1:0));
            PaintRoomLayers();
            if(IsHouseMaze)
                for (int i = 0; i < thresholdTargets.Count; i++)
                {
                    var target = thresholdTargets[i];
                    float range = IsMazeGuide(target) ? 530 : lanternTime > 0 ? 395 : 200;
                    var light = thresholdLights[i];
                    light.enabled = Vector2.Distance(feet, target.Feet) < range;
                    if (currentRoom == Room.Dining && storyDemo.shortHouse && storyDemo.houseMazePhase == 0 &&
                        (target.Label == KnockPrompt || target.Label == "Open the kitchen door"))
                    {
                        float pulse = 1 - Mathf.Clamp01((Time.time - lastLatchSound) / .42f);
                        var resting = storyDemo.diningMemory == DiningMemory.None
                            ? new Color(.54f,.65f,.72f,.42f) : new Color(.98f,.80f,.49f,.90f);
                        light.color = Color.Lerp(resting, new Color(1,.89f,.68f,1), pulse);
                    }
                }
        }
    }
}
