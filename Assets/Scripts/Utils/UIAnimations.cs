using UnityEngine;
using System;
using System.Collections;
using UnityEngine.UI;

namespace CloudBasedPetShelter.Utils
{
    public static class UIAnimations
    {
        public static IEnumerator FadeIn(CanvasGroup canvasGroup, float duration = 0.5f, Action onComplete = null)
        {
            float elapsedTime = 0f;
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = true;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                canvasGroup.alpha = Mathf.Clamp01(elapsedTime / duration);
                yield return null;
            }

            canvasGroup.alpha = 1f;
            onComplete?.Invoke();
        }

        public static IEnumerator FadeOut(CanvasGroup canvasGroup, float duration = 0.5f, Action onComplete = null)
        {
            float elapsedTime = 0f;
            canvasGroup.alpha = 1f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                canvasGroup.alpha = 1f - Mathf.Clamp01(elapsedTime / duration);
                yield return null;
            }

            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            onComplete?.Invoke();
        }

        public static IEnumerator ScaleIn(RectTransform rectTransform, float duration = 0.5f, Vector3? targetScale = null)
        {
            Vector3 target = targetScale ?? Vector3.one;
            rectTransform.localScale = Vector3.zero;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / duration);
                float smoothT = t * t * (3f - 2f * t);
                rectTransform.localScale = Vector3.Lerp(Vector3.zero, target, smoothT);
                yield return null;
            }

            rectTransform.localScale = target;
        }

        public static IEnumerator ScaleOut(RectTransform rectTransform, float duration = 0.5f)
        {
            Vector3 startScale = rectTransform.localScale;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / duration);
                float smoothT = t * t * (3f - 2f * t);
                rectTransform.localScale = Vector3.Lerp(startScale, Vector3.zero, smoothT);
                yield return null;
            }

            rectTransform.localScale = Vector3.zero;
        }

        public static IEnumerator SlideInFromBottom(RectTransform rectTransform, float duration = 0.5f, float offset = 500f)
        {
            Vector2 startPos = rectTransform.anchoredPosition + new Vector2(0, -offset);
            Vector2 endPos = rectTransform.anchoredPosition;
            rectTransform.anchoredPosition = startPos;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / duration);
                float smoothT = t * t * (3f - 2f * t);
                rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, smoothT);
                yield return null;
            }

            rectTransform.anchoredPosition = endPos;
        }

        public static IEnumerator SlideOutToBottom(RectTransform rectTransform, float duration = 0.5f, float offset = 500f)
        {
            Vector2 startPos = rectTransform.anchoredPosition;
            Vector2 endPos = rectTransform.anchoredPosition + new Vector2(0, -offset);
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / duration);
                float smoothT = t * t * (3f - 2f * t);
                rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, smoothT);
                yield return null;
            }

            rectTransform.anchoredPosition = endPos;
        }

        public static IEnumerator Pulse(Transform transform, float duration = 1f, float scaleMultiplier = 1.1f)
        {
            Vector3 originalScale = transform.localScale;
            Vector3 targetScale = originalScale * scaleMultiplier;
            float elapsedTime = 0f;

            while (elapsedTime < duration / 2)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / (duration / 2));
                float smoothT = Mathf.Sin(t * Mathf.PI);
                transform.localScale = Vector3.Lerp(originalScale, targetScale, smoothT);
                yield return null;
            }

            elapsedTime = 0f;
            while (elapsedTime < duration / 2)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / (duration / 2));
                float smoothT = Mathf.Sin(t * Mathf.PI);
                transform.localScale = Vector3.Lerp(targetScale, originalScale, smoothT);
                yield return null;
            }

            transform.localScale = originalScale;
        }

        public static IEnumerator ContinuousPulse(Transform transform, float interval = 2f, float scaleMultiplier = 1.05f)
        {
            while (true)
            {
                yield return Pulse(transform, interval, scaleMultiplier);
                yield return new WaitForSeconds(interval * 0.5f);
            }
        }

        public static IEnumerator ColorTransition(Graphic graphic, Color targetColor, float duration = 0.5f)
        {
            Color startColor = graphic.color;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / duration);
                graphic.color = Color.Lerp(startColor, targetColor, t);
                yield return null;
            }

            graphic.color = targetColor;
        }
    }
}
