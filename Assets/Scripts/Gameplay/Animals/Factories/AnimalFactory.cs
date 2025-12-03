using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Data;
using Gameplay.Animals.Interfaces;
using Gameplay.Collision;
using Gameplay.Collision.Factories;
using Gameplay.Movement;
using Gameplay.Movement.Factories;
using Infrastructure.Services.Assets;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace Gameplay.Animals.Factories
{
    public class AnimalFactory : IAnimalFactory
    {
        private readonly IAssetProvider _assetProvider;
        private readonly IMovementStrategyFactory _movementStrategyFactory;
        private readonly ICollisionHandlerFactory _collisionHandlerFactory;
        private readonly DiContainer _container;
        private readonly GameSettings _gameSettings;
        private readonly Dictionary<AnimalType, Animal> _prefabCache = new();
        
        private Transform _factoryRoot;
        
        public AnimalFactory(
            DiContainer container,
            IAssetProvider assetProvider,
            GameSettings gameSettings, IMovementStrategyFactory movementStrategyFactory, ICollisionHandlerFactory collisionHandlerFactory)
        {
            _container = container;
            _assetProvider = assetProvider;
            _gameSettings = gameSettings;
            _movementStrategyFactory = movementStrategyFactory;
            _collisionHandlerFactory = collisionHandlerFactory;
        }
        
        public async UniTask InitializeAsync()
        {
            await _assetProvider.InitializeAsync();
            CreateFactoryRoot();
            
            var loadTasks = new List<UniTask>();
            foreach (var config in _gameSettings.AnimalConfigs)
            {
                loadTasks.Add(LoadAndCachePrefabAsync(config.Type));
            }
            
            await UniTask.WhenAll(loadTasks);
        }

        private void CreateFactoryRoot()
        {
            var factoryRoot = new GameObject("[Animal Factory]");
            _factoryRoot = factoryRoot.transform;
            Object.DontDestroyOnLoad(factoryRoot);
        }
        
        private async UniTask LoadAndCachePrefabAsync(AnimalType type)
        {
            var path = AssetPath.ForAnimal(type);
            var prefab = await _assetProvider.LoadAsync<Animal>(path);
            
            if (prefab == null)
            {
                Debug.LogError($"Failed to load animal prefab at: {path}");
                return;
            }
            
            _prefabCache[type] = prefab;
        }
        
        public IAnimal Create(AnimalConfig config)
        {
            var type = config.Type;
            
            if (!_prefabCache.TryGetValue(type, out var prefab))
            {
                Debug.LogError($"Prefab for {type} not loaded. Call InitializeAsync first.");
                return null;
            }
            
            return CreateAnimal(config, prefab);
        }

        private IAnimal CreateAnimal(AnimalConfig config, Animal prefab)
        {
            var instance = _container.InstantiatePrefab(prefab, _factoryRoot);
            var animal = instance.GetComponent<IAnimal>();
            var movement = _movementStrategyFactory.Create(config, animal.Rigidbody);
            var collisionHandler = _collisionHandlerFactory.Create(animal);
            
            animal.Initialize(config, movement, collisionHandler);
            return animal;
        }
    }
}
