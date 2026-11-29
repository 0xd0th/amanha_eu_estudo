using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PhoneHomeController : MonoBehaviour
{
    [SerializeField] private PhoneAvailabilityProfile initialProfile;
    [SerializeField, Range(0.05f, 0.9f)] private float unavailableAlpha = .3f;
    [SerializeField] private PhoneAppTile[] apps;
    [Header("Status de demonstração — conectar ao HUD posteriormente")]
    [SerializeField] private Text[] statusValues;
    [SerializeField] private UnityEvent<string> onAppSelected = new UnityEvent<string>();
    public event Action<string> AppSelected;
    [SerializeField, HideInInspector] private List<string> availableIds = new List<string>();
    [NonSerialized] private bool initialized;
    private bool refreshRequested;

    private void OnEnable()
    {
        if (initialized) return;
        var ids = new HashSet<string>();
        foreach (var app in apps)
        {
            if (app == null || string.IsNullOrWhiteSpace(app.appId) || !ids.Add(app.appId))
            {
                Debug.LogError("Phone Home: os aplicativos precisam de IDs únicos e não vazios.", this);
                enabled = false;
                return;
            }
        }
        foreach (var app in apps)
        {
            var id = app.appId;
            app.UpdateIcon();
            app.button.onClick.AddListener(() => TryOpenApp(id));
        }
        initialized = true;
        ApplyProfile(initialProfile);
    }

    public void ApplyProfile(PhoneAvailabilityProfile profile)
    {
        SetAvailableApps(profile == null ? null : profile.availableAppIds);
    }

    public void SetAvailableApps(IEnumerable<string> appIds)
    {
        availableIds.Clear();
        if (appIds != null)
            foreach (string id in appIds)
                if (!string.IsNullOrWhiteSpace(id)) availableIds.Add(id);
        RefreshAvailability();
    }

    public void SetAppAvailable(string id, bool available)
    {
        if (available && !availableIds.Contains(id)) availableIds.Add(id);
        else if (!available) availableIds.Remove(id);
        RefreshAvailability();
    }

    private void RefreshAvailability()
    {
        if (apps == null) return;
        foreach (var app in apps)
            if (app != null) app.SetAvailable(availableIds.Contains(app.appId), unavailableAlpha);
    }

    public bool TryOpenApp(string id)
    {
        if (!initialized || !availableIds.Contains(id)) return false;
        foreach (var app in apps)
        {
            if (app.appId != id || !app.IsAvailable) continue;
            onAppSelected.Invoke(id);
            AppSelected?.Invoke(id);
            return true;
        }
        return false;
    }

    public void SetStatusPercentages(float first, float second, float third)
    {
        float[] values = { first, second, third };
        for (int i = 0; i < statusValues.Length && i < values.Length; i++)
            if (statusValues[i] != null) statusValues[i].text = Mathf.RoundToInt(Mathf.Clamp(values[i], 0, 100)) + "%";
    }

    private void Update()
    {
        if (!initialized || !refreshRequested) return;
        refreshRequested = false;
        RefreshAvailability();
    }

    private void OnValidate()
    {
        refreshRequested = true;
    }
}
