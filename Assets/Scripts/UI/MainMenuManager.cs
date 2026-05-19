using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using CloudBasedPetShelter.Core;
using CloudBasedPetShelter.Managers;
using CloudBasedPetShelter.Utils;

namespace CloudBasedPetShelter.UI
{
    public class MainMenuManager : MonoBehaviour
    {
        [Header("按钮引用")]
        public Button startGameButton;
        public Button settingsButton;
        public Button aboutButton;
        public Button quitButton;

        [Header("面板引用")]
        public SettingsPanel settingsPanel;
        public AboutPanel aboutPanel;

        [Header("标题动画")]
        public RectTransform titleTransform;
        public float titlePulseInterval = 2f;
        public float titlePulseScale = 1.05f;

        [Header("按钮动画")]
        public float buttonAnimationDelay = 0.1f;
        public float buttonAnimationDuration = 0.5f;

        [Header("场景名称")]
        public string gameSceneName = "GameScene";

        private bool _isInitialized;
        private Coroutine _titlePulseCoroutine;
        private SceneManager _sceneManager;

        private IEnumerator Start()
        {
            yield return new WaitUntil(() => GameMain.Instance != null);
            yield return new WaitUntil(() => GameMain.Instance.IsInitialized);

            _sceneManager = GameMain.Instance.GetService<SceneManager>();
            InitializeMenu();
            _isInitialized = true;
        }

        private void InitializeMenu()
        {
            RegisterButtonEvents();
            StartCoroutine(PlayEnterAnimation());
            StartTitlePulseAnimation();
        }

        private void RegisterButtonEvents()
        {
            if (startGameButton != null)
                startGameButton.onClick.AddListener(OnStartGameClicked);

            if (settingsButton != null)
                settingsButton.onClick.AddListener(OnSettingsClicked);

            if (aboutButton != null)
                aboutButton.onClick.AddListener(OnAboutClicked);

            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);
        }

        private IEnumerator PlayEnterAnimation()
        {
            var buttons = new[] { startGameButton, settingsButton, aboutButton, quitButton };

            foreach (var btn in buttons)
            {
                if (btn != null)
                {
                    var canvasGroup = btn.GetComponent<CanvasGroup>();
                    if (canvasGroup == null)
                    {
                        canvasGroup = btn.gameObject.AddComponent<CanvasGroup>();
                    }
                    canvasGroup.alpha = 0f;
                }
            }

            yield return new WaitForSeconds(0.5f);

            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] != null)
                {
                    var canvasGroup = buttons[i].GetComponent<CanvasGroup>();
                    var rectTransform = buttons[i].GetComponent<RectTransform>();

                    StartCoroutine(UIAnimations.SlideInFromBottom(rectTransform, buttonAnimationDuration));
                    StartCoroutine(FadeInButton(canvasGroup, buttonAnimationDuration));
                }
                yield return new WaitForSeconds(buttonAnimationDelay);
            }
        }

        private IEnumerator FadeInButton(CanvasGroup canvasGroup, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Clamp01(elapsed / duration);
                yield return null;
            }
            canvasGroup.alpha = 1f;
        }

        private void StartTitlePulseAnimation()
        {
            if (titleTransform != null)
            {
                _titlePulseCoroutine = StartCoroutine(
                    UIAnimations.ContinuousPulse(titleTransform, titlePulseInterval, titlePulseScale)
                );
            }
        }

        private void StopTitlePulseAnimation()
        {
            if (_titlePulseCoroutine != null)
            {
                StopCoroutine(_titlePulseCoroutine);
                _titlePulseCoroutine = null;
            }
        }

        private async void OnStartGameClicked()
        {
            if (!_isInitialized) return;

            DisableAllButtons();
            StopTitlePulseAnimation();

            if (_sceneManager != null)
            {
                await _sceneManager.LoadSceneAsync(gameSceneName, showLoading: true);
            }
        }

        private void OnSettingsClicked()
        {
            if (!_isInitialized) return;

            if (aboutPanel != null && aboutPanel.IsOpen)
            {
                aboutPanel.Close();
            }

            settingsPanel?.Open();
        }

        private void OnAboutClicked()
        {
            if (!_isInitialized) return;

            if (settingsPanel != null && settingsPanel.IsOpen)
            {
                settingsPanel.Close();
            }

            aboutPanel?.Open();
        }

        private void OnQuitClicked()
        {
            if (!_isInitialized) return;

            StartCoroutine(QuitGame());
        }

        private IEnumerator QuitGame()
        {
            DisableAllButtons();

            yield return new WaitForSeconds(0.5f);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void DisableAllButtons()
        {
            if (startGameButton != null)
                startGameButton.interactable = false;

            if (settingsButton != null)
                settingsButton.interactable = false;

            if (aboutButton != null)
                aboutButton.interactable = false;

            if (quitButton != null)
                quitButton.interactable = false;
        }

        private void EnableAllButtons()
        {
            if (startGameButton != null)
                startGameButton.interactable = true;

            if (settingsButton != null)
                settingsButton.interactable = true;

            if (aboutButton != null)
                aboutButton.interactable = true;

            if (quitButton != null)
                quitButton.interactable = true;
        }

        private void OnDestroy()
        {
            StopTitlePulseAnimation();
        }
    }
}
