using Gameplay.Animals.Interfaces;

namespace Gameplay.Collision
{
    public interface ICollisionHandler
    {
        void HandleCollision(IAnimal self, IAnimal other);
    }
}

