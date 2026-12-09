using PlayerSystem;
using UnityEditor.Callbacks;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //PlayerController.GetSpeedPhase(Player.linearVelocity);
    }

        private void OnTriggerEnter2D(Collider2D other)
    {
        int damage = 10;

        IDamageable damageable = other.GetComponent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(new DamageContext(damage, gameObject, other.gameObject));
        }

    }
}
