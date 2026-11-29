using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed class Act1MenuChoice : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
    {
        static readonly Color SelectedFill = new(.96f, .82f, .54f);
        static readonly Color SelectedText = new(.14f, .09f, .045f);
        Button button;
        Image background;
        Image rail;
        Text label;
        Text arrow;
        Color normalFill;
        Color normalText;
        GameObject confirmHint;
        System.Action<Button> remember;

        public bool IsFocused => arrow.gameObject.activeSelf;

        public void Initialize(Button choice, Image surface, Image accent, Text caption, Text marker, Color fill, Color text,
            GameObject confirm = null, System.Action<Button> rememberFocus = null)
        {
            button = choice;
            background = surface;
            rail = accent;
            label = caption;
            arrow = marker;
            normalFill = fill;
            normalText = text;
            confirmHint = confirm;
            remember = rememberFocus;
            Draw(false);
        }

        void Draw(bool focused)
        {
            Color selectedFill = confirmHint ? new Color(.13f,.25f,.22f) : SelectedFill;
            Color selectedText = confirmHint ? new Color(.99f,.97f,.90f) : SelectedText;
            if (confirmHint) confirmHint.SetActive(focused && button.interactable);
            background.color = !button.interactable ? new Color(.68f, .66f, .59f) : focused ? selectedFill : normalFill;
            label.color = !button.interactable ? new Color(.27f, .26f, .22f) : focused ? selectedText : normalText;
            label.fontStyle = focused ? FontStyle.Bold : FontStyle.Normal;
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
            if (button.interactable) EventSystem.current.SetSelectedGameObject(gameObject, eventData);
        }
    }
}
