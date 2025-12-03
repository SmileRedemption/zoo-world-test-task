using Data;
using UnityEngine;

namespace Gameplay.Movement.Factories
{
    public interface IMovementStrategyFactory
    {
        IMovementStrategy Create(AnimalConfig config, Rigidbody rigidbody);
    }
}
