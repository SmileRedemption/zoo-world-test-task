using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Data;
using Gameplay.Animals.Interfaces;
using Gameplay.Pool;
using Gameplay.Services.GameStats;
using Gameplay.Services.WorldSize;
using UnityEngine;
using Utilities;
using Random = UnityEngine.Random;

namespace Gameplay.Services.Spawner
{
    public class AnimalSpawner : IAnimalSpawner
    {
        private readonly IAnimalPoolController _animalPoolController;
        private readonly IWorldSizeController _worldSizeController;
        private readonly IGameStatsService _gameStatsService;
        private readonly GameSettings _gameSettings;
        
        private CancellationTokenSource _spawnCancellationTokenSource;
        
        public AnimalSpawner(
            IAnimalPoolController animalPoolController,
            IWorldSizeController worldSizeController,
            IGameStatsService gameStatsService,
            GameSettings gameSettings)
        {
            _animalPoolController = animalPoolController;
            _worldSizeController = worldSizeController;
            _gameStatsService = gameStatsService;
            _gameSettings = gameSettings;
        }
        
        public void StartSpawning()
        {
            if (_spawnCancellationTokenSource != null)
                return;
            
            _spawnCancellationTokenSource = new CancellationTokenSource();
            SpawnRoutine(_spawnCancellationTokenSource.Token).Forget();
        }
        
        public void StopSpawning()
        {
            _spawnCancellationTokenSource?.Cancel();
            _spawnCancellationTokenSource?.Dispose();
            _spawnCancellationTokenSource = null;
        }
        
        private async UniTaskVoid SpawnRoutine(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var waitTime = Random.Range(_gameSettings.MinSpawnInterval, _gameSettings.MaxSpawnInterval);
                await UniTask.WaitForSeconds(waitTime, cancellationToken: cancellationToken);
                if (cancellationToken.IsCancellationRequested) break;
                SpawnRandomAnimal();
            }
        }
        
        private void SpawnRandomAnimal()
        {
            var configs = _gameSettings.AnimalConfigs;
            var randomIndex = Random.Range(0, configs.Length);
            var config = configs[randomIndex];
            
            SpawnAnimal(config);
        }
        
        private void SpawnAnimal(AnimalConfig config)
        {
            var spawnPosition = _worldSizeController.GetRandomSpawnPosition();
            var direction = _worldSizeController.GetDirectionTowardsCenter(spawnPosition);
            var angleOffset = Random.Range(-30f, 30f) * Mathf.Deg2Rad;
            direction = direction.RotateY(angleOffset);
            
            SetupAnimal(config, spawnPosition, direction);
        }

        private void SetupAnimal(AnimalConfig config, Vector3 spawnPosition, Vector3 direction)
        {
            var animal = _animalPoolController.Get(config.Type);
            animal.SetSpawnPosition(spawnPosition);
            animal.SetInitialDirection(direction);
            SubscribeAnimalToEvents(animal);
        }

        private void SubscribeAnimalToEvents(IAnimal animal)
        {
            animal.OnDeath += OnAnimalDeath;
            
            if (animal is IPredator predator) 
                predator.OnEat += OnPredatorEat;
        }

        private void UnsubscribeAnimalFromEvents(IAnimal animal)
        {
            animal.OnDeath -= OnAnimalDeath;
            
            if (animal is IPredator predator) 
                predator.OnEat -= OnPredatorEat;
        }
        
        private void OnAnimalDeath(IAnimal animal)
        {
            UnsubscribeAnimalFromEvents(animal);
            
            switch (animal)
            {
                case IPredator:
                    _gameStatsService.OnPredatorDied();
                    break;
                case IPrey:
                    _gameStatsService.OnPreyDied();
                    break;
            }
            
            _animalPoolController.Return(animal);
        }
        
        private void OnPredatorEat(IPredator predator) => 
            _gameStatsService.OnPredatorAte(predator);
    }
}
