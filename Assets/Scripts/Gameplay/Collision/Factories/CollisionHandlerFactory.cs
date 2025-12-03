using System;
using Gameplay.Animals.Interfaces;

namespace Gameplay.Collision.Factories
{
    public class CollisionHandlerFactory : ICollisionHandlerFactory
    {
        public ICollisionHandler Create(IAnimal animal)
        {
            return animal switch
            {
                IPredator => new PredatorCollisionHandler(),
                IPrey => new PreyCollisionHandler(),
                _ => throw new ArgumentException($"Unknown animal type: {animal.GetType().Name}")
            };
        }
    }
}

