using FMOD.Studio;
using UnityEngine;

namespace PlayerSystem
{
    [RequireComponent(typeof(PlayerHealth), typeof(PlayerInputHandler))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerData stats;
        [SerializeField] private Rigidbody2D rb;
        private PlayerHealth playerHealth;
        private PlayerInputHandler input;
        private Vector2 currentInputVector;

        private float storedSpeed = 0f;
        private bool stopHeld = false;
        private int launchStep = 0;
        private bool hadLastInput = false;
        private float cooldown = 0f;
        private float knockbackTimer = 0f;

        public PlayerData Stats => stats;

        /// <summary>
        /// Velocity at the start of the last FixedUpdate, before the physics step. Collision callbacks
        /// run after the solver has already stopped the player, so use this for impact speed.
        /// </summary>
        public Vector2 PreStepVelocity { get; private set; }

        [Tooltip("Collisions slower than this (relative speed) make no impact sound.")]
        [SerializeField] private float impactSoundMinSpeed = 2f;

        // looping sound instances
        private EventInstance jetpackIdleLoop;
        private EventInstance brakingLoop;

        // Variables needed initialized in Awake
        void Awake()
        {
            // Fallback: If not assigned in Inspector, grab the attached Rigidbody2D automatically
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            playerHealth = GetComponent<PlayerHealth>();
            input = GetComponent<PlayerInputHandler>();

            rb.linearDamping = 0f; // set to zero currently because of space
            rb.mass = stats.Mass; // from PlayerData.cs
        }

        // Update is called once per frame
        void Update()
        {
            if (!playerHealth.IsAlive)
            {
                return;
            }
            currentInputVector = input.Move;

            if (input.WasBrakePressedThisFrame)
            {
                Brake();
                AudioManager.StopLoop(ref brakingLoop);
                brakingLoop = AudioManager.StartLoop(AudioEvents.Sound_Effects.Player.Movement.Jetpack.Braking, transform.position);
            }
            if (input.WasBrakeReleasedThisFrame)
            {
                launchStep = 8;
                AudioManager.StopLoop(ref brakingLoop);
            }
            stopHeld = input.IsBrakeHeld;

            currentInputVector = currentInputVector.normalized;

            if (cooldown > 0)
            {
                cooldown -= 1f * Time.deltaTime;
            }
        }

        private void OnDisable()
        {
            hadLastInput = false;
            currentInputVector = Vector2.zero;
            StopMovementLoops();
        }

        private void StopMovementLoops()
        {
            AudioManager.StopLoop(ref jetpackIdleLoop);
            AudioManager.StopLoop(ref brakingLoop);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.relativeVelocity.magnitude >= impactSoundMinSpeed)
            {
                AudioManager.PlayOneShot(AudioEvents.Sound_Effects.Player.Movement.Collisions.Impact_Sound,
                    collision.contactCount > 0 ? (Vector3)collision.GetContact(0).point : transform.position);
            }
        }

