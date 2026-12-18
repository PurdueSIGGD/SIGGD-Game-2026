using UnityEngine;

/// <summary>
/// One card in the shop. Make one asset per item (Create > Space Jam > Shop Item),
/// or let Tools > Space Jam > Build Shop Scene make them for you.
/// Fill in the asset that matches the slot: Weapon for guns, Tool for bombs, Passive for upgrades.
/// Items with no game asset yet still show up and can be bought; they just do nothing in a fight.
/// </summary>
[CreateAssetMenu(fileName = "ShopItem", menuName = "Space Jam/Shop Item")]
public class ShopItem : ScriptableObject
{
    public enum Slot
    {
        Gun,
        Tool,
        Passive
    }

    public string displayName = "Item";
    public Sprite icon;
    [Min(0)] public int price = 100;
    public Slot slot = Slot.Gun;

    [Header("Game asset (fill the one that matches Slot)")]
    public PrimaryWeapon weapon;
    public ToolData tool;
    [Tooltip("Tools only: the tool prefab the player's ToolUser spawns, e.g. BombThrower.")]
    public GameObject toolPrefab;
    public Passive passive;

    [TextArea] public string description;
}
