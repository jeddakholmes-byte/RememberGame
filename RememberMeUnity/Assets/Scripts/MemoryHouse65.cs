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
        static readonly string[] MemoryTurns65 =
        {
            "The kitchen door leads to the clock hall. Listen for Grandma.",
            "The hall comes out somewhere else. Try another door.",
            "The table looks familiar. The doorway does not.",
            "The rooms won't stay where they belong. Keep going.",
            "The tune is closer. Follow it through one last door."
        };
        static readonly string[] CareTrace65 =
        {
            "Dad drew the spoon three times. He left just one picture out at a time so Grandma could choose the next step.",
            "Mom’s blue ribbon. Some mornings the sugar was in a different tin. Mom moved the ribbon so Grandma could still find it herself.",
            "The glasshouse lamp. Mom left it on so Grandma could see somewhere familiar, even when she woke in the dark.",
            "Dad wrote the times down. ‘2:10. Dressed to go home. 3:40. Up again. Work in two hours.’",
            "Mom wrapped the glass so Grandma could hold it. ‘Wake me the next time,’ she told Dad. ‘I can sit with her for a while.’",
            "Dad fell asleep next to his cold coffee. Mom covered his shoulders, then sat by Grandma’s door until it was time to get dressed for work."
        };
        static readonly string[] CarePaintings68 =
            { "RecipeFold41", "MomRibbon67", "CareLamp68", "CareNight68", "CareWater68", "CareNight68" };
        static readonly string[] BringGrandmaHome69 =
        {
            "I thought Dad just liked drawing. I could bring the spoon card with us so we could bake again at home.",
            "Mom will know which tin to put out. I just need to find Grandma and show her the way.",
            "I thought if I found her, I could walk her all the way home. They must have walked with her like that so many times."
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
            storyDemo.displacedCare68 = 0;
            storyDemo.step = Beat.Displaced65;
            storyDemo.houseMaze = false;
            PlayPhrase(false);
            Enter(Room.Kitchen, grace.Feet);
            SaveKeepsake();
            Notice(null, "Follow the tune through the door to the dining room.", 5f);
        }

        void DisplacedTargets65(List<Target> list)
        {
            int index = 0;
            foreach (var edge in floorplan)
            {
                if (edge.a != currentRoom && edge.b != currentRoom) continue;
                Room normal = edge.a == currentRoom ? edge.b : edge.a;
                Room roomLeft = currentRoom;
                int door = index++;
                list.Add(HouseDoor(normal, "Try the door to " + houseLabels[(int)normal],
                    () => CrossDisplaced65(roomLeft, normal, door)));
            }

            int trace = currentRoom switch { Room.Kitchen => 0, Room.Hall => 1, Room.Study => 2, _ => -1 };
            if (trace < 0 || BakeryHas(storyDemo.displacedCare68, trace)) return;
            var detail = trace switch
            {
                0 => Spot(765, 356, "Look at the wrapped glass", () => ExploreDisplacedCare68(0)),
                1 => Spot(678, 419, "Look at the note under the clock", () => ExploreDisplacedCare68(1)),
                _ => Spot(452, 446, "Look at Dad’s chair", () => ExploreDisplacedCare68(2))
            };
            list.Add(detail);
        }

        void ExploreDisplacedCare68(int trace)
        {
            storyDemo.displacedCare68 |= 1 << trace;
            string[] art = { "CareWater68", "CareBell68", "CareNight68" };
            string[] words =
            {
                "Mom wrapped the glass in cloth so Grandma could grip it. Grandma put my hands around it when it was my turn to drink.",
                "Dad drew a little bell on the paper. Mom said if Grandma rang it, whoever was awake could sit with her.",
                "His cardigan is still warm. From the doorway I thought he was reading. He’d fallen asleep with his coat on."
            };
            ShowCareTrace68(art[trace], words[trace], "displaced-" + trace);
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
            Notice(null, MemoryTurns65[step], 4.5f);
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
                "Three things from home are caught in these corridors. Each one brings back a part of Grandma’s tune.",
                "Follow the gold light and the direction at the top. R winds the music box, and M shows where you’ve been."
            });
        }

        Vector2 MazeDestination65()
        {
            for (int i = 0; i < 3; i++)
                if (!BakeryHas(storyDemo.mazeMemories, i)) return PassagePoint((char)('1' + i));
            return passageExit;
        }

        void VisitMemoryTrace65(char tile)
        {
            int index = tile - '1';
            if (index < 0 || index >= CareTrace65.Length || BakeryHas(storyDemo.mazeMemories, index)) return;
            storyDemo.mazeMemories |= 1 << index;
            if (index < 3)
            {
                BuildEchoDirections();
                PlayPhrase(false);
            }
            ShowCareTrace68(CarePaintings68[index], CareTrace65[index], "passage-" + tile,
                nextLine: index < BringGrandmaHome69.Length ? BringGrandmaHome69[index] : null,
                after: index == 3 ? RememberSlippers69 : null);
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
            if (verifyingRoute && (id == "passage-4" || id == "passage-5" || id == "passage-6"))
            {
                if (!hud.HasIllustration) throw new InvalidOperationException("The optional care painting was not visible.");
                StartCoroutine(Capture("v68-second-maze-" + id));
            }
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
            string goal = (storyDemo.mazeMemories & 7) == 7 ? "Glasshouse door" :
                "Fragment " + (BakeryCount(storyDemo.mazeMemories & 7) + 1) + " / 3";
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
                KitchenText(mazeMapCard65,"Map key",new Rect(13,248,285,25),"Gold: Grace  ·  Blue: care traces  ·  M: close",16,FolioInk);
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
                    cells[Put(cell.x, cell.y)] = PassageAt(cell.x, cell.y) is '4' or '5' or '6' ?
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
            string goal = (storyDemo.mazeMemories & 7) == 7 ? "glasshouse door" : "next fragment";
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
