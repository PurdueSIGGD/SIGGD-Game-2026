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
    [SerializeField] private BossSection bossSectionPrefab;
    [SerializeField] private float xOffset;
    [SerializeField] private float yOffset;
    [SerializeField] private List<BossSection> sectionList = new();
    private Vector2 sectionSize; // stored at x, y
    [SerializeField] private int maxAttacksPerSection; // Only Valid 0-(num of fire points per section) (don't choose 0; boss won't attack)

    [SerializeField] private float playerCooldown;

    /// <summary>
    /// Applies damage done to boss and updates related parts (i.e. health, phase, death)
    /// </summary>
    /// <param name="context">Information about the damage done (i.e. damage amount, attacker, victim)</param>
    public void TakeDamage(DamageContext context)
    {
        // in case you think damage is broken because its not updating live in the inspector. click on something else then click back on boss to see the update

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
                
                // Creates a list of boss sections based on how close they are from the player and finds the closest on with fire points available
                var sections = sectionList.OrderBy(obj => Vector3.Distance(p.transform.position, obj.transform.position));
                BossSection closest = null;
                for (int i = 0; i < sections.Count(); i++)
                {
                    if (sections.ElementAt(i).GetPointsInUse() < maxAttacksPerSection)
                    {
                        closest = sections.ElementAt(i);
                        break;
                    }
                }
                if (closest == null) continue;

                // Finds the closest fire point to the player on the boss section
                var firePoints = closest.transform.Cast<Transform>().Select(t => t.gameObject).ToList().OrderBy(obj => Vector3.Distance(p.transform.position, obj.transform.position));
                GameObject firePoint = null;
                for (int i = 0; i < firePoints.Count(); i++)
                {
                    if (firePoints.ElementAt(i).GetComponent<BossFirePoint>().GetCooldown() <= 0) {
                        firePoint = firePoints.ElementAt(i);
                        break;
                    }
                }

                BossAttack attack = CalculateRandomBossAttack();
                if (attack == null) continue;
                p.Controller.SetCooldown(playerCooldown);
                firePoint.GetComponent<BossFirePoint>().SetCooldown(attack.Cooldown);
                closest.AddPoint();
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
        }
    }
}



