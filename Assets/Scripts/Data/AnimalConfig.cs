using UnityEngine;

namespace Data
{
    [CreateAssetMenu(fileName = "AnimalConfig", menuName = "Zoo World/Animal Config")]
    public class AnimalConfig : ScriptableObject
    {
        [field: Header("Animal Type")]
        [field: SerializeField] public AnimalType Type { get; private set; }
        
        [field: Header("Movement Settings")]
        [field: SerializeField] public float MoveSpeed { get; private set; } = 1f;
        [field: SerializeField] public float JumpInterval { get; private set; } = 2f;
        [field: SerializeField] public float JumpForce { get; private set; } = 5f;
        [field: SerializeField] public float JumpHeight { get; private set; } = 2f;
        
        [field: Header("Physics")]
        [field: SerializeField] public float BounceForce { get; private set; } = 3f;
    }
}
