using Data;
using Gameplay;
using Gameplay.Animals;
using Gameplay.Animals.Factories;
using Gameplay.Collision;
using Gameplay.Collision.Factories;
using Gameplay.Movement;
using Gameplay.Movement.Factories;
using Gameplay.Pool;
using Gameplay.Services;
using Gameplay.Services.GameStats;
using Gameplay.Services.Spawner;
using Gameplay.Services.WorldSize;
using Infrastructure.Services.Assets;
using UnityEngine;
using Zenject;

namespace Infrastructure.Installers
{
    public class GameSceneInstaller : MonoInstaller
    {
        [SerializeField] private GameSettings _gameSettings;
        [SerializeField] private GameEntryPoint _gameEntryPointPrefab;

        public override void InstallBindings()
        {
            BindGameSettings();
            BindWorldSizeController();
            BindFactories();
            BindGameStatsService();
            BindAnimalPoolController();
            BindAnimalSpawner();
            BindGameController();
        }

        private void BindGameSettings()
        {
            Container
                .Bind<GameSettings>()
                .FromInstance(_gameSettings)
                .AsSingle();
        }

        private void BindWorldSizeController()
        {
            Container
                .BindInterfacesAndSelfTo<WorldSizeController>()
                .AsSingle()
                .WithArguments(Camera.main);
        }

        private void BindFactories()
        {
            Container
                .BindInterfacesAndSelfTo<MovementStrategyFactory>()
                .AsSingle();

            Container
                .BindInterfacesAndSelfTo<CollisionHandlerFactory>()
                .AsSingle();

            Container
                .BindInterfacesAndSelfTo<AnimalFactory>()
                .AsSingle();
        }

        private void BindGameStatsService()
        {
            Container
                .BindInterfacesAndSelfTo<GameStatsService>()
                .AsSingle();
        }

        private void BindAnimalPoolController()
        {
            Container
                .BindInterfacesAndSelfTo<AnimalPoolController>()
                .AsSingle();
        }

        private void BindAnimalSpawner()
        {
            Container
                .BindInterfacesAndSelfTo<AnimalSpawner>()
                .AsSingle();
        }

        private void BindGameController()
        {
            Container
                .Bind<GameEntryPoint>()
                .FromInstance(_gameEntryPointPrefab)
                .AsSingle();
        }
    }
}