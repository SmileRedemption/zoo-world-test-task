using System;

namespace Gameplay.Animals.Interfaces
{
    public interface IPredator : IAnimal
    {
        event Action<IPredator> OnEat;
        
        void Eat(IAnimal animal);
    }
}
