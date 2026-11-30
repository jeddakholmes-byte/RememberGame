using System;
using System.Collections.Generic;
using UnityEngine;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        const string ChapterSaveKey = "RememberMe.Kitchen.StoryV41.v1";
        internal static bool RestoreOnStart;
        internal static bool HasLatestSave => PlayerPrefs.GetInt("RememberMe.v41.resume",0)==1 && PlayerPrefs.HasKey(ChapterSaveKey);
        internal static Act1Story OnArrival;
        Act1Story cemeteryItems;
        [SerializeField] Sprite cemeteryRibbon, musicBoxArt, letterArt;
        readonly Dictionary<(Texture2D, Rect), Sprite> bagSprites = new Dictionary<(Texture2D, Rect), Sprite>();
        string SaveKey => verifyingRoute ? ChapterSaveKey + ".QA" : ChapterSaveKey;
        [Serializable] sealed class ChapterSave
        {
            public Act1Story cemeteryItems;
            public StoryProgress story;
            public Story41Log.Session session;
            public Chapter chapter;
            public Room room;
            public Vector2 feet;
            public int ingredients, cards, baking, mixCount, shapedSlots, anchors, inspectedDoors, wrongDoors;
            public bool photoSeen, sugarClueFound, looped, largestServed, flourSetOut;
        }

        void PauseChapter(string message = null)
        {
            motor.CanMove = false;
            motor.SetInput(Vector2.zero, false, false);
            Offer(message ?? "Paused", new[] { "Resume", "Inventory", "Save Game", "Load Game", "Return to title" }, index => {
                if (index == 1) ShowInventory();
                else if (index == 2) { SaveChapter(); PauseChapter("Game saved."); }
                else if (index == 3) LoadChapter();
                else if (index == 4) UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1");
            }, false);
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
                if (cemeteryItems.Photo) items.Add(("Family photograph", Plate41("Photograph")));
                if (cemeteryItems.Book && !cemeteryItems.Shelved) items.Add(("Blue storybook", deskBookArt));
                if (cemeteryItems.ParcelOpened && cemeteryItems.Stage > StoryStage.OpenParcel) { items.Add(("Music box & key", musicBoxArt)); items.Add(("Grandma’s letter", letterArt)); }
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
            if (chapter >= Chapter.FirstCollapse)
                items.Add(("Cookies & blue tray", InventorySprite(cardArt[2], new Rect(0, 0, cardArt[2].width, cardArt[2].height))));
            motor.CanMove = false;
            motor.SetInput(Vector2.zero, false, false);
            Offer("Inventory", new[] { "Back" }, _ => { if (fromPause) PauseChapter(); }, false);
            hud.Inventory(items, () => Choose(0),ToolLabel,name=>{if(fromPause)CloseChoices();UseHouseTool(name);});
        }

        void SaveChapter()
        {
            var save = new ChapterSave { cemeteryItems = cemeteryItems, session=Story41Log.Snapshot(), story = storyDemo, chapter = chapter, room = currentRoom, feet = grace.Feet,
                ingredients = ingredients, cards = cards, baking = baking, mixCount = mixCount, shapedSlots = shapedSlots,
                anchors = anchors, inspectedDoors = inspectedDoors, wrongDoors = wrongDoors, photoSeen = photoSeen,
                sugarClueFound = sugarClueFound, looped = looped, largestServed = largestServed,
                flourSetOut = flourSetOut };
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(save));
            if(!verifyingRoute)PlayerPrefs.SetInt("RememberMe.v41.resume",1);
            PlayerPrefs.Save();
        }

        void LoadChapter()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) { PauseChapter("No saved kitchen chapter yet."); return; }
            ChapterSave save;
            try { save = JsonUtility.FromJson<ChapterSave>(PlayerPrefs.GetString(SaveKey)); }
            catch (ArgumentException) { save = null; }
            if (save == null || !Enum.IsDefined(typeof(Room),save.room) || !Enum.IsDefined(typeof(Chapter),save.chapter) ||
                (save.story != null && !Enum.IsDefined(typeof(Beat),save.story.step)) ||
                float.IsNaN(save.feet.sqrMagnitude) || float.IsInfinity(save.feet.sqrMagnitude))
            {
                PauseChapter("This save could not be read. Resume to keep playing.");
                return;
            }
            Story41Log.Restore(save.session);
            cemeteryItems = save.cemeteryItems;
            storyDemo = save.story ?? new StoryProgress();
            HideLids();
            chapter = save.chapter;
            ingredients = save.ingredients; cards = save.cards; baking = save.baking;
            flourSetOut = save.flourSetOut || chapter > Chapter.Ingredients;
            mixCount = save.mixCount; shapedSlots = save.shapedSlots; shapedCount = CountFinds(shapedSlots);
            anchors = save.anchors; inspectedDoors = save.inspectedDoors; wrongDoors = save.wrongDoors;
            photoSeen = save.photoSeen; sugarClueFound = save.sugarClueFound;
            looped = save.looped; largestServed = save.largestServed;
            waterSpace = mixing = shaping = showingFreshCookies = false;
            CloseChoices();
            hud.Picture(null);
            if(storyDemo.step==Beat.Photograph || storyDemo.step==Beat.Sit || storyDemo.step==Beat.End)
                PlayMusic("Farewell41");
            else if(storyDemo.step==Beat.Chase || storyDemo.step==Beat.Exit) PlayMusic("Night41");
            else if(storyDemo.step!=Beat.Opening || chapter!=Chapter.Bedroom) PlayMusic("RM_StoryKeepsake");
            else PlayMusic("Rain");
            // Earlier playtests reached Dad's study after the maze. Keep their discoveries and
            // place a study save at the handoff so the return still has a starting point.
            if(storyDemo.step==Beat.Search){
                storyDemo.step=Beat.GiveCake; storyDemo.cakeDelivered=false;
                Enter(Room.Study,new Vector2(570,575)); return;
            }
            if(storyDemo.step==Beat.Maze || storyDemo.step==Beat.Window || storyDemo.step==Beat.Lamp)
                storyDemo.cakeDelivered=true;
            if(storyDemo.step==Beat.Window && save.room==Room.Compass){
                Enter(Room.Hall,new Vector2(317,390));return;
            }
            if(storyDemo.step==Beat.Maze && save.room==Room.Compass){BeginHouseMaze();return;}
            if(storyDemo.step==Beat.Lamp && save.room!=Room.Dining){Travel(Room.Dining,660,487);return;}
            lanternTime=toolCooldown=houseShock=0;
            Enter(save.room, save.feet);
            if((save.room==Room.Dining || save.room==Room.Hall || save.room==Room.Court || save.room==Room.Foyer) &&
                Physics2D.OverlapCircle(World(grace.Feet),motor.Feet.bounds.extents.x,1<<8)){
                grace.Feet=save.room==Room.Dining?new Vector2(575,574):new Vector2(575,535);
                motor.Place(World(grace.Feet));
            }
        }
    }
}
