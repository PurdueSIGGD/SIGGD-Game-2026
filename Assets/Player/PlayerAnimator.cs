using PlayerSystem;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    public GameObject Booster;
    private Animator animator;
    private Rigidbody2D rb;
    
    private static readonly int CharVelocityHash = Animator.StringToHash("CharVelocity");
    private PlayerInputHandler input;
    private readonly Vector2 zero = new Vector2(0, 0);

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInputHandler>();
    }

    void Update()
    {
        if (input.Move != zero) {
            animator.SetBool("MoveInHeldDown", true);
            Booster.SetActive(true);
            // Debug.Log("input.Move != Vector2(0,0)");
        } else {
            animator.SetBool("MoveInHeldDown", false);
            Booster.SetActive(false);
            // Debug.Log("input.Move == Vector2(0,0)");
        }
        animator.SetFloat(CharVelocityHash, rb.linearVelocity.magnitude);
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

