using System;
using Gameplay.Animals.Interfaces;

namespace Gameplay.Services.GameStats
{
    public class GameStatsService : IGameStatsService
    {
        public event Action<int> OnPreyDeathCountChanged;
        public event Action<int> OnPredatorDeathCountChanged;
        public event Action<IPredator> OnPredatorAteAnimal;

        public int PreyDeathCount { get; private set; }

        public int PredatorDeathCount { get; private set; }

        public void OnPreyDied()
        {
            PreyDeathCount++;
            OnPreyDeathCountChanged?.Invoke(PreyDeathCount);
        }
        
        public void OnPredatorDied()
        {
            PredatorDeathCount++;
            OnPredatorDeathCountChanged?.Invoke(PredatorDeathCount);
        }
        
        public void OnPredatorAte(IPredator predator)
        {
            OnPredatorAteAnimal?.Invoke(predator);
        }
        
        public void Reset()
        {
            PreyDeathCount = 0;
            PredatorDeathCount = 0;
            OnPreyDeathCountChanged?.Invoke(PreyDeathCount);
            OnPredatorDeathCountChanged?.Invoke(PredatorDeathCount);
        }
    }
}

