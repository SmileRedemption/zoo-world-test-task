using System;
using Data;
using Gameplay.Animals.Interfaces;
using Gameplay.Collision;
using Gameplay.Collision.Factories;
using Gameplay.Movement;
using Gameplay.Movement.Factories;
using Gameplay.Services;
using Gameplay.Services.WorldSize;
using UnityEngine;
using Zenject;

namespace Gameplay.Animals
{
    [RequireComponent(typeof(Rigidbody))]
    public abstract class Animal : MonoBehaviour, IAnimal
    {
        private IMovementStrategy _movementStrategy;
        private ICollisionHandler _collisionHandler;
        private IWorldSizeController _worldSizeController;

        public AnimalConfig Config { get; private set; }
        public Transform Transform { get; private set; }

        public Rigidbody Rigidbody { get; private set; }

        public event Action<IAnimal> OnDeath;

        [Inject]
        private void Construct(IWorldSizeController worldSizeController)
        {
            _worldSizeController = worldSizeController;
        }

        private void Awake()
        {
            Rigidbody = GetComponent<Rigidbody>();
            Transform = transform;
        }

        public void Initialize(AnimalConfig config, IMovementStrategy movementStrategy,
            ICollisionHandler collisionHandler)
        {
            Config = config;
            _movementStrategy = movementStrategy;
            _collisionHandler = collisionHandler;
        }

        public void SetSpawnPosition(Vector3 spawnPosition) =>
            Transform.position = spawnPosition;

        public void SetInitialDirection(Vector3 initialDirection)
        {
            UpdateRotation(initialDirection);
            _movementStrategy.SetDirection(initialDirection);
        }

        private void FixedUpdate()
        {
            _movementStrategy?.UpdateMovement(Time.fixedDeltaTime);
            CheckBounds();
        }

        private void Update()
        {
            UpdateRotation(_movementStrategy.CurrentDirection);
        }

        private void CheckBounds()
        {
            if (_worldSizeController.IsOutOfBounds(transform.position))
            {
                Vector3 newDirection = _worldSizeController.GetDirectionTowardsCenter(transform.position);
                _movementStrategy.SetDirection(newDirection);
            }
        }

        private void UpdateRotation(Vector3 direction)
        {
            if (direction != Vector3.zero) Transform.rotation = Quaternion.LookRotation(direction);
        }
        
        private void OnCollisionEnter(UnityEngine.Collision other)
        {
            if (other.gameObject.TryGetComponent(out IAnimal otherAnimal))
                _collisionHandler?.HandleCollision(this, otherAnimal);
        }

        public void Die() => 
            OnDeath?.Invoke(this);

        public void OnSpawn() => 
            gameObject.SetActive(true);

        public void OnDespawn() => 
            gameObject.SetActive(false);
    }
}