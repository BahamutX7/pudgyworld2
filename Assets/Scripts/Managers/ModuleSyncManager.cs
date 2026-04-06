using PurrNet;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ModuleSyncManager : NetworkBehaviour
{
    public static ModuleSyncManager Instance { get; private set; }
    public IReadOnlyDictionary<ModuleID, BaseObjectModule> Modules => isServer ? _syncedModules.ToDictionary() : _localModules;
    public event Action OnServerModuleChanged = delegate { };

    private Dictionary<ModuleID, BaseObjectModule> _localModules = new();
    private SyncDictionary<ModuleID, BaseObjectModule> _syncedModules = new();

    private Dictionary<ModuleID, List<Action<BaseObjectModule>>> _registeredListeners = new();

    public static bool TryRegisterModule(ModuleID moduleId, BaseObjectModule initialModule, Action<BaseObjectModule> onServerModuleChanged = null)
    {
        if (Instance == null) return false;

        if (Instance.isServer) Instance._syncedModules[moduleId] = initialModule;
        else
        {
            if (Instance._syncedModules.TryGetValue(moduleId, out BaseObjectModule serverModule)) Instance._localModules[moduleId] = serverModule;
            else Instance._localModules[moduleId] = initialModule;
        }

        if (onServerModuleChanged != null && !TryRegisterListener(moduleId, onServerModuleChanged)) { Debug.LogError($"(ModuleSyncManager) Failed to register the listener for module ${moduleId}"); }

        var registeredModule = Instance.Modules[moduleId];
        registeredModule.Changed += HandleModuleDirty;
        if (!registeredModule.Equals(initialModule)) 
        {
            // ensure server values are reflected locally on start
            Instance.OnServerModuleChanged?.Invoke();
            InvokeListeners(moduleId, registeredModule);
        }
        
        return true;
    }

    public static void UnregisterModuleAndListeners(ModuleID moduleId)
    {
        if (Instance == null) return;

        if (Instance.isServer) Instance._syncedModules.Remove(moduleId);
        else Instance._localModules.Remove(moduleId);

        Instance._registeredListeners.Remove(moduleId);
    }

    public static bool TryGetModule<T>(ModuleID moduleId, out T module) where T : BaseObjectModule
    {
        module = null;
        if (!Instance.Modules.TryGetValue(moduleId, out var uncastedModule)) return false;
        if (uncastedModule is not T castedModule) return false;

        module = castedModule;
        return module != null;
    }

    public static void PullFromServer(ModuleID moduleId)
    {
        if (Instance == null) return;
        if (Instance.isServer) return;

        if (!Instance._syncedModules.TryGetValue(moduleId, out var serverModule)) return;

        Instance._localModules[moduleId] = serverModule;
        InvokeListeners(moduleId, serverModule);
    }

    protected override void OnEarlySpawn(bool asServer)
    {
        base.OnEarlySpawn();
        
        _syncedModules.onChanged += HandleServerModuleChanged;
    }

    private static bool TryRegisterListener(ModuleID moduleId, Action<BaseObjectModule> onChanged)
    {
        if (Instance == null) return false;
        if (onChanged == null) return false;

        // don't listen to changes as the server
        if (Instance.isServer) return true;

        if (Instance._registeredListeners.TryGetValue(moduleId, out var list))
        {
            list.Add(onChanged);
        }
        else Instance._registeredListeners[moduleId] = new() { onChanged };
        return true;
    }

    private void HandleServerModuleChanged(SyncDictionaryChange<ModuleID, BaseObjectModule> change)
    {
        Instance.OnServerModuleChanged?.Invoke();
        
        // if client, pull from server
        if (!isServer)
        {
            if (_localModules.TryGetValue(change.key, out var localModule) && localModule.Equals(change.value)) return;

            if (_localModules.TryGetValue(change.key, out BaseObjectModule old)) old.Changed -= HandleModuleDirty;
            _localModules[change.key] = change.value;
            if (change.value != null) change.value.Changed += HandleModuleDirty;
        }
        
        InvokeListeners(change.key, change.value);
    }

    private static void HandleModuleDirty(ModuleID moduleId, BaseObjectModule module)
    {
        if (Instance == null) return;
        
        if (Instance.isServer) Instance._syncedModules.SetDirty(moduleId);
    }

    private static void InvokeListeners(ModuleID moduleId, BaseObjectModule module)
    {
        if (Instance == null) return;

        if (Instance._registeredListeners.TryGetValue(moduleId, out var list))
        {
            foreach (var listener in list) listener?.Invoke(module);
        }
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (Instance == this) Instance = null;
    }
}
