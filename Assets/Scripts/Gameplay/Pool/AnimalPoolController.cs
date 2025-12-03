using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Data;
using Gameplay.Animals;
using Gameplay.Animals.Factories;
using Gameplay.Animals.Interfaces;
using Infrastructure.ObjectPooling;
using UnityEngine;

namespace Gameplay.Pool
{
    public class AnimalPoolController : IAnimalPoolController
    {
        private readonly IAnimalFactory _animalFactory;
        private readonly GameSettings _gameSettings;
        private readonly Dictionary<AnimalType, IPool<IAnimal>> _pools = new();
        
        public AnimalPoolController(IAnimalFactory animalFactory, GameSettings gameSettings)
        {
            _animalFactory = animalFactory;
            _gameSettings = gameSettings;
        }
        
        public async UniTask InitializeAsync()
        {
            await _animalFactory.InitializeAsync();
            
            foreach (var config in _gameSettings.AnimalConfigs) 
                CreatePoolForType(config);
        }
        
        private void CreatePoolForType(AnimalConfig config)
        {
            IPool<IAnimal> pool = new Pool<IAnimal>(() => _animalFactory.Create(config));
            pool.Warmup(_gameSettings.InitialPoolSize);
            
            _pools[config.Type] = pool;
        }
        
        public IAnimal Get(AnimalType type) => 
            _pools[type].Get();

        public void Return(IAnimal animal) => 
            _pools[animal.Config.Type].Return(animal);
    }
}
