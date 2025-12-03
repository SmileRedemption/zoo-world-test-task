using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace Infrastructure.Scenes
{
    public class SceneLoader : ISceneLoader
    {
        public void LoadScene(SceneType sceneType, Action onLoaded = null) => 
            LoadingScene(sceneType, onLoaded).Forget();

        private async UniTaskVoid LoadingScene(SceneType sceneType, Action onLoaded = null)
        {
            var nextScene = sceneType.ToString();
            
            if (SceneManager.GetActiveScene().name == nextScene)
            {
                onLoaded?.Invoke();
                return;
            }
      
            var waitNextScene = SceneManager.LoadSceneAsync(nextScene);
            await waitNextScene.ToUniTask();
      
            onLoaded?.Invoke();
        }
    }
}
