using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;


namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        bool verifyingRoute;
        bool nativeRoute;
        string captureDirectory;
        Vector2 routeInput;
        bool routeConfirm, routeCancel, routeCrouch;

        void StartPlaythroughIfRequested()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out var page) &&
                (page.Query == "?remember-smoke=1" || page.Query == "?kitchen-check=1"))
                StartCoroutine(VerifyChapter());
#else
            string[] arguments = Environment.GetCommandLineArgs();
            nativeRoute = Array.IndexOf(arguments, "-kitchen-check") >= 0 || Array.IndexOf(arguments, "-remember-smoke") >= 0;
            int captureIndex = Array.IndexOf(arguments, "-kitchen-capture");
            if (nativeRoute && captureIndex >= 0 && captureIndex + 1 < arguments.Length)
            {
                captureDirectory = Path.GetFullPath(arguments[captureIndex + 1]);
                Directory.CreateDirectory(captureDirectory);
            }
            if (nativeRoute) StartCoroutine(VerifyChapter());
#endif
        }

        IEnumerator VerifyChapter()
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-spatial-check") >= 0) { yield return VerifySpatial59(); yield break; }
#endif
            verifyingRoute=true;
            // Hidden native windows do not wait for display refresh. Keep verification
            // at a real player frame rate, including the separate 8 fps garden check.
            if(nativeRoute){QualitySettings.vSyncCount=0;Application.targetFrameRate=60;}
            float previousScale=Time.timeScale;
            // A real-time run allows review recordings to keep the player's timing.
            Time.timeScale=Application.absoluteURL.EndsWith("#realtime",StringComparison.Ordinal)?1f:2f;
            IEnumerator Press()
            {
                routeConfirm=true;
                yield return null;
            }
            IEnumerator Read()
            {
                while(lines!=null || WaitingForBeat || bedroomArrival>0) yield return Press();
            }
            IEnumerator Select(int index)
            {
                if(choices==null || index>=choices.Length)throw new InvalidOperationException("Missing choice in "+storyDemo.step);
                yield return null; hud.HoverForVerification(index); yield return Press(); yield return Read();
            }
            IEnumerator Visit(string label,int x,int y)
            {
                Debug.Log("STORY_VISIT: "+storyDemo.step+" / "+label);
                yield return WalkTo(new Vector2(x,y)); yield return null;
                if(nearby==null || nearby.Label!=label)throw new InvalidOperationException("Expected "+label+" at "+grace.Feet+" but found "+nearby?.Label);
                yield return Press(); yield return Read();
            }
            IEnumerator VisitDoor(Room destination, string label)
            {
                Room origin = currentRoom;
                var door = DoorPoint(origin, destination);
                yield return Visit(label, (int)door.x, (int)door.y);
                if (currentRoom != destination || Vector2.Distance(grace.Feet, DoorPoint(destination, origin)) > 85 ||
                    Physics2D.OverlapCircle(motor.Body.position, motor.Feet.bounds.extents.x, 1 << 8))
                    throw new InvalidOperationException($"Arrival from {origin} did not land on the walkable side of the {destination} door: {grace.Feet}.");
            }
            IEnumerator Flip(int n)
            {
                if(!lidBoardOpen)throw new InvalidOperationException("Lids board closed unexpectedly.");
                var lid=lidRims[n].GetComponent<UnityEngine.UI.Button>();lid.onClick.Invoke();
                yield return null;
                if (secondLid >= 0) {
                    while (revealTime > 0) yield return null;
                    if (!compareLids.interactable || !lidBoardOpen) throw new InvalidOperationException("The pantry closed before comparison.");
                    yield return Press();
                }
                yield return Read();
            }
            IEnumerator CheckBag(string item)
            {
                yield return null;
                ShowInventory(false);
                if (!hud.BagContains(item)) throw new InvalidOperationException("Bag is missing " + item);
                yield return null;
                routeCancel = true;
                yield return null;
                if (hud.BagIsOpen || choices != null || lines != null)
                    throw new InvalidOperationException("Closing the bag did not resume exploration.");
            }
            IEnumerator UseBagKeepsake(string item)
            {
                yield return null;
                ShowInventory(false);
                if (!hud.BagContains(item) || ToolLabel(item) == null)
                    throw new InvalidOperationException("Expected an action for " + item);
                while (!hud.SelectedItemIs(item)) hud.NextItemForRoute();
                yield return null;
                yield return Press();
                if (hud.BagIsOpen) throw new InvalidOperationException("Could not use " + item);
                yield return Read();
            }
            IEnumerator ChooseEnding(int index, string expected)
            {
                if (choices == null || choices.Length != 2 || choices[0] != "Whisper \"One...\"" ||
                    choices[1] != "Just sit quietly with Dad" || storyDemo.step == Beat.End)
                    throw new InvalidOperationException("Dad's final choice did not wait for Grace's response.");
                yield return Select(index);
                if (storyDemo.step != Beat.End || storyDemo.endingChoice != expected)
                    throw new InvalidOperationException("The selected ending did not complete: " + expected);
                SaveChapter();
                storyDemo.endingChoice = "";
                LoadChapter();
                yield return Read();
                if (storyDemo.step != Beat.End || storyDemo.endingChoice != expected ||
                    choices == null || choices[0] != "Care and resources")
                    throw new InvalidOperationException("The ending choice did not survive loading: " + expected);
                Debug.Log("V57_ENDING_SAVE_PASS: " + expected);
            }
            bool sofaOnly=nativeRoute && Array.IndexOf(Environment.GetCommandLineArgs(),"-sofa-check")>=0;
            bool fromParlor=sofaOnly || nativeRoute && Array.IndexOf(Environment.GetCommandLineArgs(),"-chase-check")>=0;
            bool verifySoundtrack = (nativeRoute && Array.IndexOf(Environment.GetCommandLineArgs(), "-verify-soundtrack") >= 0) ||
                Application.absoluteURL.EndsWith("#soundtrack", StringComparison.Ordinal);
            VerifySuppliedAudio57();
            yield return Read();
            PauseChapter();yield return null;hud.HoverForVerification(4);yield return Press();
            if(!hud.SoundSettingsOpen || motor.CanMove)throw new InvalidOperationException("Act II sound controls did not open from Pause.");
            hud.SetSoundForVerification(.4f,.2f);yield return null;
            if(Mathf.Abs(sound.volume-AudioPreferences.Level(sound)*.2f)>.001f ||
                Mathf.Abs(footsteps.volume-AudioPreferences.Level(footsteps)*.2f)>.001f)
                throw new InvalidOperationException("Act II sound gain missed effects or footsteps.");
            yield return Capture("v61-act2-sound-settings");
            hud.SetSoundForVerification(1,1);hud.CloseSoundSettings();yield return Select(0);
            Debug.Log("V61_ACT2_SOUND_SETTINGS_PASS");
            if(fromParlor){
                bedroomArrival=0;hud.Fade(0);chapter=Chapter.Ingredients;storyDemo.cakeDelivered=true;storyDemo.shortHouse=true;
                StartChase(Room.Parlor);yield return Read();
            }else{
                yield return Read();
                ShowInventory(false);
                if (hud.BagContains("Keepsake box") || hud.BagContains("Grandma’s star stamp"))
                    throw new InvalidOperationException("The bedroom supplied items before collection.");
                if(cemeteryItems == null) hud.VerifyInventory(0);
                routeCancel=true; yield return null; yield return null;
                if (cemeteryItems != null && cemeteryItems.Ribbon) yield return CheckBag("Blue ribbon");
                TickStoryAudio57();
                VerifyStoryWeather57("real bedroom",.74f,.76f,false);
                yield return Capture("real-bedroom-rain");
                string openingSave=CaptureChapter();
                LoadChapter(openingSave);yield return null;
                if(music.Current)throw new InvalidOperationException("Bedroom reload resumed an outdoor rain BGM.");
                VerifySceneAudio57("bedroom autosave reload");
                yield return Visit("Open the keepsake box",450,497);yield return Select(0);
                if(storyDemo.step!=Beat.Lids)throw new InvalidOperationException("Kitchen reunion failed.");
                yield return Capture("sunny-kitchen");
                if (verifySoundtrack) yield return VerifyBakingSoundtrack();
                yield return Visit("Blue ribbon on the sugar",585,373);
                yield return Visit("One-step picture cards",761,373);
                yield return Visit(PantryStation,351,487);
                for (int i = 0; i < Pantry.Length; i++)
                {
                    bool sugar = (1 << Pantry[i]) == SugarBit;
                    bool hasRibbon = lidRims[i].transform.Find("Blue ribbon") != null;
                    if (hasRibbon != sugar || (lidLabels[i].text == "Blue ribbon") != sugar)
                        throw new InvalidOperationException("A closed tin gave the wrong ribbon clue.");
                }
                yield return Flip(0);yield return Flip(1);
                if(storyDemo.matched!=0)throw new InvalidOperationException("Mismatch counted.");
                yield return Flip(0);yield return Flip(4);
                HideLids();SaveChapter();storyDemo.matched=0;LoadChapter();
                yield return CheckBag("Flour");
                yield return UseBagKeepsake("Grandma’s star stamp");
                if (!storyDemo.flourTicket || storyDemo.step != Beat.Lids)
                    throw new InvalidOperationException("The flour ticket changed the pantry task or failed to register.");
                if(storyDemo.matched!=1)throw new InvalidOperationException("Partial pantry lost.");
                yield return Visit(PantryStation,351,559);
                Debug.Log("PANTRY_TWO_APPROACHES_PASS");
                foreach(int n in new[]{1,5,2,3})yield return Flip(n);
                yield return Visit(BakingStation, 677, 374);
                int response=Application.platform==RuntimePlatform.WebGLPlayer?0:1;
                yield return Select(response);
                yield return Capture("mixing-first-target");
                for (int n = 0; n < MixSteps; n++)
                {
                    float window = FoldCenter;
                    yield return null;
                    while (!SpoonInTime) yield return null;
                    VerifyBakingControl();
                    yield return Read();
                    if (mixCount != n + 1 || (n + 1 < MixSteps && Mathf.Abs(FoldCenter - window) < .18f))
                        throw new InvalidOperationException("A successful stir did not move its timing target.");
                    if (n == 0) yield return Capture("mixing-next-target");
                }
                yield return Visit(BakingStation, 895, 374);
                for (int n = 0; n < DoughPieces; n++)
                {
                    yield return null;
                    VerifyBakingControl(n);
                    yield return Read();
                    if (n == 0) yield return Capture("shaping-first-piece");
                }
                yield return WalkTo(new Vector2(508, 443));
                yield return Visit(BakingStation, 508, 374);
                if (Array.Exists(targets, target => target.Label == "Family photograph") || !Act1Game.LoadSoundtrack("oven"))
                    throw new InvalidOperationException("The oven is missing its separate interaction or sound.");
                yield return Select(0);
                if (baking != 3 || !coolingTray.enabled || choices != null || CarryingCake)
                    throw new InvalidOperationException("The oven skipped the cooling table.");
                yield return Visit(BakingStation,351,555);
                yield return Select(0);
                Debug.Log("KITCHEN_MIX_SHAPE_STAMP_PASS");
                if (!music.Current || !music.Current.name.StartsWith("BakingPart", StringComparison.Ordinal))
                    throw new InvalidOperationException("Baking music stopped while Grace was still in the kitchen.");
                if(storyDemo.firstChoice!=(response==0?"coop":"takeover"))throw new InvalidOperationException("First choice was overwritten.");
                yield return CheckBag("Crooked-Star Biscuit for Dad");
                var portal=Array.Find(targets,t=>t.Kind==Reach.Threshold);
                foreach(var outside in new[]{new Vector2(576,730),new Vector2(500,650)})
                {
                    yield return WalkTo(outside);yield return null;
                    if(TryReach(portal,out _))throw new InvalidOperationException("The door triggered beside or short of its end.");
                }
                yield return Visit("Kitchen doorway",576,787);
                if(currentRoom!=Room.Dining || storyDemo.cakeDelivered || InPassages) throw new InvalidOperationException("The outward corridor changed too soon.");
                yield return VisitDoor(Room.Parlor, DinnerDoor);
                yield return VisitDoor(Room.Hall, ClockHallDoor);
                if (!lightWellDoor || !lightWellDoor.enabled || lightWellDoor.sortingOrder <= backdrop.sortingOrder ||
                    Mathf.Abs(DoorPoint(Room.Hall, Room.Court).x - lightWellDoor.transform.position.x * Ppu) > 1)
                    throw new InvalidOperationException("The light well prompt does not align with the glazed doorway.");
                if (backdrop.sprite.texture.name != "HallDay" || roomMaterial.GetVector("_HouseDark").z != 0)
                    throw new InvalidOperationException("The hall did not use its painted daytime background.");
                yield return null;
                if (!miniMap || !miniMap.gameObject.activeInHierarchy || mapLocation.text != houseLabels[(int)Room.Hall] ||
                    mapNames[(int)Room.Hall].enabled)
                    throw new InvalidOperationException("The compact plan did not identify the current room.");
                yield return Capture("house-plan-compact");
                mapButton.onClick.Invoke();
                yield return null;
                if (!mapExpanded || !mapNames[(int)Room.Hall].enabled)
                    throw new InvalidOperationException("Clicking the plan did not reveal its room labels.");
                yield return Capture("house-plan-expanded");
                routeCancel = true;
                yield return null;
                yield return null;
                if (mapExpanded || choices != null)
                    throw new InvalidOperationException("Escape did not close just the house plan.");
                Debug.Log("HOUSE_PLAN_PASS");
                yield return Capture("hall-glazed-door-day");
                yield return VisitDoor(Room.Court, LightWellDoor);
                if (!lightWellSill || !lightWellSill.enabled || backdrop.sprite.texture != LoadTexture("LightCourtDay") ||
                    roomMaterial.GetVector("_HouseDark").z != 0)
                    throw new InvalidOperationException("The light well lost its return threshold or normal daylight.");
                yield return Capture("light-well-day");
                yield return Visit("Listen to the rain barrel",964,455);
                yield return VisitDoor(Room.Hall,"Back to the inner hall");
                yield return VisitDoor(Room.DeepRoom,"Go into the inner room");
                if(grandma.Renderer.enabled || grandmaFeet.enabled)
                    throw new InvalidOperationException("Grandma teleported from the kitchen during cake delivery.");
                Debug.Log("V59_DELIVERY_GRANDMA_PASS: inner room remains empty while Grandma stays in the kitchen.");
                yield return VisitDoor(Room.GrandmaBedroom,"Open Grandma’s bedroom door");
                yield return Capture("grandmas-bedroom-day");
                yield return VisitDoor(Room.DeepRoom,"Back to the inner room");
                yield return VisitDoor(Room.Hall,"Back to the inner hall");
                yield return Visit("Try the music box",433,451);
                yield return Visit(StudyDoor,317,347);
                if (!parentsBed.enabled || !Physics2D.OverlapPoint(World(new Vector2(274, 459)), 1 << 8))
                    throw new InvalidOperationException("The parents’ bed is missing its painted sprite or footprint.");
                yield return Capture("parents-bedroom-day");
                yield return Visit("Unfold Dad's notes",490,433);yield return UseBagKeepsake("Dad’s notes");
                yield return Select(2);
                if (!string.IsNullOrEmpty(storyDemo.spoonCaption)) throw new InvalidOperationException("Leaving the sketch wrote a caption.");
                yield return Visit("Unfold Dad's notes",490,433);
                yield return Select(1);
                if (storyDemo.spoonCaption != "Very small shovel") throw new InvalidOperationException("Dad’s sketch lost its caption.");
                if (!music.Current || !music.Current.name.StartsWith("BakingPart", StringComparison.Ordinal))
                    throw new InvalidOperationException("Baking music stopped before Grace gave Dad the star biscuit.");
                yield return Visit("Give Dad the star biscuit",581,453);
                if (!music.Current || music.Current.name != "Maze-Part1")
                    throw new InvalidOperationException("Maze Part 1 must begin as soon as Dad receives the biscuit.");
                Debug.Log("DELIVERY_MAZE_AUDIO_PASS");
                SaveChapter();LoadChapter();yield return null;
                if(CarryingCake || !storyDemo.cakeDelivered || !dadInRoom.enabled || !platedCookie.enabled)
                    throw new InvalidOperationException("The handoff did not survive reloading.");
                if (!StoreChapterSlot(2) || GameSaveSlots.Read(2)?.kitchen != true)
                    throw new InvalidOperationException("The Act II manual slot was not available in the shared list.");
                LoadChapter(GameSaveSlots.Read(2).data); yield return null;
                if (!storyDemo.cakeDelivered || currentRoom != Room.Study)
                    throw new InvalidOperationException("The shared Act II slot did not restore the study handoff.");
                Debug.Log("KITCHEN_SAVE_SLOT_PASS");
                ShowInventory(false);
                if(hud.BagContains("Crooked-Star Biscuit for Dad"))throw new InvalidOperationException("Delivered star biscuit still in inventory.");
                routeCancel=true;yield return null;yield return null;
                yield return Visit("Return to the kitchen",576,787);
                if(storyDemo.step!=Beat.Window || currentRoom!=Room.Hall) throw new InvalidOperationException("Missing return to the familiar corridor.");
                yield return Visit("Retrace the route past the sitting room",575,798);
                yield return new WaitForSecondsRealtime(3.2f);
                VerifyStoryWeather57("return parlor",.99f,1.01f,true);
                yield return Capture("return-parlor-storm");
                if (!music.Current || !music.Current.name.StartsWith("Maze-Part", StringComparison.Ordinal))
                    throw new InvalidOperationException("The maze must retain the delivery score through the room transitions.");
                if (verifySoundtrack)
                    yield return VerifyScoreLoop("Maze-Part1", "Maze-Part2");
                yield return VerifyMazeAutosave(0);
                Debug.Log("KITCHEN_AUTOSAVE_PASS");
                ShowInventory(false);
                if(!hud.BagContains("Folded recipe card"))throw new InvalidOperationException("Missing route card.");
                while(!hud.SelectedItemIs("Folded recipe card"))hud.NextItemForRoute();
                yield return null;routeConfirm=true;yield return null;yield return null;
                if(hud.BagIsOpen || lanternTime<=0)throw new InvalidOperationException("Using the card failed to light the route.");
                if (currentRoom != Room.Parlor) throw new InvalidOperationException("The oak door did not lead into the same parlor at dusk.");
                yield return Capture("ribbon-door");
                yield return VisitDoor(Room.Dining,RibbonDoor);
                string untouchedDiningRoom = CaptureChapter();
                yield return Visit("Examine the plain plate",787,495);
                yield return Visit("Examine the flowered plate",560,535);
                yield return Select(1);
                if (storyDemo.diningMemory != DiningMemory.None) throw new InvalidOperationException("Putting the plate down opened the door.");
                yield return UseBagKeepsake("Folded recipe card");
                yield return Select(0);
                if (!cardAtPlace.enabled || storyDemo.diningMemory != DiningMemory.SteadiedPlate)
                    throw new InvalidOperationException("The paper did not steady the plate.");
                var diningObjects=obstacles.transform.Find("Independent room objects · Dining");
                if(cardAtPlace.sortingOrder<=diningObjects.Find("Dining table").GetComponent<SpriteRenderer>().sortingOrder)
                    throw new InvalidOperationException("The dining memory paper is hidden beneath the table.");
                yield return Capture("dining-steady-plate");
                LoadChapter(untouchedDiningRoom); yield return null;
                yield return Visit("Listen at the west door",109,342);
                yield return Visit("Knock on the wood",109,342);
                string halfReply = CaptureChapter();
                LoadChapter(halfReply); yield return null;
                yield return Visit("Knock once more",109,342);
                if (storyDemo.diningMemory != DiningMemory.AnsweredKnock || cardAtPlace.enabled)
                    throw new InvalidOperationException("The audible reply did not open the latch independently.");
                yield return Visit("Open the kitchen door",109,342);
                if (currentRoom != Room.Study || storyDemo.houseMazePhase != 1 ||
                    DoorPoint(Room.Study, Room.Dining) != new Vector2(576, 784))
                    throw new InvalidOperationException("The changed door lost its study destination or reverse threshold.");
                yield return Capture("wrong-door-study-distortion");
                yield return VerifyMazeAutosave(1);
                var shiftedSave = GameSaveSlots.Read(GameSaveSlots.Auto);
                LoadChapter(shiftedSave.data);
                yield return null;
                if (storyDemo.houseMazePhase != 1 || currentRoom != Room.Study)
                    throw new InvalidOperationException("The shifted passage layout did not survive load.");
                yield return Visit("Look at the biscuit",529,423);
                yield return Visit(WindowListen,414,510);
                if (!storyDemo.heardStudyRain || storyDemo.answeredStudyDoor)
                    throw new InvalidOperationException("The rain was mistaken for a reply.");
                yield return Visit(DoorListen,576,788);
                yield return new WaitUntil(() => !playingPattern);
                echoBrass.onClick.Invoke(); // The knock route begins on wood.
                if (!playingPattern || answeredTones != 0)
                    throw new InvalidOperationException("A crossed reply did not start a fresh listen.");
                yield return null;
                routeCancel = true;
                yield return null;
                if (EchoOpen || storyDemo.answeredStudyDoor)
                    throw new InvalidOperationException("Stepping away moved the door.");
                yield return Visit(DoorListen,576,788);
                yield return new WaitUntil(() => !playingPattern);
                yield return Capture("study-listening-at-the-wood");
                foreach (var tone in HeardPattern)
                {
                    yield return null;
                    (tone == EchoTone.Wood ? echoWood : echoBrass).onClick.Invoke();
                }
                yield return Read();
                LoadChapter(CaptureChapter());
                yield return null;
                if (!storyDemo.answeredStudyDoor || !storyDemo.heardStudyRain || EchoOpen)
                    throw new InvalidOperationException("The answered doorway was lost after loading.");
                Debug.Log("STUDY_ECHO_PASS: rain, wrong tone, exit, three correct taps and restore.");
                yield return Visit(ReturnFromEcho,576,788);
                if (currentRoom != Room.Dining || storyDemo.step != Beat.Lamp)
                    throw new InvalidOperationException("The return from the changed door did not lead to Grandma’s call.");
                Debug.Log("SHIFTING_HOUSE_ROUTE_PASS");
                yield return Visit("Follow the voice into the parlor",575,788);
                if(storyDemo.dadRoom!=(int)Room.Dining)throw new InvalidOperationException("Dad followed through the cut.");
            }
            if(storyDemo.step!=Beat.Chase || grandma.Renderer.enabled)throw new InvalidOperationException("Grandma should be missing.");
            string chaseCheckpoint = CaptureChapter();
            if (!music.Current || music.Current.name != "chase-part1" || !Act1Game.LoadSoundtrack("chase-part2"))
                throw new InvalidOperationException("The chase is missing its intro or loop.");
            if (verifySoundtrack)
            {
                Time.timeScale = 0;
                yield return VerifyScoreLoop("chase-part1", "chase-part2", AudioTiming57.ChaseRepeatFrom);
                Time.timeScale = 2;
            }
            if(!sofaOnly){
            yield return VisitDoor(Room.Foyer,"Toward the front porch");
            yield return VisitDoor(Room.Porch, "Through to the front porch");
            yield return Capture("front-porch-day");
            yield return VisitDoor(Room.Foyer, "Back inside");
            yield return VisitDoor(Room.Porch, "Through to the front porch");
            yield return Visit("Call Dad from the porch",111,404);yield return Select(1);
            if(currentRoom!=Room.Foyer || storyDemo.leftThroughPorch)throw new InvalidOperationException("Could not turn back from the porch.");
            yield return Visit("Through to the front porch",430,346);yield return Visit("Call Dad from the porch",111,404);yield return Select(0);
            if(!storyDemo.leftThroughPorch || storyDemo.step!=Beat.Garden || currentRoom!=Room.Garden)
                throw new InvalidOperationException("Calling Dad did not lead back to Grandma in the garden.");
            if (!music.Current || !music.Current.name.StartsWith("relax-part", StringComparison.Ordinal))
                throw new InvalidOperationException("The pursuit resolution must lead into the supplied relax score.");
            if (verifySoundtrack) yield return VerifyScoreLoop("relax-part1", "relax-part2",
                AudioTiming57.RelaxRepeatFrom);
            Debug.Log("RELAX_RESOLUTION_AUDIO_PASS");
            yield return UseBagKeepsake(PhotoTitles[1]);
            if (storyDemo.framedBench) throw new InvalidOperationException("The bench photo aligned from the gate.");
            yield return Visit("Line up the bench photo", BirdbathSpot.x, BirdbathSpot.y);
            yield return UseBagKeepsake(PhotoTitles[1]);
            var framedSave = GameSaveSlots.Read(GameSaveSlots.Auto);
            if (framedSave == null) throw new InvalidOperationException("Missing garden autosave.");
            LoadChapter(framedSave.data);
            yield return null;
            if (!storyDemo.framedBench || storyDemo.step != Beat.Garden || storyDemo.packed)
                throw new InvalidOperationException("Framing the photo failed to persist independently of packing.");
            yield return VerifyGardenApproach();
            yield return Visit("Sit on the bench", GardenBenchSpot.x, GardenBenchSpot.y);
            yield return Select(0);
            if (!storyDemo.packed || storyDemo.photos == prints.Length)
                throw new InvalidOperationException("The porch route must return the bench photo without crediting all three discoveries.");
            yield return Select(0);yield return Select(0);yield return Select(0);
            yield return Visit("Garden gate", GardenGateSpot.x, GardenGateSpot.y);yield return Select(2);
            yield return Visit("Take the kitchen photograph",450,497);
            yield return Visit("Sit beside Dad",349,609);yield return Select(0);
            yield return ChooseEnding(1, "quiet_sit");
            if(storyDemo.step!=Beat.End || choices==null || choices[0]!="Care and resources")
                throw new InvalidOperationException("Porch ending skipped Grace’s photograph or the end screen.");
            yield return Select(0);
            LoadChapter(chaseCheckpoint);yield return null;
            Debug.Log("CHASE_TWO_PATHS_PASS");
            }
            // Test the actual parlor sideboard. The shortest geometric line crosses wood.
            var savedShadow=shadowFeet;var across=new Vector2(367,335);
            shadowFeet=new Vector2(170,335);
            if(ShadowClear(shadowFeet,across))throw new InvalidOperationException("Shade can see through the sideboard.");
            FindShadowRoute(across);
            if(shadowRoute.Count<2)throw new InvalidOperationException("Shade could not find a way around the sideboard.");
            var corner=shadowFeet;
            foreach(var point in shadowRoute){
                if(!ShadowClear(corner,point))throw new InvalidOperationException("Shade path clips a furniture corner.");
                corner=point;
            }
            shadowRoute.Clear();PlaceShade(savedShadow);
            Debug.Log("SHADE_FURNITURE_PASS");
            yield return WalkTo(SofaReach);
            yield return Visit("Reach under the sofa",291,415);
            if(handAction!=HandAction.None || storyDemo.photos!=0)throw new InvalidOperationException("Standing picked up the sofa print.");
            routeCrouch=true;yield return null;yield return null;
            float sofaDeadline=Time.realtimeSinceStartup+30;
            while(storyDemo.photos==0){
                if(Time.realtimeSinceStartup>sofaDeadline)throw new InvalidOperationException("Sofa print could not be recovered from cover: "+grace.Feet+" dad "+shadowFeet+" crouch "+motor.Crouched+" exposed "+ExposedAtSofa+" hand "+handAction);
                if(lines!=null || WaitingForBeat){yield return Read();continue;}
                if(ExposedAtSofa)
                {
                    // Waiting in Dad's clear view correctly prevents collecting the print.
                    // Move around the right sofa arm and let him pass before returning.
                    yield return WalkTo(new Vector2(430,415));
                    float passDeadline=Time.realtimeSinceStartup+5;
                    while(shadowFeet.x<=354 && shadowFeet.y<=435 && Time.realtimeSinceStartup<passDeadline)
                        yield return null;
                }
                yield return WalkTo(SofaReach);
                if(!motor.Crouched){routeCrouch=true;yield return null;}
                if(!ExposedAtSofa && handAction==HandAction.None)yield return Press();
                yield return null;
            }
            Debug.Log("SOFA_COVER_PASS");
            if(sofaOnly){Application.Quit(0);yield break;}
            int catchesBeforeRetry = storyDemo.touches;
            for(int attempt=1;attempt<=2;attempt++){
                // Exercise the real catch and reset from a clear strip of floor. Furniture routing is checked above.
                var retryFeet = new Vector2(576, 615);
                grace.Feet = retryFeet;
                motor.Place(World(retryFeet));
                storyDemo.dadRoom = (int)currentRoom;
                shadowDad.enabled = true;
                PlaceShade(retryFeet + new Vector2(18, 0));
                gracePeriod = stun = recoilLeft = 0;
                float until=Time.realtimeSinceStartup+5;
                while(storyDemo.touches<catchesBeforeRetry+attempt || WaitingForBeat){
                    if(Time.realtimeSinceStartup>until)throw new InvalidOperationException("The chase did not register contact on a clear floor.");
                    yield return null;
                }
                routeInput=Vector2.zero;
                if(storyDemo.photos!=1)throw new InvalidOperationException("Retry dropped a photo.");
                if (catchesBeforeRetry == 0 && attempt == 1 && (lines == null || speaker != "Grace"))
                    throw new InvalidOperationException("The first catch did not explain the room restart.");
                yield return Read();
            }
            // Walk the clear strip in front of the sofa. Running *towards* Dad for the
            // catch checks above can end a chase before his first full stride.
            for(int lap=0;lap<4 && shadowDad.GetComponent<FatherGait>().RunFramesSeen!=15;lap++){
                yield return WalkTo(new Vector2(lap%2==0?825:400,630));
                yield return Read();
            }
            var gait = shadowDad.GetComponent<FatherGait>();
            if (gait.RunFramesSeen != 15) throw new InvalidOperationException("Pursuit did not display all four running poses.");
            Debug.Log("FATHER_PURSUIT_GAIT_PASS");
            yield return CheckBag(PhotoTitles[0]);
            ShowInventory(false);
            while(!hud.SelectedItemIs(PhotoTitles[0]))hud.NextItemForRoute();
            yield return null;routeConfirm=true;yield return null;yield return null;
            if(hud.BagIsOpen || stun<3)throw new InvalidOperationException("Showing the print did not interrupt pursuit.");

            yield return VisitDoor(Room.Hall,"Follow Grandma’s voice");
            yield return Visit("Wind the music box",433,451);
            if(!hallKeyTurned || melodyTime<=0)throw new InvalidOperationException("The music box failed to divert Dad.");
            yield return WalkTo(new Vector2(545,543));
            yield return Visit("Ease the print under the door",832,365);
            float paperDeadline=Time.realtimeSinceStartup+8;
            while(storyDemo.photos==1){
                if(Time.realtimeSinceStartup>paperDeadline)throw new InvalidOperationException("Door print still trapped: "+grace.Feet+" dad "+shadowFeet);
                if(PrintClearOfDad && handAction==HandAction.None)yield return Press();
                yield return null;
            }
            yield return null;
            var savedPrints = GameSaveSlots.Read(GameSaveSlots.Auto);
            var checkpoint = savedPrints?.kitchen == true ? JsonUtility.FromJson<ChapterSave>(savedPrints.data) : null;
            if (checkpoint?.story?.photos != 2 || checkpoint.room != Room.Hall)
                throw new InvalidOperationException("Collecting the hall print did not update the autosave.");
            Debug.Log("MUSIC_BOX_DIVERSION_PASS");
            yield return Visit("Duck into Grace’s bedroom",576,347);
            yield return VisitDoor(Room.Hall,"Back to the clock hall");
            yield return Visit("Follow Grandma’s voice",836,346);

            yield return Visit("Call to Dad",510,546);
            float offerDeadline=Time.realtimeSinceStartup+12;
            while(handAction!=HandAction.Offered || lines!=null){
                if(Time.realtimeSinceStartup>offerDeadline)throw new InvalidOperationException("No handoff: "+handAction+" Grace "+grace.Feet+" Dad "+shadowFeet+" photos "+storyDemo.photos+" time "+handTime+" line "+(lines==null?"none":speaker));
                if(lines!=null)yield return Press();
                else yield return null;
            }
            if(storyDemo.photos!=2)throw new InvalidOperationException("Last picture awarded before Dad offered it.");
            yield return Visit("Take Dad’s outstretched photograph",510,546);
            Debug.Log("DAD_OFFERS_PHOTO_PASS");
            yield return WalkTo(new Vector2(581,475));
            yield return null;
            if (storyDemo.step != Beat.Chase || revealingDad || lines != null)
                throw new InvalidOperationException("Approaching Grandma skipped the player’s choice to reunite.");
            yield return Visit("Go to Grandma",581,475);
            if(revealingDad || shadowDad.enabled || !dadInRoom.enabled ||
                Vector2.Distance(dadInRoom.transform.position,World(DadRestingPlace))>.01f)
                throw new InvalidOperationException("Dad's reveal did not preserve his final position.");
            yield return VisitDoor(Room.Garden, "Through Grandma’s glasshouse door");
            yield return Capture("glasshouse-entry");
            Debug.Log("HOUSE_DOOR_AND_GLASSHOUSE_PASS");
            if(storyDemo.step!=Beat.Garden || choices!=null || Array.Exists(targets,t=>t.Label=="Garden gate"))
                throw new InvalidOperationException("The garden opened its exit or menu before the farewell.");
            if (!gardenProps || !gardenProps.activeInHierarchy || !grace.Renderer.enabled || graceAtBench.enabled)
                throw new InvalidOperationException("Garden props and the waiting bench were not visible on arrival.");
            grace.Feet = new Vector2(576, 788);
            motor.Place(World(grace.Feet));
            SaveChapter();
            LoadChapter();
            if (Vector2.Distance(grace.Feet, GardenEntry) > .1f)
                throw new InvalidOperationException("An older garden save was not moved clear of the new boundary.");
            yield return VerifyGardenApproach();
            yield return Visit("Sit on the bench", GardenBenchSpot.x, GardenBenchSpot.y);
            if (grace.Renderer.enabled || !graceAtBench.enabled)
                throw new InvalidOperationException("Grace did not take her place beside Grandma.");
            yield return Select(0);
            if (!storyDemo.packed || storyDemo.photos != prints.Length)
                throw new InvalidOperationException("Grace did not return all three photos in the garden.");
            // Reload the real intermediate checkpoint; resume writing and comfort from the bench.
            SaveChapter(); LoadChapter(); yield return null;
            if(lines!=null || choices!=null || WaitingForBeat || !grace.Renderer.enabled)
                throw new InvalidOperationException("A garden checkpoint retained a stale callback or hid Grace.");
            yield return Visit("Continue beside Grandma",GardenBenchSpot.x,GardenBenchSpot.y);
            yield return Select(0);yield return Select(1);
            if(storyDemo.comfortChoice!="lean_against" || !storyDemo.copied || choices==null)
                throw new InvalidOperationException("Garden continuation skipped writing or comfort.");
            yield return Capture("v58-garden-before-last-song");
            AudioClip gardenScore=music.Current;
            PlayPhrase(false);
            yield return new WaitForSecondsRealtime(.9f);
            if(!gardenScore || music.Current!=gardenScore || music.AudibleLevel<.15f || !musicBoxVoice.isPlaying)
                throw new InvalidOperationException("The garden music box muted or replaced the background score.");
            Debug.Log("V58_GARDEN_CONTINUATION_AND_BGM_PASS");
            yield return Select(0);
            if (!storyDemo.copied || !storyDemo.songPlayed || !grace.Renderer.enabled || graceAtBench.enabled || gardenBox.enabled)
                throw new InvalidOperationException("The name, last melody or return to walking failed.");
            yield return Visit("Look back at Grandma", GardenBenchSpot.x, GardenBenchSpot.y);
            yield return Visit("Garden gate", GardenGateSpot.x, GardenGateSpot.y);yield return Select(1);
            if(currentRoom!=Room.Garden || storyDemo.step!=Beat.Goodbye || insert)
                throw new InvalidOperationException("Staying in the garden advanced the farewell.");
            yield return Visit("Garden gate", GardenGateSpot.x, GardenGateSpot.y);yield return Select(0);
            yield return Visit("Garden gate", GardenGateSpot.x, GardenGateSpot.y);yield return Select(2);
            if(currentRoom!=Room.Bedroom || gardenProps.activeInHierarchy || insert || memoryFade>0)
                throw new InvalidOperationException("The garden props or fade did not release the bedroom.");
            yield return Visit("Take the kitchen photograph",450,497);
            yield return Visit("Sit beside Dad",349,609);yield return Select(0);
            yield return ChooseEnding(0, "count_to_two");
            Debug.Log("V57_ENDINGS_PASS");
            if(storyDemo.step!=Beat.End || !storyDemo.lookedBack || !storyDemo.foundPhoto || Story41Log.Data.key_behaviors.chase_caught_count<2)
                throw new InvalidOperationException("Goodbye or telemetry failed.");
            if(choices==null || choices[0]!="Care and resources")
                throw new InvalidOperationException("Garden ending skipped the end screen.");
            yield return Select(0);
            if(choices==null || !Array.Exists(choices,item=>item=="Export playtest activity"))
                throw new InvalidOperationException("The resources did not open on request.");
            yield return Capture("v41-ending");
            PlayerPrefs.DeleteKey(SaveKey); Time.timeScale=previousScale; verifyingRoute=false;
            Debug.Log("KITCHEN_ROUTE_PASS: v4.1 pantry, star biscuit received by Dad, changed corridor on return, restored save, two fading rooms, saved boundaries, three photos, two catches with progress retained, reconciliation, latch, copied name, garden, sofa and care card.");
            if(nativeRoute && !Application.isEditor)Application.Quit();
        }

        IEnumerator Capture(string name)
        {
            TickStoryAudio57();
            VerifySceneAudio57(name);
            if(storyDemo.songPlayed && storyDemo.step==Beat.Goodbye && music.Current?.name!="Farewell41")
                throw new InvalidOperationException("The garden farewell cue was replaced after the last song.");
            if (string.IsNullOrEmpty(captureDirectory)) yield break;
            yield return new WaitForSeconds(.5f);
            var target = RenderTexture.GetTemporary(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
            var previous = RenderTexture.active;
            var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            hud.PrepareCapture(view);
            yield return null;
            try
            {
                view.targetTexture=target; view.Render(); view.targetTexture=null;
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                image.Apply();
                if (image.GetPixel(target.width / 2, target.height / 2).maxColorComponent < .01f)
                    throw new InvalidOperationException("Empty Kitchen capture: " + name);
                File.WriteAllBytes(Path.Combine(captureDirectory, name + ".png"), image.EncodeToPNG());
            }
            finally
            {
                hud.FinishCapture();
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Destroy(image);
            }
        }

        IEnumerator VerifyFadingPassages()
        {
            IEnumerator WalkToMarker(char marker)
            {
                Vector2 goal=PassagePoint(marker);
                var start=Vector2Int.FloorToInt(grace.Feet/PassageTile);
                var end=Vector2Int.FloorToInt(goal/PassageTile);
                var frontier=new Queue<Vector2Int>();
                var parent=new Dictionary<Vector2Int,Vector2Int>{{start,start}};
                frontier.Enqueue(start);
                var steps=new[]{Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
                while(frontier.Count>0 && !parent.ContainsKey(end)){
                    var cell=frontier.Dequeue();
                    foreach(var step in steps){
                        var next=cell+step;
                        if(parent.ContainsKey(next) || PassageSolid(PassageAt(next.x,next.y)))continue;
                        parent.Add(next,cell);frontier.Enqueue(next);
                    }
                }
                if(!parent.ContainsKey(end))throw new InvalidOperationException("Maze marker unreachable: "+marker);
                var trail=new Stack<Vector2Int>();
                for(var at=end;at!=start;at=parent[at])trail.Push(at);
                while(trail.Count>0){
                    var cell=trail.Pop();
                    yield return WalkTo(new Vector2(cell.x+.5f,cell.y+.5f)*PassageTile);
                }
                yield return null;
            }
            Debug.Log("MAZE_PLAY: leave the kitchen light");
            yield return new WaitForSecondsRealtime(1.4f);
            yield return WalkToMarker('a');
            if(storyDemo.wrongTotal!=1 || storyDemo.fadingWing!=1)throw new InvalidOperationException("Wrong branch entry did not warn before the dead end.");
            yield return WalkToMarker('A');
            if(storyDemo.fadingWing!=1)throw new InvalidOperationException("First false room did not react.");
            Debug.Log("MAZE_PLAY: the first room shudders");
            SaveChapter(); LoadChapter();
            if(storyDemo.fadingWing!=1 || !InPassages)throw new InvalidOperationException("A fading room lost its retreat on load.");
            yield return new WaitForSecondsRealtime(1.4f);
            yield return WalkToMarker('1');
            if(!PassageSolid('a') || storyDemo.fadingWing!=0)throw new InvalidOperationException("Backtracking did not seal the branch.");
            Vector2 closedPoint=PassagePoint('A');
            if(!Physics2D.OverlapPoint(World(closedPoint),1<<8))throw new InvalidOperationException("Sealed room still walkable.");
            Debug.Log("MAZE_PLAY: the runner on the main path");
            yield return WalkToMarker('B');
            if(storyDemo.fadingWing!=2)throw new InvalidOperationException("Second room did not react.");
            Debug.Log("MAZE_PLAY: a second false room");
            yield return new WaitForSecondsRealtime(1.5f);
            yield return WalkToMarker('2');
            if(!PassageSolid('b') || !storyDemo.assistedMaze)throw new InvalidOperationException("No second collapse.");
            Debug.Log("MAZE_PLAY: blue ribbon at the turn");
            SaveChapter();LoadChapter();
            if(!PassageSolid('a')||!PassageSolid('b'))throw new InvalidOperationException("Sealed branches reopened after load.");
            yield return WalkToMarker('3');
            Debug.Log("MAZE_PLAY: Dad's picture frame");
            yield return WalkToMarker('L');
            if(storyDemo.mazeMemories!=7)throw new InvalidOperationException("Missing a landmark from the walked route.");
            Debug.Log("MAZE_PLAY: found the real exit");
        }

        IEnumerator VerifyBakingSoundtrack()
        {
            yield return VerifyScoreLoop("BakingPart1", "BakingPart2", AudioTiming57.BakingRepeatFrom);
            Debug.Log("KITCHEN_BAKING_AUDIO_PASS");
        }

        IEnumerator VerifyMazeAutosave(int phase)
        {
            float deadline = Time.realtimeSinceStartup + 12;
            do
            {
                // Room transitions advance on a capped tick, even when browser frames are slow.
                if (transition <= 0 && CanExplore)
                {
                    var entry = GameSaveSlots.Read(GameSaveSlots.Auto);
                    var save = entry?.kitchen == true ? JsonUtility.FromJson<ChapterSave>(entry.data) : null;
                    if (save != null && save.story.step == Beat.Maze && save.story.houseMazePhase == phase)
                        yield break;
                }
                yield return null;
            } while (Time.realtimeSinceStartup < deadline);
            throw new InvalidOperationException($"The changed route was not autosaved in phase {phase}.");
        }

        IEnumerator VerifyScoreLoop(string introName, string loopName, float restart = 0)
        {
            AudioClip intro = Act1Game.LoadSoundtrack(introName);
            AudioClip loop = Act1Game.LoadSoundtrack(loopName);
            if (!intro || !loop || (music.Current != intro && music.Current != loop))
                throw new InvalidOperationException($"Music did not start with {introName}.");
            bool startedInIntro = music.Current == intro;
            float remaining = startedInIntro ? intro.length - music.PositionSeconds : 0;
            float began = Time.realtimeSinceStartup;
            float deadline = began + intro.length + 4;
            while (music.Current == intro && Time.realtimeSinceStartup < deadline) yield return null;
            if (music.Current != loop || (startedInIntro && music.PositionSeconds > .4f))
                throw new InvalidOperationException($"{loopName} did not start at its opening ({music.Current?.name}, {music.PositionSeconds:F2}s).");
            if(startedInIntro && Time.realtimeSinceStartup-began < remaining-.15f)
                throw new InvalidOperationException($"{introName} was cut short before its natural end.");
            if(startedInIntro)Debug.Log($"V58_COMPLETE_INTRO_PASS: {introName} length={intro.length:F3}s remaining={remaining:F3}s played={Time.realtimeSinceStartup-began:F3}s");
            float expectedPosition = restart + 2;
            deadline = Time.realtimeSinceStartup + Mathf.Max(0, expectedPosition - music.PositionSeconds) + 3;
            while (music.PositionSeconds < expectedPosition && Time.realtimeSinceStartup < deadline) yield return null;
            if (music.PositionSeconds < expectedPosition) throw new InvalidOperationException($"{loopName} did not advance.");
            deadline = Time.realtimeSinceStartup + loop.length + 4;
            while (music.PositionSeconds >= restart + .65f && Time.realtimeSinceStartup < deadline) yield return null;
            if (music.Current != loop || music.PositionSeconds > restart + .65f)
                throw new InvalidOperationException($"{loopName} did not repeat.");
            yield return VerifyOutputMix57(loopName);
            Debug.Log($"MUSIC_LOOP_PASS: {introName} → {loopName}");
        }

        IEnumerator WalkTo(Vector2 goal)
        {
            const float limit = 12f;
            float deadline = Time.realtimeSinceStartup+limit;
            var fixedStep = new WaitForFixedUpdate();
            Vector2 CurrentFeet() => new Vector2(motor.Body.position.x, -motor.Body.position.y) * Ppu;
            while (Vector2.Distance(CurrentFeet(),goal)>5f)
            {
                if (Time.realtimeSinceStartup>deadline) {
                    Debug.Log("ROUTE_DIAG: waypoint="+FirstWaypoint(CurrentFeet(),goal)+" radius="+motor.Feet.bounds.extents.x*Ppu+" canMove="+motor.CanMove);
                    foreach(var c in Physics2D.OverlapCircleAll(World(goal),motor.Feet.bounds.extents.x+.02f,(1<<8)|(1<<9)))
                        Debug.Log("ROUTE_GOAL_SOLID: "+c.name+" "+c.bounds+" parent="+c.transform.parent?.name);
                    throw new InvalidOperationException("Route blocked in "+chapter+" / "+currentRoom+" at "+CurrentFeet()+" going to "+goal);
                }
                if (lines != null || WaitingForBeat)
                {
                    routeInput = Vector2.zero;
                    motor.SetInput(Vector2.zero, false, false);
                    routeConfirm = lines != null;
                    yield return null;
                    continue;
                }
                Vector2 waypoint = goal;
                if (!ClearSegment(CurrentFeet(),goal)) {
                    var nearSide=Vector2.MoveTowards(goal,CurrentFeet(),4.5f);
                    waypoint=ClearSegment(CurrentFeet(),nearSide)?nearSide:FirstWaypoint(CurrentFeet(),goal);
                }
                float end=Time.time+.12f;
                do {
                    // Physics can catch up through many ticks during one slow browser frame.
                    // Steer from the actual body each tick, rather than its render-frame cache.
                    var delta=waypoint-CurrentFeet();
                    routeInput=new Vector2(delta.x,-delta.y).normalized*Mathf.Clamp01(delta.magnitude/16f);
                    motor.SetInput(routeInput, false, false);
                    yield return fixedStep;
                } while (Time.time<end && Vector2.Distance(CurrentFeet(),waypoint)>5f);
            }
            routeInput=Vector2.zero;
            motor.SetInput(Vector2.zero, false, false);
            yield return new WaitForFixedUpdate();yield return null;
        }

        IEnumerator VerifyGardenApproach()
        {
            int previousRate = Application.targetFrameRate;
            int previousSync = QualitySettings.vSyncCount;
            try
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = 8;
                // Revisit the exact formerly stalled approach with multiple physics ticks per frame.
                var approach = new Vector2(1044.58f, 627.2f);
                if (!ClearSegment(approach, GardenGateSpot))
                    throw new InvalidOperationException("The garden gate approach is blocked by a collider.");
                yield return WalkTo(approach);
                yield return WalkTo(GardenGateSpot);
                if (Physics2D.OverlapCircle(motor.Body.position, motor.Feet.bounds.extents.x, 1 << 8))
                    throw new InvalidOperationException("The slow-frame garden approach crossed its boundary.");
            }
            finally
            {
                Application.targetFrameRate = previousRate;
                QualitySettings.vSyncCount = previousSync;
            }
            Debug.Log("GARDEN_SLOW_FRAME_APPROACH_PASS");
        }

        bool ClearSegment(Vector2 from,Vector2 to) => motor.CanSweep(World(from), World(to));

        Vector2 FirstWaypoint(Vector2 start,Vector2 goal)
        {
            const int step=20;
            var queue=new Queue<Vector2Int>(); var visited=new HashSet<Vector2Int>();
            var first=new Dictionary<Vector2Int,Vector2>();
            var origin=Vector2Int.RoundToInt(start/step);
            queue.Enqueue(origin);visited.Add(origin);
            while(queue.Count>0)
            {
                var node=queue.Dequeue();Vector2 point=node==origin?start:(Vector2)node*step;
                // WalkTo accepts a five-pixel arrival radius. A doorway mark can touch the
                // foot-circle boundary, so plan to its reachable near side within that radius.
                if(node!=origin && (ClearSegment(point,goal) ||
                    ClearSegment(point,Vector2.MoveTowards(goal,point,4))))return first[node];
                for(int x=-1;x<=1;x++)for(int y=-1;y<=1;y++)
                {
                    var next=node+new Vector2Int(x,y);Vector2 at=(Vector2)next*step;
                    if(at.x<110||at.x>1040||at.y<180||at.y>800||visited.Contains(next)||!ClearSegment(point,at))continue;
                    visited.Add(next);queue.Enqueue(next);
                    first[next]=node==origin?at:first[node];
                }
            }
            return start;
        }
    }
}
