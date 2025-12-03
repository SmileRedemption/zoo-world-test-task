using UnityEngine;

namespace Gameplay.Services.WorldSize
{
    public interface IWorldSizeController
    {
        bool IsOutOfBounds(Vector3 position);
        Vector3 GetRandomSpawnPosition();
        Vector3 GetDirectionTowardsCenter(Vector3 position);
    }
}

