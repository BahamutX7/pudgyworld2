using System;
using UnityEngine;

public class PlayerEvents : MonoBehaviour
{
    public event Action SnowballHit = delegate { };

    public void OnSnowballHit() => SnowballHit?.Invoke(); 
}
