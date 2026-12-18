using PlayerSystem;
using UnityEngine;
using Sirenix.OdinInspector;

public class Asteroid : MonoBehaviour, IDamageable
{
    // FOR TESTING PURPOSES ONLY
    [SerializeField] private float speed = 2f;

    private Rigidbody2D rb;
    private Vector2 startPos;

    [ShowInInspector, ReadOnly] public float CurrentHealth { get; private set; }
    [ShowInInspector, ReadOnly] public float MaxHealth { get; private set; }
    [ShowInInspector, ReadOnly] public bool IsAlive { get; private set; } = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        startPos = rb.position;
        rb.linearVelocity = Random.insideUnitCircle.normalized * speed;

        MaxHealth = 1; // i hate it here
        CurrentHealth = MaxHealth;
    }

    void FixedUpdate()
    {
        /*
        if ((startPos - rb.position).magnitude > 20f)
        {
            // Destroy(gameObject);
        }
        */
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(Tags.Player))
        {
            collision.collider.GetComponent<IDamageable>()?.TakeDamage(new DamageContext
            {
                DamageAmount = 1f,
                Attacker = gameObject,
                Victim = collision.otherCollider.gameObject
            });
        }
        // if (collision.collider.CompareTag("bullet"))
        // {
        //     Destroy(collision.otherCollider.gameObject)
        // }
        Destroy(gameObject);
    }

    public void TakeDamage(DamageContext context)
    {
        CurrentHealth -= context.DamageAmount;

        if (CurrentHealth < 0)
        {
            IsAlive = false;
            Destroy(gameObject);
        }
    }

    public void ResetHealth()
    {
        CurrentHealth = MaxHealth;
    }
}
