using UnityEngine;

namespace DeadAir
{
    // One pinned actor's six clips. No Animator framework or root-transform teleporting.
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(PlayerController2D))]
    public sealed class HomeCharacterController : MonoBehaviour
    {
        public enum MotionPhase { Idle, EntryTurn, EntryStep, Walk, ExitStep, ExitTurn }
        [SerializeField] private HomeCharacterMotion motion;
        [SerializeField] private SpriteRenderer visual;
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
        private void OnDisable() { if (movement != null) movement.ClearMotionVelocity(); }

        private HomeCharacterMotion.Clip Clip
        {
            get
            {
                switch (phase)
                {
                    case MotionPhase.EntryTurn: return motion.entryTurn;
                    case MotionPhase.EntryStep: return motion.entryStep;
                    case MotionPhase.Walk: return motion.walk;
                    case MotionPhase.ExitStep: return motion.exitStep;
                    case MotionPhase.ExitTurn: return motion.exitTurn;
                    default: return motion.idle;
                }
            }
        }
        private bool Translates => phase == MotionPhase.EntryStep || phase == MotionPhase.Walk || phase == MotionPhase.ExitStep;
        private void Enter(MotionPhase next) { phase = next; clock = 0; expectedTravel = 0; }

        private void FixedUpdate()
        {
            if (motion == null || visual == null) return;
            float dt = Time.fixedDeltaTime;
            float travelled = Mathf.Abs(body.position.x - previousX); previousX = body.position.x;
            if (!movement.isActiveAndEnabled)
            {
                movement.ClearMotionVelocity(); expectedTravel = 0; blockedSeconds = 0; blockedLatch = false;
                phase = MotionPhase.Idle; clock = Mathf.Repeat(clock + dt, motion.idle.Duration); return;
            }
            int requested = Mathf.Abs(movement.HorizontalInput) > .1f ? (int)Mathf.Sign(movement.HorizontalInput) : 0;
            if (requested < 0 && !motion.allowMirroredLeft) requested = 0;
            if (requested == 0 || requested != direction) blockedLatch = false;
            blockedSeconds = Translates && expectedTravel > .00001f && travelled < expectedTravel * .05f ? blockedSeconds + dt : 0;
            if (blockedSeconds > .12f)
            {
                blockedLatch = requested != 0; blockedSeconds = 0; Enter(MotionPhase.ExitTurn);
            }

            if (phase == MotionPhase.Idle)
            {
                clock = Mathf.Repeat(clock + dt, motion.idle.Duration);
                if (requested != 0 && !blockedLatch) { direction = requested; Enter(MotionPhase.EntryTurn); }
            }
            else if (!Translates)
            {
                clock += dt;
                if (clock >= Clip.Duration)
                    Enter(phase == MotionPhase.EntryTurn ? (requested == 0 ? MotionPhase.ExitTurn : MotionPhase.EntryStep) : MotionPhase.Idle);
            }
            else
            {
                if (phase == MotionPhase.Walk)
                    clock += travelled / (motion.walk.endRootMetres / motion.walk.Duration);
                else clock += dt * (expectedTravel > .00001f ? Mathf.Clamp01(travelled / expectedTravel) : 1);
                if (clock >= Clip.Duration - .00001f)
                {
                    if (phase == MotionPhase.EntryStep) Enter(requested == direction ? MotionPhase.Walk : MotionPhase.ExitStep);
                    else if (phase == MotionPhase.ExitStep) Enter(MotionPhase.ExitTurn);
                    else if (requested == direction) clock = Mathf.Repeat(clock, motion.walk.Duration);
                    else Enter(MotionPhase.ExitStep); // Source authors stops only at walk_00 boundaries.
                }
            }

            float velocity = 0;
            if (Translates)
            {
                velocity = phase == MotionPhase.Walk ? motion.walk.endRootMetres / motion.walk.Duration
                    : Mathf.Max(0, Clip.RootAt(clock + dt) - Clip.RootAt(clock)) / dt;
                velocity *= direction;
            }
            expectedTravel = Mathf.Abs(velocity) * dt;
            movement.SetMotionVelocity(velocity);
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
