using UnityEngine;
using System.Collections.Generic;

// i snatched all these from the PlayerData scriptable object since thats what these are gon edit
[System.Serializable]
public enum Stat
{
    // player stuff
    MoveSpeed,
    Mass,
    Acceleration,
    Deceleration,
    MaxVelocity,
    Impulse,
    MaxHealth,
    ReviveHealth,
    IframeDuration,
    DamageSpeedDecrease,

    // gun stuff
    Spread,
    ReloadSpeed,
    Recoil,
    AmmoCapacity,
    FireSpeed,
    
    // tool stuff
    ToolCooldown
}

[System.Serializable]
public enum ModificationType
{
    FlatChange,
    PercentChange
}

[System.Serializable]
public struct StatModifier
{
    public Stat Stat;
    public ModificationType Type;
    public float Amount;
}

[CreateAssetMenu(fileName = "PassiveObject", menuName = "Scriptable Objects/PassiveObject")]
public class PassiveObject : ScriptableObject
{
    public Sprite IconSprite;
    public Vector2 IconScale = new Vector2(1, 1); // might not actually be needed since this will all be in UI but i dunno
    public StatModifier[] Modifiers;

    [SerializeField] private bool playerStatsEdited = false;
    [SerializeField] private bool weaponStatsEdited = false;
    [SerializeField] private bool toolStatsEdited = false;

    public bool PlayerStatsEdited => playerStatsEdited;
    public bool WeaponStatsEdited => weaponStatsEdited;
    public bool ToolStatsEdited => toolStatsEdited;

    private void OnValidate()
    {
        // check through all the stats with a big long switch case and mark what it changes to save on some compute later
    }
}