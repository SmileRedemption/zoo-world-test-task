using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Infrastructure.Services.Assets
{
    public interface IAssetProvider
    {
        UniTask InitializeAsync();
        UniTask<TAsset> LoadAsync<TAsset>(string path) where TAsset : MonoBehaviour;
    }
}
