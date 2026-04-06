using System;
using UnityEngine;

public class SettingObserver<T> : IDisposable
{
    public T Value
    {
        get => _value;
        set
        {
            if (_value.Equals(value)) return;

            _value = value;
            onValueChanged?.Invoke(value);
        }
    }

    public event Action<T> onValueChanged;

    private T _value;
    private string _id;
    private bool _onlyApplied;

    public SettingObserver(string id, Action<T> valueChanged = null, bool onlyApplied = true)
    {
        onValueChanged = delegate { };
        _id = id;
        _onlyApplied = onlyApplied;

        if (valueChanged != null) onValueChanged += valueChanged;

        FetchSetting();

        if (EventManager.Instance != null)
        {
            if (_onlyApplied) EventManager.SettingsEvents.SettingsApplied += FetchSetting;
            else EventManager.SettingsEvents.SettingChanged += HandleSettingChanged;
        }
    }

    public void Dispose()
    {
        if (EventManager.Instance != null)
        {
            if (_onlyApplied) EventManager.SettingsEvents.SettingsApplied -= FetchSetting;
            else EventManager.SettingsEvents.SettingChanged -= HandleSettingChanged;
        }
    }

    private void FetchSetting()
    {
        if (SettingsManager.TryGetSetting(_id, out T initialValue, _onlyApplied))
        {
            Value = initialValue;
        }
    }

    private void HandleSettingChanged(string id, object value)
    {
        if (!_id.Equals(id)) return;
        if (value is not T casted) return;

        Value = casted;
    }

    
}
