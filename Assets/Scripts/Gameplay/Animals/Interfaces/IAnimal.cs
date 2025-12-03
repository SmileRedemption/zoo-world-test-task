using System;
using Data;
using Gameplay.Collision;
using Gameplay.Movement;
using Gameplay.Pool;
using Infrastructure.ObjectPooling;
using UnityEngine;

namespace Gameplay.Animals.Interfaces
{
    public interface IAnimal : IPoolable
    {
        AnimalConfig Config { get; }
        Transform Transform { get; }
        Rigidbody Rigidbody { get; }
        event Action<IAnimal> OnDeath;

        void Initialize(AnimalConfig config, IMovementStrategy movementStrategy, ICollisionHandler collisionHandler);
        void SetInitialDirection(Vector3 initialDirection);
        void Die();
    }
}
