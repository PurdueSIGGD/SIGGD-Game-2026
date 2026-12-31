using UnityEngine;

[CreateAssetMenu(fileName = "PrimaryWeapon", menuName = "Scriptable Objects/PrimaryWeapon")]
public class PrimaryWeapon : ScriptableObject, IEquipment
{
    public ProjectileScriptableObject Projectile;
    public string WeaponName;
    public int NumBullets; // how many bullets should shoot when you fire. ammo only decreses by one no matter how many bullets are fired. should really only be 1 unless you got a shotgun
    public float Spread; // how much the bullet should deviate from where you are shooting at
    public float ReloadTime;
    public float ReloadDelay = 0.35f; // how much should it wait before starting the reload .35 is a decent default and im not making passive setters for this cuz like why tf is a passive changing this (maybe it could be fun but we do that later)
    public float Offset; // offset is how much each bullet should be offset from each other in a mult bullet gun
    public float Recoil;
    public int AmmoCapacity;
    public float FireSpeed;
    public bool AutomaticFiring;
    public GameObject WeaponVisualPrefab; // prefab for what the gun should look like when equipped
    public float WeaponVisualRotationOffset; // for if model needs to be facing a different direction when spawned probably not needed but good to have

    public void SetSpread(float newSpread) => Spread = newSpread;
    public void SetReloadTime(float newReloadTime) => ReloadTime = newReloadTime;
    public void SetRecoil(float newRecoil) => Recoil = newRecoil;
    public void SetAmmoCapacity(int newAmmoCapacity) => AmmoCapacity = newAmmoCapacity;
    public void SetFireSpeed(float newFireSpeed) => FireSpeed = newFireSpeed;

    public void Use()
    {

    }
}
/* this class creates a scriptable object for gun weapons! simply create a new scriptable object
 * in the editor and then fill in values to create your gun. PrimaryGun will use this scriptable object
 * and make the magic happen! - ryan :]
 */