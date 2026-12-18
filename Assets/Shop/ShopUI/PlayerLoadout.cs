using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One player's shop state: scrap, what they own, and what they have equipped.
/// There is one asset per player (Assets/Shop/Loadouts/P1Loadout and P2Loadout), like PlayerStats.
/// The shop writes it. PlayerLoadoutApplier on the Player prefab reads it when a player appears in a fight.
/// Values changed in Play mode stay changed; edit the asset to set them back.
/// </summary>
[CreateAssetMenu(fileName = "PlayerLoadout", menuName = "Space Jam/Player Loadout")]
public class PlayerLoadout : ScriptableObject
{
    public const int PassiveSlots = 3;

    [Min(0)] public int scrap = 1000;
    public List<ShopItem> owned = new List<ShopItem>();

    [Header("Equipped")]
    public ShopItem gun;
    public ShopItem tool;
    public List<ShopItem> passives = new List<ShopItem>();

    /// <summary>Raised after any buy, equip, or scrap change.</summary>
    public event Action Changed;

    // The game assets behind the equipped items, for whoever spawns the player.
    public PrimaryWeapon Weapon => gun != null ? gun.weapon : null;
    public ToolData ToolAsset => tool != null ? tool.tool : null;
    public GameObject ToolPrefab => tool != null ? tool.toolPrefab : null;
    public IEnumerable<Passive> PassiveAssets
    {
        get
        {
            foreach (ShopItem item in passives)
                if (item != null && item.passive != null) yield return item.passive;
        }
    }

    public bool Owns(ShopItem item) => item != null && owned.Contains(item);

    public bool IsEquipped(ShopItem item)
    {
        if (item == null) return false;
        switch (item.slot)
        {
            case ShopItem.Slot.Gun: return gun == item;
            case ShopItem.Slot.Tool: return tool == item;
            default: return passives.Contains(item);
        }
    }

    public void AddScrap(int amount)
    {
        scrap = Mathf.Max(0, scrap + amount);
        Changed?.Invoke();
    }

    public enum ClickResult
    {
        Bought,
        Equipped,
        Unequipped,
        NotEnoughScrap,
        PassiveSlotsFull,
        AlreadyEquipped,
        Invalid
    }

    /// <summary>
    /// What clicking a shop card does: buy it if not owned (and equip it), or equip it if owned.
    /// Clicking an equipped upgrade takes it off to free a slot.
    /// </summary>
    public ClickResult Click(ShopItem item)
    {
        if (item == null) return ClickResult.Invalid;

        if (Owns(item))
        {
            if (item.slot == ShopItem.Slot.Passive && passives.Contains(item))
            {
                passives.Remove(item);
                Changed?.Invoke();
                return ClickResult.Unequipped;
            }
            if (IsEquipped(item)) return ClickResult.AlreadyEquipped;
            if (!Equip(item)) return ClickResult.PassiveSlotsFull;
            Changed?.Invoke();
            return ClickResult.Equipped;
        }

        if (scrap < item.price) return ClickResult.NotEnoughScrap;
        if (item.slot == ShopItem.Slot.Passive && passives.Count >= PassiveSlots) return ClickResult.PassiveSlotsFull;

        scrap -= item.price;
        owned.Add(item);
        Equip(item);
        Changed?.Invoke();
        return ClickResult.Bought;
    }

    private bool Equip(ShopItem item)
    {
        switch (item.slot)
        {
            case ShopItem.Slot.Gun:
                gun = item;
                return true;
            case ShopItem.Slot.Tool:
                tool = item;
                return true;
            default:
                if (passives.Contains(item)) return true;
                if (passives.Count >= PassiveSlots) return false;
                passives.Add(item);
                return true;
        }
    }
}
