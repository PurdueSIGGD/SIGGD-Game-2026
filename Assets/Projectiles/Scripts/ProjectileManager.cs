using UnityEngine;
using UnityEngine.Pool;
using Unity.Netcode;
using Extensions.Singleton;

public class ProjectileManager : NetworkSingleton<ProjectileManager>
{
    public ObjectPool<GameObject> ProjectilePool;

    private NetworkObject bulletNetworkObject;

    [SerializeField] private GameObject bulletPrefab;

    protected override void Awake()
    {
        base.Awake();

        // setting up actions for the projectilePool
        ProjectilePool = new ObjectPool<GameObject>(
            createFunc: MakeProjectile,
            actionOnRelease: OnRelease,
            actionOnGet: OnGet,
            actionOnDestroy: OnDestroyItem,
            defaultCapacity: 20, // allocates memory for the first 20 objects
            collectionCheck: true
        );
    }

    // will be called when a new projectile needs to be made
    private GameObject MakeProjectile()
    {
        // check to make sure the its the server making the bullet
        if (NetworkManager.Singleton.IsServer) {
            // we dont have a way to access transform or rotation so we just 0 them for now and theyll get set when the bullet values are populated
            GameObject newBullet = Instantiate(bulletPrefab, Vector3.zero, Quaternion.identity);
            bulletNetworkObject = newBullet.GetComponent<NetworkObject>();
            bulletNetworkObject.Spawn();
            newBullet.SetActive(false);
            return newBullet;
        }
        return null;
    }

    private void OnRelease(GameObject pooledObject)
    {
        pooledObject.SetActive(false);
        // assuming this is when the bullet is despawned
        if (bulletNetworkObject != null && bulletNetworkObject.IsSpawned)
        {
            bulletNetworkObject.Despawn();
        }

        Rigidbody2D bulletRigidbody = pooledObject.GetComponent<Rigidbody2D>();
        bulletRigidbody.linearVelocity = Vector3.zero;
        bulletRigidbody.angularVelocity = 0f;
    }

    private void OnGet(GameObject pooledObject)
    {
        pooledObject.SetActive(true);
        // assuming this is when the bullet is spawned
        if (!bulletNetworkObject.IsSpawned && bulletNetworkObject != null)
        {
            bulletNetworkObject.Spawn();
        }
    }

    // if above max pool size or pool needs to destroy an object it will use this, might not be needed but good to have
    private void OnDestroyItem(GameObject pooledObject)
    {
        // NetworkManager.Singleton.prefabHandler.RemoveHandler(prefabToSpawn);
        Destroy(pooledObject);
    }

    #region Player / Bosses shooting bullets
    /// <summary>
    /// Shoots the projectile towards the passed in direction vector for boss attacks / enemy attacks
    /// </summary>
    /// <param name="projectileScriptableObject"> The scriptableobject that holds all the values for the bullet </param>
    /// <param name="firePoint"> The point where the bullet is shooting from </param>
    /// <param name="direction"> The direction that the projectile should be shot in </param>
    /// <param name="layerToHit"> The layers the projectile can hit </param>
    /// <param name="layerToIgnore"> The layers the projectile passes through </param>
    public void ShootProjectileTowardsDirection(ProjectileScriptableObject projectileScriptableObject, Transform firePoint, Vector2 direction, LayerMask layerToHit, LayerMask layerToIgnore) // this could not work i dunno testing will come later
    {
        if (NetworkManager.Singleton.IsClient) 
        {
            // Client -> Server because PingRpc sends to Server
            Debug.Log("client attempting to shoot from client");
            PlayerWantsToShootRpc(projectileScriptableObject, firePoint, direction, layerToHit, layerToIgnore);
        }
        else
        {
            Debug.Log("Is not client so not requesting permission to shoot");
            ShootProjectile(projectileScriptableObject, firePoint, direction, layerToHit, layerToIgnore);
        }
        
        
    }

    // RPC TESTING
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void PlayerWantsToShootRpc(ProjectileScriptableObject projectileScriptableObject, Transform firePoint, Vector2 direction, LayerMask layerToHit, LayerMask layerToIgnore)
    {
        Debug.Log("sending RPC request");
        ShootProjectile(projectileScriptableObject, firePoint, direction, layerToHit, layerToIgnore);
        RequestServerToShootRpc();
    }

    [Rpc(SendTo.NotServer, InvokePermission = RpcInvokePermission.Everyone)]
    public void RequestServerToShootRpc()
    {
        Debug.Log("SERVER KNOWS CLIENT WANTS TO SHOOT");
    }

    [Rpc(SendTo.Server)]
    public void PingRpc(int pingCount)
    {
        // Server -> Clients because PongRpc sends to NotServer
        // Note: This will send to all clients.
        // Sending to the specific client that requested the pong will be discussed in the next section.
        PongRpc(pingCount, "PONG!");
    }

    [Rpc(SendTo.NotServer)]
    void PongRpc(int pingCount, string message)
    {
        Debug.Log($"Received pong from server for ping {pingCount} and message {message}");
    }


    /// <summary>
    /// Shoots the projectile towards a target point
    /// </summary>
    /// <param name="projectileScriptableObject"> The scriptableobject that holds all the values for the bullet </param>
    /// <param name="firePoint"> The point where the bullet is shooting from </param>
    /// <param name="targetPoint"> the target that the projectile is being shot to </param>
    /// <param name="layerToHit"> The layers the projectile can hit </param>
    /// <param name="layerToIgnore"> The layers the projectile passes through </param>
    public void ShootProjectileTowardsPoint(ProjectileScriptableObject projectileScriptableObject, Transform firePoint, Transform targetPoint, LayerMask layerToHit, LayerMask layerToIgnore)
    {
        // make direction vector from the starting point and end point
        Vector2 direction = (targetPoint.position - firePoint.position).normalized;

        ShootProjectile(projectileScriptableObject, firePoint, direction, layerToHit, layerToIgnore);
    }

    private void ShootProjectile(ProjectileScriptableObject projectileScriptableObject, Transform firePoint, Vector2 direction, LayerMask layerToHit, LayerMask layerToIgnore)
    {
        GameObject bullet = ProjectilePool.Get();
        bullet.SetActive(true);
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        bulletScript.PopulateBulletValues(projectileScriptableObject, firePoint, direction.normalized, layerToHit, layerToIgnore);
    }

    // private void MultiplayerShootProjectile(string bulletType, Transform firePoint, Vector2 direction, LayerMask layerToHit, LayerMask layerToIgnore)
    // {
    //     GameObject bullet = ProjectilePool.Get();
    //     bullet.SetActive(true);
    //     Bullet bulletScript = bullet.GetComponent<Bullet>();
    //     switch (bulletType)
    //     {
    //         case "BulletPistol":
    //             bulletScript.PopulateBulletValues();
    //             break;
    //     }
    //     bulletScript.PopulateBulletValues(projectileScriptableObject, firePoint, direction.normalized, layerToHit, layerToIgnore);
    // }
    #endregion

    /// <summary>
    /// Shoots a tool projectile along the arm from the fire point
    /// </summary>
    public ToolProjectile ShootToolProjectile(ToolProjectileData data, Transform firePoint, Vector2 direction)
    {
        GameObject obj = Instantiate(data.prefab, firePoint.position, firePoint.rotation);
        ToolProjectile projectile = obj.GetComponent<ToolProjectile>();
        projectile.Init(data, direction.normalized);
        return projectile;
    }
}
