using PurrNet.Prediction;
using UnityEngine;

[RequireComponent(typeof(PredictionManager))]
public class PredictionManagerReferencer : MonoBehaviour
{
    public static PredictionManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = GetComponent<PredictionManager>();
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
