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
    ReloadTime,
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
        playerStatsEdited = false;
        weaponStatsEdited = false;
        toolStatsEdited = false;

        // this was an idea i had to track if a stat was edited so then we dont need to remake them when a new tool/weapon/player data is equiped to save a little bit of runtime processing power but tbh its not doing that much
        for (int i = 0; i < Modifiers.Length; i++)
        {
            StatModifier curModifier = Modifiers[i];

            switch (curModifier.Stat)
            {
                // player stats
                case Stat.MoveSpeed:
                    playerStatsEdited = true;
                    break;
                case Stat.Mass:
                    playerStatsEdited = true;
                    break;
                case Stat.Acceleration:
                    playerStatsEdited = true;
                    break;
                case Stat.Deceleration:
                    playerStatsEdited = true;
                    break;
                case Stat.MaxVelocity:
                    playerStatsEdited = true;
                    break;
                case Stat.Impulse:
                    playerStatsEdited = true;
                    break;
                case Stat.MaxHealth:
                    playerStatsEdited = true;
                    break;
                case Stat.ReviveHealth:
                    playerStatsEdited = true;
                    break;
                case Stat.IframeDuration:
                    playerStatsEdited = true;
                    break;
                case Stat.DamageSpeedDecrease:
                    playerStatsEdited = true;
                    break;

                // weapon stats
                case Stat.Spread:
                    weaponStatsEdited = true;
                    break;
                case Stat.ReloadTime:
                    weaponStatsEdited = true;
                    break;
                case Stat.Recoil:
                    weaponStatsEdited = true;
                    break;
                case Stat.AmmoCapacity:
                    weaponStatsEdited = true;
                    break;
                case Stat.FireSpeed:
                    weaponStatsEdited = true;
                    break;

                // tool stats
                case Stat.ToolCooldown:
                    toolStatsEdited = true;
                    break;
            }
        }
    }
}