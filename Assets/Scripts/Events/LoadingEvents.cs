using System;
using UnityEngine;

public class LoadingEvents : MonoBehaviour
{
    public event Action<float> ProgressChanged = delegate { };
    public event Action LoadingComplete = delegate { };

    public void OnProgressChanged(float progress) => ProgressChanged?.Invoke(progress);
    public void OnLoadingComplete() => LoadingComplete?.Invoke();
}
