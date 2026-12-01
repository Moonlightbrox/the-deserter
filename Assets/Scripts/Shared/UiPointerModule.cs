using UnityEngine;
using UnityEngine.InputSystem.UI;

namespace TheDeserter.Shared
{
    /// <summary>
    /// Makes sure the Input System UI module has pointer actions before it enables.
    /// This project uses Input System only, so StandaloneInputModule cannot drive UI.
    /// Awake runs before OnEnable on this object, which is when the module hooks actions.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("The Deserter/UI Pointer Module")]
    [DefaultExecutionOrder(-100)]
    public sealed class UiPointerModule : MonoBehaviour
    {
        void Awake()
        {
            var module = GetComponent<InputSystemUIInputModule>();
            if (module == null)
                module = gameObject.AddComponent<InputSystemUIInputModule>();

            if (NeedsActions(module))
                module.AssignDefaultActions();
        }

        static bool NeedsActions(InputSystemUIInputModule module)
        {
            return module.point == null
                || module.point.action == null
                || module.leftClick == null
                || module.leftClick.action == null;
        }
    }
}
