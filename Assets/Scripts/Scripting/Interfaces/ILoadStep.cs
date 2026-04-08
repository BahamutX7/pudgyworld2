using BlueMuffinGames.Utility;
using System.Threading.Tasks;
using UnityEngine;

public interface ILoadStep
{
    public string LoadingHint { get; }
    public void Initialize(bool isServer, ProgressTracker progressTracker);
    public Task RunAsync(bool isServer, ProgressTracker progressTracker);
}
