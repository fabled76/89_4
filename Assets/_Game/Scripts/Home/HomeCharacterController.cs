using UnityEngine;

namespace DeadAir
{
    // Physics owns movement; pinned clips follow actual travel and settle in place.
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(PlayerController2D))]
    public sealed class HomeCharacterController : MonoBehaviour
    {
        public enum MotionPhase { Idle, Walk, ExitTurn }
        [SerializeField] private HomeCharacterMotion motion;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField, Min(.05f), Tooltip("Walk frame cadence multiplier. Lower values slow the legs without changing movement speed.")]
        private float walkAnimationSpeed = .5f;
        private Rigidbody2D body;
        private PlayerController2D movement;
        private MotionPhase phase;
        private float clock, previousX, expectedTravel, blockedSeconds;
        private int direction = 1;
        private bool blockedLatch;
        public MotionPhase Phase => phase;
        public float ClipTime => clock;
        public bool Blocked => blockedLatch;

        private void Awake() { body = GetComponent<Rigidbody2D>(); movement = GetComponent<PlayerController2D>(); }
        private void OnEnable() { previousX = transform.position.x; phase = MotionPhase.Idle; clock = 0; expectedTravel = 0; }

        private HomeCharacterMotion.Clip Clip
        {
            get
            {
                switch (phase)
                {
                    case MotionPhase.Walk: return motion.walk;
                    case MotionPhase.ExitTurn: return motion.exitTurn;
                    default: return motion.idle;
                }
            }
        }
        private void Enter(MotionPhase next) { phase = next; clock = 0; }

        private void FixedUpdate()
        {
            if (motion == null || visual == null) return;
            float dt = Time.fixedDeltaTime;
            float travelled = Mathf.Abs(body.position.x - previousX);
            previousX = body.position.x;
            int requested = movement.isActiveAndEnabled && movement.MoveSpeed > 0
                && Mathf.Abs(movement.HorizontalInput) > .1f ? (int)Mathf.Sign(movement.HorizontalInput) : 0;
            bool changedDirection = requested != 0 && requested != direction;
            if (requested == 0 || changedDirection) { blockedLatch = false; blockedSeconds = 0; }
            else if (expectedTravel > .00001f && travelled < expectedTravel * .05f) blockedSeconds += dt;
            else blockedSeconds = 0;
            if (blockedSeconds > .12f) blockedLatch = true;

            if (requested != 0 && !blockedLatch)
            {
                direction = requested;
                bool starting = phase != MotionPhase.Walk || changedDirection;
                if (starting) Enter(MotionPhase.Walk);
                // The player owns velocity. Advance gait only by distance physics actually covered.
                float authoredSpeed = motion.walk.endRootMetres / motion.walk.Duration;
                clock = Mathf.Repeat(clock + (starting ? 0 : travelled / authoredSpeed * Mathf.Max(.05f, walkAnimationSpeed)), motion.walk.Duration);
            }
            else
            {
                if (phase == MotionPhase.Walk) Enter(MotionPhase.ExitTurn);
                clock += dt;
                if (phase == MotionPhase.ExitTurn && clock >= motion.exitTurn.Duration) Enter(MotionPhase.Idle);
                if (phase == MotionPhase.Idle) clock = Mathf.Repeat(clock, motion.idle.Duration);
            }
            expectedTravel = requested != 0 ? movement.MoveSpeed * dt : 0;
        }
        private void LateUpdate()
        {
            if (motion == null || visual == null) return;
            var sprite = Clip.At(clock);
            if (sprite != null) visual.sprite = sprite;
            // Mirror once through the visual transform. SpriteRenderer.flipX and the
            // shared field's vertex flip otherwise cancel each other in this renderer.
            visual.flipX = false;
            var scale = visual.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * direction;
            visual.transform.localScale = scale;
        }
    }
}