        private void FixedUpdate()
        {
            PreStepVelocity = rb.linearVelocity;

            if (!playerHealth.IsAlive)
            {
                return;
            }

            // While knocked back, movement input, braking and deceleration are ignored so the knockback carries.
            if (knockbackTimer > 0f)
            {
                knockbackTimer -= Time.fixedDeltaTime;
                return;
            }

            if (stopHeld)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            if (launchStep > 0)
            {
                if (currentInputVector.sqrMagnitude > 0.01f)
                {
                    rb.linearVelocity = currentInputVector * storedSpeed;
                    storedSpeed = 0f;
                    launchStep = 0;
                }
                launchStep--;
            }

            Vector2 velocity = rb.linearVelocity;
            bool hasInput = currentInputVector.sqrMagnitude > 0.01f;

            if (hasInput)
            {
                velocity = rb.linearVelocity;
                Vector2 curDir = velocity.normalized;
                if (velocity.sqrMagnitude > stats.SoftVelocity * stats.SoftVelocity) {
                    // Debug.Log(curDir);
                    if (Mathf.Abs(curDir.x) > Mathf.Abs(curDir.y)) {if (currentInputVector.x > 0 == curDir.x > 0) {currentInputVector.x = 0;}}
                    else {if (currentInputVector.y > 0 == curDir.y > 0) {currentInputVector.y = 0;}}
                }
                if (!hadLastInput && velocity.sqrMagnitude < 0.001f)
                {
                    rb.AddForce(currentInputVector * stats.Impulse, ForceMode2D.Impulse);
                }
                rb.AddForce(currentInputVector * stats.Acceleration, ForceMode2D.Force);

                if (!hadLastInput)
                {
                    // player started input movement, play jetpack starting sfx
                    AudioManager.PlayOneShot(AudioEvents.Sound_Effects.Player.Movement.Jetpack.Jetpack_Start);
                    // keep the jetpack humming while input is held
                    AudioManager.StopLoop(ref jetpackIdleLoop);
                    jetpackIdleLoop = AudioManager.StartLoop(AudioEvents.Sound_Effects.Player.Movement.Jetpack.Jetpack_Idle, transform.position);
                }
            }
            else if (velocity.sqrMagnitude > 0.0001f)
            {
                float maxStopForce = velocity.magnitude * rb.mass / Time.fixedDeltaTime;
                float backForce = Mathf.Min(stats.Deceleration * rb.mass, maxStopForce);
                rb.AddForce(-velocity.normalized * backForce);
            }

            if (!hasInput && hadLastInput)
            {
                // player stopped input movement, play jetpack ending sfx
                AudioManager.PlayOneShot(AudioEvents.Sound_Effects.Player.Movement.Jetpack.Jetpack_End);
                AudioManager.StopLoop(ref jetpackIdleLoop);
            }
            hadLastInput = hasInput;

            velocity = rb.linearVelocity;
            if (velocity.sqrMagnitude > stats.MaxVelocity * stats.MaxVelocity)
            {
                rb.linearVelocity = velocity.normalized * stats.MaxVelocity;
            }

        }

        /// <summary>
        /// Sets the player's velocity and ignores movement input and braking for controlLockTime seconds.
        /// </summary>
        public void ApplyKnockback(Vector2 velocity, float controlLockTime)
        {
            if (velocity.sqrMagnitude > stats.MaxVelocity * stats.MaxVelocity)
            {
                velocity = velocity.normalized * stats.MaxVelocity;
            }
            rb.linearVelocity = velocity;
            launchStep = 0;
            storedSpeed = 0f;
            knockbackTimer = controlLockTime;
        }

        /// <summary>
        /// Handles the player being damaged, reducing their speed.
        /// </summary>
        public void PlayerDamaged()
        {
            if (stopHeld || launchStep > 0)
            {
                storedSpeed = Mathf.Max(storedSpeed - stats.DamageSpeedDecrease, 0f);
            }
            else
            {
                if (stats.DamageSpeedDecrease * stats.DamageSpeedDecrease >= rb.linearVelocity.sqrMagnitude)
                {
                    rb.linearVelocity = Vector2.zero;
                }
                else
                {
                    rb.linearVelocity -= rb.linearVelocity.normalized * stats.DamageSpeedDecrease;
                }
            }
            // Implement iframe animations?
            // Apply displacement manually?
        }

        /// <summary>
        /// Stops all inputs and movement on player death.
        /// </summary>
        public void PlayerDeath()
        {
            rb.linearVelocity = Vector2.zero;
            storedSpeed = 0f;
            stopHeld = false;
            currentInputVector = Vector2.zero;
            hadLastInput = false;
            StopMovementLoops();
            input.DisableInput();
        }

        /// <summary>
        /// Re-enables inputs on player revive.
        /// </summary>
        public void PlayerRevive()
        {
            input.EnableInput();
        }

        // The instant brake system.
        void Brake()
        {
            float speed = rb.linearVelocity.magnitude;
            if (speed > 0.1f) storedSpeed = speed;
        }
        
        public float GetCooldown()
        {
            return cooldown;
        }

        public void SetCooldown(float cooldown)
        {
            this.cooldown = cooldown;
        }
    }
}
