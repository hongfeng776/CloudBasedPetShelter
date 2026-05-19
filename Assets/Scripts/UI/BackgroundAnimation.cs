using UnityEngine;
using UnityEngine.UI;

namespace CloudBasedPetShelter.UI
{
    public enum BackgroundAnimationType
    {
        Parallax,
        ColorCycle,
        Floating,
        Zoom,
        Rotate
    }

    public class BackgroundAnimation : MonoBehaviour
    {
        [Header("动画类型")]
        public BackgroundAnimationType animationType = BackgroundAnimationType.Parallax;

        [Header("通用设置")]
        public float speed = 1f;
        public bool useUnscaledTime = false;

        [Header("视差设置")]
        public RectTransform[] parallaxLayers;
        public float[] parallaxSpeeds = { 0.1f, 0.2f, 0.3f };
        public Vector2 parallaxDirection = new Vector2(1, 0.5f);

        [Header("颜色循环设置")]
        public Image colorTarget;
        public Color[] colorCycle = { Color.cyan, Color.magenta, Color.yellow };
        public float colorTransitionTime = 3f;

        [Header("浮动设置")]
        public RectTransform floatingTarget;
        public float floatingAmplitude = 50f;
        public float floatingFrequency = 1f;

        [Header("缩放设置")]
        public RectTransform zoomTarget;
        public float zoomMinScale = 0.9f;
        public float zoomMaxScale = 1.1f;
        public float zoomSpeed = 0.5f;

        [Header("旋转设置")]
        public RectTransform rotateTarget;
        public float rotationSpeed = 10f;
        public bool clockwise = true;

        private float _time;
        private int _currentColorIndex;
        private float _colorTransitionProgress;
        private Vector2 _originalParallaxPosition;
        private Vector2 _originalFloatingPosition;
        private Vector3 _originalZoomScale;

        private void Start()
        {
            InitializeAnimation();
        }

        private void InitializeAnimation()
        {
            switch (animationType)
            {
                case BackgroundAnimationType.Parallax:
                    if (parallaxLayers != null && parallaxLayers.Length > 0)
                    {
                        _originalParallaxPosition = parallaxLayers[0].anchoredPosition;
                    }
                    break;

                case BackgroundAnimationType.Floating:
                    if (floatingTarget != null)
                    {
                        _originalFloatingPosition = floatingTarget.anchoredPosition;
                    }
                    break;

                case BackgroundAnimationType.Zoom:
                    if (zoomTarget != null)
                    {
                        _originalZoomScale = zoomTarget.localScale;
                    }
                    break;
            }
        }

        private void Update()
        {
            _time = useUnscaledTime ? Time.unscaledTime : Time.time;

            switch (animationType)
            {
                case BackgroundAnimationType.Parallax:
                    UpdateParallax();
                    break;

                case BackgroundAnimationType.ColorCycle:
                    UpdateColorCycle();
                    break;

                case BackgroundAnimationType.Floating:
                    UpdateFloating();
                    break;

                case BackgroundAnimationType.Zoom:
                    UpdateZoom();
                    break;

                case BackgroundAnimationType.Rotate:
                    UpdateRotate();
                    break;
            }
        }

        private void UpdateParallax()
        {
            if (parallaxLayers == null) return;

            for (int i = 0; i < parallaxLayers.Length; i++)
            {
                if (parallaxLayers[i] == null) continue;

                float layerSpeed = (i < parallaxSpeeds.Length) ? parallaxSpeeds[i] : 0.1f;
                float offset = _time * layerSpeed * speed;
                Vector2 offsetVector = new Vector2(
                    (parallaxDirection.x * offset) % 1920,
                    (parallaxDirection.y * offset) % 1080
                );

                parallaxLayers[i].anchoredPosition = _originalParallaxPosition + offsetVector;
            }
        }

        private void UpdateColorCycle()
        {
            if (colorTarget == null || colorCycle.Length < 2) return;

            _colorTransitionProgress += (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime) * speed / colorTransitionTime;

            if (_colorTransitionProgress >= 1f)
            {
                _colorTransitionProgress = 0f;
                _currentColorIndex = (_currentColorIndex + 1) % colorCycle.Length;
            }

            int nextColorIndex = (_currentColorIndex + 1) % colorCycle.Length;
            colorTarget.color = Color.Lerp(
                colorCycle[_currentColorIndex],
                colorCycle[nextColorIndex],
                _colorTransitionProgress
            );
        }

        private void UpdateFloating()
        {
            if (floatingTarget == null) return;

            float offset = Mathf.Sin(_time * floatingFrequency * speed) * floatingAmplitude;
            floatingTarget.anchoredPosition = _originalFloatingPosition + new Vector2(0, offset);
        }

        private void UpdateZoom()
        {
            if (zoomTarget == null) return;

            float t = (Mathf.Sin(_time * zoomSpeed * speed) + 1f) / 2f;
            float scale = Mathf.Lerp(zoomMinScale, zoomMaxScale, t);
            zoomTarget.localScale = _originalZoomScale * scale;
        }

        private void UpdateRotate()
        {
            if (rotateTarget == null) return;

            float rotation = rotationSpeed * speed * (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
            rotateTarget.Rotate(0, 0, clockwise ? -rotation : rotation);
        }

        public void SetAnimationType(BackgroundAnimationType type)
        {
            ResetAnimation();
            animationType = type;
            InitializeAnimation();
        }

        public void ResetAnimation()
        {
            _time = 0f;
            _colorTransitionProgress = 0f;
            _currentColorIndex = 0;

            if (parallaxLayers != null)
            {
                foreach (var layer in parallaxLayers)
                {
                    if (layer != null)
                    {
                        layer.anchoredPosition = _originalParallaxPosition;
                    }
                }
            }

            if (floatingTarget != null)
            {
                floatingTarget.anchoredPosition = _originalFloatingPosition;
            }

            if (zoomTarget != null)
            {
                zoomTarget.localScale = _originalZoomScale;
            }
        }
    }
}
