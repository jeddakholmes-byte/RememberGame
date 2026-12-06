using System;
using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class Act1HUD
    {
        int dialoguePage, dialogueRequest;
        string currentSpeaker, currentWords;
        bool currentThought, scrollToLatest;
        Text historyLabel, menuLabel, continueLabel;
        ScrollRect historyScroll;
        Image endingBackdrop;
        RectTransform titleKeepsakes;
        internal bool DialogueVisible => dialogue.gameObject.activeSelf;
        internal bool DialogueToolsOpen => dialoguePage != 0;

        void CreateDialogueControls()
        {
            historyLabel = AddDialogueButton(dialogue, "History", new(198, 8), new(325, 40), 1);
            menuLabel = AddDialogueButton(dialogue, "Menu", new(335, 8), new(439, 40), 2);
        }

        Text AddDialogueButton(Transform parent, string label, Vector2 min, Vector2 max, int page)
        {
            var hit = Surface(parent, label, new Color(.87f, .81f, .68f), Vector2.zero, Vector2.zero, min, max);
            hit.gameObject.AddComponent<Button>().onClick.AddListener(() => dialogueRequest = page);
            return Copy(hit.transform, label, 18, Ink, TextAnchor.MiddleCenter, Vector2.zero, max-min);
        }

        internal void ActivityDialogueControls(Transform parent, float width, float height)
        {
            AddDialogueButton(parent, "History", new Vector2(width-248, height-43), new Vector2(width-137, height-9), 1);
            AddDialogueButton(parent, "Menu", new Vector2(width-125, height-43), new Vector2(width-17, height-9), 2);
        }

        void RefreshDialogue()
        {
            speaker.font = paragraph.font = historyLabel.font = menuLabel.font = continueLabel.font = StoryTypeface;
            speaker.text = StoryText.Display(currentSpeaker);
            paragraph.text = StoryText.Display(currentWords, currentThought);
            historyLabel.text = StoryText.Display("History");
            menuLabel.text = StoryText.Display("Menu");
            continueLabel.text = StoryText.Display("E / Enter  ·  Continue");
        }

        internal bool TickDialogueTools(Func<int, bool> save, Func<int, bool> load, bool activity = false, Action relayout = null)
        {
            bool escape = Input.GetKeyDown(KeyCode.Escape);
            bool history = Input.GetKeyDown(KeyCode.H);
            if (dialoguePage == 0)
            {
                if ((!DialogueVisible && !activity) || IsModal)
                {
                    dialogueRequest = 0;
                    return false;
                }
                if (history) dialogueRequest = 1;
                if (escape) dialogueRequest = 2;
                if (dialogueRequest == 0) return false;
                clickedContinue = false;
                if (dialogueRequest == 1) OpenJournal();
                else OpenDialogueMenu(save, load, relayout);
                dialogueRequest = 0;
                return true;
            }
            if (escape || (dialoguePage == 1 && history))
            {
                if (dialoguePage == 3) OpenDialogueMenu(save, load, relayout);
                else CloseDialogueTools();
            }
            else if (dialoguePage == 1)
            {
                if (scrollToLatest)
                {
                    Canvas.ForceUpdateCanvases();
                    historyScroll.verticalNormalizedPosition = 0;
                    scrollToLatest = false;
                }
                if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.PageUp))
                    historyScroll.verticalNormalizedPosition += .14f;
                if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.PageDown))
                    historyScroll.verticalNormalizedPosition -= .14f;
                if (StoryInput.Consume(StoryInput.ConfirmPressed)) CloseDialogueTools();
            }
            else HandleMenuInput();
            return true;
        }

        internal void CloseDialogueTools()
        {
            dialoguePage = dialogueRequest = 0;
            clickedContinue = false;
            HideMenu();
        }

        void OpenDialogueMenu(Func<int, bool> save, Func<int, bool> load, Action relayout)
        {
            dialoguePage = 2;
            Menu("Dialogue menu", "", new[] { "Resume", "Save Game", "Load Game", StoryText.Language }, index =>
            {
                if (index == 0) CloseDialogueTools();
                else if (index == 3)
                {
                    StoryText.Toggle();
                    RefreshDialogue();
                    relayout?.Invoke();
                    OpenDialogueMenu(save, load, relayout);
                }
                else OpenDialogueSlots(index == 1, save, load, relayout);
            });
        }

        void OpenDialogueSlots(bool saving, Func<int, bool> save, Func<int, bool> load, Action relayout, string notice = null)
        {
            dialoguePage = 3;
            Menu(saving ? "Save Game" : "Load Game", notice ?? (saving ?
                "Choose a manual slot. An occupied slot will be replaced." : "Choose a saved game."),
                GameSaveSlots.Labels(), slot =>
                {
                    if (slot == GameSaveSlots.Count) OpenDialogueMenu(save, load, relayout);
                    else if (saving) OpenDialogueSlots(true, save, load, relayout, save(slot) ? "Game saved." : "Couldn’t save the game.");
                    else
                    {
                        CloseDialogueTools();
                        if (!load(slot)) OpenDialogueSlots(false, save, load, relayout, "This save could not be read.");
                    }
                }, slot => GameSaveSlots.CanChoose(slot, saving));
        }

        void OpenJournal()
        {
            HideMenu();
            dialoguePage = 1;
            modal.SetAsLastSibling();
            modal.gameObject.SetActive(true);
            modal.GetComponent<Image>().color = new Color(.03f,.05f,.045f,.86f);
            var center = new Vector2(.5f,.5f);
            var sheet = Surface(modal,"Dialogue history",Paper,center,center,new(-398,-310),new(398,310)).rectTransform;
            Frame(sheet,4,Edge);
            Copy(sheet,"Dialogue history",34,Ink,TextAnchor.MiddleLeft,new(32,542),new(605,607));
            Stroke(sheet,Edge,new(32,539),new(764,540));
            var back = Surface(sheet,"Back",Night,Vector2.zero,Vector2.zero,new(636,555),new(764,596));
            back.gameObject.AddComponent<Button>().onClick.AddListener(CloseDialogueTools);
            Copy(back.transform,"Back",21,Paper,TextAnchor.MiddleCenter,Vector2.zero,new(128,41));
            var window = Surface(sheet,"History scroll",Paper,Vector2.zero,Vector2.one,new(32,26),new(-32,-96));
            window.gameObject.AddComponent<RectMask2D>();
            historyScroll = window.gameObject.AddComponent<ScrollRect>();
            historyScroll.viewport = window.rectTransform;
            historyScroll.horizontal = false;
            historyScroll.movementType = ScrollRect.MovementType.Clamped;
            historyScroll.scrollSensitivity = 44;
            var area = Rect(window.transform,"History entries",Vector2.up,Vector2.one,Vector2.zero,Vector2.zero);
            area.pivot = Vector2.up;
            historyScroll.content = area;
            float top = 10;
            foreach (var entry in DialogueJournal.Lines)
            {
                var name = Copy(area,entry.speaker,18,new Color(.39f,.25f,.14f),TextAnchor.UpperLeft,Vector2.zero,new(709,24));
                name.fontStyle = FontStyle.Bold;
                var words = Copy(area,entry.text,23,Ink,TextAnchor.UpperLeft,Vector2.zero,new(709,28));
                words.text = StoryText.Display(entry.text,entry.thought);
                float height = Mathf.Max(28,words.preferredHeight + 4);
                Position(name,top,24);
                Position(words,top+25,height);
                top += height+40;
            }
            if (DialogueJournal.Lines.Count == 0)
                Copy(window.transform,"No dialogue yet.",24,Ink,TextAnchor.MiddleCenter,new(0,205),new(732,265));
            area.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,top);
            scrollToLatest = true;

            void Position(Text item, float offset, float height)
            {
                item.rectTransform.anchorMin = Vector2.up;
                item.rectTransform.anchorMax = Vector2.one;
                item.rectTransform.offsetMin = new Vector2(8,-offset-height);
                item.rectTransform.offsetMax = new Vector2(-12,-offset);
            }
        }

        internal void TitleKeepsakes(Sprite box)
        {
            if (titleKeepsakes)
            {
                titleKeepsakes.gameObject.SetActive(true);
                return;
            }
            var backdrop = Surface(canvas,"Title cover",new Color(.06f,.113f,.129f),Vector2.zero,Vector2.one,
                Vector2.zero,Vector2.zero);
            backdrop.raycastTarget = false;
            titleKeepsakes = backdrop.rectTransform;
            var right = new Vector2(.69f,.5f);
            var plate = Rect(titleKeepsakes,"Original music box artwork",right,right,new(-232,-186),new(261,211))
                .gameObject.AddComponent<RawImage>();
            var originalBox = Resources.Load<Texture2D>("Story/TitleMusicBox72");
            plate.texture = originalBox ? originalBox : box.texture;
            plate.raycastTarget = false;
            var stamp = Rect(titleKeepsakes,"Original star stamp",right,right,new(221,-238),new(309,-155))
                .gameObject.AddComponent<RawImage>();
            stamp.texture = Story41Art.Load("StarSeal41");
            stamp.raycastTarget = false;
            stamp.rectTransform.localRotation = Quaternion.Euler(0,0,-9);
        }

        internal void HideTitleKeepsakes()
        {
            if (titleKeepsakes) titleKeepsakes.gameObject.SetActive(false);
        }

        internal void ShowEndingBackdrop()
        {
            if (!endingBackdrop)
                endingBackdrop = Surface(canvas,"After the credits",new Color(.045f,.086f,.093f),Vector2.zero,Vector2.one,
                    Vector2.zero,Vector2.zero);
            endingBackdrop.rectTransform.SetAsLastSibling();
            dialogue.SetAsLastSibling();
            modal.SetAsLastSibling();
        }
    }
}
