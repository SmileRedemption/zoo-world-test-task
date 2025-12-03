using System;
using Gameplay.Animals.Interfaces;

namespace Gameplay.Services.GameStats
{
    public interface IGameStatsService
    {
        event Action<int> OnPreyDeathCountChanged;
        event Action<int> OnPredatorDeathCountChanged;
        event Action<IPredator> OnPredatorAteAnimal;
        
        void OnPreyDied();
        void OnPredatorDied();
        void OnPredatorAte(IPredator predator);
    }
}

