using System.Collections;
using UnityEngine;

namespace TheDeserter.Shared
{
    /// <summary>
    /// Fades a full-screen overlay from opaque to clear when the scene starts.
    /// CityHub uses this so the handoff from the intro's fade-to-black stays continuous.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("The Deserter/Scene Fade In")]
    public sealed class SceneFadeIn : MonoBehaviour
    {
        [SerializeField] CanvasGroup overlay;
        [SerializeField, Min(0f)] float duration = 0.6f;

        void Awake()
        {
            if (overlay == null)
                return;

            overlay.alpha = 1f;
            overlay.blocksRaycasts = false;
            overlay.interactable = false;
        }

        IEnumerator Start()
        {
            if (overlay == null)
                yield break;

            float seconds = duration < 0.01f ? 0.01f : duration;
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / seconds));
                overlay.alpha = 1f - t;
                yield return null;
            }

            overlay.alpha = 0f;
            overlay.gameObject.SetActive(false);
        }
    }
}
