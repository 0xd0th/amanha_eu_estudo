using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    [RequireComponent(typeof(Button))]
    public sealed class DialogueResponseView : MonoBehaviour, IPointerEnterHandler,
        IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text marker;
        private Button button;
        private bool hovered, selected;

        public void SetText(string text) => label.text = text ?? "";
        private void Awake() => button = GetComponent<Button>();
        private void OnEnable()
        {
            hovered = selected = false;
            Refresh();
        }
        private void OnDisable()
        {
            hovered = selected = false;
            if (marker != null) marker.enabled = false;
        }
        private void Update() => Refresh();
        private void Refresh()
        {
            if (marker != null)
                marker.enabled = button != null && button.IsInteractable() && (hovered || selected);
        }
        public void OnPointerEnter(PointerEventData data) { hovered = true; Refresh(); }
        public void OnPointerExit(PointerEventData data) { hovered = false; Refresh(); }
        public void OnSelect(BaseEventData data) { selected = true; Refresh(); }
        public void OnDeselect(BaseEventData data) { selected = false; Refresh(); }
    }
}
