using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    public class MatchEndView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text body;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text buttonLabel;
        [SerializeField, Min(0)] private float charactersPerSecond = 35;
        private Action onClick;
        private bool wired, typing;
        private float revealed;
        public bool IsOpen => gameObject.activeSelf;

        public void Show(string titleText, string bodyText, string buttonText, Action onClick, bool gameOver = false)
        {
            SoundEffects.SetTyping(this,false);
            if (!wired)
            {
                wired=true;
                button.onClick.AddListener(() =>
                {
                    if(typing){Reveal();return;}
                    var leave=this.onClick;this.onClick=null;leave?.Invoke();
                });
            }
            this.onClick=onClick;
            title.text=titleText ?? "";body.text=bodyText ?? "";
            buttonLabel.text=gameOver ? "VOLTAR AO MENU" : buttonText;
            body.maxVisibleCharacters=int.MaxValue;
            gameObject.SetActive(true);
            body.ForceMeshUpdate();
            revealed=0;
            typing=gameOver && charactersPerSecond>0 && body.textInfo.characterCount>0;
            body.maxVisibleCharacters=typing ? 0 : int.MaxValue;
            button.interactable=!typing;
            if(gameOver)
            {
                foreach(var ambience in FindObjectsByType<EnvironmentAmbience>()) ambience.StopPlayback();
                SoundEffects.Play("gameover");
            }
            SoundEffects.SetTyping(this,typing);
        }
        private void Update()
        {
            if(!typing)return;
            revealed+=Time.unscaledDeltaTime*charactersPerSecond;
            body.maxVisibleCharacters=Mathf.FloorToInt(revealed);
            var key=Keyboard.current;
            if(body.maxVisibleCharacters>=body.textInfo.characterCount || charactersPerSecond<=0
                || (key!=null&&(key.spaceKey.wasPressedThisFrame||key.enterKey.wasPressedThisFrame)))Reveal();
        }
        public void OnPointerClick(PointerEventData data)
        {
            if(typing && data.button==PointerEventData.InputButton.Left)Reveal();
        }
        private void Reveal()
        {
            typing=false;body.maxVisibleCharacters=int.MaxValue;button.interactable=true;
            SoundEffects.SetTyping(this,false);
        }
        public void Hide() => gameObject.SetActive(false);
        private void OnDisable(){typing=false;SoundEffects.SetTyping(this,false);}
    }
}
