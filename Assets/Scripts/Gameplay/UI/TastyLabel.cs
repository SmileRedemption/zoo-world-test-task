using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Infrastructure.ObjectPooling;
using TMPro;
using UnityEngine;

namespace Gameplay.UI
{
    public class TastyLabel : MonoBehaviour, IPoolable
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private CanvasGroup _canvasGroup;
        
        private Camera _mainCamera;
        private Transform _targetTransform;
        private float _duration;
        private readonly Vector3 _offset = new Vector3(0, 0, 0);
        private CancellationTokenSource _fadeCancellationTokenSource;
        
        public void Initialize(Camera mainCamera)
        {
            _mainCamera = mainCamera;
        }
        
        public void Show(Transform target, float duration)
        {
            _targetTransform = target;
            _duration = duration;
            
            gameObject.SetActive(true);
            if (_canvasGroup != null)
                _canvasGroup.alpha = 1f;
            
            _fadeCancellationTokenSource?.Cancel();
            _fadeCancellationTokenSource?.Dispose();
            _fadeCancellationTokenSource = new CancellationTokenSource();
            
            FadeAndFollow(_fadeCancellationTokenSource.Token).Forget();
        }
        
        private async UniTaskVoid FadeAndFollow(CancellationToken cancellationToken)
        {
            float elapsed = 0f;
            
            while (elapsed < _duration && !cancellationToken.IsCancellationRequested)
            {
                elapsed += Time.deltaTime;
                
                if (_targetTransform != null)
                {
                    UpdatePosition();
                }
                
                if (_canvasGroup != null)
                {
                    _canvasGroup.alpha = 1f - (elapsed / _duration);
                }
                
                try
                {
                    await UniTask.Yield(cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
            
            if (!cancellationToken.IsCancellationRequested)
            {
                if (this != null && gameObject != null)
                {
                    gameObject.SetActive(false);
                }
            }
        }
        
        private void UpdatePosition()
        {
            if (_mainCamera == null || _targetTransform == null) return;
            
            Vector3 worldPosition = _targetTransform.position - _offset;
            Vector3 screenPosition = _mainCamera.WorldToScreenPoint(worldPosition);
            
            if (screenPosition.z > 0)
            {
                transform.position = screenPosition;
            }
        }
        
        public void OnSpawn()
        {
            gameObject.SetActive(true);
        }
        
        public void OnDespawn()
        {
            if (this == null || gameObject == null) return;
            
            _fadeCancellationTokenSource?.Cancel();
            _fadeCancellationTokenSource?.Dispose();
            _fadeCancellationTokenSource = null;
            
            _targetTransform = null;
            
            if (gameObject != null)
            {
                gameObject.SetActive(false);
            }
            
            if (_canvasGroup != null)
                _canvasGroup.alpha = 1f;
        }
        
        public void SetSpawnPosition(Vector3 spawnPosition)
        {
        }
    }
}
