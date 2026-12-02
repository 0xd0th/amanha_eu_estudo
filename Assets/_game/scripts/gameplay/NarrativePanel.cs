using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Layout, fonts and colors live in the shared prefab. This component only supplies content/actions.
    public sealed class NarrativePanel : MonoBehaviour
    {
        public const string ResourceName = "narrative_panel";
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private Image illustration;
        [SerializeField] private RectTransform actions;
        [SerializeField, Tooltip("Editable button model; hidden on runtime instances.")]
        private Button actionTemplate;
        private GameObject previousSelection;
        public bool IsOpen => gameObject.activeSelf;

        public static NarrativePanel Create(Transform parent)
        {
            var prefab = Resources.Load<GameObject>(ResourceName);
            if (prefab == null) throw new InvalidOperationException("Missing shared narrative_panel prefab in Resources.");
            var instance = Instantiate(prefab, parent, false);
            var panel = instance.GetComponent<NarrativePanel>();
            if (panel == null || panel.heading == null || panel.body == null || panel.illustration == null
                || panel.actions == null || panel.actionTemplate == null)
                throw new InvalidOperationException("Shared narrative_panel prefab has incomplete UI references.");
            panel.actionTemplate.gameObject.SetActive(false);
            instance.SetActive(false);
            return panel;
        }
        private void Awake()
        {
            if (Application.isPlaying && actionTemplate != null) actionTemplate.gameObject.SetActive(false);
        }
        public void Show(string title, string text, Sprite sprite = null)
        {
            if (!IsOpen) previousSelection = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            gameObject.SetActive(true);
            heading.text = title ?? "";
            body.text = text ?? "";
            illustration.sprite = sprite;
            illustration.gameObject.SetActive(sprite != null);
            ClearButtons();
        }
        public void ClearButtons()
        {
            foreach (Transform child in actions)
            {
                if (child == actionTemplate.transform) continue;
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }
        public void AddButton(string label, Action selected, GameFlowController choiceFlow = null, string alternativeId = null)
        {
            var button = Instantiate(actionTemplate, actions, false);
            button.name = "ContinueOrResponse";
            button.GetComponentInChildren<Text>(true).text = label ?? "continuar";
            button.onClick.RemoveAllListeners();
            bool used = false;
            button.onClick.AddListener(() => { if (used) return; used = true; selected?.Invoke(); });
            if (choiceFlow != null && alternativeId != null) ChoiceImpactHover.Bind(button, choiceFlow, alternativeId, duringPresentation: true);
            button.gameObject.SetActive(true);
            if (EventSystem.current != null && actions.GetComponentsInChildren<Button>().Length == 1) button.Select();
        }
        public void Hide()
        {
            gameObject.SetActive(false);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(previousSelection);
            previousSelection = null;
        }
    }
}
