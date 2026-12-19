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
        RectTransform dialogueTools, dialogueRule;
        ScrollRect historyScroll;
        Image endingBackdrop;
        internal bool DialogueVisible => dialogue.gameObject.activeSelf;
        internal bool DialogueToolsOpen => dialoguePage != 0;

        void CreateDialogueControls()
        {
            dialogueTools = Rect(dialogue, "Dialogue actions", Vector2.zero, Vector2.zero, new(198, 14), new(928, 44));
            historyLabel = AddDialogueButton(dialogueTools, "History", Vector2.zero, new(132, 30), 1);
            menuLabel = AddDialogueButton(dialogueTools, "Menu", new(142, 0), new(254, 30), 2);
            // The whole page still advances the story. This affordance never
            // intercepts clicks or becomes a second keyboard focus target.
            var next = Surface(dialogueTools, "Continue reading", Pine, Vector2.right, Vector2.right, new(-219, 0), new(0, 30));
            next.raycastTarget = false;
            continueLabel = Copy(next.transform, "E / Enter  ·  Continue", 17, Paper, TextAnchor.MiddleCenter,
                new(6, 0), new(192, 30));
            Copy(next.transform, "›", 24, Gold, TextAnchor.MiddleCenter, new(191, 1), new(212, 30)).font = serif;
        }

        Text AddDialogueButton(Transform parent, string label, Vector2 min, Vector2 max, int page)
        {
            var hit = Surface(parent, label, new Color(.89f,.84f,.73f), Vector2.zero, Vector2.zero, min, max);
            var button = hit.gameObject.AddComponent<Button>();
            button.targetGraphic = hit;
            InteractionColors(button);
            button.onClick.AddListener(() => dialogueRequest = page);
            float keyWidth = page == 1 ? 23 : 35;
            var key = Surface(hit.transform, "Shortcut", Paper, Vector2.zero, Vector2.up, new(4, 4), new(keyWidth+4, -4));
            key.raycastTarget = false;
            Copy(key.transform, page == 1 ? "H" : "Esc", 14, Pine, TextAnchor.MiddleCenter,
                Vector2.zero, new(keyWidth, max.y-min.y-8)).font = serif;
            return Copy(hit.transform, label, 18, Ink, TextAnchor.MiddleCenter, new(keyWidth+6, 0), max-min-new Vector2(2,0));
        }

        internal void ActivityDialogueControls(Transform parent, float width, float height)
        {
            AddDialogueButton(parent, "History", new Vector2(width-248, height-43), new Vector2(width-137, height-9), 1);
            AddDialogueButton(parent, "Menu", new Vector2(width-125, height-43), new Vector2(width-17, height-9), 2);
        }

        void RefreshDialogue()
        {
            speaker.font = paragraph.font = historyLabel.font = menuLabel.font = continueLabel.font = StoryTypeface;
            speaker.fontStyle = StoryText.Chinese ? FontStyle.Normal : FontStyle.Bold;
            speaker.text = StoryText.Display(currentSpeaker);
            StoryText.LayoutDialogue(paragraph, StoryText.Display(currentWords, currentThought),
                StoryText.Chinese ? 24 : 20, StoryText.Chinese ? 26 : 28);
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

        void OpenDialogueMenu(Func<int, bool> save, Func<int, bool> load, Action relayout, int focusedChoice = 0)
        {
            dialoguePage = 2;
            Menu("Dialogue menu", "", new[] { "Resume", "Save Game", "Load Game", StoryText.Language, "Return to title" }, index =>
            {
                if (index == 0) CloseDialogueTools();
                else if (index == 3)
                {
                    StoryText.Toggle();
                    RefreshDialogue();
                    relayout?.Invoke();
                    OpenDialogueMenu(save, load, relayout, 3);
                }
                else if (index == 4)
                    UnityEngine.SceneManagement.SceneManager.LoadScene("RememberMeAct1");
                else OpenDialogueSlots(index == 1, save, load, relayout);
            }, focusedChoice: focusedChoice);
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
            Album(sheet, 39);
            Copy(sheet,"Dialogue history",34,Pine,TextAnchor.MiddleLeft,new(72,542),new(605,607));
            Stroke(sheet,Edge,new(32,539),new(764,540));
            var back = Surface(sheet,"Back",Night,Vector2.zero,Vector2.zero,new(636,555),new(764,596));
            back.gameObject.AddComponent<Button>().onClick.AddListener(CloseDialogueTools);
            Copy(back.transform,"Back",21,Paper,TextAnchor.MiddleCenter,Vector2.zero,new(128,41));
            var window = Surface(sheet,"History scroll",Color.clear,Vector2.zero,Vector2.one,new(32,26),new(-32,-96));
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
                if (!StoryText.Chinese) name.fontStyle = FontStyle.Bold;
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
