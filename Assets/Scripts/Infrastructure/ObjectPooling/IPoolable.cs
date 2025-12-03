
using UnityEngine;

namespace Infrastructure.ObjectPooling
{
    public interface IPoolable
    {
        void OnSpawn();
        void OnDespawn();
        void SetSpawnPosition(Vector3 spawnPosition);
    }
}

