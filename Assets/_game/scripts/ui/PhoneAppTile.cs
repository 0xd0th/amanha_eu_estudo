using System;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class PhoneAppTile : MonoBehaviour
{
    public string appId;
    public Button button;
    public CanvasGroup group;
    public Image icon;
    public Text placeholder;
    public Text label;
    [Tooltip("Substitua o placeholder arrastando um sprite aqui.")]
    public Sprite iconSprite;
    public bool IsAvailable => button != null && button.interactable;
    private bool refreshIcon = true;

    private void OnValidate() { refreshIcon = true; }
    private void Update()
    {
        if (!refreshIcon) return;
        refreshIcon = false;
        UpdateIcon();
    }
    public void UpdateIcon()
    {
        if (icon == null || placeholder == null) return;
        icon.sprite = iconSprite;
        icon.enabled = iconSprite != null;
        placeholder.gameObject.SetActive(iconSprite == null);
    }
    public void SetAvailable(bool available, float disabledAlpha)
    {
        button.interactable = available;
        group.alpha = available ? 1f : Mathf.Clamp01(disabledAlpha);
        // Keep raycasts so blocked icons cannot click through to the world behind the phone.
        group.blocksRaycasts = true;
    }
}
