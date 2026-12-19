using UnityEngine;

public class BossSection : MonoBehaviour, IDamageable
{
    private int pointsInUse = 0;

    // ! none of these are needed or used in here the GenericBoss.cs holds the overall boss health (for now)
    public float CurrentHealth { get; private set; }
    public float MaxHealth { get; private set; }
    public bool IsAlive { get; private set; }

    private GenericBoss bossScript;

    public void Awake()
    {
        bossScript = GetComponentInParent<GenericBoss>();
        if (bossScript == null)
        {
            Debug.LogError("section cant find boss script");
        }
    }

    public void AddPoint()
    {
        pointsInUse++;
    }

    public void RemovePoint()
    {
        pointsInUse--;
    }

    public int GetPointsInUse()
    {
        return pointsInUse;
    }

    // pass player contact up to the boss, which resolves it based on the player's velocity
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (bossScript != null)
        {
            bossScript.HandleCollision(collision);
        }
    }

    // pass damage context up to boss head to get boss to take damage
    public void TakeDamage(DamageContext context)
    {
        if (bossScript != null)
        {
            bossScript.TakeDamage(context);
        }
    }

    public void ResetHealth()
    {
        // just needed for the interface
    }
}

