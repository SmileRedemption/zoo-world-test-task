using UnityEngine;

namespace Gameplay.Movement
{
    public class LinearMovementStrategy : IMovementStrategy
    {
        private Rigidbody _rigidbody;
        private readonly float _speed;
        
        public Vector3 CurrentDirection { get; private set; }

        public LinearMovementStrategy(float speed)
        {
            _speed = speed;
        }
        
        public void Initialize(Rigidbody rigidbody)
        {
            _rigidbody = rigidbody;
        }
        
        public void UpdateMovement(float deltaTime) => 
            _rigidbody.velocity = CurrentDirection * _speed;

        public void SetDirection(Vector3 direction) => 
            CurrentDirection = direction.normalized;
    }
}
