using PurrNet;
using UnityEngine;
using PurrNet.Prediction;

using InternalPredictionManager = PurrNet.Prediction.PredictionManager;

[RequireComponent(typeof(InternalPredictionManager))]
public class PredictionManager : MonoBehaviour
{
    public static InternalPredictionManager Instance { get; private set; }

    public static bool TryCreate(
        GameObject prefab, 
        out GameObject newInstance, 
        PlayerID? owner = null, 
        Vector3? position = null, 
        Quaternion? rotation = null)
    {
        newInstance = null;
        if (Instance == null) return false;
        if (Instance.hierarchy == null) return false;

        if (!Instance.hierarchy.TryCreate(
            prefab,
            position ?? Vector3.zero,
            rotation ?? Quaternion.identity,
            out PredictedObjectID predictedObjectID,
            owner))
            return false;

        return predictedObjectID.TryGetGameObject(Instance, out newInstance);
    }

    public static void Destroy(GameObject instance)
    {
        if (Instance == null) return;
        if (instance == null) return;

        Instance.hierarchy.Delete(instance);
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = GetComponent<InternalPredictionManager>();
        }
        else Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
