using PlayerSystem;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// this script should be attatched to the player object! - ryan :P

public class PrimaryGun : MonoBehaviour
{
    public PrimaryWeapon Weapon;
    public Transform FirePoint;
    private Transform weaponHolderTransform;

    [SerializeField] private Transform armRotatePoint;
    [SerializeField] private GameObject curWeaponVisual;

    public Rigidbody2D PlayerBody;

    public event UnityAction Fired;

    public int CurrentAmmo;
    public bool IsReloading;
    public bool IsContinuouslyFiring;

    private float nextFireTime;
    private bool playedEmptySound;
    private float reloadAccumulator;
    private Coroutine reloadRoutine;
    private PlayerInputHandler input;

    private void Awake()
    {
        if (FirePoint == null) FirePoint = transform;
        if (PlayerBody == null) PlayerBody = GetComponent<Rigidbody2D>();

        input = GetComponentInParent<PlayerInputHandler>();

        weaponHolderTransform = gameObject.transform;
    }

    private void OnEnable()
    {
        // Always listen to both; the current weapon decides what a press does.
        // That way swapping between automatic and single-shot guns (shop, loadout menu) keeps working.
        input.FirePressed += OnFirePressed;
        input.FireReleased += OnFireReleased;
    }

    private void OnFirePressed()
    {
        if (Weapon != null && Weapon.AutomaticFiring) StartSustainedFire();
    }

    private void OnFireReleased()
    {
        if (Weapon == null) return;
        if (Weapon.AutomaticFiring) EndSustainedFire();
        else Fire();
    }

    private void Start()
    {
        if (Weapon != null)
        {
            CurrentAmmo = Weapon.AmmoCapacity;
            if (Weapon.FireSpeed == 0) {Weapon.FireSpeed = 1;}
            nextFireTime = 0f; // ready to fire right away
        }
        else
        {
            Debug.LogWarning("dude put a gun in here");
        }

        // just for now i this will be replaced later with the player actaully buying a gun
        EquipWeapon(Weapon);
    }

    private void Update()
    {
        if (Weapon == null) return;
        if (IsContinuouslyFiring) Fire();
    }

    private void Fire()
    {
        if (CurrentAmmo <= 0)
        {
            if (!playedEmptySound)
            {
                AudioManager.PlayOneShot(AudioEvents.Sound_Effects.Player.Gun.FirstGun.FirstGun_CantShoot);
                playedEmptySound = IsContinuouslyFiring;
            }
            return;
        }

        if (Time.time < nextFireTime)
        {
            return;
        }

        nextFireTime = Time.time + 1f / Mathf.Max(Weapon.FireSpeed, 0.01f);

        /*
        Vector2 mouseScreenPosition = InputManager.Instance.PointerScreenPosition;
        float distanceToCamera = FirePoint.position.z - Camera.main.transform.position.z;
        targetPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, distanceToCamera));
        Vector2 aimDir = ((Vector2)((Vector3)targetPos - FirePoint.position)).normalized;
        if (aimDir == Vector2.zero) aimDir = Vector2.right;
        */


        Vector2 aimDir = -(armRotatePoint.position - FirePoint.position).normalized;

        AudioManager.PlayOneShot(AudioEvents.Sound_Effects.Player.Gun.FirstGun.FirstGun_Shoot);

        int count = Mathf.Max(1, Weapon.NumBullets);
        for (int i = 0; i < count; i++)
        {
            Vector2 shotDir = GetShotDirection(aimDir, i, count);

            ProjectileManager.Instance.ShootProjectileTowardsDirection(Weapon.Projectile, FirePoint, shotDir);
        }
        CurrentAmmo--;
        ApplyRecoil(-aimDir);
        Fired?.Invoke();

        StartReload();
    }

    private void StartSustainedFire()
    {
        IsContinuouslyFiring = true;
        playedEmptySound = false;
    }

    private void EndSustainedFire()
    {
        IsContinuouslyFiring = false;
    }

    private Vector2 GetShotDirection(Vector2 aimDir, int index, int count)
    {
        float half = Weapon.Spread * 0.5f;
        float spreadAngle;

        if (count == 1)
        {
            spreadAngle = UnityEngine.Random.Range(-half, half);
        }
        else
        {
            float t = (float)index / (count - 1);
            spreadAngle = Mathf.Lerp(-half, half, t);
        }

        float offsetAngle = UnityEngine.Random.Range(-Weapon.Offset, Weapon.Offset);

        return Quaternion.Euler(0f, 0f, spreadAngle + offsetAngle) * aimDir;
    }

    private void ApplyRecoil(Vector2 aimDir)
    {
        if (PlayerBody == null || Weapon.Recoil <= 0f) return;
        PlayerBody.AddForce(aimDir * Weapon.Recoil, ForceMode2D.Impulse);
    }

    public void StartReload()
    {
        if (IsReloading || Weapon == null || CurrentAmmo >= Weapon.AmmoCapacity) return;
        reloadRoutine = StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        IsReloading = true;
        reloadAccumulator = 0f;

        while (CurrentAmmo < Weapon.AmmoCapacity)
        {
            float ammoPerSecond = Weapon.AmmoCapacity / Mathf.Max(Weapon.ReloadTime, 0.01f);
            reloadAccumulator += ammoPerSecond * Time.deltaTime;

            int wholeAmmo = Mathf.FloorToInt(reloadAccumulator);
            if (wholeAmmo > 0)
            {
                CurrentAmmo = Mathf.Min(CurrentAmmo + wholeAmmo, Weapon.AmmoCapacity);
                reloadAccumulator -= wholeAmmo;
            }

            yield return null;
        }

        reloadAccumulator = 0f;
        IsReloading = false;
        reloadRoutine = null;
    }

    // Call this script every time the player's weapon is changed! (please!!! ty) - ryan <3
    public void EquipWeapon(PrimaryWeapon newWeapon)
    {
        if (newWeapon == null) return;

        if (reloadRoutine != null)
        {
            StopCoroutine(reloadRoutine);
            reloadRoutine = null;
        }
        IsReloading = false;
        reloadAccumulator = 0f;

        Weapon = newWeapon;
        CurrentAmmo = Weapon.AmmoCapacity;

        // spawn and update new weapon visual
        if(curWeaponVisual != null)
        {
            Destroy(curWeaponVisual);
        }

        if (Weapon.WeaponVisualPrefab != null && weaponHolderTransform != null)
        {
            curWeaponVisual = Instantiate(Weapon.WeaponVisualPrefab);

            WeaponPrefabTransformHolder holder = curWeaponVisual.GetComponent<WeaponPrefabTransformHolder>();

            // parent first (keeping world scale), so the rotation below is relative to the hand
            // and does not depend on where the arm happens to be aimed when the weapon is equipped
            curWeaponVisual.transform.SetParent(weaponHolderTransform, true);
            curWeaponVisual.transform.localRotation = Quaternion.Euler(0, 0, Weapon.WeaponVisualRotationOffset);

            // put weapon's hold point in the hand
            curWeaponVisual.transform.position += weaponHolderTransform.position - holder.Holdpoint.position;

            FirePoint = holder.Firepoint;

            // quick lil thing to make sure if firepoint is deleted bullets still work
            if (FirePoint == null)
            {
                FirePoint = weaponHolderTransform;
            }
        }
    }

    private void OnDisable()
    {
        input.FirePressed -= OnFirePressed;
        input.FireReleased -= OnFireReleased;
        IsContinuouslyFiring = false;
        IsReloading = false;
        reloadAccumulator = 0f;
        reloadRoutine = null;
    }
}
