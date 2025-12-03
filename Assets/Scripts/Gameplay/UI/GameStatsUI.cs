using Gameplay.Services;
using Gameplay.Services.GameStats;
using TMPro;
using UnityEngine;
using Zenject;

namespace Gameplay.UI
{
    public class GameStatsUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _preyDeathCountText;
        [SerializeField] private TextMeshProUGUI _predatorDeathCountText;

        private IGameStatsService _gameStatsService;
        
        private int InitialCounterValue => 0;

        [Inject]
        public void Construct(IGameStatsService gameStatsService)
        {
            _gameStatsService = gameStatsService;
        }

        private void Start()
        {
            _gameStatsService.OnPreyDeathCountChanged += UpdatePreyDeathCount;
            _gameStatsService.OnPredatorDeathCountChanged += UpdatePredatorDeathCount;

            UpdatePreyDeathCount(InitialCounterValue);
            UpdatePredatorDeathCount(InitialCounterValue);
        }
        
        private void OnDestroy()
        {
            _gameStatsService.OnPreyDeathCountChanged -= UpdatePreyDeathCount;
            _gameStatsService.OnPredatorDeathCountChanged -= UpdatePredatorDeathCount;
        }

        private void UpdatePreyDeathCount(int count) => 
            _preyDeathCountText.text = $"Dead Prey: {count}";

        private void UpdatePredatorDeathCount(int count) => 
            _predatorDeathCountText.text = $"Dead Predators: {count}";
    }
}