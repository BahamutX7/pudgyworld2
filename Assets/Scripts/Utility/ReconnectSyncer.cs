using BlueMuffinGames.Utility;
using PurrNet;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ReconnectSyncer : NetworkBehaviour, ILoadStep
{
    [SerializeField] private string _loadingHint = "Syncing With Server...";

    private SyncVar<bool> _initializationFinishedOnServer = new(false);

    #region ILoadStep
    public string LoadingHint => _loadingHint;

    public void Initialize(bool isServer, ProgressTracker progressTracker)
    {
        if (EventManager.Instance == null) return;

        if (isServer) EventManager.LoadingEvents.LoadingComplete += HandleLoadingComplete;
    }

    public async Task RunAsync(bool isServer, ProgressTracker progressTracker)
    {
        if (isServer || !_initializationFinishedOnServer)
        {
            progressTracker.Progress = 1f;
            return;
        }

        ProgressTracker objectSpawningTracker = new();

        progressTracker.TrackSubprocesses(
            objectSpawningTracker
        );

        await ObjectManager.SetAllRegisteredObjectsAsync(await GetServerObjectRegistry(), objectSpawningTracker);
    }
    #endregion

    protected override void OnDestroy()
    {
        if (EventManager.Instance == null) return;

        if (isServer) EventManager.LoadingEvents.LoadingComplete -= HandleLoadingComplete;
    }

    [ServerRpc(requireOwnership: false)]
    private Task<List<ObjectID>> GetServerObjectRegistry()
    {
        if (ObjectManager.Instance == null) return null;

        return Task.FromResult(ObjectManager.GetAllRegisteredObjects());
    }

    private void HandleLoadingComplete()
    {
        _initializationFinishedOnServer.value = true;
    }
}
