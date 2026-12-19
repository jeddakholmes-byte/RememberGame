using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed class Act1MenuChoice : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
    {
        static readonly Color SelectedFill = new(.94f, .79f, .52f);
        static readonly Color SelectedText = new(.14f, .09f, .045f);
        Button button;
        Image background;
        Image rail;
        Text label;
        Text arrow;
        Color normalFill;
        Color normalText;
        Color focusedFill;
        Color focusedText;
        GameObject confirmHint;
        System.Action<Button> remember;

        public bool IsFocused => arrow.gameObject.activeSelf;
        // An actionable keepsake owns the inventory shortcut. Hovering Close
        // must not move the selection away from the action that E performs.
        internal bool SelectOnHover { get; set; } = true;

        public void Initialize(Button choice, Image surface, Image accent, Text caption, Text marker, Color fill, Color text,
            GameObject confirm = null, System.Action<Button> rememberFocus = null, bool coverMenu = false)
        {
            button = choice;
            background = surface;
            rail = accent;
            label = caption;
            arrow = marker;
            normalFill = fill;
            normalText = text;
            focusedFill = coverMenu ? new Color(.45f,.29f,.15f,.94f) : confirm ? new Color(.075f,.22f,.19f) : SelectedFill;
            focusedText = coverMenu || confirm ? new Color(.99f,.97f,.90f) : SelectedText;
            confirmHint = confirm;
            remember = rememberFocus;
            Draw(false);
        }

        void Draw(bool focused)
        {
            if (confirmHint) confirmHint.SetActive(focused && button.interactable);
            background.color = !button.interactable ? new Color(.68f, .66f, .59f) : focused ? focusedFill : normalFill;
            label.color = !button.interactable ? new Color(.27f, .26f, .22f) : focused ? focusedText : normalText;
            // Maintain line breaks while the reader moves between replies.
            label.fontStyle = focused && !confirmHint && !StoryText.Chinese ? FontStyle.Bold : FontStyle.Normal;
            arrow.gameObject.SetActive(focused);
            rail.enabled = focused;
        }

        public void OnSelect(BaseEventData eventData)
        {
            Draw(button.interactable);
            if (button.interactable) remember?.Invoke(button);
        }
        public void OnDeselect(BaseEventData eventData) => Draw(false);

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (SelectOnHover && button.interactable) EventSystem.current.SetSelectedGameObject(gameObject, eventData);
        }
    }
}
