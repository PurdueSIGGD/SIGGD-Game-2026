using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using System.Linq;
using System.Collections.Generic;
using Extensions.Singleton;
using PlayerSystem;

public class GenericBoss : Singleton<GenericBoss>, IDamageable
{
    [SerializeField] private BossData bossData;
    public UnityEvent<DamageContext> OnBossTakeDamage;
    public UnityEvent<DamageContext> OnBossDeath;

    /// <summary>
    /// Stores the current phase (index into PhaseHealthBoundries).
    /// </summary>
    public int CurrentPhase = 0;
    private BossAttack lastAttack = null;

    [ShowInInspector, ReadOnly] public float CurrentHealth { get; private set; }
    [ShowInInspector, ReadOnly] public float MaxHealth { get; private set; }
    [ShowInInspector, ReadOnly] public bool IsAlive { get; private set; } = true;

    [SerializeField] public int bossSectionsCount;
    [SerializeField] private BossSection bossSectionPrefab;
    [SerializeField] private float xOffset;
    [SerializeField] private float yOffset;
    [SerializeField] private List<BossSection> sectionList = new();
    [SerializeField] private List<BossFirePoint> firePointList = new();
    public Vector2 sectionSize; // stored at x, y
    [SerializeField] private int maxAttacksPerSection; // Only Valid 0-(num of fire points per section) (don't choose 0; boss won't attack)

    [SerializeField] private float playerCooldown;

    private float playerHitCooldown = 0.15f;
    private readonly Dictionary<Player, float> lastPlayerHitTime = new();

    /// <summary>
    /// Applies damage done to boss and updates related parts (i.e. health, phase, death)
    /// </summary>
    /// <param name="context">Information about the damage done (i.e. damage amount, attacker, victim)</param>
    public void TakeDamage(DamageContext context)
    {
        // in case you think damage is broken because its not updating live in the inspector. click on something else then click back on boss to see the update

        if (IsAlive) AudioManager.PlayOneShot(AudioEvents.Sound_Effects.Boss_1.Boss_1_Hurt);

        CurrentHealth -= context.DamageAmount;
        OnBossTakeDamage?.Invoke(context);

        for (; CurrentPhase < bossData.PhaseHealthBoundaries.Length-1 && CurrentHealth < bossData.PhaseHealthBoundaries[CurrentPhase+1]; CurrentPhase++) {}

        if (CurrentHealth <= 0)
        {
            IsAlive = false;
            OnBossDeath?.Invoke(context);
        }
    }

    private BossAttack CalculateRandomBossAttack()
    {
        AttackPercents[] list = bossData.AttackPercentList;

        uint WeightOf(AttackPercents c, bool excludeLast) =>
            c == null || c.Attack == null || (excludeLast && c.Attack == lastAttack) ? 0u : c.ChanceWeights[CurrentPhase];

        uint total = 0;
        foreach (AttackPercents c in list) total += WeightOf(c, true);

        // only one attack is available this phase: allow repeating it
        bool excludeLast = total > 0;
        if (!excludeLast)
        {
            foreach (AttackPercents c in list) total += WeightOf(c, false);
        }
        if (total == 0)
        {
            Debug.LogError("GenericBoss: no attacks with weight > 0 in phase " + CurrentPhase);
            return null;
        }

        int roll = Random.Range(0, (int)total);
        foreach (AttackPercents c in list)
        {
            int w = (int)WeightOf(c, excludeLast);
            if (roll < w)
            {
                lastAttack = c.Attack;
                return c.Attack;
            }
            roll -= w;
        }
        return null;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        HandleCollision(collision);
    }

    /// <summary>
    /// Resolves something hitting the boss. Called for the boss's own collider and, through
    /// BossSection, for each section's collider. Players are handled by HandlePlayerContact;
    /// anything else that hits the boss's own collider fast enough damages it.
    /// </summary>
    public void HandleCollision(Collision2D collision) {
        Player player = collision.collider.GetComponentInParent<Player>();
        if (player != null) {
            HandlePlayerContact(player, collision);
            return;
        }
        // Non-player hits on sections keep their old behaviour (no damage).
        if (collision.otherCollider.gameObject != gameObject) return;

        float impactSpeed = collision.relativeVelocity.magnitude;

        if (impactSpeed > bossData.SpeedDamageThreshold) {
            float damageAmount = impactSpeed * bossData.DamageMultiplier;
            TakeDamage(new DamageContext {
                DamageAmount = damageAmount,
                Attacker = collision.gameObject,
                Victim = gameObject
            });
        }
    }

