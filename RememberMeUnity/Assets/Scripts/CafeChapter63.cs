using System;
using System.Collections.Generic;
using UnityEngine;
using Expression = RememberMe.Act1Game.Expression;

namespace RememberMe
{
    internal enum CafeStage63
    {
        CafeOpen, CafeBake, CafeGrandpa, CafeMom, CafePack, CafeCarry, CafeSeparate, CafeDelivery,
        FoldReturn, Search, Reopen, PearWalk
    }

    [Serializable]
    internal sealed partial class CafeState63
    {
        public CafeStage63 stage;
        public int entryFrom = -1;
        public bool heardBenchLocation, sawBenchPrint, leftDadAtDesk;
    }

    public sealed partial class KitchenPrototype
    {
        bool InCafe63 => storyDemo.step == Beat.Cafe && storyDemo.cafe != null;
        bool CafeOrdersActive63 => InCafe63 && storyDemo.cafe.stage <= CafeStage63.CafeDelivery;
        bool CafeDrizzle63 => InCafe63 && storyDemo.cafe.stage == CafeStage63.CafeMom && storyDemo.cafe.momServed;
        bool FoldUnease63 => InCafe63 && storyDemo.cafe.stage == CafeStage63.FoldReturn && storyDemo.cafe.provedFold &&
            !storyDemo.cafe.doorWedged && (currentRoom == Room.Parlor || currentRoom == Room.Study);
        bool RainAtCafe63 => InCafe63 && storyDemo.cafe.stage >= CafeStage63.CafePack && storyDemo.cafe.stage < CafeStage63.PearWalk;

#if UNITY_EDITOR
        public static void VerifyCafeSaveContract63()
        {
            void Verify(Beat before, CafeStage63 expected, Room room, bool carrying)
            {
                var saved = new ChapterSave { chapter=Chapter.Ingredients, room=Room.Kitchen,
                    story=new StoryProgress {step=before} };
                string message = UpgradeChapter63(saved);
                var restored = JsonUtility.FromJson<ChapterSave>(JsonUtility.ToJson(saved));
                if (string.IsNullOrEmpty(message) || restored.story?.step != Beat.Cafe ||
                    restored.story.cafe.stage != expected || restored.room != room || restored.layoutVersion != 63 ||
                    restored.story.cafe.biscuitDelivered != carrying || UpgradeChapter63(restored) != null)
                    throw new InvalidOperationException("Cafe save conversion failed for " + before);
            }
            Verify(Beat.Lids, CafeStage63.CafeBake, Room.Kitchen, false);
            Verify(Beat.ToStudy, CafeStage63.CafeSeparate, Room.Dining, false);
            Verify(Beat.Maze, CafeStage63.FoldReturn, Room.Study, true);
            Verify(Beat.Chase, CafeStage63.Search, Room.Dining, true);
        }
#endif

        void OpenCafe63()
        {
            Vector2 beforeHiring = grandma.Feet;
            storyDemo.cafe = new CafeState63();
            storyDemo.step = Beat.Cafe;
            chapter = Chapter.Ingredients;
            ConfigureStoryRoom();
            if (verifyingRoute && currentRoom == Room.Kitchen)
            {
                if (Vector2.Distance(beforeHiring, grandma.Feet) > .01f)
                    throw new InvalidOperationException("Grandma changed position before the café dialogue.");
                Debug.Log("V64_HIRING_POSITION_PASS: " + grandma.Feet);
            }
            SaveKeepsake();
            Say("Grandma", Expression.Warm, new[] { "Hiring today? I bake. You can pay me in biscuits." },
                () => Say("Grace", Expression.Warm, new[] { "You're hired. I'll put our sign up. Do we still take buttons?" }));
        }

        void PlayCafeScore63()
        {
            var c = storyDemo.cafe;
            string current = music.Current ? music.Current.name : "";
            if (c.stage < CafeStage63.FoldReturn)
            {
                if (current != "BakingPart1" && current != "BakingPart2") PlayBakingMusic();
            }
            else if (c.stage == CafeStage63.FoldReturn)
            {
                if (current != "Maze-Part1" && current != "Maze-Part2") PlayMazeMusic();
            }
            else if (c.stage == CafeStage63.Search && !c.dadCoordinated && !c.grandmaFound)
            {
                if (current != "chase-part1" && current != "chase-part2") PlayChaseMusic();
            }
            else PlayRelaxMusic();
        }

