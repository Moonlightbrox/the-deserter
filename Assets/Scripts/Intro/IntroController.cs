using System.Collections;
using TheDeserter.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheDeserter.Intro
{
    /// <summary>
    /// Plays <see cref="IntroSequenceData"/>: timed stills, a bottom progress bar,
    /// tap-to-advance, and fades between frames and into the next scene.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("The Deserter/Intro Controller")]
    public sealed class IntroController : MonoBehaviour
    {
        [Header("Sequence")]
        [SerializeField] IntroSequenceData sequence;

        [Header("View")]
        [SerializeField] Image artwork;
        [SerializeField] AspectRatioFitter artworkFitter;
        [SerializeField] TMP_Text caption;
        [SerializeField] Text legacyCaption;
        [SerializeField] Image progressFill;
        [SerializeField] CanvasGroup fadeOverlay;

        [Header("Timing")]
        [Tooltip("Fade between frames, and the fade to black before the next scene.")]
        [SerializeField, Min(0f)] float fadeSeconds = 0.6f;
        [SerializeField] string nextSceneName = SceneNames.CityHub;

        bool acceptingInput;
        bool advanceRequested;
        Coroutine routine;

        void Awake()
        {
            if (fadeOverlay != null)
            {
                fadeOverlay.alpha = 1f;
                fadeOverlay.blocksRaycasts = false;
                fadeOverlay.interactable = false;
            }

            SetProgress(0f);
        }

        void Start()
        {
            routine = StartCoroutine(Play());
        }

        void OnDisable()
        {
            if (routine == null)
                return;

            StopCoroutine(routine);
            routine = null;
            acceptingInput = false;
        }

        /// <summary>
        /// Ends the current still early. Presses during a fade are ignored.
        /// </summary>
        public void RequestAdvance()
        {
            if (!acceptingInput)
                return;

            advanceRequested = true;
        }

        IEnumerator Play()
        {
            if (sequence == null || sequence.FrameCount == 0)
            {
                Debug.LogError("[The Deserter] IntroSequenceData is missing or has no frames.");
                yield break;
            }

            Canvas.ForceUpdateCanvases();
            if (artwork != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(artwork.rectTransform);
            ApplyFrame(0);
            SetProgress(0f);
            yield return Fade(1f, 0f);

            for (int index = 0; index < sequence.FrameCount; index++)
            {
                if (index > 0)
                {
                    yield return Fade(0f, 1f);
                    ApplyFrame(index);
                    SetProgress(0f);
                    yield return Fade(1f, 0f);
                }

                advanceRequested = false;
                acceptingInput = true;
                float duration = DurationOf(index);
                float elapsed = 0f;
                while (elapsed < duration && !advanceRequested)
                {
                    elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
                    SetProgress(elapsed / duration);
                    yield return null;
                }

                acceptingInput = false;
                SetProgress(1f);
            }

            yield return Fade(0f, 1f);
            routine = null;
            LoadNext();
        }

        float DurationOf(int index)
        {
            float seconds = sequence.GetFrame(index).durationSeconds;
            if (seconds < 0.1f)
                return IntroFrame.DefaultDurationSeconds;

            return seconds;
        }

        void ApplyFrame(int index)
        {
            IntroFrame frame = sequence.GetFrame(index);
            if (artwork != null)
            {
                artwork.sprite = frame.image;
                artwork.color = frame.image == null
                    ? new Color(0.12f, 0.14f, 0.16f, 1f)
                    : Color.white;
                artwork.enabled = true;
            }

            if (artworkFitter != null && frame.image != null && frame.image.rect.height > 0.01f)
                artworkFitter.aspectRatio = frame.image.rect.width / frame.image.rect.height;

            string value = frame.caption ?? string.Empty;
            if (caption != null)
                caption.text = value;
            if (legacyCaption != null)
                legacyCaption.text = value;
        }

        void SetProgress(float value)
        {
            if (progressFill != null)
                progressFill.fillAmount = Mathf.Clamp01(value);
        }

        IEnumerator Fade(float from, float to)
        {
            if (fadeOverlay == null)
                yield break;

            if (fadeSeconds <= 0.001f)
            {
                fadeOverlay.alpha = to;
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < fadeSeconds)
            {
                elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fadeSeconds));
                fadeOverlay.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }

            fadeOverlay.alpha = to;
        }

        void LoadNext()
        {
            string sceneName = string.IsNullOrWhiteSpace(nextSceneName)
                ? SceneNames.CityHub
                : nextSceneName;

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError(
                    "[The Deserter] Cannot load '" + sceneName
                    + "'. Add it to Build Settings with The Deserter/Setup Intro Scene.");
                return;
            }

            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
    }
}
