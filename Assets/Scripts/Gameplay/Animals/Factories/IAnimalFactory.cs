using Cysharp.Threading.Tasks;
using Data;
using Gameplay.Animals.Interfaces;

namespace Gameplay.Animals.Factories
{
    public interface IAnimalFactory
    {
        UniTask InitializeAsync();
        IAnimal Create(AnimalConfig config);
    }
}