        void ConfigureCafe63()
        {
            PlayCafeScore63();
            grandma.View.gameObject.SetActive(false);
            grandma.Renderer.enabled = grandmaShadow.enabled = grandmaFeet.enabled = false;
            grandmaTarget = null;
            bool study = currentRoom == Room.Study;
            // Dad can finish speaking beside the blue plate. On returning through
            // the wrong door, Grace recognizes that same desk after he has left.
            bool stillAtDesk = study && storyDemo.cafe.stage == CafeStage63.FoldReturn &&
                !storyDemo.cafe.leftDadAtDesk && !storyDemo.cafe.provedFold;
            dadInRoom.enabled = stillAtDesk;
            if (stillAtDesk)
            {
                dadInRoom.transform.position = World(new Vector2(575,433));
                dadInRoom.sortingOrder = ActorView.Depth(dadInRoom.transform.position.y);
            }
            deskNotes.enabled = studyDesk.enabled = studyRug.enabled = notebook.enabled = storyChair.enabled = study;
            foreach (var scrap in draftScraps) scrap.enabled = study;
            photoOnShelf.enabled = boxOnTable.enabled = waitingBox.enabled = false;
            SetSolid(studyDesk, study, new Rect(408,353,145,37));
            SetSolid(storyChair, study, new Rect(635,455,80,18));
            SetSolid(hallDesk, currentRoom == Room.Hall, new Rect(373,397,119,23));
            SetSolid(hallBench, currentRoom == Room.Hall, new Rect(640,346,104,26));
            if (CafeOrdersActive63) ConfigureCafeOrders63();
            else ConfigureCafeHouse63();
            if (currentRoom == Room.Parlor)
            {
                var withPrint = new List<Target>(targets);
                AddSofaPrint63(withPrint);
                targets = withPrint.ToArray();
            }
            RefreshThresholdLights();
            Physics2D.SyncTransforms();
            Story41Log.Phase("cafe_" + storyDemo.cafe.stage);
        }

        const string SofaPrintLabel63 = "Look at Dad's pear-tree photograph";
        const string BirdbathMemory63 = "Remember the branch by the birdbath";
        SpriteRenderer sofaPrint63;

        void AddSofaPrint63(List<Target> list)
        {
            if (storyDemo.cafe == null || currentRoom != Room.Parlor) return;
            var print = Plate41(PhotoArt[1]);
            // The print lies on the right arm. Grace stands on the floor beside it.
            sofaPrint63 = PaintProp63("Dad's print on the sofa arm", print, new Vector2(352,509), 44,33,83);
            if (sofaPrint63) sofaPrint63.transform.rotation = Quaternion.Euler(0,0,-8);
            list.Add(Spot(391,530,SofaPrintLabel63,() => {
                bool seen = storyDemo.cafe.sawBenchPrint;
                hud.Picture(print);
                string words = seen ? "There's the bend just over her shoulder. Dad still keeps it here." :
                    "There's a fork in the pear branch, just above her shoulder. Dad's pencilled the date along the white edge.";
                Say("Grace", Expression.Reflective, new[]{words}, () => {
                    hud.Picture(null);
                    storyDemo.cafe.sawBenchPrint = true;
                    SaveKeepsake();
                    Say("Grace",Expression.Quiet,new[]{"I'll leave it here, where he can see it from his chair."});
                });
            }));
        }

        void AddCafeDoors63(List<Target> list, Func<Room,bool> include = null)
        {
            // Both garden paths meet at the same painted gate. Choose a path there.
            if (currentRoom == Room.Garden)
            {
                bool porch = include == null || include(Room.Porch);
                bool inner = include == null || include(Room.DeepRoom);
                if (porch && inner)
                    list.Add(HouseDoor(Room.Porch, "Garden gate", () =>
                        Offer("Two paths run back to the house.", new[] {"Go to the front porch", "Go through the glasshouse"}, i => Cross(i == 0 ? Room.Porch : Room.DeepRoom))));
                else if (porch || inner)
                {
                    var to = porch ? Room.Porch : Room.DeepRoom;
                    list.Add(HouseDoor(to, "Garden gate", () => Cross(to)));
                }
                return;
            }
            foreach (var edge in floorplan)
            {
                if (edge.a != currentRoom && edge.b != currentRoom) continue;
                Room to = edge.a == currentRoom ? edge.b : edge.a;
                if (include != null && !include(to)) continue;
                list.Add(HouseDoor(to, "Go to " + houseLabels[(int)to], () => Cross(to)));
            }
        }

        void EnterCafeGarden63()
        {
            storyDemo.step = Beat.Garden;
            if (currentRoom == Room.DeepRoom || currentRoom == Room.Porch) Cross(Room.Garden);
            else Travel(Room.Garden, GardenEntry.x, GardenEntry.y);
            motor.View.Look(Vector2.up + Vector2.left);
            SaveKeepsake();
            Say("Grandma", Expression.Warm, new[] {"There's the branch your dad got his sleeve caught on. Come sit at my end. You can reach the pears from there."});
        }
    }
}