    /// <summary>
    /// Player contact, based on the player's speed at impact:
    ///  - below escape velocity (softVelocity): the player takes damage and is knocked away.
    ///  - at escape velocity: the boss takes damage, the player bounces off and loses some speed.
    ///  - at terminal velocity (maxVelocity): the boss dies instantly.
    /// Tuning values live in the player's PlayerData (Velocity States and Boss Contact).
    /// </summary>
    private void HandlePlayerContact(Player player, Collision2D collision) {
        if (!IsAlive || player.Health == null || !player.Health.IsAlive) return;
        PlayerController controller = player.Controller;
        PlayerData stats = controller != null ? controller.Stats : null;
        if (stats == null) return;

        if (lastPlayerHitTime.TryGetValue(player, out float lastHit) && Time.time - lastHit < playerHitCooldown) return;
        lastPlayerHitTime[player] = Time.time;

        // In the boss's callback the contact normal points toward the boss, so flip it.
        Vector2 away = collision.contactCount > 0
            ? -collision.GetContact(0).normal
            : ((Vector2)player.transform.position - (Vector2)collision.otherCollider.bounds.center).normalized;

        Vector2 impactVelocity = controller.PreStepVelocity;
        if (collision.relativeVelocity.sqrMagnitude > impactVelocity.sqrMagnitude) impactVelocity = collision.relativeVelocity;
        if (Vector2.Dot(impactVelocity, away) > 0f) impactVelocity = -impactVelocity; // point it into the boss
        float speed = impactVelocity.magnitude;

        string outcome;
        if (stats.IsTerminalVelocity(speed)) {
            // Instant kill: the player keeps their speed.
            TakeDamage(new DamageContext(Mathf.Max(CurrentHealth, 0f), player.gameObject, gameObject));
            controller.ApplyKnockback(BounceDirection(impactVelocity, away) * speed, stats.BossKnockbackTime);
            outcome = "terminal: boss killed";
        }
        else if (stats.IsEscapeVelocity(speed)) {
            TakeDamage(new DamageContext(stats.BossRamDamage, player.gameObject, gameObject));
            float bounceSpeed = Mathf.Max(speed - stats.BossRamSpeedLoss, stats.BossBounceSpeed);
            controller.ApplyKnockback(BounceDirection(impactVelocity, away) * bounceSpeed, stats.BossKnockbackTime);
            outcome = $"escape: boss took {stats.BossRamDamage}, bounce {bounceSpeed:0.#}";
        }
        else {
            player.Health.TakeDamage(new DamageContext(stats.BossContactDamage, gameObject, player.gameObject));
            if (player.Health.IsAlive) controller.ApplyKnockback(away * stats.BossBounceSpeed, stats.BossKnockbackTime);
            outcome = player.Health.IsAlive ? "slow: player hurt, knocked back" : "slow: player died";
        }

        if (DebugSettings.Instance != null && DebugSettings.Instance.EnableDebugMode) {
            Debug.Log($"[GenericBoss] player hit at speed {speed:0.#} -> {outcome}", this);
        }
    }

    // Reflect off the boss surface, making sure the result points away from it.
    private static Vector2 BounceDirection(Vector2 impactVelocity, Vector2 away) {
        Vector2 dir = Vector2.Reflect(impactVelocity, away).normalized;
        if (Vector2.Dot(dir, away) < 0.2f) dir = (dir + away).normalized;
        return dir == Vector2.zero ? away : dir;
    }

    void Start()
    {
        SpawnBoss(bossSectionPrefab, bossSectionsCount, xOffset, yOffset);
        
        Debug.Assert(bossData.PhaseHealthBoundaries.Length > 0, "Missing Full Health Phase");
        MaxHealth = bossData.PhaseHealthBoundaries[0];
        CurrentHealth = MaxHealth;
        //AttackLoop(this.GetCancellationTokenOnDestroy()).Forget();

        AudioManager.PlayTrack(bossData.BossSoundTrack);
    }

    private void Update()
    {
        AttackLoop();
    }

    /// <summary>
    /// Continuously loops through each player, finds a fire point that can attack them, 
    /// picks a random attack, and sets the cooldown for the section and player. Stops when the boss dies or is destroyed.
    /// </summary>
    private void AttackLoop()
    {
        if (IsAlive)
        {
            foreach (Player p in PlayerRegistry.Players)
            {
                // Does not attack a player that does not exist or is on cooldown
                if (p == null) continue;
                if (p.Controller.GetCooldown() > 0) continue;

                // Finds the closest fire point to the player on the boss section
                var firePoints = firePointList.OrderBy(obj => Vector3.Distance(p.transform.position, obj.transform.position));
                BossFirePoint firePoint = null;
                for (int i = 0; i < firePoints.Count(); i++)
                {
                    if (firePoints.ElementAt(i).GetCooldown() <= 0 && firePoints.ElementAt(i).GetBossSection().GetPointsInUse() < maxAttacksPerSection) {
                        firePoint = firePoints.ElementAt(i);
                        break;
                    }
                }
                if (firePoint == null) continue;

                BossAttack attack = CalculateRandomBossAttack();
                if (attack == null) continue;
                p.Controller.SetCooldown(playerCooldown);
                firePoint.SetCooldown(attack.Cooldown);
                firePoint.GetBossSection().AddPoint();
                attack.Shoot(gameObject, firePoint.transform.position);
            }
        }
    }

    public void ResetHealth()
    {
        throw new System.NotImplementedException();
    }

    private void SpawnBoss(BossSection bossSectionPrefab, int segmentCount, float xOffset, float yOffset)
    {
        sectionList.Clear();

        SpriteRenderer sectionSR = bossSectionPrefab.GetComponent<SpriteRenderer>();
        sectionSize = sectionSR.bounds.size;

        // put all pieces of boss into scene together
        Vector3 sectionPosition = new Vector3(((-(sectionSize.x * segmentCount) / 2) - (sectionSize.x / 2)) + xOffset, -sectionSize.y + yOffset, 0);
        for (int i = 0; i < segmentCount; i++)
        {
            sectionPosition.x += sectionSize.x;

            // make section as a child of the boss object for easy accessing later
            BossSection section = Instantiate(bossSectionPrefab, transform);
            section.transform.SetPositionAndRotation(sectionPosition, Quaternion.identity);

            sectionList.Add(section);

            foreach(Transform child in section.transform)
            {
                firePointList.Add(child.gameObject.GetComponent<BossFirePoint>());
            }
        }
    }
}



