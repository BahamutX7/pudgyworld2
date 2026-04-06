using System;
using UnityEngine;

public class SettingsEvents : MonoBehaviour
{
    public event Action<string, object> SettingChanged = delegate { };
    public event Action SettingsApplied = delegate { };

    public void OnSettingsChanged(string id, object value) => SettingChanged?.Invoke(id, value);
    public void OnSettingsApplied() => SettingsApplied?.Invoke();
}
