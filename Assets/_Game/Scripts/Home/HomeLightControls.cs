using DeadAir.Studies;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DeadAir
{
    // Local review switches; independent of the story's portable radio and F1 language panel.
    public sealed class HomeLightControls : MonoBehaviour
    {
        [SerializeField] private LabLightField field;
        private void Update()
        {
            var keys = Keyboard.current;
            if (keys == null || field == null) return;
            if (keys.f5Key.wasPressedThisFrame) field.warm.isOn = !field.warm.isOn;
            if (keys.f6Key.wasPressedThisFrame) field.neon.isOn = !field.neon.isOn;
        }
    }
}
