using BlueMuffinGames.Tools.SettingsSystem;
using UnityEngine;

public class SettingsManager : BaseSettingsManager
{
    public static bool TryGetSetting<T>(string id, out T value, bool onlyApplied = true)
    {
        value = default;
        if (Instance == null) return false;

        return Instance.TryGetValue(id, out value, onlyApplied);
    }

    public override void RecordChange(string id, object value)
    {
        base.RecordChange(id, value);

        if (EventManager.Instance != null) EventManager.SettingsEvents.OnSettingsChanged(id, value);
    }

    public override void PushAllChanges()
    {
        base.PushAllChanges();

        if (EventManager.Instance != null) EventManager.SettingsEvents.OnSettingsApplied();
    }

    protected override void SaveSetting<T>(string id, T value)
    {
        base.SaveSetting(id, value);

#warning TO-DO: Settings File Save
    }

    protected override bool TryGetSavedSetting(string id, SettingDefinition.Type type, out object value)
    {
        return base.TryGetSavedSetting(id, type, out value);

#warning TO-DO: Settings File Read
    }
}
