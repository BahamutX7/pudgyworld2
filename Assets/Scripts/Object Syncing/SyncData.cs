using System;
using System.Collections.Generic;
using UnityEngine;

public class SyncData<T>
{
    public T Value
    {
        get => _value;
        set
        {
            if (_comparer.Equals(_value, value)) return;
            _value = value;
            _module.Value = value;
            Changed?.Invoke(_value);
        }
    }

    public readonly byte moduleId;

    public event Action<T> Changed = delegate { };

    private T _value;
    private DataModule _module;
    private IEqualityComparer<T> _comparer;

    public SyncData(BaseObject owner, T initialValue = default, Action<T> handleChanged = null, IEqualityComparer<T> comparer = null)
    {
        moduleId = owner.GetModuleId();
        _comparer = comparer ?? EqualityComparer<T>.Default;

        _module = new DataModule(owner.UID, moduleId, initialValue);

        if (handleChanged != null) Changed += handleChanged;
        _value = initialValue;
        _module.Value = initialValue;

        if (!ModuleSyncManager.TryRegisterModule(_module.id, _module, HandleServerModuleChanged)) { Debug.LogError($"(InventorySlot) Failed to register a DataModule with ModuleID {_module.id}"); return; }
    }

    public void SetDirty() => _module.SetDirty();

    private void HandleServerModuleChanged(BaseObjectModule module)
    {
        if (module is not DataModule dataModule) { Debug.LogError($"(SyncData) Failed to convert the module to a DataModule: {module}"); return; }
        if (!dataModule.TryGetValue(out T value)) { Debug.LogError($"(SyncData) Failed to get the value of DataModule as {typeof(T)}: {dataModule.Value}"); return; }
        Value = value;
    }
}
