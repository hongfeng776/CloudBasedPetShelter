using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using CloudBasedPetShelter.Managers;
using CloudBasedPetShelter.Utils;

namespace CloudBasedPetShelter.Core
{
    public class Bootstrap : MonoBehaviour
    {
        [Header("加载界面")]
        public CanvasGroup loadingCanvasGroup;
        public Slider loadingProgressBar;
        public Text loadingText;
        public Text progressText;

        [Header("设置")]
        public float minimumLoadTime = 2f;
        public string mainMenuSceneName = "MainMenu";
        public bool showDebugLogs = true;

        private float _startTime;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            DontDestroyOnLoad(gameObject);

            if (GameMain.Instance == null)
            {
                var gameMainObject = new GameObject("GameMain");
                gameMainObject.AddComponent<GameMain>();
                DontDestroyOnLoad(gameMainObject);
            }
        }

        private IEnumerator Start()
        {
            _startTime = Time.time;

            if (loadingCanvasGroup != null)
            {
                loadingCanvasGroup.alpha = 1f;
                loadingCanvasGroup.blocksRaycasts = true;
            }

            UpdateProgress(0f, "正在初始化游戏...");
            yield return null;

            UpdateProgress(0.2f, "正在加载核心系统...");
            yield return new WaitUntil(() => GameMain.Instance != null);
            yield return new WaitUntil(() => GameMain.Instance.IsInitialized);

            UpdateProgress(0.5f, "正在初始化数据库...");
            var sqliteManager = GameMain.Instance.GetService<SQLiteManager>();
            yield return new WaitUntil(() => sqliteManager != null);

            UpdateProgress(0.7f, "正在准备资源...");
            var addressableManager = GameMain.Instance.GetService<AddressableManager>();
            yield return new WaitUntil(() => addressableManager != null);

            UpdateProgress(0.85f, "正在连接云端服务...");
            var firebaseManager = GameMain.Instance.GetService<FirebaseManager>();
            yield return new WaitUntil(() => firebaseManager != null);

            UpdateProgress(0.95f, "即将完成...");

            float elapsedTime = Time.time - _startTime;
            float remainingTime = Mathf.Max(0f, minimumLoadTime - elapsedTime);
            yield return new WaitForSeconds(remainingTime);

            UpdateProgress(1f, "加载完成！");
            yield return new WaitForSeconds(0.5f);

            yield return StartCoroutine(FadeOutLoadingScreen());
            yield return LoadMainMenu();
        }

        private void UpdateProgress(float progress, string message)
        {
            if (loadingProgressBar != null)
                loadingProgressBar.value = progress;

            if (loadingText != null)
                loadingText.text = message;

            if (progressText != null)
                progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";

            if (showDebugLogs)
            {
                Logger.Log("Bootstrap", $"{message} ({Mathf.RoundToInt(progress * 100)}%)");
            }
        }

        private IEnumerator FadeOutLoadingScreen()
        {
            if (loadingCanvasGroup != null)
            {
                yield return StartCoroutine(UIAnimations.FadeOut(loadingCanvasGroup, 0.5f));
                loadingCanvasGroup.gameObject.SetActive(false);
            }
        }

        private IEnumerator LoadMainMenu()
        {
            var sceneManager = GameMain.Instance.GetService<SceneManager>();
            if (sceneManager != null)
            {
                yield return sceneManager.LoadSceneAsync(mainMenuSceneName, showLoading: false);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
            }
        }
    }
}
