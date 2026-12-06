using System;
using System.Collections.Generic;
using UnityEngine;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        internal const string ChapterSaveKey = "RememberMe.Kitchen.StoryV41.v1";
        internal static string RestoreOnStart;
        internal static Act1Story OnArrival;
        Beat? lastAutoBeat;
        int lastAutoMazePhase = -1;
        int lastAutoPhotoCount;
        bool chapterPreview, saveSlotMenu;
        Act1Story cemeteryItems;
        [SerializeField] Sprite cemeteryRibbon, musicBoxArt, letterArt;
        readonly Dictionary<(Texture2D, Rect), Sprite> bagSprites = new Dictionary<(Texture2D, Rect), Sprite>();
        string SaveKey => ChapterSaveKey + (verifyingRoute ? ".cafe63.QA" : ".cafe63");
        [Serializable] sealed class ChapterSave
        {
            public int layoutVersion;
            public Vector2 facing;
            public Act1Story cemeteryItems;
            public StoryProgress story;
            public Story41Log.Session session;
            public Chapter chapter;
            public Room room;
            public Vector2 feet;
            public int ingredients, cards, baking, mixCount, shapedSlots, anchors, inspectedDoors, wrongDoors;
            public int[] recipeOrder;
            public Vector2Int[] mazeVisited65;
            public bool photoSeen, sugarClueFound, looped, largestServed, flourSetOut;
            public BakeryCheckpoint bakery;
        }

        void PauseChapter(string message = null)
        {
            motor.CanMove = false;
            motor.SetInput(Vector2.zero, false, false);
            Offer(message ?? "Paused", new[] { "Resume", "Inventory", "Save Game", "Load Game", "Sound settings", "Return to title", StoryText.Language }, index => {
                if (index == 1) ShowInventory();
                else if (index == 2) ChooseChapterSlot(true);
                else if (index == 3) ChooseChapterSlot(false);
                else if (index == 4)
                {
                    Offer("Sound settings",new[]{"Back"},_=>PauseChapter(),false);
                    hud.SoundSettings(()=>{CloseChoices();PauseChapter();});
                }
                else if (index == 5) UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1");
                else if (index == 6)
                {
                    StoryText.Toggle();
                    PauseChapter();
                    hud.FocusMenuChoice(6);
                }
            }, false, description: ChapterThought());
        }

        void ChooseChapterSlot(bool saving, string message = null)
        {
            string title = saving ? "Save Game" : "Load Game";
            Offer(title, GameSaveSlots.Labels(), slot =>
            {
                if (slot == GameSaveSlots.Count) { PauseChapter(); return; }
                if (saving)
                {
                    ChooseChapterSlot(true, StoreChapterSlot(slot) ? "Game saved." : "Couldn’t save the game.");
                    return;
                }
                if (!LoadChapterSlot(slot)) ChooseChapterSlot(false, "This save could not be read.");
            }, false, slot => GameSaveSlots.CanChoose(slot, saving), message ?? (saving ?
                "Choose a manual slot. An occupied slot will be replaced." : "Choose a saved game."));
            saveSlotMenu = true;
        }

        void MaybeAutosaveChapter()
        {
            var step = storyDemo.step;
            if (chapterPreview || resumingChapter || dialogueReplay.Replaying || !CanExplore || transition > 0 || InCafe63) return;
            if (lastAutoBeat == step &&
                (step != Beat.Maze || lastAutoMazePhase == storyDemo.houseMazePhase) &&
                (step != Beat.Chase || lastAutoPhotoCount == storyDemo.photos)) return;
            if (step != Beat.Opening && step != Beat.Lids && step != Beat.Cooperate && step != Beat.ToStudy && step != Beat.Maze &&
                step != Beat.Lamp && step != Beat.Chase && step != Beat.Exit && step != Beat.Garden &&
                step != Beat.Goodbye && step != Beat.Photograph && step != Beat.Sit) return;
            lastAutoBeat = step;
            lastAutoMazePhase = storyDemo.houseMazePhase;
            lastAutoPhotoCount = storyDemo.photos;
            hud.AutosaveNotice(StoreChapterSlot(GameSaveSlots.Auto));
        }

        bool StoreChapterSlot(int slot)
        {
            DialogueSave dialogue = null;
            if (activeDialogue != null && lines != null)
            {
                var remaining = new SpokenLine[lines.Length-line];
                for (int i=0;i<remaining.Length;i++)
                    remaining[i] = new SpokenLine { speaker=speaker, text=lines[line+i] };
                dialogue = dialogueReplay.Capture(remaining);
            }
            return GameSaveSlots.Write(slot,true,"Act II · " + houseLabels[(int)currentRoom],CaptureChapter(),dialogue);
        }

        bool LoadChapterSlot(int slot)
        {
            var entry = GameSaveSlots.Read(slot);
            if (entry == null) return false;
            if (entry.kitchen)
            {
                DialogueJournal.Restore(entry.history);
                return RestoreChapterDialogue(entry.data,entry.dialogue);
            }
            if (!Act1Story.TryDecode(entry.data,out var saved)) return false;
            Act1Game.TransferSlot = entry;
            Act1Game.RestoreOnStart = saved;
            UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1");
            return true;
        }

        void MarkDialogueStart(string action)
        {
            if (!dialogueReplay.Replaying) dialogueReplay.Reset(action,CaptureChapter());
        }

        bool RestoreChapterDialogue(string data, DialogueSave saved)
        {
            dialogueReplay.Reset();
            bool replay = !string.IsNullOrEmpty(saved?.action);
            if (replay) dialogueReplay.Resume(saved);
            resumingChapter = true;
            bool loaded = LoadChapter(string.IsNullOrEmpty(saved?.state) ? data : saved.state);
            resumingChapter = false;
            if (!loaded) { dialogueReplay.Reset(); return false; }
            if (!replay)
            {
                if (saved?.pending != null && saved.pending.Length != 0 && lines == null)
                {
                    speaker = saved.pending[0].speaker;
                    mood = Act1Game.Expression.Quiet;
                    lines = Array.ConvertAll(saved.pending,entry => entry.text);
                    line = 0;
                    ShowCurrentLine(true);
                }
                return true;
            }
            if (saved.action == "farewell")
            {
                if (lines == null) SayGlasshouse65();
                return true;
            }
            if (saved.action == "bakery-handoff") { BeginBakeryHandoff66(); return true; }
            if (saved.action.StartsWith("maze:",StringComparison.Ordinal) &&
                int.TryParse(saved.action.Substring(5),out var memory))
            {
                VisitMemoryTrace65((char)('1'+memory));
                return true;
            }
            if (saved.action.StartsWith("target:",StringComparison.Ordinal))
            {
                var label = saved.action.Substring(7);
                var target = targets == null ? null : Array.Find(targets,t=>t.Label==label);
                if (target != null)
                {
                    target.Use();
                    return true;
                }
            }
            dialogueReplay.Reset();
            return true;
        }

        Sprite InventorySprite(Texture2D texture, Rect region)
        {
            if (bagSprites.TryGetValue((texture, region), out var sprite)) return sprite;
            sprite = Sprite.Create(texture, region, new Vector2(.5f, .5f), Ppu);
            bagSprites.Add((texture, region), sprite);
            roomPropSprites.Add(sprite);
            return sprite;
        }

        void ShowInventory(bool fromPause = true)
        {
            var items = new List<(string Name, Sprite Art)>();
            if (storyDemo.packed || storyDemo.copied) items.Add((storyDemo.copied ? "Box with Grace’s name" : "Keepsake box",
                storyDemo.copied ? Plate41("NamedParcel41") : keepsake.sprite));
            if (cemeteryItems != null)
            {
                if (cemeteryItems.Ribbon) items.Add(("Blue ribbon", cemeteryRibbon));
                if (cemeteryItems.Book && !cemeteryItems.Shelved) items.Add(("Blue storybook", deskBookArt));
                if (cemeteryItems.ParcelOpened && cemeteryItems.Stage > StoryStage.OpenParcel) { items.Add(("Music box & key", musicBoxArt)); items.Add(("Blue cloth from the parcel", Plate41("RecipeFold41"))); }
            }
            if (storyDemo.packed && (cemeteryItems == null || !cemeteryItems.ParcelOpened || cemeteryItems.Stage <= StoryStage.OpenParcel))
                items.Add(("Music box & key", musicBoxArt));
            if (InNewStory) AddStoryInventory(items);
            for (int i = 0; i < IngredientGroups.Length; i++)
                if ((ingredients & IngredientGroups[i]) == IngredientGroups[i])
                    items.Add((IngredientGroupNames[i], InventorySprite(ingredientArtwork,
                        new Rect(ingredientArtwork.width * i / 3f, 0, ingredientArtwork.width / 3f, ingredientArtwork.height))));
            for (int i = 0; i < counterCards.Length; i++)
                if ((cards & (1 << i)) != 0) items.Add((CardNames[i], counterCards[i].sprite));
            if (sugarClueFound)
                items.Add(("Dad’s note", InventorySprite(kitchenArt, new Rect(565f / Width * kitchenArt.width,
                    (1 - 239f / Height) * kitchenArt.height, 70f / Width * kitchenArt.width, 51f / Height * kitchenArt.height))));
            if (storyDemo.cafe == null && chapter >= Chapter.FirstCollapse)
                items.Add(("Cookies & blue tray", InventorySprite(cardArt[2], new Rect(0, 0, cardArt[2].width, cardArt[2].height))));
            motor.CanMove = false;
            motor.SetInput(Vector2.zero, false, false);
            Offer("Inventory", new[] { "Back" }, _ => { if (fromPause) PauseChapter(); }, false);
            hud.Inventory(items, () => Choose(0),ToolLabel,name=>{if(fromPause)CloseChoices();UseHouseTool(name);});
        }

        string CaptureChapter()
        {
            var save = new ChapterSave { layoutVersion = 65, facing = motor.View.Forward, cemeteryItems = cemeteryItems, session=Story41Log.Snapshot(), story = storyDemo, chapter = chapter, room = currentRoom, feet = grace.Feet,
                ingredients = ingredients, cards = cards, baking = baking, mixCount = mixCount, shapedSlots = shapedSlots,
                anchors = anchors, inspectedDoors = inspectedDoors, wrongDoors = wrongDoors, photoSeen = photoSeen,
                sugarClueFound = sugarClueFound, looped = looped, largestServed = largestServed,
                flourSetOut = flourSetOut, recipeOrder = recipeOrder.ToArray(), bakery = CaptureBakery() };
            if (InPassages && storyDemo.memoryMaze65)
            {
                save.mazeVisited65 = new Vector2Int[mazeSeen65.Count];
                mazeSeen65.CopyTo(save.mazeVisited65);
            }
            return JsonUtility.ToJson(save);
        }

        void SaveChapter()
        {
            PlayerPrefs.SetString(SaveKey, CaptureChapter());
            PlayerPrefs.Save();
        }

        void LoadChapter()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) { PauseChapter("No saved kitchen chapter yet."); return; }
            LoadChapter(PlayerPrefs.GetString(SaveKey));
        }

        static string UpgradeChapter63(ChapterSave save)
        {
            if (save.layoutVersion >= 63) return null;
            bool legacyFinale = false;
            if (save.story == null)
            {
                // Early standalone chapter saves predate StoryProgress. Preserve their
                // nearest playable milestone instead of reactivating retired minigames.
                save.story = new StoryProgress();
                if (save.chapter >= Chapter.Ending)
                {
                    save.story.step = Beat.Sit;
                    legacyFinale = true;
                    save.room = Room.Parlor;
                    save.feet = new Vector2(576,740);
                    save.story.foundPhoto = true;
                }
                else if (save.chapter >= Chapter.ReturnForGrandma) save.story.step = Beat.Chase;
                else if (save.chapter >= Chapter.FirstCollapse) save.story.step = Beat.Maze;
                else if (save.chapter == Chapter.Tray) save.story.step = Beat.ToStudy;
                else if (save.chapter >= Chapter.Ingredients) save.story.step = Beat.Lids;
            }
            var old = save.story.step;
            if (old == Beat.Opening && save.chapter == Chapter.Bedroom) return null;
            var original = save.story;
            var cafe = new CafeState63();
            original.cafe = cafe;
            save.layoutVersion = 63;
            bool atGardenOrLater = old == Beat.Garden || old == Beat.Name || old == Beat.LastSong ||
                old == Beat.Goodbye || old == Beat.Photograph || old == Beat.Sit || old == Beat.End;
            if (atGardenOrLater)
            {
                cafe.RestoreDeliveredOrder63();
                cafe.sawBenchPrint = original.framedBench || original.photos >= 2;
                cafe.plateReturned = true;
                return legacyFinale ? "Your earlier chapter reached the end of the dream. Take the photograph to Dad on the sofa." : null;
            }
            save.chapter = Chapter.Ingredients;
            original.step = Beat.Cafe;
            save.ingredients = save.cards = save.baking = save.anchors = 0;
            if (old == Beat.Chase || old == Beat.Exit || old == Beat.Lamp)
            {
                cafe.RestoreDeliveredOrder63();
                cafe.RestoreSearch63();
                cafe.stage = CafeStage63.Search;
                original.cakeDelivered = true;
                save.room = Room.Dining; save.feet = new Vector2(575,560);
                return "You had started looking for Grandma. The café table is inside and the starred door is held open. Look for the tea cosy or ask Mom.";
            }
            if (original.cakeDelivered || old == Beat.Window || old == Beat.Maze || old == Beat.ReturnFromDad)
            {
                cafe.RestoreDeliveredOrder63(); cafe.stage = CafeStage63.FoldReturn;
                original.cakeDelivered = true;
                save.room = Room.Study; save.feet = new Vector2(576,556);
                return "Dad has the biscuit. Continue from his desk on your way back to the café. Your old version didn't record a chair, so it's under the porch roof.";
            }
            if (old == Beat.Cookies || old == Beat.ToStudy || old == Beat.GiveCake || old == Beat.Search)
            {
                cafe.RestoreDeliveredOrder63(); cafe.stage = CafeStage63.CafeSeparate;
                cafe.biscuitDelivered = cafe.chairLocked = cafe.pickedDadPlate = false;
                original.cakeDelivered = false;
                save.room = Room.Dining; save.feet = new Vector2(575,560);
                return "Your biscuits are baked. You can choose where to leave the chair at the dining table before you take Dad his plate.";
            }
            bool started = old == Beat.Cooperate || old == Beat.Lids;
            if (started) cafe.signName = "The Button Café";
            cafe.stage = started ? CafeStage63.CafeBake : CafeStage63.CafeOpen;
            save.room = Room.Kitchen; save.feet = new Vector2(585,540);
            return started ? "Your kitchen is now a café. Your sign is up. Continue at the biscuit tray beside Grandma." :
                "You've kept your place after the funeral. Put up the sign in the kitchen to open the café.";
        }

        bool LoadChapter(string data)
        {
            ChapterSave save;
            try { save = !string.IsNullOrEmpty(data) && data.Contains("\"chapter\"") && data.Contains("\"room\"") && data.Contains("\"feet\"") ? JsonUtility.FromJson<ChapterSave>(data) : null; }
            catch (ArgumentException) { save = null; }
            if (save == null || save.layoutVersion > 65 || (save.story?.step == Beat.Cafe &&
                (save.story.cafe == null || !Enum.IsDefined(typeof(CafeStage63), save.story.cafe.stage))) || !Enum.IsDefined(typeof(Room),save.room) || !Enum.IsDefined(typeof(Chapter),save.chapter) ||
                (save.story != null && !Enum.IsDefined(typeof(Beat),save.story.step)) ||
                float.IsNaN(save.feet.sqrMagnitude) || float.IsInfinity(save.feet.sqrMagnitude))
            {
                PauseChapter("This save could not be read. Resume to keep playing.");
                return false;
            }
            string restoredAt = UpgradeChapter63(save);
            restoredAt = UpgradeChapter65(save) ?? restoredAt;
            closeDoorAt = 0;
            bedroomArrival = 0;
            whenGrandmaArrives = null;
            mapExpanded = false;
            hud.Fade(0);
            CloseCafeWorkbench63();
            CloseBakery64();
            HideMazeMap65();
            mazeSeen65.Clear();
            if (save.mazeVisited65 != null) mazeSeen65.UnionWith(save.mazeVisited65);
            clockEchoPending = false;
            clockTick57 = 0;
            Story41Log.Restore(save.session);
            cemeteryItems = save.cemeteryItems;
            storyDemo = save.story ?? new StoryProgress();
            pursuitLead = 0;
            if (storyDemo.shortHouse && storyDemo.step == Beat.Maze && storyDemo.houseMazePhase == 1 && save.room == Room.Dining)
                storyDemo.step = Beat.Lamp;
            storyDemo.houseMazePhase = Mathf.Clamp(storyDemo.houseMazePhase, 0, 3);
            chapterPreview = false;
            lastAutoBeat = storyDemo.step;
            lastAutoMazePhase = storyDemo.houseMazePhase;
            lastAutoPhotoCount = storyDemo.photos;
            HideLids();
            CloseDoorEcho();
            chapter = save.chapter;
            ingredients = save.ingredients; cards = save.cards; baking = save.baking;
            recipeOrder.Clear();
            if (save.recipeOrder != null)
                foreach (int card in save.recipeOrder)
                    if (card >= 0 && card < 3 && !recipeOrder.Contains(card)) recipeOrder.Add(card);
            flourSetOut = save.flourSetOut || chapter > Chapter.Ingredients;
            mixCount = save.mixCount; shapedSlots = save.shapedSlots; shapedCount = CountFinds(shapedSlots);
            anchors = save.anchors; inspectedDoors = save.inspectedDoors; wrongDoors = save.wrongDoors;
            photoSeen = save.photoSeen; sugarClueFound = save.sugarClueFound;
            looped = save.looped; largestServed = save.largestServed;
            waterSpace = mixing = shaping = showingFreshCookies = false;
            CloseChoices();
            lines=null;
            activeDialogue=null;
            StopFamilySong();
            afterDialogue=null;
            afterBeat=null;
            duringBeat=null;
            if(insert) EndInsert();
            hud.HideDialogue();
            hud.Picture(null);
            if (InCafe63) PlayCafeScore63();
            else if(storyDemo.step==Beat.Photograph || storyDemo.step==Beat.Sit || storyDemo.step==Beat.End ||
                storyDemo.step==Beat.Glasshouse65 || storyDemo.step==Beat.Goodbye || storyDemo.songPlayed)
                PlayRelaxMusic(resumed: true);
            else if(storyDemo.step==Beat.Chase) { if(storyDemo.dadCalmed) PlayRelaxMusic(); else PlayChaseMusic(); }
            else if(storyDemo.step==Beat.Displaced65) PlayDisplacedMusic();
            else if(storyDemo.step==Beat.Maze || storyDemo.step==Beat.Lamp || storyDemo.step==Beat.ReturnFromDad || storyDemo.step==Beat.Window) PlayMazeMusic(resumed: true);
            else if(storyDemo.step==Beat.Exit || storyDemo.step==Beat.Garden || storyDemo.step==Beat.Name || storyDemo.step==Beat.LastSong) PlayRelaxMusic(resumed: true);
            else if (chapter == Chapter.Baking || storyDemo.step == Beat.Lids || storyDemo.step == Beat.Cooperate ||
                CarryingCake || (save.room == Room.Kitchen && chapter == Chapter.MeetGrandma) || storyDemo.step == Beat.Search)
                PlayBakingMusic();
            else if(storyDemo.step!=Beat.Opening || chapter!=Chapter.Bedroom) PlayMusic("RM_StoryKeepsake");
            else music.Play(null,fade:2.5f);
            // Earlier playtests reached Dad's study after the maze. Keep their discoveries and
            // place a study save at the handoff so the return still has a starting point.
            if(storyDemo.step==Beat.Search){
                storyDemo.step=Beat.GiveCake; storyDemo.cakeDelivered=false;
                Enter(Room.Study,new Vector2(570,575)); return true;
            }
            if(storyDemo.step==Beat.Maze || storyDemo.step==Beat.Window || storyDemo.step==Beat.Lamp)
                storyDemo.cakeDelivered=true;
            if(storyDemo.step==Beat.Window && save.room==Room.Compass){
                Enter(Room.Hall,new Vector2(317,390));return true;
            }
            if(storyDemo.step==Beat.Maze && save.room==Room.Compass && !storyDemo.memoryMaze65){BeginHouseMaze();return true;}
            if(storyDemo.step==Beat.Lamp && save.room!=Room.Dining){Travel(Room.Dining,660,487);return true;}
            lanternTime=toolCooldown=houseShock=0;
            Enter(save.room, save.feet);
            if (storyDemo.step == Beat.Glasshouse65) SayGlasshouse65();
            if (save.bakery != null && InCafe63) RestoreBakery(save.bakery);
            if (save.facing.sqrMagnitude > .1f) motor.View.Look(save.facing);
            if (restoredAt != null) Say("Your earlier save", new[] {restoredAt, "This version writes to its own slots. The original save is still available in the earlier game."});
            if((save.room==Room.Dining || save.room==Room.Hall || save.room==Room.Court ||
                save.room==Room.Foyer || save.room==Room.Porch) &&
                Physics2D.OverlapCircle(World(grace.Feet),motor.Feet.bounds.extents.x,1<<8)){
                grace.Feet=save.room==Room.Dining?new Vector2(575,574):new Vector2(575,535);
                motor.Place(World(grace.Feet));
            }
            if(storyDemo.step==Beat.End)
            {
                if(string.IsNullOrEmpty(storyDemo.endingChoice)) { storyDemo.step=Beat.Sit; FinalChoice57(); }
                else ShowEnding();
            }
            return true;
        }

        static string UpgradeChapter65(ChapterSave save)
        {
            if (save.layoutVersion >= 65 || save.story == null) return null;
            var progress = save.story;
            bool afterBakery = progress.step == Beat.Cafe && progress.cafe != null &&
                (progress.cafe.stage > CafeStage63.CafeBake || progress.cafe.bakeryComplete);
            bool oldPursuit = progress.step == Beat.Chase || progress.step == Beat.Lamp || progress.step == Beat.Exit;
            if (!afterBakery && !oldPursuit) return null;
            progress.step = Beat.Displaced65;
            progress.displacedPasses65 = 0;
            progress.houseMaze = progress.shortHouse = progress.memoryMaze65 = false;
            progress.mazeMemories = 0;
            save.layoutVersion = 65;
            save.chapter = Chapter.Ingredients;
            save.room = Room.Kitchen;
            save.feet = new Vector2(703,375);
            return "Your baking is finished. Continue in the house as its rooms begin to change.";
        }
    }
}
