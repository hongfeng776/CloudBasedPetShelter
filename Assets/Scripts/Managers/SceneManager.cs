using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CloudBasedPetShelter.Core;

namespace CloudBasedPetShelter.Managers
{
    public class SceneManager : MonoBehaviour, IService
    {
        [SerializeField] private float _minimumLoadTime = 0.5f;

        private readonly Dictionary<string, float> _sceneLoadProgress = new Dictionary<string, float>();
        private readonly List<string> _loadedScenes = new List<string>();

        public bool IsInitialized { get; private set; }
        public string CurrentScene { get; private set; }
        public bool IsLoading { get; private set; }

        public event Action<string> OnSceneLoading;
        public event Action<string, float> OnSceneLoadProgress;
        public event Action<string> OnSceneLoaded;
        public event Action<string> OnSceneUnloaded;

        public async Task InitializeAsync()
        {
            CurrentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            _loadedScenes.Add(CurrentScene);
            IsInitialized = true;
            await Task.CompletedTask;
        }

        public void Shutdown()
        {
            _sceneLoadProgress.Clear();
            _loadedScenes.Clear();
        }

        public async Task LoadSceneAsync(string sceneName, bool showLoading = true, LoadSceneMode mode = LoadSceneMode.Single)
        {
            if (IsLoading)
            {
                Debug.LogWarning($"[SceneManager] Already loading a scene. Cannot load {sceneName}");
                return;
            }

            IsLoading = true;
            OnSceneLoading?.Invoke(sceneName);
            Log($"Loading scene: {sceneName}");

            try
            {
                var startTime = Time.time;

                AsyncOperation asyncOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName, mode);
                asyncOperation.allowSceneActivation = false;

                while (!asyncOperation.isDone)
                {
                    float progress = Mathf.Clamp01(asyncOperation.progress / 0.9f);
                    _sceneLoadProgress[sceneName] = progress;
                    OnSceneLoadProgress?.Invoke(sceneName, progress);

                    if (asyncOperation.progress >= 0.9f)
                    {
                        float elapsedTime = Time.time - startTime;
                        if (elapsedTime >= _minimumLoadTime)
                        {
                            asyncOperation.allowSceneActivation = true;
                        }
                    }

                    await Task.Yield();
                }

                if (mode == LoadSceneMode.Single)
                {
                    _loadedScenes.Clear();
                    CurrentScene = sceneName;
                }

                if (!_loadedScenes.Contains(sceneName))
                {
                    _loadedScenes.Add(sceneName);
                }

                OnSceneLoaded?.Invoke(sceneName);
                Log($"Scene loaded: {sceneName}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SceneManager] Failed to load scene {sceneName}: {ex.Message}");
                throw;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task UnloadSceneAsync(string sceneName)
        {
            if (!_loadedScenes.Contains(sceneName))
            {
                Debug.LogWarning($"[SceneManager] Scene {sceneName} is not loaded");
                return;
            }

            try
            {
                Log($"Unloading scene: {sceneName}");
                AsyncOperation asyncOperation = UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);

                while (!asyncOperation.isDone)
                {
                    await Task.Yield();
                }

                _loadedScenes.Remove(sceneName);
                OnSceneUnloaded?.Invoke(sceneName);
                Log($"Scene unloaded: {sceneName}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SceneManager] Failed to unload scene {sceneName}: {ex.Message}");
                throw;
            }
        }

        public async Task RestartCurrentSceneAsync()
        {
            await LoadSceneAsync(CurrentScene, showLoading: true);
        }

        public bool IsSceneLoaded(string sceneName)
        {
            return _loadedScenes.Contains(sceneName);
        }

        public float GetSceneLoadProgress(string sceneName)
        {
            return _sceneLoadProgress.TryGetValue(sceneName, out float progress) ? progress : 0f;
        }

        public List<string> GetLoadedScenes()
        {
            return new List<string>(_loadedScenes);
        }

        private void Log(string message)
        {
            if (GameMain.Instance?.IsDebugMode ?? false)
            {
                Debug.Log($"[SceneManager] {message}");
            }
        }
    }
}
