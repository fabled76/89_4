using Game894.Studies;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game894
{
    // Local review switches; independent of the story's portable radio and F1 language panel.
    public sealed class HomeLightControls : MonoBehaviour
    {
        [SerializeField] private LabLightField field;
        [SerializeField] private HomeLightSource primary, secondary, tertiary;
        private void Update()
        {
            var keys = Keyboard.current;
            if (keys == null) return;
            if (primary != null)
            {
                if (keys.f5Key.wasPressedThisFrame) primary.isOn = !primary.isOn;
                if (keys.f6Key.wasPressedThisFrame && secondary != null) secondary.isOn = !secondary.isOn;
                if (keys.f7Key.wasPressedThisFrame && tertiary != null) tertiary.isOn = !tertiary.isOn;
                return;
            }
            if (field == null || !field.isActiveAndEnabled) return;
            if (keys.f5Key.wasPressedThisFrame) field.warm.isOn = !field.warm.isOn;
            if (keys.f6Key.wasPressedThisFrame) field.neon.isOn = !field.neon.isOn;
        }
    }
}
