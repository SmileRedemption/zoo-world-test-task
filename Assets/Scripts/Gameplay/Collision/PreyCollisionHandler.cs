using Gameplay.Animals.Interfaces;
using UnityEngine;

namespace Gameplay.Collision
{
    public class PreyCollisionHandler : ICollisionHandler
    {
        public void HandleCollision(IAnimal self, IAnimal other)
        {
            if (self is not IPrey) return;

            if (other is IPrey) 
                ApplyBounceForce(self, other);
        }
        
        private void ApplyBounceForce(IAnimal self, IAnimal other)
        {
            var direction = (self.Transform.position - other.Transform.position).normalized;
            direction.y = 0;
            
            self.Rigidbody.AddForce(direction * self.Config.BounceForce, ForceMode.Impulse);
        }
    }
}
