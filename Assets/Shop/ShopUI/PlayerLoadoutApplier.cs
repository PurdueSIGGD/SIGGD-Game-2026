using PlayerSystem;
using UnityEngine;

/// <summary>
/// Sits on the Player prefab. When the player appears in a scene, it equips what that player
/// picked in the shop: the gun (PrimaryGun), the tool (ToolUser) and the upgrades (PassiveHolder).
/// P1 uses the first loadout, P2 the second, matched by Player.PlayerIndex.
/// Added by Tools > Space Jam > Build Shop Scene (or Hook Loadouts Into Player Prefab).
/// </summary>
[RequireComponent(typeof(Player))]
public class PlayerLoadoutApplier : MonoBehaviour
{
    [Tooltip("P1 first, then P2.")]
    [SerializeField] private PlayerLoadout[] loadouts;

    public void Configure(PlayerLoadout[] playerLoadouts)
    {
        loadouts = playerLoadouts;
    }

    private void Start()
    {
        int index = GetComponent<Player>().PlayerIndex;
        if (loadouts == null || index < 0 || index >= loadouts.Length || loadouts[index] == null) return;
        PlayerLoadout loadout = loadouts[index];

        PrimaryGun gun = GetComponentInChildren<PrimaryGun>(true);
        if (gun != null && loadout.Weapon != null)
        {
            gun.EquipWeapon(loadout.Weapon);
        }

        ToolUser toolUser = GetComponentInChildren<ToolUser>(true);
        if (toolUser != null && loadout.ToolPrefab != null)
        {
            toolUser.EquipTool(loadout.ToolPrefab);
        }

        // Upgrades are only stored for now; nothing reads Passive stats yet.
        PassiveHolder holder = GetComponent<PassiveHolder>();
        if (holder == null) holder = gameObject.AddComponent<PassiveHolder>();
        holder.listOfPassive.Clear();
        holder.listOfPassive.AddRange(loadout.PassiveAssets);
        holder.setPassive(holder.listOfPassive.Count > 0 ? holder.listOfPassive[0] : null);
    }
}
