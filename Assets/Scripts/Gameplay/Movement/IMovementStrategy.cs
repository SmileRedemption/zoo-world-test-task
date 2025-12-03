using UnityEngine;

namespace Gameplay.Movement
{
    public interface IMovementStrategy
    {
        Vector3 CurrentDirection { get; }
        
        void Initialize(Rigidbody rigidbody);
        void UpdateMovement(float deltaTime);
        void SetDirection(Vector3 direction);
    }
}
