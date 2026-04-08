using System.ComponentModel;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Scriptable Objects/Object Data/Character Data")]
public class CharacterData : ObjectData
{
    [Category("Movement Settings")]
    [Header("Profiles")]
    [SerializeField] private MovementProfile _groundedMovementProfile;
    [SerializeField] private MovementProfile _airMovementProfile;
    [SerializeField] private MovementProfile _slideMovementProfile;

    [Header("Physics")]
    [SerializeField] private float _mass = 3f;
    [SerializeField, Range(0.01f, 1f)] private float _elasticity = 1f;
    [SerializeField] private float _gravity = -9.81f;

    [SerializeField] private float _jumpInitialVelocity = 3f;
    [SerializeField] private float _knockbackRecoveryDuration = 1f;

    public MovementProfile GroundedMovementProfile => _groundedMovementProfile;
    public MovementProfile AirMovementProfile => _airMovementProfile;
    public MovementProfile SlideMovementProfile => _slideMovementProfile;
    public float Mass => _mass;
    public float Elasticity => _elasticity;
    public float Gravity => _gravity;
    public float JumpInitialVelocity => _jumpInitialVelocity;
    public float KnockbackRecoveryDuration => _knockbackRecoveryDuration;
}
