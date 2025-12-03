using System;

namespace Infrastructure.Scenes
{
    public interface ISceneLoader
    {
        void LoadScene(SceneType sceneType, Action onLoaded = null);
    }
}