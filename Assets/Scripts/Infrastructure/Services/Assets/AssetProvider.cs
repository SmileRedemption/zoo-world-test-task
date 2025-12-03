using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Infrastructure.Services.Assets
{
    public class AssetProvider : IAssetProvider
    {
        private readonly Dictionary<string, Object> _assetCache = new();
        
        public UniTask InitializeAsync() => 
            UniTask.CompletedTask;

        public async UniTask<TAsset> LoadAsync<TAsset>(string path) where TAsset : MonoBehaviour
        {
            if (_assetCache.TryGetValue(path, out var cached))
            {
                return cached as TAsset;
            }
            
            var request = Resources.LoadAsync<TAsset>(path);
            await request.ToUniTask();
            
            if (request.asset != null)
            {
                _assetCache[path] = request.asset;
                return request.asset as TAsset;
            }
            
            Debug.LogError($"Failed to load asset at path: {path}");
            return null;
        }
        
        public void Cleanup()
        {
            foreach (var asset in _assetCache.Values)
            {
                if (asset != null)
                {
                    Resources.UnloadAsset(asset);
                }
            }
            
            _assetCache.Clear();
            Resources.UnloadUnusedAssets();
        }
    }
}
