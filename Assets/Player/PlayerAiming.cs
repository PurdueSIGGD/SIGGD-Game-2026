using PlayerSystem;
using UnityEngine;

/**
 * <summary>
 * Rotates a character's arm sprite toward where the player is aiming. The aim comes from the player's
 * PlayerInputHandler, so mouse players aim at the cursor and gamepad players aim with the right stick.
 * </summary>
 */
// run after PlayerAnimator (default order 0) so the body's facing flip is already applied this frame
[DefaultExecutionOrder(100)]
public class PlayerAiming : MonoBehaviour
{
    public bool CanLook = true;

    [SerializeField] private float spriteAngleOffset = 180f;
    //[SerializeField] private float rotateSmoothing = 1000f;

    public Vector2 AimDirection { get; private set; } = Vector2.right;

    private PlayerInputHandler input;

    [SerializeField] private Camera playerCamera;

    [Tooltip("Gun whose fire point should line up with the cursor. Leave empty to find one on this object or its children.")]
    [SerializeField] private PrimaryGun gun;

    void Awake()
    {
        input = GetComponentInParent<PlayerInputHandler>();
        if (gun == null) gun = GetComponentInChildren<PrimaryGun>();
    }

    void LateUpdate()
    {
        if (!CanLook) return;

        RotatePlayerArm(input.GetAimDirection(transform.position, playerCamera));
    }

    private void RotatePlayerArm(Vector2 direction)
    {
        // Rotate in the parent's space so the arm stays correct while the body is flipped.
        AimDirection = transform.parent.InverseTransformDirection(direction);

        float aimAngle = Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg;

        if (TryGetFirePointAngle(out float firePointAngle))
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, aimAngle - firePointAngle);
            return;
        }

        transform.localRotation = Quaternion.Euler(0f, 0f, aimAngle + spriteAngleOffset);
    }

    private bool TryGetFirePointAngle(out float angle)
    {
        angle = 0f;
        if (gun == null || gun.FirePoint == null || gun.FirePoint == transform) return false;

        Vector3 offset = transform.parent.InverseTransformPoint(gun.FirePoint.position) - transform.localPosition;
        // undo the arm's current rotation so the result doesn't depend on last frame's aim
        offset = Quaternion.Inverse(transform.localRotation) * offset;

        if (((Vector2)offset).sqrMagnitude < 0.0001f) return false;
        angle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
        return true;
    }
}