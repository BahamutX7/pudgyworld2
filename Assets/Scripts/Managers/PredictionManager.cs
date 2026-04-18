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
        out PredictedObjectID newInstanceID,
        PlayerID? owner = null,
        Vector3? position = null,
        Quaternion? rotation = null)
    {
        newInstanceID = default;
        if (Instance == null) return false;
        if (Instance.hierarchy == null) return false;

        if (!Instance.hierarchy.TryCreate(
            prefab,
            position ?? Vector3.zero,
            rotation ?? Quaternion.identity,
            out newInstanceID,
            owner))
            return false;

        return true;
    }

    public static bool TryCreate(
        GameObject prefab,
        out PredictedObjectID newInstanceID,
        out GameObject newInstance,
        PlayerID? owner = null,
        Vector3? position = null,
        Quaternion? rotation = null)
    {
        newInstance = null;
        if (!TryCreate(prefab, out newInstanceID, owner, position, rotation)) return false;

        return newInstanceID.TryGetGameObject(Instance, out newInstance);
    }

    public static bool TryCreate(
        GameObject prefab, 
        out GameObject newInstance, 
        PlayerID? owner = null, 
        Vector3? position = null, 
        Quaternion? rotation = null)
    {
        return TryCreate(prefab, out PredictedObjectID _, out newInstance, owner, position, rotation);
    }

    public static void Destroy(PredictedObjectID objID)
    {
        if (Instance == null) return;

        Instance.hierarchy.Delete(objID);
    }

    public static void Destroy(GameObject obj)
    {
        if (Instance == null) return;
        if (obj == null) return;

        Instance.hierarchy.Delete(obj);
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
