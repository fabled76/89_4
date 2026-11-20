using UnityEngine;
using UnityEngine.InputSystem;

namespace DeadAir
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class PlayerController2D : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float moveSpeed = 4f;
        private Rigidbody2D body;
        private InputAction move;
        private bool hasMotionOverride;
        private float motionVelocity;
        public float HorizontalInput => isActiveAndEnabled && move != null ? move.ReadValue<float>() : 0;
        // Optional local animation driver; existing scenes retain their original input/physics path.
        public void SetMotionVelocity(float velocity) { hasMotionOverride = true; motionVelocity = velocity; }
        public void ClearMotionVelocity() => hasMotionOverride = false;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            move = new InputAction("Walk", InputActionType.Value);
            move.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
        }

        private void OnEnable() => move.Enable();
        private void FixedUpdate()
        {
            // Preserve vertical physics; walking never teleports through a wall.
            body.linearVelocity = new Vector2(hasMotionOverride ? motionVelocity : move.ReadValue<float>() * moveSpeed, body.linearVelocity.y);
        }

        private void OnDisable()
        {
            move.Disable();
            ClearMotionVelocity();
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        }

        private void OnDestroy() => move.Dispose();
    }
}
