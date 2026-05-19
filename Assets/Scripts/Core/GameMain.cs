using UnityEngine;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CloudBasedPetShelter.Managers;

namespace CloudBasedPetShelter.Core
{
    public class GameMain : Singleton<GameMain>
    {
        [SerializeField] private bool _isDebugMode = true;
        [SerializeField] private string _bootstrapSceneName = "Bootstrap";
        [SerializeField] private string _mainSceneName = "Main";

        private readonly Dictionary<Type, IService> _services = new Dictionary<Type, IService>();
        private readonly List<IUpdateable> _updateables = new List<IUpdateable>();
        private readonly List<ILateUpdateable> _lateUpdateables = new List<ILateUpdateable>();
        private readonly List<IFixedUpdateable> _fixedUpdateables = new List<IFixedUpdateable>();

        public bool IsInitialized { get; private set; }
        public bool IsDebugMode => _isDebugMode;
        public event Action OnGameInitialized;

        protected override void Awake()
        {
            base.Awake();
            Application.targetFrameRate = 60;
            DontDestroyOnLoad(gameObject);
        }

        private async void Start()
        {
            await InitializeGameAsync();
        }

        private async Task InitializeGameAsync()
        {
            try
            {
                Log("Starting game initialization...");

                RegisterServices();
                await InitializeServicesAsync();
                await LoadInitialSceneAsync();

                IsInitialized = true;
                OnGameInitialized?.Invoke();

                Log("Game initialization completed successfully!");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Game initialization failed: {ex.Message}\n{ex.StackTrace}");
                HandleInitializationError(ex);
            }
        }

        private void RegisterServices()
        {
            Log("Registering services...");

            RegisterService<AddressableManager>();
            RegisterService<SQLiteManager>();
            RegisterService<FirebaseManager>();
            RegisterService<SceneManager>();

            Log("All services registered.");
        }

        private void RegisterService<T>() where T : MonoBehaviour, IService
        {
            var service = gameObject.AddComponent<T>();
            _services[typeof(T)] = service;

            if (service is IUpdateable updateable)
                _updateables.Add(updateable);

            if (service is ILateUpdateable lateUpdateable)
                _lateUpdateables.Add(lateUpdateable);

            if (service is IFixedUpdateable fixedUpdateable)
                _fixedUpdateables.Add(fixedUpdateable);

            Log($"Registered service: {typeof(T).Name}");
        }

        private async Task InitializeServicesAsync()
        {
            Log("Initializing services...");

            foreach (var service in _services.Values)
            {
                await service.InitializeAsync();
                Log($"Initialized service: {service.GetType().Name}");
            }

            Log("All services initialized.");
        }

        private async Task LoadInitialSceneAsync()
        {
            Log("Loading initial scene...");
            var sceneManager = GetService<SceneManager>();
            await sceneManager.LoadSceneAsync(_mainSceneName, showLoading: true);
        }

        public T GetService<T>() where T : class, IService
        {
            if (_services.TryGetValue(typeof(T), out var service))
                return service as T;

            Debug.LogError($"Service {typeof(T).Name} not found!");
            return null;
        }

        public bool TryGetService<T>(out T service) where T : class, IService
        {
            service = null;
            if (_services.TryGetValue(typeof(T), out var svc))
            {
                service = svc as T;
                return service != null;
            }
            return false;
        }

        private void Update()
        {
            if (!IsInitialized) return;

            for (int i = _updateables.Count - 1; i >= 0; i--)
            {
                _updateables[i]?.Update();
            }
        }

        private void LateUpdate()
        {
            if (!IsInitialized) return;

            for (int i = _lateUpdateables.Count - 1; i >= 0; i--)
            {
                _lateUpdateables[i]?.LateUpdate();
            }
        }

        private void FixedUpdate()
        {
            if (!IsInitialized) return;

            for (int i = _fixedUpdateables.Count - 1; i >= 0; i--)
            {
                _fixedUpdateables[i]?.FixedUpdate();
            }
        }

        private void HandleInitializationError(Exception ex)
        {
            Debug.LogError("Critical error during initialization!");
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            foreach (var service in _services.Values)
            {
                try
                {
                    service.Shutdown();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error shutting down service {service.GetType().Name}: {ex.Message}");
                }
            }

            _services.Clear();
            _updateables.Clear();
            _lateUpdateables.Clear();
            _fixedUpdateables.Clear();
        }

        public void Log(string message)
        {
            if (_isDebugMode)
            {
                Debug.Log($"[GameMain] {message}");
            }
        }
    }
}
