using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace TheDeserter.Intro
{
    /// <summary>
    /// Advances the intro on a press anywhere. Pointer events cover the UI path.
    /// Mouse, pen, and touch are also read from the Input System so a tap still
    /// registers if the EventSystem module has no actions yet. There is no skip control.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("The Deserter/Intro Advance Input")]
    public sealed class IntroAdvanceInput : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] IntroController controller;

        void Awake()
        {
            if (controller == null)
                controller = GetComponentInParent<IntroController>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (controller != null)
                controller.RequestAdvance();
        }

        void Update()
        {
            if (controller == null || !PressedThisFrame())
                return;

            controller.RequestAdvance();
        }

        static bool PressedThisFrame()
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                return true;

            if (Pen.current != null && Pen.current.tip.wasPressedThisFrame)
                return true;

            Touchscreen screen = Touchscreen.current;
            return screen != null && screen.primaryTouch.press.wasPressedThisFrame;
        }
    }
}
