using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        static readonly Room[][] MemoryArrivals65 =
        {
            new[]{Room.Hall, Room.Study}, new[]{Room.Foyer, Room.Parlor},
            new[]{Room.Dining, Room.Hall}, new[]{Room.Parlor, Room.DeepRoom},
            new[]{Room.DeepRoom, Room.Foyer}
        };
        static readonly string[] MazeLandmarks =
        {
            "Spoon card", "Blue-ribbon tin", "Glasshouse lamp",
            "Chair-side memory", "Recipe sketches", "Glass of water"
        };
        static readonly int[] MazeStoryOrder = { 0, 3, 1, 4, 2, 5 };
        static readonly string[] MazePaintings =
            { "RecipeFold41", "MomRibbon67", "CareLamp68", "CareHand71", "CareRecipe71", "CareGlass71" };
        static readonly string[] MazeParents = { "Dad", "Mom", "Dad", "Mom", "Dad", "Mom" };
        static readonly string[][] MazeRecollections =
        {
            new[] {
                "Mum put me in charge of holding the bowl. She laughed every time I let it wobble.",
                "I did it on purpose the last time. Then she made me wipe the whole table. Fair enough.",
                "She taught me that two taps meant another round. I tapped back. After that I always knew how to join in."
            },
            new[] {
                "Your grandma ran a market stall before she had this kitchen. She could find her tins in a whole row by the knots she tied.",
                "At home she asked me to keep the blue one by the kettle. Your grandpa used the labels. She could spot that bit of blue from her chair.",
                "When I forgot which shelf to look on, she showed me the blue knot. It was her way of finding things long before she needed mine."
            },
            new[] {
                "I used to get so frustrated at night. I’d tell Mum she was home, louder each time. She’d just keep reaching for the latch.",
                "One night I heard her say she couldn’t see the step. I put the glasshouse lamp on and waited beside it. She came over and showed me where the latch stuck.",
                "Once the step was lit, she took my arm. We moved the little stool that kept catching her foot."
            },
            new[] {
                "When she was first diagnosed, I was scared to be alone with her. I knew so little. When she raised her voice, I found a reason to go to the kitchen.",
                "One night I pulled up a chair. I left my hand open between us. She put two fingers in it, and we stayed like that through a whole cup of tea.",
                "I thought I had to find the right thing to say. She just wanted somebody to stay. After that, I looked forward to our Thursdays."
            },
            new[] {
                "I started reading out the whole recipe. By the time I got to the dough, I’d lost track myself. Mum slid the notebook over and sketched the steps.",
                "She could see what came next and keep the bowl in front of her. I turned the page when she asked. We got flour all over those drawings.",
                "Mum put a floury finger on the spoon she’d drawn. I held the page still while she finished the batter."
            },
            new[] {
                "One night Eleanor kept calling from her chair. I thought she wanted to go upstairs. Your dad sat down and asked if her throat felt dry.",
                "He set the water where she pointed. She took it when she was ready. Then she asked him to tell her what you’d baked that day.",
                "I used to think I couldn’t do a whole night on my own. We took turns. That night she wanted the cup with the blue flowers, the one she always used at breakfast."
            }
        };
        static readonly string[][] MazeActions =
        {
            new[] { "Tap twice and listen", "Tap as fast as I can" },
            new[] { "Follow the biggest tin", "Follow Grandma’s ribbon" },
            new[] { "Turn up the lamp and wait", "Call from the next hall" },
            new[] { "Take her hand straight away", "Sit beside her and offer a hand" },
            new[] { "Leave the spoon drawing open", "Read all three steps aloud" },
            new[] { "Carry the glass to the next room", "Set the glass within reach" }
        };
        static readonly int[] MazeCorrectActions = { 0, 1, 0, 1, 0, 1 };
        static readonly string[] MazeReplies =
        {
            "Two taps from the next hall. She’s asking for another turn.",
            "There it is again, a little blue knot on the next turn.",
            "Now I can see the threshold. I can leave the light on for her.",
            "Her fingers are warm. I can stay a little while.",
            "The spoon goes round the bowl. The candle down the hall is lit again.",
            "It’s right where she can see it. The tune is coming from the glasshouse door."
        };

        readonly HashSet<Vector2Int> mazeSeen65 = new();
        const int MapScale = 8;
        Texture2D memoryMap65;
        Color32[] mapInk;
        RectTransform mazeMapCard65, mazeListenCard66;
        Text mazeDirection67;
        Vector2 mazeToward66;
        Vector2Int mazeMapPosition66 = new(-1, -1);
        float mazeListenUntil66;
        bool showMazeMap65;
        Sprite farewell65;

        void BeginBakeryHandoff66()
        {
            MarkDialogueStart("bakery-handoff");
            Say("Grandma", Expression.Warm, new[]{
                "The doctor said the shaking was a separate thing. Would you steady the bowl for me?"
            }, () => Say("Grace", Expression.Warm, new[]{
                "I’ve got it. Want one more turn together? I liked standing here with you."
            }, () => Say("Grandma", Expression.Warm, new[]{
                "So did I. Next time I make biscuits, will you stand by me again?",
                "Let the dough rest. I’m going through the dining room to get the star tin. Wait here for me, love."
            }, () =>
            {
                var departure = grandma.Feet;
                var stop = departure + new Vector2(0, 145);
                PauseBeat(1.65f, () =>
                {
                    StopGrandma();
                    PlayDoor(false, .22f);
                    PlayDisplacedMusic();
                    grandma.View.gameObject.SetActive(false);
                    grandmaShadow.enabled = false;
                    hud.Fade(0);
                    Say("Grace", Expression.Concern, new[]{
                        "Grandma? I can hear our tune through the dining-room door.",
                        "I’ll find you. We can go back together before the dough’s ready."
                    }, EnterDisplaced65);
                }, t =>
                {
                    MoveGrandma(Vector2.Lerp(departure, stop, Mathf.SmoothStep(0, 1, t)));
                    hud.Fade(Mathf.SmoothStep(0, .9f, Mathf.InverseLerp(.44f, 1, t)));
                }, realTime: true);
            })));
        }

        void EnterDisplaced65()
        {
            Bakery.bakeryComplete = true;
            storyDemo.displacedPasses65 = 0;
            storyDemo.displacedGuidance70 = 0;
            storyDemo.step = Beat.Displaced65;
            storyDemo.houseMaze = false;
            PlayPhrase(false);
            Enter(Room.Kitchen, grace.Feet);
            SaveKeepsake();
            Notice(null, "Dad’s voice is coming from the marked door.", 4f);
        }

        const string QuietDisplacedDoor = "Try the quiet door";
        int DisplacedLesson => storyDemo.displacedPasses65 switch { 0 => 0, 2 => 1, _ => -1 };
        bool NeedsDisplacedLesson => DisplacedLesson >= 0 && !BakeryHas(storyDemo.displacedGuidance70, DisplacedLesson);

        void DisplacedTargets65(List<Target> list)
        {
            int index = 0;
            foreach (var edge in floorplan)
            {
                if (edge.a != currentRoom && edge.b != currentRoom) continue;
                Room normal = edge.a == currentRoom ? edge.b : edge.a;
                Room roomLeft = currentRoom;
                int door = index++;
                string label = door != 0 ? QuietDisplacedDoor : NeedsDisplacedLesson ?
                    (DisplacedLesson == 0 ? "Listen for Dad at the doorway" : "Listen for Mom at the doorway") : "Follow the tune through the door";
                list.Add(HouseDoor(normal, label, () =>
                {
                    if (door != 0)
                    {
                        Notice(null, "Nothing on the other side. The tune is by the marked door.", 3f);
                        return;
                    }
                    if (NeedsDisplacedLesson) RecallDisplacedLesson();
                    else CrossDisplaced65(roomLeft, normal, door);
                }));
            }
        }

        void RecallDisplacedLesson()
        {
            int lesson = DisplacedLesson;
            var painting = Plate41(lesson == 0 ? "CareBell68" : "MomRibbon67");
            toastLeft = 0;
            if (toast) toast.gameObject.SetActive(false);
            hud.Picture(painting);
            PauseBeat(.7f, () =>
            {
                if (lesson == 0)
                    Say("Dad", Expression.Warm, new[]{
                        "I could hear you laughing all the way from my study. I sat down for one race and stayed until the last tray came out.",
                        "Some days the kitchen felt like work. That day Mum made me laugh so hard I forgot to put the timer on.",
                        "She left that little bell by the stairs, but at the bowl she always called me with two taps of her spoon."
                    }, () => Say("Grace", Expression.Warm, new[]{ "Tap, tap. I can hear it through this door." },
                        () => FinishDisplacedLesson(lesson)));
                else
                    Say("Mom", Expression.Quiet, new[]{
                        "I used to bring a cup to her chair on Thursdays. She always left the tin with the blue ribbon by the kettle for me.",
                        "If you find that blue knot, go the way she used to take her tea."
                    }, () => Say("Grace", Expression.Reflective, new[]{ "I saw a little blue knot at the next door." },
                        () => FinishDisplacedLesson(lesson)));
                if (verifyingRoute) StartCoroutine(CaptureMazeMemory("v71-displaced-parent-" + lesson, painting));
            }, hud.EaseIntoCarePicture, realTime: true);
        }

        void FinishDisplacedLesson(int lesson)
        {
            storyDemo.displacedGuidance70 |= 1 << lesson;
            hud.Picture(null);
            PlayPhrase(false);
            ConfigureStoryRoom();
            SaveKeepsake();
        }

        void CrossDisplaced65(Room from, Room expected, int door)
        {
            int step = storyDemo.displacedPasses65++;
            PlayDoor(true, .45f);
            houseShock = .64f;
            if (step >= MemoryArrivals65.Length)
            {
                StartRememberingMaze65();
                return;
            }
            var destinations = MemoryArrivals65[step];
            Room to = destinations[door % destinations.Length];
            if (to == from || to == expected) to = destinations[1 - door % destinations.Length];
            if (to == from || to == expected)
                to = from != Room.Kitchen && expected != Room.Kitchen ? Room.Kitchen :
                    from != Room.Parlor && expected != Room.Parlor ? Room.Parlor : Room.Study;
            var exits = Array.FindAll(floorplan, p => p.a == to || p.b == to);
            var entrance = exits[(door + step + 1) % exits.Length];
            Room opposite = entrance.a == to ? entrance.b : entrance.a;
            Vector2 arrival = InsideDoor(opposite, to);
            Enter(to, arrival);
            closeDoorAt = Time.unscaledTime + .45f;
            SaveKeepsake();
            Notice(null, NeedsDisplacedLesson ? "There’s a voice by the marked door." : "The tune moved. Follow it to the next marked door.", 4f);
            Debug.Log("V65_DISPLACED_CROSS: " + storyDemo.displacedPasses65 + " / " + from + " door for " + expected + " => " + to);
        }

        void StartRememberingMaze65()
        {
            toastLeft = 0;
            if (toast) toast.gameObject.SetActive(false);
            storyDemo.step = Beat.Maze;
            storyDemo.memoryMaze65 = true;
            storyDemo.expandedCareMaze71 = true;
            storyDemo.houseMaze = false;
            storyDemo.newPassages = false;
            storyDemo.mazeMemories = 0;
            storyDemo.sealedWings = storyDemo.fadingWing = 0;
            mazeSeen65.Clear();
            Enter(Room.Compass);
            PlayMazeMusic();
            if (verifyingRoute && music.Current && music.Current.name == "Maze-Part1") Debug.Log("V72_MAZE_SCORE_ENTRY_PASS");
            SaveKeepsake();
            Say("Grace", Expression.Quiet, new[]{
                "I’ll take Grandma’s hand when I find her. If the rooms change again, we can stop and listen together.",
                "Their memories are in these halls. I can follow the tune from one to the next.",
                "Follow the light. R plays the tune and M shows the rooms you’ve walked through."
            });
        }

        int NextMazeMemory()
        {
            foreach (int index in MazeStoryOrder)
            {
                if (index >= 3 && !storyDemo.expandedCareMaze71) continue;
                if (!BakeryHas(storyDemo.mazeMemories, index)) return index;
            }
            return MazeLandmarks.Length;
        }

        Vector2 MazeDestination65()
        {
            int next = NextMazeMemory();
            return next < MazeLandmarks.Length ? PassagePoint((char)('1' + next)) : passageExit;
        }

        void VisitMemoryTrace65(char tile)
        {
            int index = tile - '1';
            if (index < 0 || index >= MazeLandmarks.Length || index != NextMazeMemory()) return;
            MarkDialogueStart("maze:" + index);
            toastLeft = 0;
            if (toast) toast.gameObject.SetActive(false);
            ShowMazeLandmark(index);
            PauseBeat(.7f, () =>
            {
                Say(MazeParents[index], index is 2 or 3 or 5 ? Expression.Quiet : Expression.Warm, MazeRecollections[index],
                    () => ChooseMazeAction(index));
                if (verifyingRoute) StartCoroutine(CaptureMazeMemory("v71-maze-memory-" + index, Plate41(MazePaintings[index])));
            }, progress => EaseIntoMazeLandmark(index, progress), realTime: true);
        }

        void ShowMazeLandmark(int index)
        {
            hud.Picture(Plate41(MazePaintings[index]));
            EaseIntoMazeLandmark(index, 0);
        }

        void EaseIntoMazeLandmark(int index, float progress) =>
            hud.EaseIntoCarePicture(progress, index == 0 ? .46f : 1f);

        void ChooseMazeAction(int index)
        {
            Offer("At the " + MazeLandmarks[index].ToLowerInvariant(), MazeActions[index], choice =>
            {
                if (choice != MazeCorrectActions[index])
                {
                    Say("Grace", Expression.Reflective, new[]{ MazeTryAgain[index] }, () => ChooseMazeAction(index));
                    return;
                }
                if (index == 0)
                {
                    Play("RM_StoryTap", .22f);
                    PauseBeat(.24f, () =>
                    {
                        Play("RM_StoryTap", .22f);
                        PauseBeat(.56f, () =>
                        {
                            Play("RM_StoryTap", .12f);
                            PauseBeat(.24f, () =>
                            {
                                Play("RM_StoryTap", .12f);
                                CompleteMazeMemory(index);
                            }, realTime: true);
                        }, realTime: true);
                    }, realTime: true);
                }
                else CompleteMazeMemory(index);
            });
            requiredChoice = true;
        }

        static readonly string[] MazeTryAgain =
        {
            "The hall stays quiet. Dad said she always left a little gap after the second tap.",
            "The largest tin has a plain lid. Grandma marked the one she could find by touch.",
            "My voice carries, but the step is still dark. What did Dad leave on for her?",
            "She pulls back a little. I can sit close enough for her to reach me when she’s ready.",
            "She’s still looking at the first drawing. The flour’s already in the bowl. Which picture comes next?",
            "She looks toward the table. The cup will be easier to find if I leave it where she’s pointing."
        };

        void CompleteMazeMemory(int index)
        {
            storyDemo.mazeMemories |= 1 << index;
            BuildEchoDirections();
            RefreshPassageGrid();
            PlayPhrase(false);
            SaveKeepsake(false);
            Debug.Log("V70_MAZE_CARE_PASS: " + MazeLandmarks[index]);
            Say("Grace", Expression.Reflective, new[]{ MazeReplies[index] }, () =>
            {
                if (index == (storyDemo.expandedCareMaze71 ? 5 : 2)) RememberSlippers69();
                else hud.Picture(null);
            });
        }

        void RememberSlippers69()
        {
            var slippers = Plate41("CareSlippers69");
            hud.Picture(slippers);
            if (verifyingRoute)
            {
                if (!hud.ShowsPicture(slippers)) throw new InvalidOperationException("The slipper memory was not visible.");
                StartCoroutine(Capture("v69-care-slippers"));
            }
            PauseBeat(.8f, () => Say("Dad", Expression.Quiet, new[]{
                "I couldn’t picture doing this every night. Your mum and I took turns. Whoever was up put the slippers where Mum could reach them.",
                "She’d hold out her hand if she wanted help. Some nights she’d do them herself and walk me down the hall.",
                "At the window she’d point out which tree was moving first. I still look for that tree when the wind picks up."
            }, () => hud.Picture(null)), hud.EaseIntoCarePicture, realTime: true);
        }

        void ShowCareTrace68(string art, string words, string id, string nextLine = null, Action after = null)
        {
            toastLeft = 0;
            if (toast) toast.gameObject.SetActive(false);
            hud.HideAutosaveSuccess();
            SaveKeepsake(false);
            hud.Picture(Plate41(art));
            PauseBeat(.86f, () =>
            {
                if (verifyingRoute) Debug.Log("V68_CARE_TRACE: " + id);
                Say("Grace", Expression.Reflective, nextLine == null ? new[]{words} : new[]{words, nextLine}, () =>
                {
                    if (after == null) hud.Picture(null);
                    else after();
                    if (storyDemo.step == Beat.Displaced65) ConfigureStoryRoom();
                });
            }, hud.EaseIntoCarePicture, realTime: true);
        }

        void MemoryMazeControls65(int x, int y, Vector2 toward)
        {
            bool discovered = mazeSeen65.Add(new Vector2Int(x, y));
            mazeToward66 = toward;
            if (!mazeListenCard66)
            {
                mazeListenCard66 = KitchenFrame(hud.OverlayRoot, "Maze controls", new Rect(0, 0, 338, 83), false);
                mazeListenCard66.anchorMin = mazeListenCard66.anchorMax = mazeListenCard66.pivot = new Vector2(1, 1);
                mazeListenCard66.anchoredPosition = new Vector2(-19, -24);
                var listen = KitchenButton(mazeListenCard66, "Listen to the music box", new Rect(9, 7, 236, 38), ListenInMaze66);
                KitchenText((RectTransform)listen.transform, "Listen label", new Rect(3, 0, 230, 38), "R  ·  Follow the tune", 19, FolioPaper);
                var map = KitchenButton(mazeListenCard66, "Toggle passage map", new Rect(250,7,79,38),
                    () => { if (InPassages && CanExplore) showMazeMap65 = !showMazeMap65; });
                KitchenText((RectTransform)map.transform, "Map key", new Rect(1,0,77,38), "M  Map", 17, FolioPaper);
                mazeDirection67 = KitchenText(mazeListenCard66, "Next turn", new Rect(12, 48, 314, 26), "", 17, FolioInk);
            }
            mazeListenCard66.gameObject.SetActive(true);
            int next = NextMazeMemory();
            string goal = next == MazeLandmarks.Length ? "Glasshouse door" : MazeLandmarks[next];
            mazeDirection67.text = StoryText.Format(toward == Vector2.zero ? "{0} · Here" : "{0} · Go {1}",
                StoryText.Display(goal), StoryText.Display(MazeDirection67(toward)));
            if (Input.GetKeyDown(KeyCode.R)) ListenInMaze66();
            if (Input.GetKeyDown(KeyCode.M)) showMazeMap65 = !showMazeMap65;
            if (!showMazeMap65) { if (mazeMapCard65) mazeMapCard65.gameObject.SetActive(false); return; }
            if (!mazeMapCard65)
            {
                mazeMapCard65 = KitchenFrame(hud.OverlayRoot, "Paths Grace remembers", new Rect(0,0,311,278), false);
                mazeMapCard65.anchorMin = mazeMapCard65.anchorMax = mazeMapCard65.pivot = Vector2.one;
                // Leave the right-hand item button accessible even on a short viewport.
                mazeMapCard65.anchoredPosition = new Vector2(-116, -122);
                KitchenText(mazeMapCard65,"Map heading",new Rect(12,7,289,29),"Paths Grace remembers",19,FolioInk);
                memoryMap65 = new Texture2D(passages[0].Length * MapScale, passages.Length * MapScale,
                    TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
                mapInk = new Color32[memoryMap65.width * memoryMap65.height];
                var sketch = PantryImage(mazeMapCard65, "Explored passages", new Rect(18,39,275,207), memoryMap65);
                sketch.raycastTarget = true;
                var closeMap = sketch.gameObject.AddComponent<Button>();
                closeMap.navigation = new Navigation { mode = Navigation.Mode.None };
                closeMap.onClick.AddListener(HideMazeMap65);
                KitchenText(mazeMapCard65,"Map key",new Rect(13,248,285,25),"Gold: Grace  ·  Blue: waypoints  ·  M: close",16,FolioInk);
            }
            bool wasVisible = mazeMapCard65.gameObject.activeSelf;
            mazeMapCard65.gameObject.SetActive(true);
            if (!discovered && wasVisible && mazeMapPosition66 == new Vector2Int(x, y)) return;
            mazeMapPosition66 = new Vector2Int(x, y);
            // Sketch only the cells Grace has seen. Marks and their key stay legible
            // even when the display downsamples the whole page.
            int w = memoryMap65.width, h = memoryMap65.height;
            var paper = new Color32(27,43,42,255);
            var chalk = new Color32(199,189,157,255);
            var blue = new Color32(107,205,238,255);
            for (int i = 0; i < mapInk.Length; ++i) mapInk[i] = paper;
            bool Seen(int col, int row) => mazeSeen65.Contains(new Vector2Int(col,row)) &&
                !PassageSolid(PassageAt(col,row));
            void Dot(int col, int row, int radius, Color32 ink)
            {
                for (int j = -radius; j <= radius; j++)
                for (int i = -radius; i <= radius; i++)
                {
                    int u = col*MapScale + MapScale/2 + i;
                    int v = row*MapScale + MapScale/2 + j;
                    if (u >= 0 && v >= 0 && u < w && v < h && i*i + j*j <= radius*radius)
                        mapInk[(h-1-v)*w+u] = ink;
                }
            }
            foreach (var cell in mazeSeen65)
            {
                int col = cell.x, row = cell.y;
                if (!Seen(col,row)) continue;
                bool east = Seen(col+1,row), south = Seen(col,row+1);
                int at = (h-1-row*MapScale-MapScale/2)*w + col*MapScale + MapScale/2;
                for (int i = 0; i <= MapScale; ++i)
                for (int j = -2; j <= 2; ++j)
                {
                    if (east) mapInk[at+i+j*w] = chalk;
                    if (south) mapInk[at-i*w+j] = chalk;
                }
                Dot(col,row,2,chalk);
            }
            foreach (var cell in mazeSeen65)
            {
                char tile = PassageAt(cell.x,cell.y);
                if (tile < '1' || tile > (storyDemo.expandedCareMaze71 ? '6' : '3')) continue;
                Dot(cell.x,cell.y,6,paper);
                Dot(cell.x,cell.y,5,blue);
            }
            Dot(x,y,8,paper);
            Dot(x,y,6,new Color32(255,201,95,255));
            Dot(x,y,2,new Color32(255,247,208,255));
            memoryMap65.SetPixels32(mapInk);
            memoryMap65.Apply(false);
        }

        static string MazeDirection67(Vector2 toward) =>
            toward.x > 0 ? "right" : toward.x < 0 ? "left" : toward.y > 0 ? "down" : "up";

        void ListenInMaze66()
        {
            if (!InPassages || !CanExplore) return;
            PlayPhrase(false);
            mazeListenUntil66 = Time.unscaledTime + 4;
            string direction = MazeDirection67(mazeToward66);
            int next = NextMazeMemory();
            string goal = next == MazeLandmarks.Length ? "glasshouse door" : MazeLandmarks[next].ToLowerInvariant();
            Notice(null, mazeToward66 == Vector2.zero ? StoryText.Format("You’re at the {0}.", StoryText.Display(goal)) :
                StoryText.Format("Music box: go {0} here for the {1}.", StoryText.Display(direction), StoryText.Display(goal)), 3.8f);
        }

        void HideMazeMap65()
        {
            showMazeMap65 = false;
            mazeMapPosition66 = new Vector2Int(-1, -1);
            if (mazeMapCard65) mazeMapCard65.gameObject.SetActive(false);
        }

        void LeaveRememberingMaze65()
        {
            if (NextMazeMemory() < MazeLandmarks.Length)
            {
                Say("Grace", Expression.Quiet, new[]{"The tune is still missing a note. I’ll stop and listen for the way back to it."});
                return;
            }
            HideMazeMap65();
            if (mazeListenCard66) mazeListenCard66.gameObject.SetActive(false);
            music.Play(null, fade:1.65f);
            PauseBeat(2.15f, () =>
            {
                storyDemo.step = Beat.Glasshouse65;
                Enter(Room.DeepRoom, new Vector2(576,653));
                transition = 0;
                PlayRelaxMusic();
                ShowGlasshouse65();
                SaveKeepsake();
                PauseBeat(.8f, () => { hud.Fade(0); SayGlasshouse65(); }, t => hud.Fade(1 - t));
            }, t =>
            {
                passageAlarm = Mathf.SmoothStep(0, 1, t * 1.5f);
                passagePaint.SetFloat("_Collapse", t);
                hud.Fade(Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.4f, 1, t)));
            });
        }

        void ShowGlasshouse65()
        {
            if (!farewell65)
            {
                var art = Resources.Load<Texture2D>("Story65/GreenhouseFarewell");
                farewell65 = InventorySprite(art, new Rect(0, 0, art.width, art.height));
            }
            hud.Picture(farewell65);
        }

        void SayGlasshouse65()
        {
            MarkDialogueStart("farewell");
            ShowGlasshouse65();
            Say("Grandma", Expression.Warm, new[]{"I kept the music box on my lap. I thought you’d know the song."}, () =>
                Say("Grace", Expression.Concern, new[]{
                    "I came to take you home. I know the way now. I can hold your hand the whole time."
                }, () => Say("Grandma", Expression.Warm, new[]{
                    "Come sit with me first. Listen. You can hear the kitchen clock from here."
                }, () => GlasshouseShot69("GoodbyeHands69", SayAtGlasshouseBench69))));
        }

        void SayAtGlasshouseBench69()
        {
            Say("Grandma", Expression.Quiet, new[]{
                "Your dad took this one. He laughed when he saw the flour on both our noses.",
                "Take it with you. He’ll be glad you remembered the day."
            }, () => Say("Grace", Expression.Quiet, new[]{
                "I wish I could take you too."
            }, () => Say("Grandma", Expression.Warm, new[]{
                "I know, love. Sit with your dad a little while when you get back. Leave this door open a crack for me."
            }, SayAtGlasshouseDoor69)));
        }

        void SayAtGlasshouseDoor69()
        {
            Say("Grace", Expression.Quiet, new[]{"Goodnight, Grandma."}, () =>
                Say("Grandma", Expression.Warm, new[]{"Goodnight, Gracie."}, LeaveGarden));
        }

        void GlasshouseShot69(string art, Action after)
        {
            var panel = Plate41(art);
            PauseBeat(.28f, () =>
            {
                hud.Picture(panel);
                if (verifyingRoute)
                {
                    if (!hud.ShowsPicture(panel)) throw new InvalidOperationException("Missing farewell painting " + art);
                    Debug.Log("V69_FAREWELL_PANEL: " + art);
                }
                PauseBeat(.8f, () =>
                {
                    hud.Fade(0);
                    if (verifyingRoute) StartCoroutine(Capture("v69-" + art));
                    after();
                }, t =>
                {
                    hud.Fade(.72f * (1 - Mathf.SmoothStep(0, 1, t)));
                    hud.EaseIntoCarePicture(t);
                }, realTime: true);
            }, t => hud.Fade(.72f * Mathf.SmoothStep(0, 1, t)), realTime: true);
        }
    }
}
