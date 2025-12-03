using System;
using Data;
using UnityEngine;

namespace Gameplay.Movement.Factories
{
    public class MovementStrategyFactory : IMovementStrategyFactory
    {
        public IMovementStrategy Create(AnimalConfig config, Rigidbody rigidbody)
        {
            IMovementStrategy strategy = config.Type switch
            {
                AnimalType.Frog => new JumpMovementStrategy(config.JumpInterval, config.JumpForce, config.JumpHeight),
                AnimalType.Snake => new LinearMovementStrategy(config.MoveSpeed),
                _ => throw new ArgumentException($"Unknown animal type: {config.Type}")
            };
            
            strategy.Initialize(rigidbody);
            return strategy;
        }
    }
}
