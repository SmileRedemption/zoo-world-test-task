using System.Threading;
using Cysharp.Threading.Tasks;
using Data;
using Gameplay.Animals.Interfaces;
using Gameplay.Services.GameStats;
using Infrastructure.ObjectPooling;
using UnityEngine;
using Zenject;

namespace Gameplay.UI
{
    public class TastyLabelManager : MonoBehaviour
    {
        [SerializeField] private TastyLabel _tastyLabelPrefab;
        [SerializeField] private Transform _labelContainer;
        [SerializeField] private int _poolSize = 5;

        private IPool<TastyLabel> _labelPool;
        private IGameStatsService _gameStatsService;
        private GameSettings _gameSettings;
        private Camera _mainCamera;
        private CancellationTokenSource _managerCancellationTokenSource;

        [Inject]
        public void Construct(IGameStatsService gameStatsService, GameSettings gameSettings)
        {
            _gameStatsService = gameStatsService;
            _gameSettings = gameSettings;
        }

        private void Awake()
        {
            _mainCamera = Camera.main;
            _managerCancellationTokenSource = new CancellationTokenSource();
            InitializePool();
        }

        private void Start()
        {
            _gameStatsService.OnPredatorAteAnimal += OnPredatorAte;
        }

        private void OnDestroy()
        {
            _managerCancellationTokenSource?.Cancel();
            _managerCancellationTokenSource?.Dispose();
            _gameStatsService.OnPredatorAteAnimal -= OnPredatorAte;
        }

        private void InitializePool()
        {
            _labelPool = new Pool<TastyLabel>(CreateLabel);
            _labelPool.Warmup(_poolSize);
        }

        private TastyLabel CreateLabel()
        {
            var label = Instantiate(_tastyLabelPrefab, _labelContainer);
            label.Initialize(_mainCamera);
            return label;
        }

        private void OnPredatorAte(IPredator predator)
        {
            if (predator == null) return;

            ShowTastyLabel(predator.Transform);
        }

        private void ShowTastyLabel(Transform target)
        {
            var label = _labelPool.Get();
            label.Show(target, _gameSettings.TastyLabelShownDuration);

            ReturnToPoolAfterDelay(label, _gameSettings.TastyLabelShownDuration, _managerCancellationTokenSource.Token)
                .Forget();
        }

        private async UniTaskVoid ReturnToPoolAfterDelay(TastyLabel label, float delay,
            CancellationToken cancellationToken)
        {
            await UniTask.WaitForSeconds(delay + 0.1f, cancellationToken: cancellationToken);
            _labelPool.Return(label);
        }
    }
}