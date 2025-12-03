using UnityEngine;

namespace Data
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Zoo World/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        [field: Header("Spawn Settings")]
        [field: SerializeField] public float MinSpawnInterval { get; private set; } = 1f;
        [field: SerializeField] public float MaxSpawnInterval { get; private set; } = 2f;
        [field: SerializeField] public int InitialPoolSize { get; private set; } = 10;
        
        [field: Header("Animal Configs")]
        [field: SerializeField] public AnimalConfig[] AnimalConfigs { get; private set; }
        
        [field: Header("Tasty Label Settings")]
        [field: SerializeField] public float TastyLabelShownDuration { get; private set; } = 1f;
    }
}
