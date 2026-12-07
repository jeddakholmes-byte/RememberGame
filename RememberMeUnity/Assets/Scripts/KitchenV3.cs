using System;
using System.Collections.Generic;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        enum Beat { Opening, Lids, Cookies, Window, Maze, Search, Name, Garden, LastSong, Goodbye, Photograph, Sit, End, Cooperate, Lamp, Chase, Exit, ToStudy, GiveCake, ReturnFromDad, Cafe, Displaced65, Glasshouse65 }
        [Serializable] sealed class StoryProgress
        {
            public Beat step;
            public CafeState63 cafe;
            public int matched, crossing, photos, touches, wrongHere, wrongTotal;
            public bool called, noteRead, lookedBack, ribbon, cardsSeen, assistedMaze, packed, copied, songPlayed, foundPhoto;
            public bool newPassages, cakeDelivered, leftThroughPorch, chaseForkSeen, enteredBedroomChase;
            public int sealedWings, fadingWing, mazeMemories;
            public bool expandedCareMaze71;
            public bool houseMaze, shortHouse, alarmRaised, dadTracked;
            public int lostDoors, tintRoom, dadRoom;
            public int houseMazePhase;
            public DiningMemory diningMemory;
            public int replyKnocks;
            public bool heardStudyRain, answeredStudyDoor;
            public Vector2 dadPosition;
            public string firstChoice="", comfortChoice="", endingChoice="";
            public bool stayedLittle, dadCalmed;
            public bool flourTicket, framedBench;
            public string spoonCaption;
            public int displacedPasses65;
            public bool memoryMaze65;
            public int displacedGuidance70;
        }

        StoryProgress storyDemo = new StoryProgress();
        bool InNewStory => storyDemo.step != Beat.Opening;
        bool StoryFollowing => storyDemo.step==Beat.Exit;
        Sprite[] storyDadFaces;
        [SerializeField] Sprite studyDeskArt, studyRugArt, deskBookArt;
        SpriteRenderer dadInRoom, deskNotes, storyChair, waitingBox, studyDesk, studyRug, notebook, photoOnShelf, boxOnTable;
        Sprite endPlate;
        SpriteRenderer[] draftScraps;
        AudioClip firstPhrase, fullPhrase;
        AudioSource musicBoxVoice, musicBoxTail;
        float musicBoxTime, musicBoxStart;
        const string PantryStation = "Grandma's covered tins";
        string BakingStation => baking == 0 ? "Stir at the mixing bowl" :
            baking == 1 ? "Shape biscuits on the blue tray" : baking == 2 ? "Stamp and bake by the oven" : "Taste a biscuit at the table";
        string StoryObjective()
        {
            if (InCafe63) return CafeOrdersActive63 ? CafeOrdersGoal63() : CafeHouseGoal63();
            switch (storyDemo.step)
            {
                case Beat.Lids: return "Find three pantry pairs.";
                case Beat.Cooperate: return BakingStation + ".";
                case Beat.Cookies: return "Take the star biscuit to Dad.";
                case Beat.ToStudy: return DeliveryHint();
                case Beat.GiveCake: return "Give Dad the star biscuit.";
                case Beat.ReturnFromDad: return "Take Dad’s clue back to Grandma.";
                case Beat.Window: return "Take the same way back to the kitchen.";
                case Beat.Displaced65: return NeedsDisplacedLesson ? "Listen at the marked door" : "Follow Grandma’s tune through the marked door";
                case Beat.Glasshouse65: return "Say goodbye to Grandma.";
                case Beat.Maze: return storyDemo.memoryMaze65 ?
                    NextMazeMemory() == MazeLandmarks.Length ? "Follow the tune to the glasshouse door." :
                    "Find the " + MazeLandmarks[NextMazeMemory()].ToLowerInvariant() + "." :
                    IsHouseMaze ? HouseMazeObjective() : "Find the lit doorway at the end of the passage.";
                case Beat.Lamp: return "Follow Grandma’s voice into the parlor.";
                case Beat.Search: return storyDemo.called?"Follow Grandma’s call.":"Look at Dad’s desk.";
                case Beat.Chase: return PursuitObjective();
                case Beat.Exit: return "Follow Grandma to the glasshouse.";
                case Beat.Name: return "Write a name for the box.";
                case Beat.Garden: return "Walk to Grandma’s bench.";
                case Beat.LastSong: return "Wind the music box.";
                case Beat.Goodbye: return "Return to the glasshouse door.";
                case Beat.Photograph: return storyDemo.foundPhoto ? "Take the photograph to Dad in the sitting room." : "Lift the blue cloth.";
                case Beat.Sit: return "Show Dad the photograph.";
                case Beat.End: return "The end.";
                default: return "Remember Me";
            }
        }

        string ChapterThought()
        {
            switch (storyDemo.step)
            {
                case Beat.Opening when chapter == Chapter.Bedroom: return "I brought Grandma’s box home in my coat. I want to look inside.";
                case Beat.Lids: return "Two covered tins for each ingredient. Grandma said she chose blue for sugar.";
                case Beat.Cooperate: return baking switch
                {
                    0 => "The wooden spoon on Dad’s card looks just like the one by the mixing bowl.",
                    1 => "Grandma’s blue tray is by the fridge. I can put the dough there.",
                    3 => "The biscuits are cooling on the little table. Grandma always tries the smallest first.",
                    _ => "The dough needs its stars. We always press them beside the oven."
                };
                case Beat.ToStudy when currentRoom == Room.Parlor: return "Through the oak door to the clock hall. Dad’s desk is off that hall.";
                case Beat.Maze when storyDemo.shortHouse && currentRoom == Room.Study:
                    return "I came in through the dining room. If I turn around, will the door still take me back?";
                case Beat.Lamp: return "That was Grandma. Her voice came from the sitting room.";
                case Beat.Chase when currentRoom == Room.Parlor && storyDemo.photos == 0:
                    return "If I crouch by the sofa (C), I can reach the paper when his shoes pass. Or I can call him from the porch.";
                case Beat.Chase when currentRoom == Room.Hall && storyDemo.photos == 1:
                    return PrintClearOfDad ? "The paper’s loose under the far door. I’ll ease it out now." :
                        melodyTime > 0 ? "I’ll wait for him to turn to the music. Then I can reach the far door." :
                        "Dad always turns when Grandma’s tune starts. The key is on the little table.";
                case Beat.Chase when currentRoom == Room.DeepRoom && storyDemo.photos == 2 && handAction == HandAction.None:
                    return "He’s holding the last photo. If I stand beside Grandma, he’ll see who I’m calling him to.";
                case Beat.Goodbye: return "Grandma said to leave the gate ajar. I can look back there, if I want to.";
                case Beat.Photograph: return "She said the floury one was mine. I’ll look under the blue cloth.";
                default: return Objective();
            }
        }

        void BeginStoryKitchen()
        {
            OpenCafe63();
        }

        Target Spot(int x, int y, string label, Action use) => new Target(x,y,label,use,Reach.Spot);
        Target LowerDoor(string label, Action use) => new Target(576,790,label,use,Reach.Threshold);
        Target FrontDoor(float x,string label, Action use) =>
            new Target(x,catalog.rooms[(int)currentRoom].top+17,label,use,Reach.DoorEnd);
        SpriteRenderer FatherFigure(string name,Vector2 feet,float height)
        {
            var renderer=RoomProp(name,"FatherV3",feet,height,height);
            float scale=renderer.transform.localScale.y;
            renderer.transform.localScale=new Vector3(scale,scale,1);
            return renderer;
        }
        void Travel(Room room, int x, int y) => Enter(room,new Vector2(x,y));

        void ConfigureStoryRoom()
        {
            ShowBakingProps(currentRoom == Room.Kitchen && storyDemo.step == Beat.Cooperate);
            ShowDiningCard();
            ClearCafeOrders63();
            ClearCafeHouse63();
            if (!InNewStory) return;
            if (storyDadFaces == null)
            {
                storyDadFaces = Act1Game.LoadDadExpressions();
                var smile = Resources.Load<Sprite>("ExpressionSheets/DadWarm77");
                if (smile) storyDadFaces[(int)Expression.Warm] = smile;
            }
            if (!dadInRoom)
            {
                dadInRoom = FatherFigure("Dad by the chair",new Vector2(665,486),DadHeight);
                FatherGait.Attach(dadInRoom).Footfall += PlayDadStep;
                deskNotes = RoomProp("Paper from the desk", "NotesV3", new Vector2(490,404), 77,47);
                storyChair = RoomProp("Dad's chair", "ChairV3", new Vector2(674,484), 105,112);
                draftScraps = new SpriteRenderer[3];
                for (int i=0;i<3;i++)
                {
                    var feet=new Vector2(543+i*23,462+(i%2)*16);
                    draftScraps[i]=Prop("Discarded draft "+(i+1),deskNotes.sprite,feet,14+i*2,11+i);
                    draftScraps[i].transform.rotation=Quaternion.Euler(0,0,-26+i*37);
                }
                studyDesk = Prop("Dad's writing desk", studyDeskArt,new Vector2(481,399),186,115);
                studyRug = Prop("Worn study rug",studyRugArt,new Vector2(586,528),317,143);
                studyRug.sortingOrder=1;
                notebook = Prop("Dad's pocket notebook",deskBookArt,new Vector2(452,312),48,30);
                notebook.sortingOrder=studyDesk.sortingOrder+1;
                deskNotes.transform.position=World(new Vector2(507,321));
                deskNotes.sortingOrder=studyDesk.sortingOrder+2;
                photoOnShelf=RoomProp("Grace's kitchen snapshot","Photograph",new Vector2(281,327),46,34);
                boxOnTable=RoomProp("Grandma's music box","Parcel",new Vector2(860,521),54,41);
                waitingBox = RoomProp("The empty wooden box", "Parcel", new Vector2(743,366), 58,45);
            }
            nearby = null;
            if (InCafe63) { ConfigureCafe63(); return; }
            var list = new List<Target>();
            var step = storyDemo.step;
            grandmaTarget = null;
            ShowPantryTable(currentRoom == Room.Kitchen && step == Beat.Lids);
            if (step == Beat.Displaced65) DisplacedTargets65(list);
            else if (step == Beat.Glasshouse65)
                list.Add(Spot(576,653,"Say goodbye to Grandma",SayGlasshouse65));
            else if (currentRoom == Room.Kitchen && !IsHouseMaze)
            {
                if (step == Beat.Lids)
                {
                    foreach (var approach in PantryApproaches)
                        list.Add(Spot(approach.x, approach.y, PantryStation, OpenLids));
                }
                if (step == Beat.Cooperate)
                {
                    if (baking == 3)
                    {
                        foreach (var point in PantryApproaches)
                            list.Add(Spot(point.x, point.y, BakingStation, TasteCooledBiscuit));
                    }
                    else
                    {
                        int x = baking == 0 ? 677 : baking == 1 ? 895 : 508;
                        list.Add(Spot(x, 374, BakingStation, KitchenChoice));
                    }
                }
                list.Add(new Target(975,339,"Old baking tray",InspectOldTray));
                list.Add(new Target(585,339,"Blue ribbon on the sugar",()=>{storyDemo.ribbon=true;Say("Grandma",Expression.Warm,new[]{"I can find the sugar from across the room. He let me pick the colour."});}));
                list.Add(new Target(761,339,"One-step picture cards",()=>{storyDemo.cardsSeen=true;Say("Grace",new[]{"A spoon on one card, a tray on the next. There’s an old pencil mark where somebody rubbed out the spoon."});}));
                list.Add(grandmaTarget=new Target(625,397,"Talk to Grandma",()=>{if(step==Beat.Cooperate) Say("Grace",Expression.Quiet,new[]{BakingStation + ". Grandma can help me there."}); else Say("Grandma",Expression.Warm,new[]{"We burned the first tray at the school fair. Your dad ate one anyway."});},Reach.Character));
                list.Add(LowerDoor("Kitchen doorway",()=>{
                    if(step!=Beat.Cookies){Say("Grace",new[]{"I promised to help Grandma finish the star biscuits."});return;}
                    WaveGoodbyeFromKitchen();
                }));
            }
            else if(step==Beat.ToStudy)
            {
                DeliveryDoors(list);
            }
            else if(step==Beat.GiveCake || step==Beat.ReturnFromDad)
            {
                if(step==Beat.GiveCake) list.Add(Spot(581,453,"Give Dad the star biscuit",HandDadTheCake));
                else list.Add(LowerDoor("Return to the kitchen",LeaveDadAtHisDesk));
                list.Add(Spot(490,433,"Unfold Dad's notes",UnfoldDadNotes));
            }
            else if(step==Beat.Window)
                list.Add(HouseDoor(Room.Parlor,"Retrace the route past the sitting room",BeginHouseMaze));
            else if(IsHouseMaze)
                MazeDoors(list);
            else if(step==Beat.Maze)
                list.Add(new Target(passageExit.x,passageExit.y,"Open the glasshouse door",
                    storyDemo.memoryMaze65 ? LeaveRememberingMaze65 : LeavePassageMaze,Reach.DoorEnd));
            else if(step==Beat.Lamp)
                list.Add(HouseDoor(Room.Parlor,"Follow the voice into the parlor",()=>StartChase(Room.Parlor)));
            else if(step==Beat.Chase || step==Beat.Exit) ChaseTargets(list);
            else if (currentRoom == Room.Garden)
            {
                if (CanFrameBench)
                    list.Add(Spot(BirdbathSpot.x, BirdbathSpot.y, storyDemo.cafe != null ? BirdbathMemory63 : "Line up the bench photo", FrameBenchPhoto));
                if (step != Beat.Goodbye)
                    list.Add(Spot(GardenBenchSpot.x, GardenBenchSpot.y,
                        step==Beat.Name || step==Beat.LastSong ? "Continue beside Grandma" : "Sit on the bench", GardenBench));
                else
                {
                    list.Add(Spot(GardenBenchSpot.x, GardenBenchSpot.y, "Look back at Grandma", LookBackFromGarden));
                    list.Add(new Target(GardenGateSpot.x, GardenGateSpot.y, "Garden gate", GardenGate, Reach.DoorEnd));
                }
            }
            else if (step==Beat.Photograph)
            {
                if (!storyDemo.foundPhoto)
                    list.Add(new Target(411,487,"Take the kitchen photograph",TakeEndPhoto,Reach.Object));
                else if (currentRoom == Room.Bedroom)
                    list.Add(HouseDoor(Room.Hall, "Take the photograph to the hall", () => CarryEndPhotoTo(Room.Hall)));
                else if (currentRoom == Room.Hall)
                {
                    list.Add(HouseDoor(Room.Bedroom, "Back to the bedroom", () => CarryEndPhotoTo(Room.Bedroom)));
                    list.Add(HouseDoor(Room.Parlor, "Go to Dad’s lamp", () =>
                    {
                        storyDemo.step = Beat.Sit;
                        CarryEndPhotoTo(Room.Parlor);
                    }));
                }
            }
            else if (step==Beat.Sit)
                list.Add(Spot(349,609,"Sit beside Dad",SitWithDad));
            if (step==Beat.Sit || step==Beat.End) AddSofaPrint63(list);
            if (step != Beat.Displaced65 && step != Beat.Glasshouse65 && !InPassages) LivedInRoom(list);
            targets=list.ToArray();
            RefreshThresholdLights();

            string phase=step==Beat.Window || step==Beat.Maze || step==Beat.Lamp || step==Beat.Displaced65?"maze":
                step==Beat.ToStudy || step==Beat.GiveCake || step==Beat.ReturnFromDad?"dad_interlude":currentRoom==Room.Kitchen?"kitchen":
                currentRoom==Room.Garden?"garden":step==Beat.Sit || step==Beat.End || step==Beat.Photograph?"epilogue":"chase";
            Story41Log.Phase(phase);
            bool withGrandma=(currentRoom==Room.Kitchen && !IsHouseMaze && step!=Beat.Displaced65) ||
                (currentRoom==Room.DeepRoom && (step==Beat.Chase || step==Beat.Exit));
            withGrandma|=StoryFollowing;
            grandma.View.gameObject.SetActive(withGrandma);
            grandma.Renderer.enabled=grandmaShadow.enabled=withGrandma;
            grandmaFeet.enabled=withGrandma && !StoryFollowing;
            if(withGrandma && currentRoom==Room.DeepRoom) PutGrandma(step==Beat.Exit?495:581,429);
            if(StoryFollowing && currentRoom!=Room.DeepRoom)PutGrandma((int)grace.Feet.x,(int)grace.Feet.y);
            bool dadAtDesk=step==Beat.GiveCake || step==Beat.ReturnFromDad;
            dadInRoom.enabled=dadAtDesk || step==Beat.Sit || step==Beat.End || (step==Beat.Exit && currentRoom==Room.DeepRoom);
            if(dadAtDesk){
                dadInRoom.transform.position=World(new Vector2(571,430));
                dadInRoom.sortingOrder=ActorView.Depth(dadInRoom.transform.position.y);
            }
            storyChair.enabled=currentRoom==Room.Study;
            foreach(var scrap in draftScraps) scrap.enabled=currentRoom==Room.Study;
            deskNotes.enabled=studyDesk.enabled=studyRug.enabled=notebook.enabled=currentRoom==Room.Study;
            photoOnShelf.enabled=boxOnTable.enabled=waitingBox.enabled=false;
            if(step==Beat.Sit || step==Beat.End)SeatDad();
            hud.Picture(null);
            ConfigureChaseProps();
            dadInRoom.GetComponent<FatherGait>().ResetPosition();
            SetSolid(studyDesk,currentRoom==Room.Study,new Rect(408,353,145,37));
            SetSolid(storyChair,currentRoom==Room.Study,new Rect(635,455,80,18));
            SetSolid(hallDesk,currentRoom==Room.Hall,new Rect(373,397,119,23));
            SetSolid(hallBench,currentRoom==Room.Hall,new Rect(640,346,104,26));
            Physics2D.SyncTransforms();
        }

        Sprite StoryPlate(string name)
        {
            var tex=LoadTexture(name);
            return InventorySprite(tex,new Rect(0,0,tex.width,tex.height));
        }
        void PutGrandma(int x,int y)
        {
            grandma.Feet=new Vector2(x,y); grandma.View.transform.position=World(grandma.Feet);
            grandma.View.Look(Vector2.down);
        }
        bool IsStoryGuide(Target t)
        {
            if (InCafe63 && currentRoom == Room.Kitchen)
            {
                if (Order63.stage == CafeStage63.CafeOpen) return t.Label == "Put up the café sign";
                if (Order63.stage == CafeStage63.CafeBake)
                    return t.Label == (Order63.portions == 3 ? "Bake our biscuits" : Counter63);
            }
            if (storyDemo.step==Beat.Photograph && storyDemo.foundPhoto)
                return t.Label is "Take the photograph to the hall" or "Go to Dad’s lamp";
            if (storyDemo.step==Beat.Lids) return t.Label==PantryStation;
            if (storyDemo.step==Beat.Cookies) return t.Kind==Reach.Threshold;
            if (storyDemo.step==Beat.ToStudy) return t.Label==DeliveryHint();
            if (storyDemo.step==Beat.GiveCake) return t.Label=="Give Dad the star biscuit";
            if (storyDemo.step==Beat.ReturnFromDad) return t.Label=="Return to the kitchen";
            if (storyDemo.step==Beat.Displaced65) return t.Label != QuietDisplacedDoor;
            if (storyDemo.step==Beat.Goodbye) return t.Label=="Garden gate";
            if (currentRoom==Room.Garden) return t.Label=="Sit on the bench" || t.Label=="Continue beside Grandma";
            if(storyDemo.step==Beat.Cooperate) return t.Label==BakingStation;
            if (IsHouseMaze) return IsMazeGuide(t) || t.Label == TableClue || t.Label == StudyFoldClue ||
                t.Label == CourtFoldClue || t.Label == FinalFoldClue;
            if(storyDemo.step==Beat.Maze || storyDemo.step==Beat.Chase) return false;
            return true;
        }
        void DrawStoryProps()
        {
            if (!InNewStory) return;
            PaintPassageLight();
            PaintHouseLight();
            if (storyDemo.step==Beat.Chase){
                float decay=storyDemo.dadCalmed?.04f:storyDemo.photos==prints.Length?.23f:.63f-.08f*storyDemo.photos;
                roomMaterial.SetFloat("_Decay",decay*(1-reunionFocus));
            }
            if (!revealingDad && reunionFocus>0) reunionFocus=Mathf.MoveTowards(reunionFocus,0,Time.deltaTime/.85f);
            if (storyDemo.step==Beat.Search) roomMaterial.SetFloat("_Decay",.24f);
        }

        Sprite cakeIcon;
        Sprite CakeIcon()
        {
            if(cakeIcon) return cakeIcon;
            var target=RenderTexture.GetTemporary(128,96,0,RenderTextureFormat.ARGB32);
            var previous=RenderTexture.active;
            try{
                RenderTexture.active=target;GL.Clear(false,true,Color.clear);
                plateMaterial.SetFloat("_Cake",1);
                Graphics.Blit(Texture2D.whiteTexture,target,plateMaterial);
                var image=new Texture2D(128,96,TextureFormat.RGBA32,false);
                image.ReadPixels(new Rect(0,0,128,96),0,0);image.Apply();
                cakeIcon=Sprite.Create(image,new Rect(0,0,128,96),new Vector2(.5f,.5f));
            }finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);}
            return cakeIcon;
        }
        float cakePass;
        bool CarryingCake => InCafe63 ? storyDemo.cafe.stage == CafeStage63.CafeDelivery && !storyDemo.cafe.biscuitDelivered : !storyDemo.cakeDelivered && (storyDemo.step==Beat.Cookies || storyDemo.step==Beat.ToStudy || storyDemo.step==Beat.GiveCake);

        static readonly Vector2Int BirdbathSpot = new Vector2Int(842, 490);
        bool AtBakingTable => currentRoom == Room.Kitchen && !IsHouseMaze &&
            (storyDemo.step == Beat.Lids || storyDemo.step == Beat.Cooperate || storyDemo.step == Beat.Cookies);
        bool AtDadsDesk => currentRoom == Room.Study &&
            (storyDemo.step == Beat.GiveCake || storyDemo.step == Beat.ReturnFromDad);
        bool CanFrameBench => currentRoom == Room.Garden && storyDemo.step == Beat.Garden &&
            !storyDemo.packed && (storyDemo.cafe != null ? storyDemo.cafe.sawBenchPrint : storyDemo.photos >= 2 || storyDemo.leftThroughPorch);

        void SaveKeepsake() => SaveKeepsake(true);

        void SaveKeepsake(bool announce)
        {
            if (chapterPreview || resumingChapter || dialogueReplay.Replaying) return;
            bool saved = StoreChapterSlot(GameSaveSlots.Auto);
            if (announce || !saved) hud.AutosaveNotice(saved);
        }

        void InspectOldTray()
        {
            Say("Grandma", Expression.Warm, new[]{"See that dent on the rim? Your dad dropped it when he was four. Years later I burnt a whole tray for the bake sale. He still ate every crunchy last one."}, () => {
                if (AtBakingTable)
                    Offer("A little flour clings to the rim.", new[]{storyDemo.flourTicket ? "Look at your palm" : "Dust the star stamp", "Leave the tray"}, i => {
                        if (i == 0) StampFlourTicket();
                    });
            });
        }

        void StampFlourTicket()
        {
            if (storyDemo.flourTicket)
            {
                Say("Grace", Expression.Warm, new[]{"I curl my fingers around the star. One point is already rubbing off."});
                return;
            }
            hud.Picture(Plate41("StarSeal41"));
            Play("RM_StoryTap", .14f);
            Say("Grace", Expression.Warm, new[]{"I dust the stamp with flour and press it to my palm. Five white points."}, () => {
                hud.Picture(null);
                Say("Grandma", Expression.Warm, new[]{"One taste-tester’s ticket. Your dad used to hold out both hands. Thought that meant two biscuits."}, () => {
                    storyDemo.flourTicket = true;
                    SaveKeepsake();
                });
            });
        }

        void UnfoldDadNotes()
        {
            if (storyDemo.noteRead) { CaptionSpoon(); return; }
            storyDemo.noteRead = true;
            Say("Dad", Expression.Quiet, new[]{"She kept losing her place. She said, “Draw me the bit we’re doing now.” Took me three tries to draw a spoon that didn’t look like a shovel.",
                "Here’s the first try. You can give it a title if you like. Pencil’s by your elbow."});
        }

        void CaptionSpoon()
        {
            if (!string.IsNullOrEmpty(storyDemo.spoonCaption))
            {
                Say("Grace", Expression.Warm, new[]{"Under Dad’s first drawing, in my handwriting: “" + storyDemo.spoonCaption + ".”"});
                return;
            }
            Offer("What will you write under Dad’s first sketch?", new[]{"Wooden spoon", "Very small shovel", "Put the pencil down"}, i => {
                if (i == 2) return;
                storyDemo.spoonCaption = i == 0 ? "Wooden spoon" : "Very small shovel";
                Say("Dad", Expression.Warm, new[]{i == 0 ? "A spoon! Would you sign that as well? I may need a witness."
                    : "Pass me the little shovel, then. We’ve got a whole bowl of sugar to dig through."}, SaveKeepsake);
            });
        }

        void FrameBenchPhoto()
        {
            if (!Within(BirdbathSpot, 86))
            {
                Say("Grace", Expression.Reflective, new[]{"From here the bench looks too small. What if I stood by the stone birdbath?"});
                return;
            }
            if (storyDemo.cafe != null)
            {
                if (!CanFrameBench) return;
                if (storyDemo.framedBench)
                {
                    Say("Grace",Expression.Reflective,new[]{"There's her branch. From here it still rests just over her shoulder."});
                    return;
                }
                Say("Grace",Expression.Reflective,new[]{"There it is. That fork in the branch, just over her shoulder. It looks the way I remember it from Dad's sofa."}, () =>
                    Say("Grandma",Expression.Warm,new[]{"Your dad balanced the camera on this birdbath. I patted the seat twice so he'd hurry. Poor love, he got his sleeve wet reaching for the timer."}, () => {
                        storyDemo.framedBench=true;
                        SaveKeepsake();
                    }));
                return;
            }
            hud.Picture(Plate41(PhotoArt[1]));
            Say("Grace", Expression.Reflective, new[]{storyDemo.framedBench ? "There. The same bend in the branch, just above her shoulder."
                : "I lift the photo until the bend in the pear branch lines up. Grandma’s left a whole seat empty."}, () => {
                hud.Picture(null);
                if (storyDemo.framedBench) return;
                Say("Grandma", Expression.Warm, new[]{"Your dad balanced the camera on that birdbath. I patted the seat twice so he’d hurry. Poor love, he got his sleeve wet reaching for the timer."}, () => {
                    storyDemo.framedBench = true;
                    SaveKeepsake();
                });
            });
        }

        void HandDadTheCake()
        {
            grace.View.Look(World(new Vector2(571,430)-grace.Feet));
            Say("Grace",Expression.Warm,new[]{"Dad, fresh star biscuits! Grandma pressed the star herself—she said the crooked one is just for you."},()=>
                PauseBeat(1.25f,()=>{
                    storyDemo.cakeDelivered=true; cakePass=0;
                    Story41Log.Data.act2_biscuit_delivered=true;
                    storyDemo.step=Beat.ReturnFromDad;ConfigureStoryRoom();
                    PlayMazeMusic();
                    Say("Dad",Expression.Warm,new[]{storyDemo.flourTicket ? "A taster’s ticket! I used to hold out both hands." : "She’s given me the big one again.",
                        "Leave it on the plate, love. I’ll take it back to Grandma in a minute. We always have half each."},()=>
                    Say("Grace",Expression.Warm,new[]{"Grandma asked if you’ve seen the envelope with the pear-tree bench photo. She wants to sit out there when it dries."},()=>
                    Say("Dad",Expression.Quiet,new[]{"I saw a white corner under the sitting-room sofa this morning. I couldn’t see which picture it was. I’d look there first."},()=>
                    Say("Grace",Expression.Warm,new[]{"I’ll go back for Grandma. We can look together."}))));
                },t=>cakePass=Mathf.SmoothStep(0,1,t)));
        }

        void LeaveDadAtHisDesk()
        {
            storyDemo.step=Beat.Window;Travel(Room.Hall,317,389);
            PlayDoor(false,.27f);
        }

        void WriteName()
        {
            Say("Grandma",Expression.Quiet,new[]{"Leave me the pencil, love. I want to put your name on it myself. Show me which way your G goes?"},() =>
            Required("Grandma slides a slip of paper across the lid.",new[]{"Write Grace on the paper"},_ => {
                Say("Grace",Expression.Warm,new[]{"There. Mine always leans over like that."},() => {
                    Say("Grandma",Expression.Reflective,new[]{"I like yours. Leave the paper by my hand."},() => CopyName());
                });
            }));
        }
        void CopyName()
        {
            TraceName(() => {
                Say("Grace",Expression.Surprise,new[]{"...Grandma, that leaning G... this is the box Dad gave me today."},() => {
                    storyDemo.copied=true;
                    gardenBox.enabled = false;
                    Say("Grandma",Expression.Warm,new[]{"It's crooked."},() =>
                        Say("Grace",Expression.Warm,new[]{"I can read it."},()=>{storyDemo.step=Beat.LastSong;CollarBeat();}));
                });
            });
        }

        void GardenBench()
        {
            SetGardenSeating(true);
            if(storyDemo.packed || storyDemo.step==Beat.Name || storyDemo.step==Beat.LastSong)
            {
                if(!storyDemo.copied) WriteName();
                else if(string.IsNullOrEmpty(storyDemo.comfortChoice)) CollarBeat();
                else OfferLastSong();
                return;
            }
            if (storyDemo.cafe != null)
            {
                Say("Grandma", Expression.Warm, new[] {"Pass me the blue cloth, would you? That one of us baking is yours. Your dad can keep the other two."}, () =>
                    Required("Grandma holds the lid up with her thumb.", new[] {"Tuck in the blue cloth and star stamp"}, _ => {
                        storyDemo.packed = true; storyDemo.step = Beat.Name;
                        SaveKeepsake();
                        WriteName();
                    }));
                return;
            }
            bool allPhotos = storyDemo.photos == PhotoArt.Length;
            string returned = allPhotos ? "Grandma, I brought all three photographs back!" :
                storyDemo.photos >= 2 ? "Look, Grandma. We’re sitting on the same bench as in the picture." :
                storyDemo.photos == 1 ? "Dad found the picture of your bench. I found this one of him on your knee." :
                "Grandma, Dad found the bench photo and asked me to bring it to you!";
            hud.Picture(Plate41(PhotoArt[1]));
            Say("Grace",Expression.Warm,new[]{returned},()=>{
                hud.Picture(null);
                Say("Grandma",Expression.Warm,new[]{"That's where your dad used to lean in to hear the music. Shall we tuck the pictures under the blue cloth?"},()=>
                Required("Grandma holds the music box open on her lap.",new[]{"Put the photographs back"},_=>{
                    storyDemo.packed=true;storyDemo.step=Beat.Name;
                    SaveChapter();
                    string bakingPhoto = allPhotos
                        ? "This floury one goes under the blue cloth for you. Your dad likes to tuck the other two in his coat."
                        : "Lift that blue corner. See us with flour on our sleeves? I kept that one in here for you.";
                    Say("Grandma", Expression.Quiet, new[] { bakingPhoto, "Put the star stamp on top. Keep these for me, sweetheart." }, WriteName);
                }));
            });
        }
        void CollarBeat()
        {
            Say("Grandma",Expression.Warm,new[]{"Hold still. Your collar's tucked in again."},() =>
            Required("Grandma smooths the fold with her thumb.",new[]{"Hold her hand","Lean against her"},i =>
            ComfortGrandma57(i, () => {
                PlayPhrase(false);
                Say("Dad",Expression.Quiet,new[]{"Gracie? I’m right here, by the garden door."},() =>
                Say("Grace",Expression.Quiet,new[]{"Grandma... can we listen to the whole song one more time before I go?"},() =>
                Say("Grandma",Expression.Warm,new[]{"You wind it, then. All the way this time."},() => {
                    storyDemo.step=Beat.LastSong; OfferLastSong();
                })));
            })));
        }
        void OfferLastSong()
        {
            Required("The brass key rests against your thumb.",new[]{"Open the music box"},_ => {
                PlayPhrase(true);
                var winding=Resources.Load<AudioClip>("MusicBox/Winding");
                if(winding)sound.PlayOneShot(winding,.16f);
                float began=Time.realtimeSinceStartup;
                int previousRate=Application.targetFrameRate;
                if(verifyingRoute && System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-slow-song-check")>=0)
                    Application.targetFrameRate=8;
                PauseBeat(fullPhrase.length+.2f,() => {
                    if(verifyingRoute)
                    {
                        Application.targetFrameRate=previousRate;
                        if(Time.realtimeSinceStartup-began>fullPhrase.length+3)
                            throw new System.InvalidOperationException("The music box left a silent low-frame-rate wait.");
                        Debug.Log("MUSICBOX_REALTIME_PASS: "+(Time.realtimeSinceStartup-began).ToString("F2")+" seconds");
                    }
                    PlayRelaxMusic();
                    storyDemo.songPlayed=true;storyDemo.step=Beat.Goodbye;
                     hud.Picture(null);
                     Travel(Room.Garden, GardenBenchSpot.x, GardenBenchSpot.y);
                    Say("Grandma",Expression.Quiet,new[]{"Leave the door open a crack, would you? I like hearing the two of you talking from out here."},()=>
                        Say("Grace",Expression.Warm,new[]{"This much? Tell me when."}));
                },hud.EveningLight,realTime:true);
            });
        }
        void GardenGate()
        {
            if(storyDemo.step!=Beat.Goodbye){Say("Grace",new[]{"There's room for two on that bench."});return;}
            Offer("The door is on the latch.",new[]{"Look back","Stay a little","Walk home"},i => {
                if(i==0) LookBackFromGarden();
                if(i==1) { storyDemo.stayedLittle=true; Travel(Room.Garden,GardenBenchSpot.x,GardenBenchSpot.y); SetGardenSeating(true); Say("Grace",Expression.Quiet,new[]{"She pats the place where I was sitting. I go back and sit with her."},()=>{ SetGardenSeating(false); motor.LookAt(World(GrandmaSeat)); });return; }
                if(i!=2) return;
                LeaveGarden();
            });
        }
        void TakeEndPhoto()
        {
            storyDemo.foundPhoto=true;hud.Picture(Plate41("BakingPhoto57"));
            Say("Grace", Expression.Reflective, new[]{"It’s right where she said it would be. Dad must have been just across the table."}, () =>
            {
                hud.Picture(null);
                Say("Dad", Expression.Quiet, new[]{"Grace? I’m in the sitting room. I left the lamp on."}, () =>
                {
                    ConfigureStoryRoom();
                    SaveKeepsake();
                });
            });
        }
        void CarryEndPhotoTo(Room destination)
        {
            Cross(destination);
            SaveKeepsake();
        }

        void SeatDad()
        {
            dadInRoom.transform.position=World(new Vector2(286,589));
            dadInRoom.sortingOrder=ActorView.Depth(dadInRoom.transform.position.y);
        }
        void SitWithDad()
        {
            Say("Grace", Expression.Quiet, new[]{
                "Grandma kept this one for me. Do you remember taking it?"
            }, () =>
            Say("Dad", Expression.Warm, new[]{
                "She tried to wipe the flour off your nose. Then you put some on hers.",
                "I had to take the picture before either of you stopped laughing."
            }, () =>
            Say("Grace", Expression.Quiet, new[]{
                "I wish I’d known what to do when she wanted to go out in the rain."
            }, () =>
            Say("Dad", Expression.Reflective, new[]{
                "Grandma had Alzheimer’s. Sometimes she looked around this house and thought she was somewhere she’d never been. That night she wanted to go back to the house she grew up in.",
                "I saw the wet steps and thought she’d fall. I slammed the door and scared both of you. Gracie, that was my fault.",
                "Later I asked what she needed. She showed me the step she couldn’t see. I turned on the lamp and waited. After a while, she took my arm."
            }, () =>
            Say("Grace", Expression.Warm, new[]{"I still remember how she sang. Can I stay here a little while?"}, () =>
            Say("Dad", Expression.Warm, new[]{"Of course. I’ll move over. And if the thunder wakes you again, come and get me."}, () =>
            {
                grace.Feet = new Vector2(328, 608);
                motor.Place(World(grace.Feet));
                hud.Picture(Plate41("SofaTogether67"));
                PauseBeat(2.0f, FinalChoice57);
            }))))));
        }

        void AddStoryInventory(List<(string Name,Sprite Art)> items)
        {
            items.Add(("Grandma’s star stamp", Plate41("StarSeal41")));
            if (storyDemo.step == Beat.Lids || storyDemo.step == Beat.Cooperate)
            {
                for (int i = 0; i < PantryNames.Length; i++)
                {
                    if ((storyDemo.matched & (1 << i)) == 0) continue;
                    var crop = PantryCrops[i];
                    var size = new Vector2(ingredientArtwork.width, ingredientArtwork.height);
                    items.Add((PantryNames[i], InventorySprite(ingredientArtwork,
                        new Rect(Vector2.Scale(crop.position, size), Vector2.Scale(crop.size, size)))));
                }
            }
            if (storyDemo.cafe != null)
            {
                if (CarryingCake) items.Add(("Dad’s biscuit on the blue-rimmed plate", CakeIcon()));
                if (storyDemo.cafe.trayTaken63 && !storyDemo.cafe.traySet63) items.Add(("Our tray for the tea table", CakeIcon()));
                if (storyDemo.cafe.signTaken63 && !storyDemo.cafe.signSet63) items.Add(("Café sign and folded cloth", Plate41("RecipeFold41")));
                if (storyDemo.foundPhoto) items.Add(("Our baking photograph", Plate41("BakingPhoto57")));
                if (storyDemo.noteRead) items.Add(("Dad’s steps for the recipe", Plate41("NotesV3")));
                return;
            }
            if(storyDemo.cakeDelivered || CarryingCake)items.Add(("Folded recipe card",Plate41("RecipeFold41")));
            if (CarryingCake) items.Add(("Crooked-Star Biscuit for Dad", CakeIcon()));
            if (storyDemo.noteRead) items.Add(("Dad’s notes", Plate41("NotesV3")));
            if(!storyDemo.packed) for(int i=0;i<storyDemo.photos;i++) items.Add((PhotoTitles[i],Plate41(PhotoArt[i])));
            if(!storyDemo.packed && storyDemo.leftThroughPorch && storyDemo.photos<2 && currentRoom==Room.Garden)
                items.Add((PhotoTitles[1],Plate41(PhotoArt[1])));
            if(storyDemo.foundPhoto) items.Add(("Baking Photo",Plate41("BakingPhoto57")));
        }
        void PlayPhrase(bool whole)
        {
            if (!firstPhrase) firstPhrase=Act1Game.LoadSoundtrack("musicbox");
            if (!fullPhrase) fullPhrase=Act1Game.LoadSoundtrack("musicbox");
            if (!musicBoxVoice)
            {
                musicBoxVoice = gameObject.AddComponent<AudioSource>();
                AudioPreferences.Register(musicBoxVoice,true);
                musicBoxVoice.playOnAwake = false;
            }
            if (!musicBoxTail)
            {
                musicBoxTail = gameObject.AddComponent<AudioSource>();
                AudioPreferences.Register(musicBoxTail,true);
                musicBoxTail.playOnAwake = false;
                musicBoxTail.loop = false;
            }
            // Replacing a phrase must not cut the previous notes at full level.
            if (musicBoxVoice.isPlaying)
            {
                musicBoxTail.Stop();
                musicBoxTail.clip = musicBoxVoice.clip;
                musicBoxTail.time = musicBoxVoice.time;
                AudioPreferences.SetVolume(musicBoxTail,AudioPreferences.Level(musicBoxVoice));
                musicBoxTail.Play();
            }
            musicBoxVoice.Stop();
            musicBoxVoice.clip = fullPhrase;
            musicBoxVoice.loop = false;
            AudioPreferences.SetVolume(musicBoxVoice,0);
            musicBoxStart = whole ? fullPhrase.length : AudioTiming57.MusicBoxShortLength;
            musicBoxTime = musicBoxStart;
            musicBoxVoice.Play();
        }
        void TickMusicBox(float dt)
        {
            if (musicBoxTail && musicBoxTail.isPlaying)
            {
                AudioPreferences.SetVolume(musicBoxTail,Mathf.MoveTowards(AudioPreferences.Level(musicBoxTail), 0f, dt * .35f));
                if (AudioPreferences.Level(musicBoxTail) <= .001f) musicBoxTail.Stop();
            }
            if (!musicBoxVoice || !musicBoxVoice.isPlaying) return;
            musicBoxTime = Mathf.Max(0f, musicBoxTime - dt);
            float elapsed = Mathf.Max(0f, musicBoxStart - musicBoxTime);
            float attack = Mathf.Clamp01(elapsed / AudioTiming57.MusicBoxFadeIn);
            float release = Mathf.Clamp01(musicBoxTime / AudioTiming57.MusicBoxFadeOut);
            AudioPreferences.SetVolume(musicBoxVoice,AudioTiming57.MusicBoxVolume *
                Mathf.SmoothStep(0, 1, attack) * Mathf.SmoothStep(0, 1, release));
            if (musicBoxTime <= 0) musicBoxVoice.Stop();
        }
    }
}
