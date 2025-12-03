using Gameplay.Animals.Interfaces;

namespace Gameplay.Collision.Factories
{
    public interface ICollisionHandlerFactory
    {
        ICollisionHandler Create(IAnimal animal);
    }
}

