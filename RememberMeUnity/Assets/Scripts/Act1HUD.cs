using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace RememberMe
{
    public sealed partial class Act1HUD : MonoBehaviour
    {
        bool clickedContinue;
        bool clickedInteraction, clickedBag;
        Action bagBack;
        Button firstMenuChoice, lastStoryChoice;
        Action soundBack;
        Slider musicSlider, effectsSlider;
        public bool SoundSettingsOpen=>soundBack!=null;
        public bool BagIsOpen => bagBack != null;
        static bool BagKeyPressed => Input.GetKeyDown(KeyCode.I) || Input.GetKeyDown(KeyCode.B);
        public bool TakeBag()
        {
            bool requested = clickedBag || BagKeyPressed;
            clickedBag = false;
            return StoryInput.Consume(requested);
        }
        public bool TakeCrouchClick()
        {
            bool requested = clickedInteraction && cueKey.text == "C";
            if (requested) clickedInteraction = false;
            return StoryInput.Consume(requested);
        }
        public bool TakeInteraction()
        {
            bool requested = clickedInteraction || StoryInput.ConfirmPressed;
            clickedInteraction = false;
            return StoryInput.Consume(requested);
        }
        public bool TakeContinue()
        {
            bool requested = clickedContinue || StoryInput.ConfirmPressed;
            clickedContinue = false;
            return StoryInput.Consume(requested);
        }

        // Input is owned here while a menu is open. The EventSystem handles pointer
        // clicks only. Controllers must return after calling this method.
        public void HandleMenuInput(bool confirm = false)
        {
            if (!IsModal) return;
            var events = EventSystem.current;
            if (!events) return;
            var focused = events.currentSelectedGameObject;
            MoveDirection direction = Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) ? MoveDirection.Up :
                Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S) ? MoveDirection.Down :
                Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A) ? MoveDirection.Left :
                Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D) ? MoveDirection.Right : MoveDirection.None;
            if (!focused || !focused.transform.IsChildOf(modal))
            {
                var restore = lastStoryChoice ? lastStoryChoice : firstMenuChoice;
                if (!restore || (!lastStoryChoice && direction == MoveDirection.None && !confirm && !StoryInput.ConfirmPressed)) return;
                restore.Select();
                focused = restore.gameObject;
            }
            if (direction != MoveDirection.None)
                ExecuteEvents.Execute(focused, new AxisEventData(events) { moveDir = direction }, ExecuteEvents.moveHandler);
            if (StoryInput.Consume(confirm || StoryInput.ConfirmPressed))
                ExecuteEvents.Execute(events.currentSelectedGameObject, new BaseEventData(events), ExecuteEvents.submitHandler);
        }
        public Font BrowserTypeface;
        static readonly Color Ink = new(0.055f, 0.082f, 0.074f);
        static readonly Color Paper = new(0.98f, 0.95f, 0.88f);
        static readonly Color Gold = new(0.88f, 0.72f, 0.45f);
        static readonly Color Night = new(0.065f, 0.12f, 0.11f, 0.96f);
        static readonly Color Edge = new(0.48f, 0.39f, 0.25f, .63f);
        static readonly Color Pine = new(.105f, .23f, .20f);
        static readonly Color HintBackground = new(.047f, .115f, .10f, .91f);
        static readonly Color KeyBackground = new(.93f, .90f, .78f);
        Font serif;
        RectTransform canvas;
        RectTransform objectiveCard, saveCard;
        Text saveNotice;
        float saveNoticeUntil;
        bool saveNoticeOk;
        RectTransform hud;
        RectTransform modal;
        RectTransform dialogue;
        RectTransform chapterCard;
        RectTransform chapterCenter;
        Image illustration;
        Image illustrationBacking;
        Material windingMaterial;
        static readonly int CrankAngle = Shader.PropertyToID("_CrankAngle");
        static readonly int CylinderTravel = Shader.PropertyToID("_CylinderTravel");
        Image memoryButterfly;
        Image splash;
        Image portrait;
        RectTransform portraitFrame;
        Text objective;
        Text cue;
        Text cueKey;
        Text speaker;
        Text paragraph;
        Text chapterNumber;
        Text chapterTitle;
        Text objectiveHeading;
        readonly List<(Text Label, string Source)> controlLabels = new();
        bool controlsChinese;
        bool controlsLocalized;
        RectTransform controls;
        GameObject runKey,runLabel;
        public void ShowRunHint(bool available)
        {
            if(runKey.activeSelf==available)return;
            runKey.SetActive(available);runLabel.SetActive(available);
        }
        RectTransform interaction;
        RectTransform objectiveArrow;
        Canvas stageCanvas;
        CanvasGroup presentation;
        public float PresentationOpacity { get => presentation.alpha; set => presentation.alpha = value; }
        public bool IsModal => modal.gameObject.activeSelf;
        public bool HasObjectiveArrow => objectiveArrow.gameObject.activeInHierarchy;
        public bool HasPortrait => portrait.enabled && dialogue.gameObject.activeInHierarchy;
        internal RectTransform OverlayRoot => (RectTransform)stageCanvas.transform;
        internal Font StoryTypeface => StoryText.Typeface(serif);
        internal bool ShowsPrompt(string key, string action) =>
            interaction.gameObject.activeInHierarchy && cueKey.text == StoryText.Display(key) && cue.text == StoryText.Display(action);
        internal bool ShowsPicture(Sprite image) => illustration.enabled && illustration.sprite == image;
        internal bool ShowsDialogue(string name, string phrase) =>
            dialogue.gameObject.activeInHierarchy && currentSpeaker == name && currentWords.Contains(phrase);

        public void Initialize()
        {
            var fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#if UNITY_WEBGL && !UNITY_EDITOR
            serif = BrowserTypeface ? BrowserTypeface : fallback;
#else
            serif = BrowserTypeface ? BrowserTypeface : Font.CreateDynamicFontFromOSFont("Times New Roman", 24) ?? fallback;
#endif
            var stage = new GameObject("Storybook Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var component = stage.GetComponent<Canvas>();
            stageCanvas = component;
            component.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = stage.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 800);
            canvas = (RectTransform)stage.transform;
            _ = new GameObject("Event System", typeof(EventSystem), typeof(StandaloneInputModule));
            EventSystem.current.sendNavigationEvents = false;
            var art = Rect(canvas, "Presentation", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            presentation = art.gameObject.AddComponent<CanvasGroup>();
            presentation.blocksRaycasts = false;
            presentation.interactable = false;
            illustrationBacking = Surface(art, "Illustration backing", new Color(Night.r, Night.g, Night.b, 1), Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero);
            illustrationBacking.raycastTarget = false;
            illustrationBacking.enabled = false;
            illustration = Surface(art, "Illustration", Color.white, Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero);
            illustration.preserveAspect = true;
            illustration.raycastTarget = false;
            illustration.enabled = false;
            chapterCard = Surface(art, "Chapter card", new Color(Night.r, Night.g, Night.b, .81f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).rectTransform;
            chapterCenter = Rect(chapterCard, "Chapter lettering", new(.5f,.5f), new(.5f,.5f), new(-440,-95), new(440,95));
            chapterNumber = Copy(chapterCenter, "", 19, Gold, TextAnchor.MiddleCenter, new(0, 117), new(880, 150));
            Stroke(chapterCenter, Edge, new(356, 107), new(524, 108));
            chapterTitle = Copy(chapterCenter, "", 41, Paper, TextAnchor.MiddleCenter,
                new(0, 25), new(880, 99));
            chapterCard.gameObject.SetActive(false);
            hud = Rect(canvas, "HUD", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            objectiveArrow = Rect(hud, "Objective arrow", Vector2.zero, Vector2.zero, new(-14, -14), new(14, 14));
            ArrowWing(objectiveArrow, -1, 6, HintBackground);
            ArrowWing(objectiveArrow, 1, 6, HintBackground);
            ArrowWing(objectiveArrow, -1, 3, Gold);
            ArrowWing(objectiveArrow, 1, 3, Gold);
            objectiveArrow.gameObject.SetActive(false);
            var card = Surface(hud, "Objective card", HintBackground, Vector2.up, Vector2.up,
                new Vector2(24, -99), new Vector2(524, -24)).rectTransform;
            objectiveCard = card;
            card.GetComponent<Image>().raycastTarget = false;
            Album(card, 28, true);
            objectiveHeading = Copy(card, "Objective", 16, Gold, TextAnchor.MiddleLeft, new(52, 46), new(210, 69));
            objective = Copy(card, "", 21, Paper, TextAnchor.UpperLeft, new(52, 6), new(485, 48));
            objective.horizontalOverflow = HorizontalWrapMode.Wrap;
            objective.verticalOverflow = VerticalWrapMode.Truncate;
            objective.resizeTextForBestFit = true;
            objective.resizeTextMinSize = 15;
            objective.resizeTextMaxSize = 21;
            interaction = HintBar(hud, "Interaction");
            interaction.GetComponent<Image>().raycastTarget = true;
            var interactButton = interaction.gameObject.AddComponent<Button>();
            interactButton.targetGraphic = interaction.GetComponent<Image>();
            InteractionColors(interactButton);
            interactButton.onClick.AddListener(() => clickedInteraction = true);
            cueKey = HintKey(interaction, "", 84);
            cue = HintText(interaction, "");
            interaction.gameObject.SetActive(false);
            controls = HintBar(hud, "Controls");
            HintControl(controls, "WASD / ↑↓←→", "Move", 132);
            HintControl(controls, "Shift", "Run", 46);
            runKey=controls.GetChild(controls.childCount-2).gameObject;
            runLabel=controls.GetChild(controls.childCount-1).gameObject;
            HintControl(controls, "C", "Crouch", 24);
            HintControl(controls, "E", "Interact", 24);
            HintControl(controls, "I", "Items", 24);
            HintControl(controls, "Esc", "Menu / hint", 32);
            var bagAnchor = new Vector2(1f, .5f);
            var bag = Surface(hud, "Open inventory", Color.white, bagAnchor, bagAnchor, new(-98,-38), new(-22,38));
            bag.sprite = Resources.Load<Sprite>("Story/InventoryGrid");
            bag.alphaHitTestMinimumThreshold = .12f;
            var bagKey = Copy(bag.transform, "I", 13, Paper, TextAnchor.MiddleCenter, new(20,7), new(56,24));
            bagKey.font = serif;
            var bagButton = bag.gameObject.AddComponent<Button>();
            bagButton.targetGraphic = bag;
            InteractionColors(bagButton);
            bagButton.onClick.AddListener(() => clickedBag = true);
            memoryButterfly = Surface(canvas, "Memory butterfly", Color.white, Vector2.zero, Vector2.zero,
                new(-18, -13), new(18, 13));
            memoryButterfly.sprite = Resources.Load<Sprite>("Story/GuideButterfly");
            memoryButterfly.preserveAspect = true;
            memoryButterfly.raycastTarget = false;
            memoryButterfly.enabled = false;
            dialogue = Surface(canvas, "Dialogue panel", Paper, new Vector2(.5f, 0), new Vector2(.5f, 0),
                new Vector2(-479, 26), new Vector2(479, 226)).rectTransform;
            Album(dialogue, -48);
            portraitFrame = Surface(dialogue, "Portrait mount", new Color(.87f,.82f,.69f), Vector2.zero, Vector2.zero,
                new Vector2(27, 25), new Vector2(173, 175)).rectTransform;
            Frame(portraitFrame, 2, Edge);
            portrait = Surface(portraitFrame, "Speaker portrait", Color.white, Vector2.zero, Vector2.one,
                new Vector2(4, 4), new Vector2(-4, -4));
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;
            dialogueRule = Surface(dialogue, "Speaker rule", Edge, Vector2.zero, Vector2.zero,
                new(198, 137), new(927, 138)).rectTransform;
            dialogueRule.GetComponent<Image>().raycastTarget = false;
            speaker = Copy(dialogue, "", 28, Pine, TextAnchor.MiddleLeft,
                new Vector2(198, 143), new Vector2(876, 182));
            paragraph = Copy(dialogue, "", 28, Ink, TextAnchor.UpperLeft, new Vector2(198, 46), new Vector2(925, 128));
            paragraph.resizeTextForBestFit = true;
            paragraph.resizeTextMinSize = 20;
            paragraph.resizeTextMaxSize = 28;
            CreateDialogueControls();
            dialogue.gameObject.SetActive(false);
            var continueButton = dialogue.gameObject.AddComponent<Button>();
            continueButton.transition = Selectable.Transition.None;
            continueButton.onClick.AddListener(() => clickedContinue = true);
            modal = Surface(canvas, "Menu", new Color(.03f, .05f, .05f, .74f), Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero).rectTransform;
            modal.gameObject.SetActive(false);
            splash = Surface(canvas, "Fade", Color.black, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            splash.raycastTarget = false;
            // The expanded house plan occupies the space beneath the task.
            var savePlate = Surface(canvas, "Autosave notification", HintBackground, Vector2.up, Vector2.up,
                new Vector2(548, -62), new Vector2(732, -24));
            saveCard = savePlate.rectTransform;
            savePlate.raycastTarget = false;
            saveNotice = Copy(savePlate.transform, "", 19, Paper, TextAnchor.MiddleCenter, new(6, 0), new(178, 38));
            savePlate.gameObject.SetActive(false);
            Fade(0);
        }

        public void AutosaveNotice(bool saved)
        {
            saveNoticeOk = saved;
            saveNotice.font = StoryTypeface;
            saveNotice.text = StoryText.Display(saved ? "Autosaving…" : "Autosave failed");
            saveNoticeUntil = Time.unscaledTime + 2;
            saveNotice.transform.parent.gameObject.SetActive(true);
        }

        internal void HideAutosaveSuccess()
        {
            if (saveNoticeOk && saveNotice) saveNotice.transform.parent.gameObject.SetActive(false);
        }

        void Update()
        {
            if (!saveNotice || !saveNotice.transform.parent.gameObject.activeSelf) return;
            float left = saveNoticeUntil - Time.unscaledTime;
            if (left <= 0) saveNotice.transform.parent.gameObject.SetActive(false);
            else if (saveNoticeOk && left < 1.3f) saveNotice.text = StoryText.Display("Autosaved");
        }

        public void Guide(string goal, string key, string action)
        {
            bool refresh = !controlsLocalized || controlsChinese != StoryText.Chinese;
            if (refresh)
            {
                controlsLocalized = true;
                controlsChinese = StoryText.Chinese;
                // Synthetic bold closes the counters of the small Chinese glyphs.
                objective.fontStyle = cueKey.fontStyle = controlsChinese ? FontStyle.Normal : FontStyle.Bold;
                objectiveHeading.font = StoryTypeface;
                objectiveHeading.text = StoryText.Display("Objective");
                foreach (var (label, source) in controlLabels)
                {
                    label.font = StoryTypeface;
                    label.text = StoryText.Display(source);
                }
            }
            goal = StoryText.Display(goal);
            action = StoryText.Display(action);
            objective.font = cue.font = cueKey.font = StoryTypeface;
            if (refresh || objective.text != goal)
            {
                objective.text = goal;
                objectiveCard.gameObject.SetActive(goal.Length != 0);
                float width = Mathf.Clamp(Mathf.Ceil(objective.preferredWidth) + 72, 246, 500);
                objectiveCard.offsetMax = new Vector2(24 + width, -24);
                objective.rectTransform.offsetMax = new Vector2(width - 15, 48);
            }
            key = StoryText.Display(key);
            if (cueKey.text != key)
            {
                cueKey.text = key;
                cueKey.transform.parent.GetComponent<LayoutElement>().preferredWidth = key.Length == 1 ? 32 : 84;
            }
            if (cue.text != action) cue.text = action;
            bool hasAction = !string.IsNullOrEmpty(action);
            interaction.gameObject.SetActive(hasAction);
            controls.gameObject.SetActive(!hasAction);
        }

        public void Locate(Camera camera, Vector2? goal, Bounds? art)
        {
            objectiveArrow.gameObject.SetActive(goal.HasValue);
            if (!goal.HasValue) return;
            Vector2 size = canvas.rect.size;
            Vector2 ScreenPoint(Vector3 p) => Vector2.Scale(camera.WorldToViewportPoint(p), size);
            Vector2 center = ScreenPoint(art?.center ?? (Vector3)goal.Value);
            var min = new Vector2(24, 78);
            var max = size - new Vector2(24, 25);
            bool onScreen = center.x >= min.x && center.x <= max.x && center.y >= min.y && center.y <= max.y;
            Vector2 position;
            Vector2 direction;
            if (onScreen)
            {
                float above = (art.HasValue ? ScreenPoint(art.Value.max).y : center.y) + 22;
                if (above > MarkerCeiling(center.x, max.y))
                {
                    float below = (art.HasValue ? ScreenPoint(art.Value.min).y : center.y) - 18;
                    position = new Vector2(center.x, Mathf.Max(min.y, below));
                    direction = Vector2.up;
                }
                else
                {
                    position = new Vector2(center.x, above);
                    direction = Vector2.down;
                }
            }
            else
            {
                var middle = (min + max) / 2;
                var extent = (max - min) / 2;
                direction = center - middle;
                position = middle + direction /
                    Mathf.Max(Mathf.Abs(direction.x) / extent.x, Mathf.Abs(direction.y) / extent.y);
            }
            // A marker behind the task or save card should point back from
            // below the panel, even for offscreen goals at the upper left.
            float ceiling = MarkerCeiling(position.x, max.y);
            if (position.y > ceiling)
            {
                position.y = ceiling;
                direction = center - position;
            }
            objectiveArrow.anchoredPosition = position;
            objectiveArrow.localEulerAngles = new Vector3(0, 0, Vector2.SignedAngle(Vector2.up, direction));
        }

        float MarkerCeiling(float x, float maximum)
        {
            var panel = saveCard.gameObject.activeSelf && x >= saveCard.offsetMin.x - 16 && x <= saveCard.offsetMax.x + 16
                ? saveCard : objectiveCard;
            if (x > panel.offsetMax.x + 16 || !panel.gameObject.activeInHierarchy) return maximum;
            return Mathf.Min(maximum, canvas.rect.height + panel.offsetMin.y - 18);
        }

        static void ArrowWing(RectTransform arrow, int side, float thickness, Color color)
        {
            var wing = Surface(arrow, "Chevron wing", color, Vector2.one * .5f, Vector2.one * .5f,
                new Vector2(side * 4.5f - 7, -thickness * .5f), new Vector2(side * 4.5f + 7, thickness * .5f));
            wing.raycastTarget = false;
            wing.rectTransform.localEulerAngles = new Vector3(0, 0, -side * 42);
        }

        static RectTransform HintBar(RectTransform parent, string name)
        {
            var anchor = new Vector2(.5f, 0);
            var background = Surface(parent, name, HintBackground, anchor, anchor, new(0, 20), new(0, 64));
            background.raycastTarget = false;
            var layout = background.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(14, 16, 0, 0);
            layout.spacing = 9;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            background.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            return background.rectTransform;
        }

        Text HintKey(RectTransform parent, string key, float width)
        {
            bool prompt = parent == interaction;
            var badge = Surface(parent, "Key", prompt ? Gold : KeyBackground, Vector2.zero, Vector2.zero, Vector2.zero, new(width, 25));
            badge.raycastTarget = false;
            var size = badge.gameObject.AddComponent<LayoutElement>();
            size.preferredWidth = width;
            size.preferredHeight = prompt ? 29 : 24;
            var text = Copy(badge.transform, key, prompt ? 17 : 15, Ink, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero);
            if (!prompt) controlLabels.Add((text, key));
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.offsetMin = Vector2.zero;
            text.rectTransform.offsetMax = Vector2.zero;
            return text;
        }

        Text HintText(RectTransform parent, string label) =>
            Copy(parent, label, 19, Paper, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero);

        void HintControl(RectTransform parent, string key, string label, float width)
        {
            HintKey(parent, key, width);
            controlLabels.Add((HintText(parent, label), label));
        }

        static void InteractionColors(Button button)
        {
            var colors = button.colors;
            colors.highlightedColor = new Color(1.28f, 1.22f, 1.08f);
            colors.pressedColor = Gold;
            button.colors = colors;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        public void ShowHUD(bool shown)
        {
            if (!shown) clickedBag = clickedInteraction = false;
            hud.gameObject.SetActive(shown);
        }

        public bool ShowButterfly(Camera camera, Vector2? point, float opacity = 1)
        {
            if (!point.HasValue || !memoryButterfly.sprite || opacity <= 0)
            {
                memoryButterfly.enabled = false;
                return false;
            }
            Vector2 screen = Vector2.Scale(camera.WorldToViewportPoint(point.Value), canvas.rect.size);
            Vector2 size = canvas.rect.size;
            if (screen.x < 20 || screen.x > size.x - 20 || screen.y < 78 || screen.y > MarkerCeiling(screen.x, size.y - 21))
            {
                memoryButterfly.enabled = false;
                return false;
            }
            float flutter = Time.unscaledTime * 18;
            var rect = memoryButterfly.rectTransform;
            rect.anchoredPosition = screen;
            rect.localScale = new Vector3(.54f + .46f * Mathf.Abs(Mathf.Sin(flutter)), 1, 1);
            rect.localRotation = Quaternion.Euler(0, 0, 12 * Mathf.Sin(flutter * .17f));
            memoryButterfly.color = new Color(1, 1, 1, opacity);
            memoryButterfly.enabled = true;
            return true;
        }
        public void ChapterCard(bool visible, bool funeral = false, bool illustrated = false)
        {
            if (visible)
            {
                PresentationOpacity = 1;
                chapterNumber.font = chapterTitle.font = StoryTypeface;
                chapterCenter.anchoredPosition = new Vector2(0, funeral ? -238 : 0);
                chapterNumber.text = StoryText.Display(funeral ? "A C T   I" : "A C T   I I");
                chapterTitle.text = StoryText.Display(funeral ? "The Funeral" : "The Things Grandma Left Behind");
                chapterCard.GetComponent<Image>().color = new Color(Night.r, Night.g, Night.b, illustrated ? .60f : .81f);
            }
            chapterCard.gameObject.SetActive(visible);
        }
        public void Dialogue(string name, string line, Sprite face, bool thought = false, bool record = true)
        {
            dialogue.gameObject.SetActive(true);
            currentSpeaker = name;
            currentWords = line;
            currentThought = thought;
            if (record) DialogueJournal.Add(name,line,thought);
            portrait.sprite = face;
            portrait.enabled = face != null;
            portraitFrame.gameObject.SetActive(face != null);
            var textInset = face ? 198 : 40;
            dialogueRule.offsetMin = new(textInset, 137);
            dialogueTools.offsetMin = new(textInset, 14);
            speaker.rectTransform.offsetMin = new(textInset, 143);
            paragraph.rectTransform.offsetMin = new(textInset, 46);
            RefreshDialogue();
        }
        public void HideDialogue() => dialogue.gameObject.SetActive(false);
        internal bool HasIllustration => illustration && illustration.enabled;
        public void Picture(Sprite image)
        {
            illustration.material = null;
            illustration.rectTransform.localScale = Vector3.one;
            illustration.color = Color.white;
            illustration.sprite = image;
            illustration.enabled = image != null;
            illustrationBacking.enabled = image != null;
        }

        internal void EveningLight(float amount) => illustration.color = Color.Lerp(Color.white, new Color(.73f,.77f,.83f), Mathf.Clamp01(amount));

        internal void EaseIntoCarePicture(float progress) =>
            EaseIntoCarePicture(progress, 1f);

        internal void EaseIntoCarePicture(float progress, float size) =>
            illustration.rectTransform.localScale = Vector3.one * (size * Mathf.SmoothStep(1.04f, 1f, progress));

        internal IEnumerator PlayFamilyFilm(string title, bool verify, Func<string,IEnumerator> capture)
        {
            var screen = Surface(canvas, title, Color.black, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var frame = Rect(screen.transform, "Film", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var picture = frame.gameObject.AddComponent<RawImage>();
            picture.enabled = false;
            picture.raycastTarget = false;
            var fit = frame.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = 4f / 3f;

            var skipArea = Rect(screen.transform, "Skip film", Vector2.one, Vector2.one, new(-136,-54), new(-12,-10));
            var background = skipArea.gameObject.AddComponent<Image>();
            background.color = new Color(.06f,.07f,.08f,.7f);
            var button = skipArea.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            Copy(skipArea, "Esc  ·  Skip", 17, Paper, TextAnchor.MiddleCenter, Vector2.zero, new(124,44)).raycastTarget = false;
            bool skipped = false;
            button.onClick.AddListener(() => skipped = true);

            bool SkipRequested()
            {
                if (StoryInput.Consume(Input.GetKeyDown(KeyCode.Escape))) skipped = true;
                return skipped;
            }
            try
            {
                yield return FamilyFilm.Play(title, picture, SkipRequested, verify, capture);
            }
            finally
            {
                screen.gameObject.SetActive(false);
                Destroy(screen.gameObject);
            }
        }

        public void WindMusicBox(float progress)
        {
            if (!illustration.sprite) return;
            if (!windingMaterial)
            {
                var shader = Resources.Load<Shader>("MusicBox/WindingMotion");
                if (!shader || !shader.isSupported) return;
                windingMaterial = new Material(shader);
            }
            illustration.material = windingMaterial;
            float revolutions = 2 * Mathf.SmoothStep(0, 1, progress);
            windingMaterial.SetFloat(CrankAngle, revolutions * 2 * Mathf.PI);
            windingMaterial.SetFloat(CylinderTravel, revolutions * .62f);
        }

        void OnDestroy()
        {
            if (windingMaterial) Destroy(windingMaterial);
        }

        public void PrepareCapture(Camera camera)
        {
            stageCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            stageCanvas.worldCamera = camera;
            stageCanvas.planeDistance = 1;
            stageCanvas.sortingOrder = 32700;
            Canvas.ForceUpdateCanvases();
        }

        public void FinishCapture()
        {
            stageCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            stageCanvas.worldCamera = null;
        }
        Text openingLine, openingCreditSubheading;
        public void OpeningWords(float opacity) => OpeningLine("Remembering is God’s punishment for humanity.", 34, opacity);

        internal void TeamCredit(float opacity)
        {
            bool chinese = StoryText.Chinese;
            OpeningLine(chinese ? "Remember Me" : "Remember Me Group Presents", 72, opacity, true);
            if (!chinese) return;
            openingLine.rectTransform.anchorMin = new Vector2(.08f,.45f);
            openingLine.rectTransform.anchorMax = new Vector2(.92f,.74f);
            if (!openingCreditSubheading)
            {
                openingCreditSubheading = Copy(splash.transform, "团队呈现", 28, Gold,
                    TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero);
                var rect = openingCreditSubheading.rectTransform;
                rect.anchorMin = new Vector2(.08f,.34f);
                rect.anchorMax = new Vector2(.92f,.45f);
                rect.offsetMin = rect.offsetMax = Vector2.zero;
            }
            openingCreditSubheading.color = new Color(Gold.r, Gold.g, Gold.b, opacity);
        }

        void OpeningLine(string words, int size, float opacity, bool credit = false)
        {
            if (!openingLine)
            {
                splash.enabled = true;
                splash.color = Color.black;
                openingLine = Copy(splash.transform, words, size, Paper, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero);
                if (credit)
                {
                    var script = Resources.Load<Font>("Story/GreatVibes-Regular");
                    if (script) openingLine.font = script;
                }
                var rect = openingLine.rectTransform;
                rect.anchorMin = new Vector2(.08f,.25f);
                rect.anchorMax = new Vector2(.92f,.75f);
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                openingLine.resizeTextForBestFit = true;
                openingLine.resizeTextMinSize = 18;
                openingLine.resizeTextMaxSize = size;
            }
            openingLine.color = new Color(Paper.r, Paper.g, Paper.b, opacity);
        }

        public void EndOpeningWords()
        {
            if (openingLine) { openingLine.gameObject.SetActive(false); Destroy(openingLine.gameObject); }
            if (openingCreditSubheading) Destroy(openingCreditSubheading.gameObject);
            openingLine = null;
            openingCreditSubheading = null;
        }

        public void Fade(float amount)
        {
            splash.enabled = amount > 0.001f;
            splash.color = new Color(0.06f, 0.08f, 0.075f, amount);
        }

        List<(string Name, Sprite Art)> bagItems;
        int bagIndex;
        Action<string> itemUse;
        Func<string,string> useLabel;
        Text itemAction;
        Button useButton, closeInventory;
        Image bagArt;
        Text bagLabel, bagCounter;
        Button previousItem, nextItem;
        readonly Image[] inventoryCells = new Image[6];
        readonly Image[] inventoryIcons = new Image[6];

        public void Inventory(List<(string Name, Sprite Art)> items, Action back, Func<string,string> actionLabel=null, Action<string> onUse=null)
        {
            itemUse=onUse;useLabel=actionLabel;
            Menu("Inventory", "", new[] { "Close" }, _ => back());
            bagBack = back;
            bagItems = items;
            bagIndex = 0;
            var sheet = (RectTransform)modal.GetChild(modal.childCount - 1);
            sheet.offsetMin = new Vector2(-336,-250);
            sheet.offsetMax = new Vector2(336,250);
            // Use the common menu frame and focusable close button; lay out the bag inside it.
            foreach (var text in sheet.GetComponentsInChildren<Text>())
                if (text.transform.parent == sheet) text.gameObject.SetActive(false);
            var oldRule = sheet.Find("Rule");
            if (oldRule) oldRule.gameObject.SetActive(false);
            closeInventory = sheet.GetComponentInChildren<Button>();
            Copy(sheet,"Inventory",33,Pine,TextAnchor.MiddleCenter,new(60,424),new(612,483));
            Stroke(sheet,Edge,new(45,421),new(627,422));
            bagArt = Surface(sheet,"Keepsake",Color.white,Vector2.zero,Vector2.zero,new(174,229),new(498,406));
            bagArt.preserveAspect = true;
            bagArt.raycastTarget = false;
            bagLabel = Copy(sheet,"",25,Ink,TextAnchor.MiddleCenter,new(32,181),new(640,225));
            bagCounter = Copy(sheet,"",17,Ink,TextAnchor.MiddleCenter,new(28,74),new(644,105));
            useButton=null;
            if(onUse!=null){
                var use=Surface(sheet,"Use item",Gold,Vector2.zero,Vector2.zero,new(66,22),new(331,65));
                useButton=use.gameObject.AddComponent<Button>();useButton.targetGraphic=use;
                itemAction=Copy(use.transform,"",19,Ink,TextAnchor.MiddleCenter,new(5,0),new(260,43));
                useButton.onClick.AddListener(()=>{if(StoryInput.Consume(true))UseSelectedItem();});
            }
            previousItem = BagArrow(sheet, "Previous", "‹", 42, -1);
            nextItem = BagArrow(sheet, "Next", "›", 573, 1);
            for (int i = 0; i < inventoryCells.Length; i++)
            {
                int column = i;
                float x = 87 + i * 84;
                var cell = Surface(sheet,"Item slot",Paper,Vector2.zero,Vector2.zero,new(x,106),new(x+76,178));
                inventoryCells[i] = cell;
                Frame(cell.transform,2,Edge);
                var icon = Surface(cell.transform,"Item",Color.white,Vector2.zero,Vector2.zero,new(6,6),new(70,66));
                icon.preserveAspect = true; icon.raycastTarget = false;
                inventoryIcons[i] = icon;
                var slot = cell.gameObject.AddComponent<Button>();
                slot.transition = Selectable.Transition.None;
                slot.navigation = new Navigation { mode = Navigation.Mode.None };
                slot.onClick.AddListener(() => {
                    int target = bagIndex / inventoryCells.Length * inventoryCells.Length + column;
                    if (BagIsOpen && target < bagItems.Count && StoryInput.Consume(true)) BrowseBag(target-bagIndex);
                });
            }
            BrowseBag(0);
        }

        Button BagArrow(RectTransform sheet, string name, string label, float x, int direction)
        {
            var panel = Surface(sheet,name,Night,Vector2.zero,Vector2.zero,new(x,242),new(x+57,298));
            var button = panel.gameObject.AddComponent<Button>();
            button.targetGraphic = panel;
            InteractionColors(button);
            Copy(panel.transform,label,32,Paper,TextAnchor.MiddleCenter,new(0,1),new(57,55)).font = serif;
            button.onClick.AddListener(() => { if (BagIsOpen && StoryInput.Consume(true)) BrowseBag(direction); });
            return button;
        }

        void BrowseBag(int offset)
        {
            int count = bagItems.Count;
            previousItem.gameObject.SetActive(count > 1);
            nextItem.gameObject.SetActive(count > 1);
            bagIndex = count == 0 ? 0 : (bagIndex + offset + count) % count;
            for (int i = 0; i < inventoryCells.Length; i++)
            {
                int item = bagIndex / inventoryCells.Length * inventoryCells.Length + i;
                var cell = inventoryCells[i];
                cell.color = item == bagIndex && item < count ? Gold : Paper;
                cell.GetComponent<Button>().interactable = item < count;
                inventoryIcons[i].sprite = item < count ? bagItems[item].Art : null;
                inventoryIcons[i].enabled = item < count;
            }
            // The selected button mirrors what pressing E actually does.
            string action = count > 0 && useButton ? useLabel?.Invoke(bagItems[bagIndex].Name) : null;
            bool canUse = !string.IsNullOrEmpty(action);
            var closeRect = (RectTransform)closeInventory.transform;
            closeInventory.GetComponent<Act1MenuChoice>().SelectOnHover = !canUse;
            closeRect.offsetMin = new Vector2(canUse ? 349 : 131,22);
            closeRect.offsetMax = new Vector2(canUse ? 606 : 541,65);
            if (useButton)
            {
                useButton.gameObject.SetActive(canUse);
                if (canUse) itemAction.text = StoryText.Display(action) + "  [E]";
            }
            (canUse ? useButton : closeInventory).Select();
            bagArt.enabled = count > 0;
            if (count == 0)
            {
                bagLabel.text = StoryText.Display("No items collected yet.");
                bagCounter.text = "";
                return;
            }
            bagLabel.text = StoryText.Display(bagItems[bagIndex].Name);
            bagArt.sprite = bagItems[bagIndex].Art;
            bagCounter.text = count == 1 ? "1 / 1" : $"{bagIndex + 1} / {count}   ·   " + StoryText.Display("A / D to browse");
        }

        public void HandleBagInput(bool cancel = false, bool confirm = false)
        {
            if (StoryInput.Consume(cancel || Input.GetKeyDown(KeyCode.Escape) || BagKeyPressed)) {bagBack();return;}
            if (StoryInput.Consume(confirm || StoryInput.ConfirmPressed)){
                if(useButton && useButton.gameObject.activeSelf)UseSelectedItem();else bagBack();return;
            }
            if (StoryInput.Consume(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))) BrowseBag(-1);
            if (StoryInput.Consume(Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))) BrowseBag(1);
        }

        void UseSelectedItem()
        {
            if(!BagIsOpen || bagItems.Count==0)return;
            var action=itemUse;var name=bagItems[bagIndex].Name;
            if(string.IsNullOrEmpty(useLabel?.Invoke(name)))return;
            bagBack();action?.Invoke(name);
        }

        internal bool SelectedItemIs(string name)=>BagIsOpen && bagItems.Count > 0 && bagItems[bagIndex].Name==name;
        internal void NextItemForRoute()=>BrowseBag(1);

        internal bool BagContains(string name) => BagIsOpen && bagItems.Exists(item => item.Name == name && item.Art);

        public void VerifyInventory(int expected)
        {
            if (!BagIsOpen || bagItems.Count != expected || bagItems.Exists(item => !item.Art))
                throw new InvalidOperationException("Expected keepsakes and their illustrations in Inventory.");
        }

        public void Menu(string title, string description, string[] choices, Action<int> onChoice,
            Func<int, bool> enabled = null, bool coverMenu = false, bool photoMenu = false, int focusedChoice = 0)
        {
            HideMenu();
            modal.SetAsLastSibling();
            modal.gameObject.SetActive(true);
            description = StoryText.Display(description);
            bool singleAction = photoMenu && choices.Length == 1;
            const bool horizontal = false;
            modal.GetComponent<Image>().color = photoMenu ? new Color(.10f,.12f,.10f,.24f) :
                coverMenu ? Color.clear : new Color(.03f,.05f,.05f,.74f);
            modal.GetComponent<Image>().raycastTarget = !coverMenu;
            float listExtra = string.IsNullOrEmpty(description) ? -70 : Mathf.Max(0, description.Split('\n').Length - 3) * 25;
            float width = photoMenu ? (singleAction ? 656 : 804) : coverMenu ? 585 : 570;
            float rowHeight = singleAction ? 62 : 54;
            float gap = 7;
            float rowBase = singleAction ? 20 : 48;
            float rowsHeight = choices.Length * rowHeight + (choices.Length - 1) * gap;
            float headingHeight = 62;
            if (photoMenu)
            {
                var textSettings = new TextGenerationSettings {
                    font = StoryTypeface, fontSize = 25, fontStyle = StoryText.Chinese ? FontStyle.Normal : FontStyle.Italic, scaleFactor = 1, lineSpacing = 1,
                    richText = false, horizontalOverflow = HorizontalWrapMode.Wrap, verticalOverflow = VerticalWrapMode.Overflow,
                    generationExtents = new Vector2(width - 98, 0)
                };
                headingHeight = Mathf.Max(62, Mathf.Ceil(new TextGenerator().GetPreferredHeight(description,textSettings)) + 26);
            }
            float height = photoMenu ? rowBase + rowsHeight + headingHeight :
                coverMenu ? 428 : 208 + choices.Length * 53 + listExtra;
            var anchor = new Vector2(coverMenu ? .269f : .5f, photoMenu ? 0 : .5f);
            float minimum = photoMenu ? 36 : -height / 2;
            if (photoMenu)
                Surface(modal,"Paper shadow",new Color(.035f,.065f,.055f,.31f),anchor,anchor,
                    new Vector2(-width/2+3,minimum-5),new Vector2(width/2+3,minimum+height-5)).raycastTarget = false;
            var box = Surface(modal, "Menu sheet", coverMenu ? Color.clear : Paper, anchor, anchor,
                new Vector2(-width / 2, minimum), new Vector2(width / 2, minimum + height)).rectTransform;
            if (coverMenu)
            {
                box.GetComponent<Image>().raycastTarget = false;
                titleHeading = Copy(box,title,96,Paper,TextAnchor.MiddleLeft,new(65,height-132),new(584,height+7));
                titleHeading.resizeTextForBestFit = true;
                titleHeading.resizeTextMinSize = 57;
                titleHeading.resizeTextMaxSize = 96;
                var shade = titleHeading.gameObject.AddComponent<Shadow>();
                shade.effectColor = new Color(.07f,.03f,.015f,.72f);
                shade.effectDistance = new Vector2(1,-2);
                titleOptionLabels = new Text[choices.Length];
                Stroke(box,new Color(.79f,.60f,.36f,.93f),new(73,height-119),new(165,height-117));
            }
            if (!coverMenu) Album(box, photoMenu ? 33 : 39);
            if (photoMenu)
            {
                float headerBottom = rowBase + rowsHeight;
                var prompt = Copy(box,description,25,Pine,TextAnchor.MiddleLeft,
                    new Vector2(60,headerBottom+3),new Vector2(width-34,height-9));
                if (!StoryText.Chinese) prompt.fontStyle = FontStyle.Italic;
                if (!singleAction)
                    Copy(box,"W / S  or  arrow keys to choose     ·     Click or press Enter to confirm",18,
                        new Color(.28f,.30f,.24f),TextAnchor.MiddleLeft,new Vector2(26,8),new Vector2(width-20,43));
            }
            else if (!coverMenu)
            {
                var heading = Copy(box, title, 38, Pine, TextAnchor.MiddleCenter,
                    new Vector2(60, height - 86), new Vector2(width - 60, height - 24));
                heading.resizeTextForBestFit = true;
                heading.resizeTextMinSize = 23;
                heading.resizeTextMaxSize = 38;
                Stroke(box, Edge, new Vector2(44, height - 89), new Vector2(width - 44, height - 88));
                if (!string.IsNullOrEmpty(description))
                    Copy(box, description, 19, Ink, TextAnchor.UpperCenter,
                        new Vector2(32, height - 183 - listExtra), new Vector2(width - 32, height - 108));
            }
            var available = new List<Button>(choices.Length);
            for (int index = 0; index < choices.Length; index++)
            {
                int choice = index;
                float bottom = photoMenu ? rowBase + (choices.Length-1-index)*(rowHeight+gap) : coverMenu ? height - 196 - index * 54 : height - 225 - listExtra - index * 53;
                float buttonWidth = photoMenu ? width-44 : coverMenu ? 288 : 410;
                float left = coverMenu ? 73 : (width - buttonWidth) / 2;
                float buttonHeight = photoMenu ? rowHeight : coverMenu ? 48 : 43;
                Color coverFill = index == 0 ? new Color(.33f,.23f,.14f,.88f) : new Color(.12f,.085f,.06f,.29f);
                Color normalFill = photoMenu ? new Color(.93f,.89f,.80f) : coverMenu ? coverFill : Pine;
                Color normalText = photoMenu ? Ink : Paper;
                var image = Surface(box, choices[index], normalFill, Vector2.zero, Vector2.zero,
                    new Vector2(left, bottom), new Vector2(left + buttonWidth, bottom + buttonHeight));
                var button = image.gameObject.AddComponent<Button>();
                button.targetGraphic = image;
                button.transition = Selectable.Transition.None;
                button.interactable = enabled == null || enabled(index);
                button.onClick.AddListener(() => onChoice(choice));
                var label = Copy(image.rectTransform, choices[index], photoMenu ? 26 : coverMenu ? 23 : 20, normalText,
                    photoMenu || coverMenu ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter,
                    new Vector2(photoMenu ? 46 : coverMenu ? 41 : 24, 0), new Vector2(buttonWidth - (photoMenu ? 133 : 12), buttonHeight));
                if (photoMenu) {
                    label.resizeTextForBestFit = true;
                    label.resizeTextMinSize = 18;
                    label.resizeTextMaxSize = 26;
                }
                else if (!coverMenu)
                {
                    // Inventory reuses this button at two widths.
                    label.rectTransform.anchorMax = Vector2.one;
                    label.rectTransform.offsetMin = new Vector2(28, 0);
                    label.rectTransform.offsetMax = new Vector2(-28, 0);
                    label.resizeTextForBestFit = true;
                    label.resizeTextMinSize = 14;
                    label.resizeTextMaxSize = 20;
                }
                var marker = Copy(image.rectTransform, "›", photoMenu ? 37 : 29, photoMenu ? Gold : coverMenu ? Paper : Ink, TextAnchor.MiddleCenter,
                    new Vector2(photoMenu ? 11 : 7, 0), new Vector2(photoMenu ? 36 : 28, buttonHeight));
                if (!coverMenu) marker.font = serif;
                var accent = Surface(image.rectTransform, "Focus rule", new Color(.44f, .29f, .12f),
                    Vector2.zero, Vector2.up, new Vector2(0, 3), new Vector2(4, -3));
                accent.raycastTarget = false;
                if (coverMenu)
                {
                    accent.color = Gold;
                    titleOptionLabels[index] = label;
                    Stroke(image.transform,new Color(.77f,.60f,.39f,.42f),new(0,0),new(buttonWidth,1));
                }
                GameObject confirmHint = null;
                if (photoMenu)
                {
                    Frame(image.transform,0,new Color(.42f,.41f,.32f,.45f));
                    accent.color = Gold;
                    var hint = Rect(image.transform,"Confirm selected choice",Vector2.right,Vector2.right,
                        new Vector2(-125,0),new Vector2(-13,buttonHeight));
                    var key = Surface(hint,"E key",Gold,Vector2.zero,Vector2.zero,
                        new Vector2(3,(buttonHeight-30)/2),new Vector2(34,(buttonHeight+30)/2));
                    key.raycastTarget = false;
                    Copy(key.transform,"E",21,Ink,TextAnchor.MiddleCenter,Vector2.zero,new Vector2(31,30)).font = serif;
                    Copy(hint,"Confirm",18,Paper,TextAnchor.MiddleLeft,new Vector2(41,0),new Vector2(112,buttonHeight));
                    confirmHint = hint.gameObject;
                }
                image.gameObject.AddComponent<Act1MenuChoice>().Initialize(button,image,accent,label,marker,
                    normalFill,normalText,confirmHint,photoMenu ? (Action<Button>)(selection => lastStoryChoice=selection) : null, coverMenu);
                if (button.interactable) available.Add(button);
            }
            for (int i = 0; i < available.Count; i++)
            {
                var navigation = new Navigation { mode = Navigation.Mode.Explicit };
                if (available.Count > 1)
                {
                    var previous = available[(i + available.Count - 1) % available.Count];
                    var next = available[(i + 1) % available.Count];
                    if (horizontal || photoMenu) { navigation.selectOnLeft = previous; navigation.selectOnRight = next; }
                    if (!horizontal) { navigation.selectOnUp = previous; navigation.selectOnDown = next; }
                }
                available[i].navigation = navigation;
            }
            firstMenuChoice = available.Count > 0 ? available[0] : null;
            if (firstMenuChoice)
                available[Mathf.Clamp(focusedChoice,0,available.Count-1)].Select();
            if (coverMenu) RefreshTitleLanguage();
        }

        public void ChooseForVerification(int index)
        {
            var buttons = modal.GetComponentsInChildren<Button>();
            if (!buttons[index].interactable) throw new InvalidOperationException("Verification choice is disabled.");
            buttons[index].onClick.Invoke();
        }

        internal void FocusMenuChoice(int index) => modal.GetComponentsInChildren<Act1MenuChoice>()[index]
            .GetComponent<Button>().Select();

        public void VerifyFocus(int index)
        {
            var choices = modal.GetComponentsInChildren<Act1MenuChoice>();
            for (int i = 0; i < choices.Length; i++)
                if (choices[i].IsFocused != (i == index)) throw new InvalidOperationException("Menu focus and highlight differ.");
            if (EventSystem.current.currentSelectedGameObject != choices[index].gameObject)
                throw new InvalidOperationException("Menu selected the wrong choice.");
        }

        public void MoveFocusForVerification(MoveDirection direction)
        {
            var events = EventSystem.current;
            var input = new AxisEventData(events) { moveDir = direction };
            ExecuteEvents.Execute(events.currentSelectedGameObject, input, ExecuteEvents.moveHandler);
        }

        public void SubmitForVerification()
        {
            var events = EventSystem.current;
            ExecuteEvents.Execute(events.currentSelectedGameObject, new BaseEventData(events), ExecuteEvents.submitHandler);
        }

        public void ClickDialogueForVerification()
        {
            if (!dialogue.GetComponent<Image>().raycastTarget || !interaction.GetComponent<Image>().raycastTarget)
                throw new InvalidOperationException("Dialogue and interaction prompts must receive pointer input.");
            ExecuteEvents.Execute(dialogue.gameObject, new PointerEventData(EventSystem.current)
                { button = PointerEventData.InputButton.Left }, ExecuteEvents.pointerClickHandler);
        }

        internal void ClickInteractionForVerification() =>
            ExecuteEvents.Execute(interaction.gameObject, new PointerEventData(EventSystem.current)
                { button = PointerEventData.InputButton.Left }, ExecuteEvents.pointerClickHandler);

        public void HoverForVerification(int index)
        {
            var choices = modal.GetComponentsInChildren<Act1MenuChoice>();
            ExecuteEvents.Execute(choices[index].gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerEnterHandler);
        }

        public void HideMenu()
        {
            if(soundBack!=null)AudioPreferences.Save();
            soundBack=null;musicSlider=effectsSlider=null;
            firstMenuChoice = lastStoryChoice = null;
            titleHeading = null;
            titleOptionLabels = null;
            bagBack = null;
            clickedBag = clickedInteraction = false;
            var events = EventSystem.current;
            var selection = events ? events.currentSelectedGameObject : null;
            if (selection && selection.transform.IsChildOf(modal)) events.SetSelectedGameObject(null);
            for (int i = modal.childCount - 1; i >= 0; i--)
            {
                GameObject item = modal.GetChild(i).gameObject;
                item.SetActive(false);
                Destroy(item);
            }
            modal.gameObject.SetActive(false);
            modal.GetComponent<Image>().raycastTarget = true;
        }

        public void SoundSettings(Action back)
        {
            HideMenu();HideDialogue();ShowHUD(false);
            soundBack=back;
            modal.gameObject.SetActive(true);
            modal.GetComponent<Image>().color=new Color(.03f,.05f,.05f,.74f);
            var sheet=Surface(modal,"Sound settings",Paper,Vector2.one/2,Vector2.one/2,new(-285,-218),new(285,218)).rectTransform;
            Album(sheet,39);
            Copy(sheet,"Sound settings",36,Pine,TextAnchor.MiddleCenter,new(60,354),new(510,410));
            Stroke(sheet,Edge,new(42,349),new(528,350));
            Copy(sheet,"Drag a slider or use the arrow keys. 0% mutes.",17,Ink,TextAnchor.MiddleCenter,new(24,305),new(546,337));
            Slider Control(string title,float y,float initial,Action<float> changed)
            {
                var label=Copy(sheet,title,24,Ink,TextAnchor.MiddleLeft,new(48,y+32),new(460,y+70));
                var value=Copy(sheet,Mathf.RoundToInt(initial*100)+"%",22,Ink,TextAnchor.MiddleRight,new(450,y+32),new(522,y+70));
                var root=Rect(sheet,title+" slider",Vector2.zero,Vector2.zero,new(48,y-6),new(522,y+28));
                var track=Surface(root,"Track",new Color(.32f,.36f,.30f),Vector2.zero,Vector2.one,new(0,12),new(0,-12));
                var area=Rect(root,"Fill area",Vector2.zero,Vector2.one,new(9,12),new(-9,-12));
                var fill=Surface(area,"Fill",Gold,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
                var handleArea=Rect(root,"Handle area",Vector2.zero,Vector2.one,new(9,0),new(-9,0));
                var handle=Surface(handleArea,"Handle",Ink,new(0,.5f),new(0,.5f),new(-9,-14),new(9,14));
                var slider=root.gameObject.AddComponent<Slider>();
                slider.targetGraphic=handle;slider.fillRect=fill.rectTransform;slider.handleRect=handle.rectTransform;
                slider.minValue=0;slider.maxValue=100;slider.wholeNumbers=true;slider.SetValueWithoutNotify(initial*100);
                var colors=slider.colors;colors.selectedColor=Gold;colors.highlightedColor=new Color(.73f,.58f,.34f);slider.colors=colors;
                slider.onValueChanged.AddListener(amount=>{value.text=Mathf.RoundToInt(amount)+"%";changed(amount/100);});
                return slider;
            }
            musicSlider=Control("Music",226,AudioPreferences.Music,AudioPreferences.SetMusic);
            effectsSlider=Control("Sound effects",132,AudioPreferences.Effects,AudioPreferences.SetEffects);
            var buttonArt=Surface(sheet,"Back",new Color(.18f,.25f,.22f),Vector2.zero,Vector2.zero,new(80,33),new(490,83));
            var button=buttonArt.gameObject.AddComponent<Button>();
            button.targetGraphic=buttonArt;
            button.onClick.AddListener(CloseSoundSettings);
            Copy(buttonArt.transform,"Back",24,Paper,TextAnchor.MiddleCenter,Vector2.zero,new(410,50));
            var controls=new Selectable[]{musicSlider,effectsSlider,button};
            for(int i=0;i<controls.Length;i++)controls[i].navigation=new Navigation {mode=Navigation.Mode.Explicit,
                selectOnUp=controls[(i+2)%3],selectOnDown=controls[(i+1)%3]};
            firstMenuChoice=button;
            musicSlider.Select();
        }
        public void CloseSoundSettings(){var back=soundBack;if(back==null)return;HideMenu();back();}
        internal void SetSoundForVerification(float music,float effects)
        {
            if(!SoundSettingsOpen)throw new InvalidOperationException("Sound settings are closed.");
            musicSlider.value=music*100;effectsSlider.value=effects*100;
        }
        internal Vector2 SoundLevelsForVerification=>new(musicSlider.value/100,effectsSlider.value/100);

        static RectTransform Rect(Transform parent, string name, Vector2 min, Vector2 max, Vector2 lo, Vector2 hi)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = lo;
            rect.offsetMax = hi;
            return rect;
        }

        static Image Surface(Transform parent, string name, Color color, Vector2 min, Vector2 max, Vector2 lo, Vector2 hi)
        {
            var image = Rect(parent, name, min, max, lo, hi).gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        static void Album(Transform sheet, float bookmarkX, bool dark = false)
        {
            var mount = Rect(sheet, "Album edging", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var leaf = mount.gameObject.AddComponent<AlbumLeaf>();
            leaf.raycastTarget = false;
            leaf.bookmarkX = bookmarkX;
            leaf.dark = dark;
        }

        static void Stroke(Transform parent, Color color, Vector2 lo, Vector2 hi) =>
            Surface(parent, "Rule", color, Vector2.zero, Vector2.zero, lo, hi).raycastTarget = false;

        static void Frame(Transform parent, float inset, Color color)
        {
            var offset = Vector2.one * inset;
            Surface(parent, "Lower edge", color, Vector2.zero, Vector2.right, offset, new(-inset, inset + 1)).raycastTarget = false;
            Surface(parent, "Upper edge", color, Vector2.up, Vector2.one, new(inset, -inset - 1), -offset).raycastTarget = false;
            Surface(parent, "Left edge", color, Vector2.zero, Vector2.up, offset, new(inset + 1, -inset)).raycastTarget = false;
            Surface(parent, "Right edge", color, Vector2.right, Vector2.one, new(-inset - 1, inset), -offset).raycastTarget = false;
        }

        Text Copy(Transform parent, string value, int size, Color color, TextAnchor alignment, Vector2 lo, Vector2 hi)
        {
            var text = Rect(parent, "Text", Vector2.zero, Vector2.zero, lo, hi).gameObject.AddComponent<Text>();
            text.font = StoryText.Typeface(serif, value == "简体中文");
            text.text = StoryText.Display(value);
            text.fontSize = size;
            if (StoryText.Chinese && hi.x > lo.x && hi.y > lo.y && size >= 18)
            {
                text.resizeTextForBestFit = true;
                text.resizeTextMinSize = Mathf.Max(13, size - 8);
                text.resizeTextMaxSize = size - 1;
            }
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            return text;
        }
    }
}
