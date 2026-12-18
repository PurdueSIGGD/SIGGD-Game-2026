using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The P1 / P2 bar under the grids: gun (G), tool (T), three passive slots (P) and scrap.
/// Display only. It shows what that player owns and has equipped.
/// </summary>
public class PlayerLoadoutStrip : MonoBehaviour
{
    [SerializeField] private int playerIndex;
    [SerializeField] private Image gunIcon;
    [SerializeField] private Image toolIcon;
    [SerializeField] private Image[] passiveIcons;
    [SerializeField] private TMP_Text scrapLabel;

    public int PlayerIndex => playerIndex;

    public void Configure(int index, Image gun, Image tool, Image[] passives, TMP_Text scrap)
    {
        playerIndex = index;
        gunIcon = gun;
        toolIcon = tool;
        passiveIcons = passives;
        scrapLabel = scrap;
    }

    public void Refresh(PlayerLoadout loadout, Sprite placeholder)
    {
        if (loadout == null) return;

        SetSlot(gunIcon, loadout.gun, placeholder);
        SetSlot(toolIcon, loadout.tool, placeholder);
        for (int i = 0; i < passiveIcons.Length; i++)
        {
            SetSlot(passiveIcons[i], i < loadout.passives.Count ? loadout.passives[i] : null, placeholder);
        }
        scrapLabel.text = "SCRAP " + loadout.scrap;
    }

    private static void SetSlot(Image image, ShopItem item, Sprite placeholder)
    {
        if (image == null) return;
        image.enabled = item != null;
        if (item == null) return;
        image.sprite = item.icon != null ? item.icon : placeholder;
        image.preserveAspect = true;
    }
}
