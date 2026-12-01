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

    [SerializeField] private int bossSectionsCount;
    [SerializeField] private GameObject bossSectionPrefab;
    [SerializeField] private float xOffset;
    [SerializeField] private float yOffset;
    [SerializeField] private List<GameObject> sectionList = new();
    private Vector2 sectionSize; // stored at x, y

    /// <summary>
    /// Applies damage done to boss and updates related parts (i.e. health, phase, death)
    /// </summary>
    /// <param name="context">Information about the damage done (i.e. damage amount, attacker, victim)</param>
    public void TakeDamage(DamageContext context)
    {
        // TODO: check who dealt damage and if they're elegible to deal damage
        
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
    void Start()
    {
        SpawnBoss(bossSectionPrefab, bossSectionsCount, xOffset, yOffset);
        
        Debug.Assert(bossData.PhaseHealthBoundaries.Length > 0, "Missing Full Health Phase");
        MaxHealth = bossData.PhaseHealthBoundaries[0];
        CurrentHealth = MaxHealth;
        AttackLoop(this.GetCancellationTokenOnDestroy()).Forget();

        AudioManager.PlayTrack(bossData.BossSoundTrack);
    }

    private async UniTask AttackAll(CancellationToken token)
    {
        // check all players positions every frame and call subsections to do attacks?
        foreach (Player p in PlayerRegistry.Players)
        {
            if (p == null) continue;
            var closest = sectionList.OrderBy(obj => Vector3.Distance(p.transform.position, obj.transform.position)).FirstOrDefault();
            var firePoint = closest.transform.Cast<Transform>().Select(t => t.gameObject).ToList().OrderBy(obj => Vector3.Distance(p.transform.position, obj.transform.position)).FirstOrDefault();
            BossAttack attack = CalculateRandomBossAttack();
            if (attack == null) continue;
            await attack.Shoot(gameObject, firePoint.transform.position).AttachExternalCancellation(token);
        }
    }

    /// <summary>
    /// Continuously picks a random attack, waits for it to finish firing, then waits
    /// that attack's cooldown before the next one. Stops when the boss dies or is destroyed.
    /// </summary>
    private async UniTaskVoid AttackLoop(CancellationToken token)
    {
        while (IsAlive && !token.IsCancellationRequested)
        {
            //BossAttack attack = CalculateRandomBossAttack();
            //if (attack == null) return;
            //await attack.Shoot(gameObject, transform.position).AttachExternalCancellation(token);
            await AttackAll(token).AttachExternalCancellation(token);
            //await UniTask.Delay(Mathf.FloorToInt(attack.Cooldown * 1000), cancellationToken: token);
            //Temporary 2000: until individual cooldowns
            await UniTask.Delay(Mathf.FloorToInt(2000), cancellationToken: token);
        }
    }

    public void ResetHealth()
    {
        throw new System.NotImplementedException();
    }

    private void SpawnBoss(GameObject bossSectionPrefab, int segmentCount, float xOffset, float yOffset)
    {
        sectionList.Clear();

        SpriteRenderer sectionSR = bossSectionPrefab.GetComponent<SpriteRenderer>();
        sectionSize = sectionSR.bounds.size;

        // put all pieces of boss into scene together
        Vector3 sectionPosition = new Vector3(((-(sectionSize.x * segmentCount) / 2) - (sectionSize.x / 2)) + xOffset, -sectionSize.y + yOffset, 0);
        for (int i = 0; i < segmentCount; i++)
        {
            sectionPosition.x += sectionSize.x;
            GameObject section = Instantiate(bossSectionPrefab, sectionPosition, Quaternion.identity);
            sectionList.Add(section);
        }
    }
}



