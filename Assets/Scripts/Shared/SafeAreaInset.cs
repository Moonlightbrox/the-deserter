using UnityEngine;

namespace TheDeserter.Shared
{
    /// <summary>
    /// Adds the device safe area on top of the rect's authored offsets.
    /// Captions and the progress bar use this. Intro artwork stays full-bleed.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("The Deserter/Safe Area Inset")]
    public sealed class SafeAreaInset : MonoBehaviour
    {
        [SerializeField] bool applyLeft = true;
        [SerializeField] bool applyRight = true;
        [SerializeField] bool applyBottom = true;
        [SerializeField] bool applyTop;

        RectTransform rectTransform;
        Canvas rootCanvas;
        Vector2 authoredOffsetMin;
        Vector2 authoredOffsetMax;
        Vector2 authoredAnchoredPosition;
        Vector2 authoredSizeDelta;
        Rect appliedSafe;
        float appliedScale = -1f;
        bool captured;

        void OnEnable()
        {
            if (!Application.isPlaying)
                return;

            rectTransform = (RectTransform)transform;
            rootCanvas = GetComponentInParent<Canvas>();
            if (!captured)
            {
                authoredOffsetMin = rectTransform.offsetMin;
                authoredOffsetMax = rectTransform.offsetMax;
                authoredAnchoredPosition = rectTransform.anchoredPosition;
                authoredSizeDelta = rectTransform.sizeDelta;
                captured = true;
            }

            Apply();
        }

        void LateUpdate()
        {
            float scale = Scale();
            if (Screen.safeArea != appliedSafe || !Mathf.Approximately(scale, appliedScale))
                Apply();
        }

        void Apply()
        {
            if (rectTransform == null || Screen.width < 1 || Screen.height < 1)
                return;

            float scale = Scale();
            Rect safe = Screen.safeArea;
            float left = applyLeft ? safe.x / scale : 0f;
            float bottom = applyBottom ? safe.y / scale : 0f;
            float right = applyRight ? (Screen.width - safe.xMax) / scale : 0f;
            float top = applyTop ? (Screen.height - safe.yMax) / scale : 0f;

            bool stretchX = !Mathf.Approximately(rectTransform.anchorMin.x, rectTransform.anchorMax.x);
            bool stretchY = !Mathf.Approximately(rectTransform.anchorMin.y, rectTransform.anchorMax.y);
            Vector2 position = authoredAnchoredPosition;
            if (!stretchY)
            {
                if (rectTransform.anchorMin.y < 0.5f)
                    position.y += bottom;
                else
                    position.y -= top;
            }

            if (!stretchX)
            {
                if (rectTransform.anchorMin.x < 0.5f)
                    position.x += left;
                else
                    position.x -= right;
            }

            rectTransform.anchoredPosition = position;
            rectTransform.sizeDelta = authoredSizeDelta;

            if (stretchX || stretchY)
            {
                Vector2 offsetMin = rectTransform.offsetMin;
                Vector2 offsetMax = rectTransform.offsetMax;
                if (stretchX)
                {
                    offsetMin.x = authoredOffsetMin.x + left;
                    offsetMax.x = authoredOffsetMax.x - right;
                }

                if (stretchY)
                {
                    offsetMin.y = authoredOffsetMin.y + bottom;
                    offsetMax.y = authoredOffsetMax.y - top;
                }

                rectTransform.offsetMin = offsetMin;
                rectTransform.offsetMax = offsetMax;
            }

            appliedSafe = safe;
            appliedScale = scale;
        }

        float Scale()
        {
            if (rootCanvas == null)
                rootCanvas = GetComponentInParent<Canvas>();

            float scale = rootCanvas != null ? rootCanvas.scaleFactor : 1f;
            return scale < 0.001f ? 1f : scale;
        }
    }
}
