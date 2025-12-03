using System;
using Gameplay.Animals.Interfaces;

namespace Gameplay.Animals
{
    public class Snake : Animal, IPredator
    {
        public event Action<IPredator> OnEat;
        
        public void Eat(IAnimal animal)
        {
            animal.Die();
            OnEat?.Invoke(this);
        }
    }
}
