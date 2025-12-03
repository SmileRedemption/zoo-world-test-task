using UnityEngine;

namespace Gameplay.Movement
{
    public class JumpMovementStrategy : IMovementStrategy
    {
        private readonly float _jumpInterval;
        private readonly float _jumpForce;
        private readonly float _jumpHeight;
        
        private Rigidbody _rigidbody;
        private float _elapsedTimeSinceLastJump;
        
        public Vector3 CurrentDirection { get; private set; }

        public JumpMovementStrategy(float jumpInterval, float jumpForce, float jumpHeight)
        {
            _jumpInterval = jumpInterval;
            _jumpForce = jumpForce;
            _jumpHeight = jumpHeight;
        }

        public void Initialize(Rigidbody rigidbody)
        {
            _rigidbody = rigidbody;
            _elapsedTimeSinceLastJump = 0f;
        }
        
        public void UpdateMovement(float deltaTime)
        {
            _elapsedTimeSinceLastJump += deltaTime;
            
            if (_elapsedTimeSinceLastJump >= _jumpInterval)
            {
                Jump();
                _elapsedTimeSinceLastJump = 0f;
            }
        }
        
        private void Jump()
        {
            _rigidbody.velocity = new Vector3(0f, _rigidbody.velocity.y, 0f);
            
            Vector3 horizontalForce = CurrentDirection * _jumpForce;
            Vector3 verticalForce = Vector3.up * _jumpHeight;
            
            _rigidbody.AddForce(horizontalForce + verticalForce, ForceMode.Impulse);
        }

        public void SetDirection(Vector3 direction) => 
            CurrentDirection = new Vector3(direction.x, 0f, direction.z).normalized;
    }
}
