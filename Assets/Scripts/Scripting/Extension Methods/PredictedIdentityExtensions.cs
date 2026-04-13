using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

public static class PredictedIdentityExtensions
{
    public static bool OwnerIsLocalPlayer(this PredictedIdentity predictedIdentity) => NetworkManager.main != null &&
        predictedIdentity.owner.HasValue &&
        NetworkManager.main.localPlayer == predictedIdentity.owner;
}
