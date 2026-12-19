using UnityEngine;

namespace PlayerSystem
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "Player/Stats")]
    public class PlayerData : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField, Tooltip("Base movement speed in units per second. Not currently used.")]
        private float moveSpeed = 8f;

        [SerializeField, Tooltip("Rigidbody2D mass, used in collisions. Does not affect acceleration or deceleration.")]
        private float mass = 1f;

        [SerializeField, Tooltip("Speed gained while holding a direction, in units per second squared.")]
        private float acceleration = 8f;

        [SerializeField, Tooltip("Speed lost while not holding a direction, in units per second squared.")]
        private float deceleration = 4f;

        [SerializeField, Tooltip("The top speed in units per second that your thruster can get you to.")]
        private float softVelocity = 30f;

        [SerializeField, Tooltip("Top speed in units per second.")]
        private float maxVelocity = 80f;

        [SerializeField, Tooltip("Impulse applied when moving from a standstill. Not currently used.")]
        private float impulse = 20f;

        public float MoveSpeed => moveSpeed;
        public float Mass => mass;
        public float Acceleration => acceleration;
        public float Deceleration => deceleration;
        public float SoftVelocity => softVelocity;
        public float MaxVelocity => maxVelocity;
        public float Impulse => impulse;

        [Header("Velocity States")]
        [SerializeField, Range(0.5f, 1f), Tooltip("Fraction of maxVelocity at which the player counts as at terminal velocity.")]
        private float terminalVelocityThreshold = 0.97f;

        public float TerminalVelocityThreshold => terminalVelocityThreshold;

        /// <summary>At or above softVelocity.</summary>
        public bool IsEscapeVelocity(float speed) => speed >= softVelocity;

        /// <summary>At (or within terminalVelocityThreshold of) maxVelocity.</summary>
        public bool IsTerminalVelocity(float speed) => speed >= maxVelocity * terminalVelocityThreshold;

        [Header("Boss Contact")]
        [SerializeField, Tooltip("Damage the player takes when touching the boss below escape velocity.")]
        private float bossContactDamage = 1f;

        [SerializeField, Tooltip("Speed the player is knocked away at after touching the boss. Ramming bounces are never slower than this.")]
        private float bossBounceSpeed = 35f;

        [SerializeField, Tooltip("Seconds after touching the boss during which movement input and braking are ignored, so the knockback can't be cancelled.")]
        private float bossKnockbackTime = 0.3f;

        [SerializeField, Tooltip("Damage dealt to the boss when ramming it at escape velocity.")]
        private float bossRamDamage = 10f;

        [SerializeField, Tooltip("Speed lost when ramming the boss at escape velocity, in units per second.")]
        private float bossRamSpeedLoss = 30f;

        public float BossContactDamage => bossContactDamage;
        public float BossBounceSpeed => bossBounceSpeed;
        public float BossKnockbackTime => bossKnockbackTime;
        public float BossRamDamage => bossRamDamage;
        public float BossRamSpeedLoss => bossRamSpeedLoss;

        [Header("Health")]
        [SerializeField, Tooltip("Health the player starts with.")]
        private float maxHealth = 3f;

        [SerializeField, Tooltip("Health to restore when reviving the player.")]
        private float reviveHealth = 1f;

        [SerializeField, Tooltip("Duration of invincibility frames after taking damage, in seconds.")]
        private float iframeDuration;

        [SerializeField, Tooltip("Speed lost when taking damage, in units per second.")]
        private float damageSpeedDecrease;

        public float MaxHealth => maxHealth;
        public float ReviveHealth => reviveHealth;
        public float IframeDuration => iframeDuration;
        public float DamageSpeedDecrease => damageSpeedDecrease;

        [Header("Ghost Stats")]
        [SerializeField, Tooltip("Base ghost speed before any deaths, in units per second.")]
        private float baseGhostSpeed;

        [SerializeField, Tooltip("Increase in ghost speed per death, in units per second.")]
        private float deathSpeedIncrease;

        public float BaseGhostSpeed => baseGhostSpeed;
        public float DeathSpeedIncrease => deathSpeedIncrease;
    }
}