using System;
using Gameplay.Pool;
using Gameplay.Services.Spawner;
using UnityEngine;
using Zenject;

namespace Gameplay
{
    public class GameEntryPoint : MonoBehaviour
    {
        private IAnimalPoolController _animalPoolController;
        private IAnimalSpawner _animalSpawner;
        
        [Inject]
        public void Construct(IAnimalPoolController animalPoolController, IAnimalSpawner animalSpawner)
        {
            _animalPoolController = animalPoolController;
            _animalSpawner = animalSpawner;
        }
        
        private async void Start()
        {
            try
            {
                await _animalPoolController.InitializeAsync();
                _animalSpawner.StartSpawning();
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message);
            }
        }
        
        private void OnDestroy()
        {
            _animalSpawner?.StopSpawning();
        }
    }
}
