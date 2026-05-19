using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CloudBasedPetShelter.Core;

namespace CloudBasedPetShelter.Managers
{
    public class AddressableManager : MonoBehaviour, IService
    {
        private readonly Dictionary<string, AsyncOperationHandle> _loadedAssets = new Dictionary<string, AsyncOperationHandle>();
        private readonly Dictionary<string, int> _assetReferenceCounts = new Dictionary<string, int>();

        public bool IsInitialized { get; private set; }
        public event Action<string, float> OnDownloadProgress;
        public event Action<string> OnDownloadComplete;
        public event Action<string> OnDownloadFailed;

        public async Task InitializeAsync()
        {
            try
            {
                Log("Initializing Addressables...");
                var initOperation = Addressables.InitializeAsync();
                await initOperation.Task;

                if (initOperation.Status == AsyncOperationStatus.Succeeded)
                {
                    IsInitialized = true;
                    Log("Addressables initialized successfully.");
                }
                else
                {
                    Debug.LogError("[AddressableManager] Failed to initialize Addressables.");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[AddressableManager] Initialization error: {ex.Message}");
                throw;
            }
        }

        public void Shutdown()
        {
            UnloadAllAssets();
            Addressables.ReleaseInstance(gameObject);
        }

        public async Task<T> LoadAssetAsync<T>(string key) where T : class
        {
            if (!IsInitialized)
            {
                Debug.LogError($"[AddressableManager] Cannot load asset {key}: Addressables not initialized.");
                return null;
            }

            if (_loadedAssets.TryGetValue(key, out var existingHandle))
            {
                _assetReferenceCounts[key]++;
                return existingHandle.Result as T;
            }

            try
            {
                Log($"Loading asset: {key}");
                var handle = Addressables.LoadAssetAsync<T>(key);
                await handle.Task;

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    _loadedAssets[key] = handle;
                    _assetReferenceCounts[key] = 1;
                    Log($"Asset loaded: {key}");
                    return handle.Result;
                }
                else
                {
                    Debug.LogError($"[AddressableManager] Failed to load asset: {key}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[AddressableManager] Error loading asset {key}: {ex.Message}");
                throw;
            }
        }

        public async Task<List<T>> LoadAssetsAsync<T>(List<string> keys) where T : class
        {
            var results = new List<T>();

            foreach (var key in keys)
            {
                var asset = await LoadAssetAsync<T>(key);
                if (asset != null)
                {
                    results.Add(asset);
                }
            }

            return results;
        }

        public void UnloadAsset(string key)
        {
            if (!_loadedAssets.TryGetValue(key, out var handle))
            {
                Debug.LogWarning($"[AddressableManager] Asset {key} is not loaded.");
                return;
            }

            _assetReferenceCounts[key]--;

            if (_assetReferenceCounts[key] <= 0)
            {
                Log($"Unloading asset: {key}");
                Addressables.Release(handle);
                _loadedAssets.Remove(key);
                _assetReferenceCounts.Remove(key);
            }
        }

        public void UnloadAllAssets()
        {
            Log("Unloading all assets...");

            foreach (var handle in _loadedAssets.Values)
            {
                Addressables.Release(handle);
            }

            _loadedAssets.Clear();
            _assetReferenceCounts.Clear();
            Log("All assets unloaded.");
        }

        public async Task<GameObject> InstantiateAsync(string key, Transform parent = null)
        {
            var prefab = await LoadAssetAsync<GameObject>(key);
            if (prefab == null)
            {
                Debug.LogError($"[AddressableManager] Failed to load prefab: {key}");
                return null;
            }

            return Instantiate(prefab, parent);
        }

        public void ReleaseInstance(GameObject instance)
        {
            if (instance != null)
            {
                Addressables.ReleaseInstance(instance);
                Destroy(instance);
            }
        }

        public async Task DownloadDependenciesAsync(string key)
        {
            try
            {
                Log($"Downloading dependencies for: {key}");

                var handle = Addressables.DownloadDependenciesAsync(key, autoReleaseHandle: true);

                while (!handle.IsDone)
                {
                    OnDownloadProgress?.Invoke(key, handle.PercentComplete);
                    await Task.Yield();
                }

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    OnDownloadComplete?.Invoke(key);
                    Log($"Download complete for: {key}");
                }
                else
                {
                    OnDownloadFailed?.Invoke(key);
                    Debug.LogError($"[AddressableManager] Download failed for: {key}");
                }
            }
            catch (Exception ex)
            {
                OnDownloadFailed?.Invoke(key);
                Debug.LogError($"[AddressableManager] Download error for {key}: {ex.Message}");
                throw;
            }
        }

        public async Task<long> GetDownloadSizeAsync(string key)
        {
            try
            {
                var handle = Addressables.GetDownloadSizeAsync(key);
                await handle.Task;

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    return handle.Result;
                }

                return 0;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[AddressableManager] Error getting download size: {ex.Message}");
                return 0;
            }
        }

        public bool IsAssetLoaded(string key)
        {
            return _loadedAssets.ContainsKey(key);
        }

        public int GetReferenceCount(string key)
        {
            return _assetReferenceCounts.TryGetValue(key, out int count) ? count : 0;
        }

        public void ClearDependencyCache()
        {
            Addressables.ClearDependencyCacheAsync("default");
            Log("Dependency cache cleared.");
        }

        private void Log(string message)
        {
            if (GameMain.Instance?.IsDebugMode ?? false)
            {
                Debug.Log($"[AddressableManager] {message}");
            }
        }
    }
}
