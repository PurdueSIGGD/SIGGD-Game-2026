using System.Collections.Generic;
using UnityEngine;
using PlayerSystem;

[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private PlayerInputHandler input;
    private PlayerHealth health;
    private PrimaryGun gun;

    /// <summary>
    /// Parts hidden while the player is curled into a ball to brake (the arms and the held weapon).
    /// </summary>
    [SerializeField] private Transform[] hideWhileBraking;

    private bool isBraking;
    private readonly List<SpriteRenderer> hiddenRenderers = new();

    private static readonly int CharVelocityHash = Animator.StringToHash("CharVelocity");
    private static readonly int BrakingHash = Animator.StringToHash("Braking");
    private static readonly int ShootHash = Animator.StringToHash("Shoot");

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInputHandler>();
        health = GetComponent<PlayerHealth>();
        gun = GetComponentInChildren<PrimaryGun>(true);
    }

    void OnEnable()
    {
        if (gun != null) gun.Fired += OnGunFired;
    }

    // Each shot restarts the arm's shoot animation (the "Arm" animator layer).
    private void OnGunFired()
    {
        animator.SetTrigger(ShootHash);
    }

    void Update()
    {
        animator.SetFloat(CharVelocityHash, rb.linearVelocity.magnitude);

        bool braking = input != null && input.IsBrakeHeld && (health == null || health.IsAlive);
        if (braking != isBraking)
        {
            isBraking = braking;
            animator.SetBool(BrakingHash, braking);
            SetBrakeHidden(braking);
        }
    }

    void OnDisable()
    {
        if (gun != null) gun.Fired -= OnGunFired;
        if (isBraking)
        {
            isBraking = false;
            SetBrakeHidden(false);
        }
    }

    // Hides the arms and weapon while braking, and shows again only the renderers it hid.
    private void SetBrakeHidden(bool hide)
    {
        if (hide)
        {
            hiddenRenderers.Clear();
            foreach (Transform part in hideWhileBraking)
            {
                if (part == null) continue;
                foreach (SpriteRenderer sr in part.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (!sr.enabled) continue;
                    sr.enabled = false;
                    hiddenRenderers.Add(sr);
                }
            }
        }
        else
        {
            foreach (SpriteRenderer sr in hiddenRenderers)
            {
                if (sr != null) sr.enabled = true;
            }
            hiddenRenderers.Clear();
        }
    }

    void LateUpdate()
    {
        if (rb.linearVelocityX < 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (rb.linearVelocityX > 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }

    }
}
