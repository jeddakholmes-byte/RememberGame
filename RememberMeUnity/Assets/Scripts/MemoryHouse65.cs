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
            "Spoon card", "Blue-ribbon tin", "Glasshouse lamp"
        };
        static readonly string[] MazePaintings = { "RecipeFold41", "MomRibbon67", "CareLamp68" };
        static readonly string[] MazeParents = { "Dad", "Mom", "Dad" };
        static readonly string[] MazeReminders =
        {
            "Remember how she laughed when she beat you? Tap the spoon twice. That was how she asked me for another go.",
            "Before any of us lived here, she kept the ribbon from her first market stall. She always tied it around the tin she meant to take with her.",
            "I used to leave that lamp on when she got up looking for home. Then I’d bring her slippers and walk beside her."
        };
        static readonly string[][] MazeActions =
        {
            new[] { "Tap twice and listen", "Tap as fast as I can" },
            new[] { "Follow the biggest tin", "Follow Grandma’s ribbon" },
            new[] { "Turn up the lamp and wait", "Call from the next hall" }
        };
        static readonly string[] MazeReplies =
        {
            "Two taps from the next hall. She’s playing back.",
            "There it is again, a little blue knot on the next turn.",
            "Now I can see the threshold. I can leave the light on for her."
        };

        readonly HashSet<Vector2Int> mazeSeen65 = new();
        Texture2D memoryMap65;
        RectTransform mazeMapCard65, mazeListenCard66;
        Text mazeDirection67;
        Vector2 mazeToward66;
        Vector2Int mazeMapPosition66 = new(-1, -1);
        float mazeListenUntil66;
        bool showMazeMap65;
        Sprite farewell65;

        void BeginBakeryHandoff66()
        {
            Say("Grandma", Expression.Warm, new[]{
                "Let the dough rest a bit. I’ll fetch the tin with the star on it."
            }, () => PauseBeat(1.35f, () =>
            {
                PlayMazeMusic();
                grandma.View.gameObject.SetActive(false);
                grandmaShadow.enabled = false;
                hud.Fade(0);
                Say("Grace", Expression.Concern, new[]{
                    "Grandma? I can hear our tune through the dining-room door.",
                    "I’ll find you. We can go back together before the dough’s ready."
                }, EnterDisplaced65);
            }, t => hud.Fade(Mathf.Sin(t * Mathf.PI) * .66f), realTime: true));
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
            ShowMazeLandmark(lesson);
            PauseBeat(.7f, () =>
            {
                if (lesson == 0)
                    Say("Dad", Expression.Warm, new[]{
                        "I heard you two laughing all the way from the study. Remember the noise she made with the spoon when she wanted another race?"
                    }, () => Say("Grace", Expression.Warm, new[]{ "Tap, tap. I can hear it through this door." },
                        () => FinishDisplacedLesson(lesson)));
                else
                    Say("Mom", Expression.Warm, new[]{
                        "She had a stall before she had this kitchen. That bit of blue used to tie up her tins for market. I used to follow it all the way to her table."
                    }, () => Say("Grace", Expression.Reflective, new[]{ "I saw a little blue knot at the next door." },
                        () => FinishDisplacedLesson(lesson)));
            }, progress => EaseIntoMazeLandmark(lesson, progress), realTime: true);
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
            storyDemo.houseMaze = false;
            storyDemo.newPassages = false;
            storyDemo.mazeMemories = 0;
            storyDemo.sealedWings = storyDemo.fadingWing = 0;
            mazeSeen65.Clear();
            Enter(Room.Compass);
            SaveKeepsake();
            Say("Grace", Expression.Quiet, new[]{
                "I’ll take Grandma’s hand when I find her. If the rooms change again, we can stop and listen together.",
                "Dad said to listen for her spoon. Mom said to look for the ribbon. I’ll start with the sound.",
                "Follow the light. R plays the tune and M shows the rooms you’ve walked through."
            });
        }

        int NextMazeMemory()
        {
            for (int i = 0; i < MazeLandmarks.Length; i++)
                if (!BakeryHas(storyDemo.mazeMemories, i)) return i;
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
            ShowMazeLandmark(index);
            PauseBeat(.7f, () => Say(MazeParents[index], Expression.Warm, new[]{ MazeReminders[index] },
                () => ChooseMazeAction(index)), progress => EaseIntoMazeLandmark(index, progress), realTime: true);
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
                if (choice != (index == 1 ? 1 : 0))
                {
                    Say(MazeParents[index], Expression.Quiet, new[]{ MazeReminders[index] }, () => ChooseMazeAction(index));
                    return;
                }
                if (index == 0)
                {
                    Play("RM_StoryTap", .22f);
                    PauseBeat(.24f, () => { Play("RM_StoryTap", .22f); CompleteMazeMemory(index); }, realTime: true);
                }
                else CompleteMazeMemory(index);
            });
            requiredChoice = true;
        }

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
                if (index == 2) RememberSlippers69();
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
            PauseBeat(.8f, () => Say("Grace", Expression.Reflective, new[]{
                "When Grandma wanted to go home at night, Dad used to kneel and put on her slippers before they walked the hall.",
                "I thought he only did that once. That’s the same walk, over and over, on all these pages."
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
                KitchenText(mazeListenCard66, "Map key", new Rect(253, 7, 76, 38), "M  Map", 17, FolioInk);
                mazeDirection67 = KitchenText(mazeListenCard66, "Next turn", new Rect(12, 48, 314, 26), "", 17, FolioInk);
            }
            mazeListenCard66.gameObject.SetActive(true);
            int next = NextMazeMemory();
            string goal = next == MazeLandmarks.Length ? "Glasshouse door" : MazeLandmarks[next];
            mazeDirection67.text = goal + (toward == Vector2.zero ? " · Here" : " · Go " + MazeDirection67(toward));
            if (Input.GetKeyDown(KeyCode.R)) ListenInMaze66();
            if (Input.GetKeyDown(KeyCode.M)) showMazeMap65 = !showMazeMap65;
            if (!showMazeMap65) { if (mazeMapCard65) mazeMapCard65.gameObject.SetActive(false); return; }
            if (!mazeMapCard65)
            {
                mazeMapCard65 = KitchenFrame(hud.OverlayRoot, "Paths Grace remembers", new Rect(0,0,311,278), false);
                mazeMapCard65.anchorMin = mazeMapCard65.anchorMax = mazeMapCard65.pivot = Vector2.one;
                mazeMapCard65.anchoredPosition = new Vector2(-19, -122);
                KitchenText(mazeMapCard65,"Map heading",new Rect(12,7,289,29),"Paths Grace remembers",19,FolioInk);
                memoryMap65 = new Texture2D(passages[0].Length, passages.Length, TextureFormat.RGBA32, false);
                memoryMap65.filterMode = FilterMode.Point;
                PantryImage(mazeMapCard65, "Explored passages", new Rect(18,39,275,207), memoryMap65);
                KitchenText(mazeMapCard65,"Map key",new Rect(13,248,285,25),"Gold: Grace  ·  Blue: waypoints  ·  M: close",16,FolioInk);
            }
            bool wasVisible = mazeMapCard65.gameObject.activeSelf;
            mazeMapCard65.gameObject.SetActive(true);
            if (!discovered && wasVisible && mazeMapPosition66 == new Vector2Int(x, y)) return;
            mazeMapPosition66 = new Vector2Int(x, y);
            var cells = new Color32[passages[0].Length * passages.Length];
            int Put(int px, int py) => (passages.Length - 1 - py) * passages[0].Length + px;
            for (int row = 0; row < passages.Length; row++)
            for (int col = 0; col < passages[row].Length; col++)
                cells[Put(col, row)] = new Color32(34, 38, 32, 255);
            foreach (var cell in mazeSeen65)
                if (!PassageSolid(PassageAt(cell.x, cell.y)))
                    cells[Put(cell.x, cell.y)] = PassageAt(cell.x, cell.y) is '1' or '2' or '3' ?
                        new Color32(151, 184, 185, 255) : new Color32(167, 160, 132, 255);
            cells[Put(x,y)] = new Color32(255, 202, 97, 255);
            memoryMap65.SetPixels32(cells);
            memoryMap65.Apply();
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
            Notice(null, mazeToward66 == Vector2.zero ? "You’re at the " + goal + "." :
                "Music box: go " + direction + " here for the " + goal + ".", 3.8f);
        }

        void HideMazeMap65()
        {
            showMazeMap65 = false;
            mazeMapPosition66 = new Vector2Int(-1, -1);
            if (mazeMapCard65) mazeMapCard65.gameObject.SetActive(false);
        }

        void LeaveRememberingMaze65()
        {
            if ((storyDemo.mazeMemories & 7) != 7)
            {
                Say("Grace", Expression.Quiet, new[]{"The tune is still missing a note. I’ll stop and listen for the way back to it."});
                return;
            }
            HideMazeMap65();
            if (mazeListenCard66) mazeListenCard66.gameObject.SetActive(false);
            Play("RM_Swell", .39f);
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
            PlayPhrase(false);
            PauseBeat(AudioTiming57.MusicBoxShortLength, () =>
                GlasshouseShot69("GoodbyeDoor69", () =>
                    Say("Grace", Expression.Quiet, new[]{"One…"}, () =>
                        Say("Grandma", Expression.Warm, new[]{"Two. Goodnight, Gracie."}, () =>
                            Say("Grace", Expression.Quiet, new[]{"Goodnight, Grandma."}, LeaveGarden)))), realTime: true);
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
