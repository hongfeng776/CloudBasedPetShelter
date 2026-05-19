using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using CloudBasedPetShelter.Utils;

namespace CloudBasedPetShelter.UI
{
    public class AboutPanel : MonoBehaviour
    {
        [Header("UI引用")]
        public CanvasGroup canvasGroup;
        public Button closeButton;
        public Text titleText;
        public Text versionText;
        public Text descriptionText;
        public Text developerText;
        public Text websiteText;
        public Text copyrightText;

        [Header("滚动设置")]
        public ScrollRect scrollRect;
        public float autoScrollSpeed = 50f;
        public bool enableAutoScroll = false;

        [Header("动画设置")]
        public float animationDuration = 0.3f;

        [Header("内容设置")]
        public string gameTitle = "云端宠物收容所";
        public string version = "1.0.0";
        public string description = "一款温馨的宠物收养管理游戏，让每一个可爱的小生命都能找到温暖的家。";
        public string developer = "开发团队：CloudBased Games";
        public string website = "官网：www.cloudpetshelter.com";
        public string copyright = "© 2024 CloudBased Games. 保留所有权利。";

        private bool _isOpen;
        private Coroutine _autoScrollCoroutine;

        private void Awake()
        {
            InitializeContent();
            RegisterEvents();
        }

        private void Start()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        private void InitializeContent()
        {
            if (titleText != null)
                titleText.text = gameTitle;

            if (versionText != null)
                versionText.text = $"版本 {version}";

            if (descriptionText != null)
                descriptionText.text = description;

            if (developerText != null)
                developerText.text = developer;

            if (websiteText != null)
                websiteText.text = website;

            if (copyrightText != null)
                copyrightText.text = copyright;
        }

        private void RegisterEvents()
        {
            if (closeButton != null)
                closeButton.onClick.AddListener(Close);
        }

        public void Open()
        {
            if (_isOpen) return;
            _isOpen = true;
            gameObject.SetActive(true);
            StartCoroutine(UIAnimations.FadeIn(canvasGroup, animationDuration, OnOpenComplete));
        }

        private void OnOpenComplete()
        {
            if (enableAutoScroll && scrollRect != null)
            {
                _autoScrollCoroutine = StartCoroutine(AutoScroll());
            }
        }

        public void Close()
        {
            if (!_isOpen) return;
            _isOpen = false;

            if (_autoScrollCoroutine != null)
            {
                StopCoroutine(_autoScrollCoroutine);
                _autoScrollCoroutine = null;
            }

            StartCoroutine(UIAnimations.FadeOut(canvasGroup, animationDuration, () =>
            {
                gameObject.SetActive(false);
                if (scrollRect != null)
                {
                    scrollRect.verticalNormalizedPosition = 1f;
                }
            }));
        }

        private IEnumerator AutoScroll()
        {
            yield return new WaitForSeconds(2f);

            while (_isOpen && enableAutoScroll)
            {
                if (scrollRect != null)
                {
                    scrollRect.verticalNormalizedPosition -= autoScrollSpeed * 0.0001f * Time.deltaTime;

                    if (scrollRect.verticalNormalizedPosition <= 0f)
                    {
                        yield return new WaitForSeconds(2f);
                        scrollRect.verticalNormalizedPosition = 1f;
                        yield return new WaitForSeconds(1f);
                    }
                }
                yield return null;
            }
        }

        public void SetTitle(string title)
        {
            gameTitle = title;
            if (titleText != null)
                titleText.text = title;
        }

        public void SetVersion(string ver)
        {
            version = ver;
            if (versionText != null)
                versionText.text = $"版本 {version}";
        }

        public void SetDescription(string desc)
        {
            description = desc;
            if (descriptionText != null)
                descriptionText.text = description;
        }

        public bool IsOpen => _isOpen;
    }
}
