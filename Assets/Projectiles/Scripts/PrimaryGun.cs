using PlayerSystem;
using System.Collections;
using UnityEngine;

// this script should be attatched to the player object! - ryan :P

public class PrimaryGun : MonoBehaviour
{
    public PrimaryWeapon Weapon;
    public Transform FirePoint;
    private Transform weaponHolderTransform;

    [SerializeField] private Transform armRotatePoint;
    [SerializeField] private GameObject curWeaponVisual;

    private Rigidbody2D playerBody;

    public int CurrentAmmo;
    public bool IsReloading;
    public bool IsContinuouslyFiring;

    private float nextFireTime;
    private float reloadAccumulator;
    private Coroutine reloadRoutine;
    private PlayerInputHandler input;

    private PlayerStats playerStats;

    private void Awake()
    {
        if (FirePoint == null) FirePoint = transform;

        playerBody = GetComponentInParent<Rigidbody2D>();
        input = GetComponentInParent<PlayerInputHandler>();
        playerStats = GetComponentInParent<PlayerStats>();

        weaponHolderTransform = gameObject.transform;
    }

    private void OnEnable()
    {
        if (Weapon.AutomaticFiring) 
        {
            input.FirePressed += StartSustainedFire;
            input.FireReleased += EndSustainedFire;
        }
        else
        {
            input.FireReleased += Fire;
        }
        playerStats.OnPrimaryWeaponDataChanged += HandleWeaponDataChanged;
    }

    private void OnDisable()
    {
        input.FirePressed -= Fire;
        IsReloading = false;
        reloadAccumulator = 0f;
        reloadRoutine = null;

        playerStats.OnPrimaryWeaponDataChanged -= HandleWeaponDataChanged;
    }

    private void Start()
    {
        if (Weapon != null)
        {
            CurrentAmmo = Weapon.AmmoCapacity;
            if (Weapon.FireSpeed == 0) {Weapon.FireSpeed = 1;}
            nextFireTime = 1/Weapon.FireSpeed;
        }
        else
        {
            Debug.LogWarning("dude put a gun in here");
        }

        // just for now i this will be replaced later with the player actaully buying a gun
        EquipWeapon(Weapon);
    }

    // the F students... theyre the engineers
    private void Update()
    {
        if (Weapon == null) return;
        if (IsContinuouslyFiring) Fire();
    }

    private void Fire()
    {
        if (CurrentAmmo <= 0 || nextFireTime < 1/Weapon.FireSpeed)
        {
            AudioManager.PlayOneShot(AudioEvents.Sound_Effects.Player.Gun.FirstGun.FirstGun_CantShoot);
            return;
        }
        nextFireTime = 0;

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

        StartReload();
    }

    private void StartSustainedFire()
    {
        IsContinuouslyFiring = true;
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
        if (playerBody == null || Weapon.Recoil <= 0f) return;
        playerBody.AddForce(aimDir * Weapon.Recoil, ForceMode2D.Impulse);
    }

    private void HandleWeaponDataChanged()
    {
        Weapon = playerStats.GetPrimaryWeaponData();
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

        // apply any passive effects that might exist onto the weapon and then equip and use that
        playerStats.SetPrimaryWeaponData(newWeapon);

        Weapon = playerStats.GetPrimaryWeaponData();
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

            // put weapon in right position in hand
            Vector3 offset = holder.Holdpoint.position - curWeaponVisual.transform.position;
            curWeaponVisual.transform.position = weaponHolderTransform.position - offset;

            // rotate weapon
            curWeaponVisual.transform.localRotation = Quaternion.Euler(0, 0, Weapon.WeaponVisualRotationOffset);

            FirePoint = holder.Firepoint;

            // quick lil thing to make sure if firepoint is deleted bullets still work
            if (FirePoint == null)
            {
                FirePoint = weaponHolderTransform;
            }

            curWeaponVisual.transform.SetParent(weaponHolderTransform, true);
        }
    }
}
