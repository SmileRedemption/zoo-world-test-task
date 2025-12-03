using Cysharp.Threading.Tasks;
using Data;
using Gameplay.Animals.Interfaces;

namespace Gameplay.Pool
{
    public interface IAnimalPoolController
    {
        UniTask InitializeAsync();
        IAnimal Get(AnimalType type);
        void Return(IAnimal animal);
    }
}
