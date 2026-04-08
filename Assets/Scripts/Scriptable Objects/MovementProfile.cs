using UnityEngine;

[CreateAssetMenu(fileName = "MovementProfile", menuName = "Scriptable Objects/MovementProfile")]
public class MovementProfile : ScriptableObject
{
    [SerializeField] private float _movementSpeed = 5f;
    [SerializeField] private float _acceleration = 2.5f;
    [SerializeField] private float _deceleration = 4f;

    public float MovementSpeed => _movementSpeed;
    public float Acceleration => _acceleration;
    public float Deceleration => _deceleration;
}
