using Gameplay.Animals.Interfaces;
using UnityEngine;

namespace Gameplay.Collision
{
    public class PredatorCollisionHandler : ICollisionHandler
    {
        public void HandleCollision(IAnimal self, IAnimal other)
        {
            if (self is not IPredator predator) 
                return;

            if (other is IPredator otherPredator)
                HandlePredatorVsPredator(predator, otherPredator);
            else
                predator.Eat(other);
        }
        
        private void HandlePredatorVsPredator(IPredator self, IPredator other)
        {
            var selfMono = self as MonoBehaviour;
            var otherMono = other as MonoBehaviour;
            
            if (selfMono == null || otherMono == null) return;
            
            if (selfMono.GetInstanceID() < otherMono.GetInstanceID())
            {
                self.Eat(other);
            }
        }
    }
}

