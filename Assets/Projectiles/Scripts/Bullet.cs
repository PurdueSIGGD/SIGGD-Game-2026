using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using UnityEngine.Splines;
using FMODUnity;


public class Bullet : MonoBehaviour
{
    public static UnityEvent<Bullet, GameObject> OnBulletHit;
    [SerializeField] float offScreenBufferX = 50f;
    [SerializeField] float offScreenBufferY = 50f;
    private bool isExplosive;
    private bool hasSpline;
    private int damage;
    private float lifetime;
    private Rigidbody2D bulletRB;
    private SpriteRenderer bulletSR;
    private PolygonCollider2D bulletCollider;
    private float velocity;
    private Spline spline;
    private int currentKnotIndex = 0;
    private int nextKnotIndex = 0;

    private bool hasHit = false; // track if bullet has hit something yet

    private float bulletRotation;
    private Vector3 curTarget;
    private bool initialzedTarget = false;
    public bool DestroyOnHit { get; set; } = true;
    private Camera mainCamera;

    private void Awake()
    {
        bulletRB = gameObject.GetComponent<Rigidbody2D>();
        bulletSR = gameObject.GetComponent<SpriteRenderer>();
        bulletCollider = gameObject.GetComponent<PolygonCollider2D>();
        mainCamera = Camera.main;
    }

    // The Vector3.MoveTowards will need to be changed to a Lerp or some sort of physics based movement to move more smoothly but thats for later
    private void MoveAlongSpline()
    {
        // get knot at index
        BezierKnot curKnot = spline[currentKnotIndex];

        nextKnotIndex = currentKnotIndex + 1;

        // if we are at end of spline reset to start
        if (nextKnotIndex >= spline.Count)
        {
            currentKnotIndex = 0;
            curKnot = spline[currentKnotIndex];
            nextKnotIndex = currentKnotIndex + 1;
        }

        BezierKnot nextKnot = spline[nextKnotIndex];

        // set the target at the beginning of moving one spline to another since the target wont change at all until the bullet reaches it
        if (initialzedTarget == false)
        {
            float cos = Mathf.Cos(bulletRotation);
            float sin = Mathf.Sin(bulletRotation);

            float changeInX = nextKnot.Position.x - curKnot.Position.x;
            float changeInY = nextKnot.Position.y - curKnot.Position.y;

            float xMoveAmount = changeInX * cos - changeInY * sin;
            float yMoveAmount = changeInX * sin - changeInY * cos;

            // move the actual bullet by the move amount
            curTarget = new Vector3(transform.position.x + xMoveAmount, transform.position.y + yMoveAmount, 0);

            initialzedTarget = true;
        }
        // calculate how much it should move based on velocity then move it
        float step = velocity * Time.deltaTime;

        Vector3 moveVector = Vector3.MoveTowards(transform.position, curTarget, step); // cpuld swap this for a smoothdamp/lerp to give a more smooth feeling

        gameObject.transform.position = new Vector3(moveVector.x, moveVector.y, 0);

        // now that the move has happened check if the current position is at the nextKnot position and increment index if so
        if ((gameObject.transform.position - curTarget).sqrMagnitude < 0.0001f)
        {
            currentKnotIndex += 1;
            initialzedTarget = false;
        }
    }

    private void Update()
    {
        bool isOffScreen = CheckIfOffScreen();
        if (isOffScreen)
        {
            DestroyBullet();
        }
        else if (lifetime > 0)
        {
            lifetime -= 1f * Time.deltaTime;

            if (hasSpline) 
            {
                MoveAlongSpline();
            }
        }
        else
        {
            if (isExplosive)
            {
                // call some sort of blow up function eventually when that gets made
            }

            DestroyBullet();
        }
    }

    /// <summary>
    /// Set the sprite, position, rotation and velocity of the bullet as well as the basic bullet values gotten from the ProjectilScriptableObject
    /// </summary>
    public void PopulateBulletValues(ProjectileScriptableObject projectileScriptableObject, Transform firePoint, Vector2 shootDirection)
    {
        currentKnotIndex = 0;
        initialzedTarget = false;

        bulletRB.angularVelocity = 0f; // reset angular velocity just incase its not 0 before firing

        isExplosive = projectileScriptableObject.IsExplosive;
        hasSpline = projectileScriptableObject.HasSpline;
        damage = projectileScriptableObject.Damage;
        lifetime = projectileScriptableObject.Lifetime;
        velocity = projectileScriptableObject.Velocity;
        hasHit = false;

        gameObject.transform.position = firePoint.position;

        // set bullet sprite
        bulletSR.sprite = projectileScriptableObject.ProjectileSprite;
        bulletSR.color = projectileScriptableObject.ProjectileColor;

        gameObject.transform.localScale = projectileScriptableObject.ProjectileScale;

        gameObject.layer = projectileScriptableObject.BulletLayer;
        SetBulletCollider(projectileScriptableObject);

        // rotate bullet
        Vector2 finalDirection = Quaternion.Euler(0, 0, projectileScriptableObject.SpriteAngleOffset) * shootDirection;
        bulletRotation = Mathf.Atan2(finalDirection.y, finalDirection.x);
        bulletRB.rotation = bulletRotation * Mathf.Rad2Deg;

        // if have a spline thatll determine velocity and shooting stuff so set rigidbody velocity to 0 this will totally not cause unexpected issues later what are you talking about
        if (projectileScriptableObject.HasSpline)
        {
            spline = projectileScriptableObject.Spline;
        }
        else
        {
            // give bullet its speed and in the direction
            bulletRB.linearVelocity = finalDirection * projectileScriptableObject.Velocity;
        }
    }

    private void SetBulletCollider(ProjectileScriptableObject projectileScriptableObject)
    {
        List<Vector2[]> paths = projectileScriptableObject.PhysicsPaths;

        bulletCollider.excludeLayers = projectileScriptableObject.CollisionExcludes;

        if (paths != null && paths.Count > 0)
        {
            bulletCollider.pathCount = paths.Count;

            for (int i = 0; i < paths.Count; i++) { bulletCollider.SetPath(i, paths[i]); }
        }
        else
        {
            bulletCollider.pathCount = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        IDamageable damageable = other.GetComponent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(new DamageContext(damage, gameObject, other.gameObject));
        }

        OnBulletHit?.Invoke(this, other.gameObject);

        if (DestroyOnHit)
        {
            hasHit = true;

            DestroyBullet();
        }
    }

    private void DestroyBullet()
    {
        ProjectileManager.Instance.ProjectilePool.Release(gameObject);
    }

    private bool CheckIfOffScreen()
    {
        Vector2 screenPosition = mainCamera.WorldToScreenPoint(transform.position);
        return (screenPosition.x < -offScreenBufferX || screenPosition.x > mainCamera.pixelWidth + offScreenBufferX || 
        screenPosition.y < -offScreenBufferY || screenPosition.y > mainCamera.pixelHeight + offScreenBufferY);
    }

    public bool GetIsExplosive() { return isExplosive; }

    public int GetDamage() { return damage; }

    public float GetLifetime() { return lifetime; }

    public void SetIsExplosive(bool inIsExplosive) { isExplosive = inIsExplosive; }

    public void SetDamage(int inDamage) { damage = inDamage; }

    public void SetLifetime(float inLifetime) { lifetime = inLifetime; }
}
