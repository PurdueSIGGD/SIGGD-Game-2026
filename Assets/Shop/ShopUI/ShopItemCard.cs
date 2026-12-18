using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// One clickable item card. There is no Buy button: clicking the card buys or equips it.
/// Hovering highlights the card. ShopController fills and refreshes the card.
/// </summary>
[RequireComponent(typeof(Button))]
public class ShopItemCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public ShopItem item;

    [Header("Parts")]
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private TMP_Text priceLabel;
    [SerializeField] private Outline frame;

    [Header("Colors")]
    [SerializeField] private Color frameColor = new Color32(142, 194, 143, 255);
    [SerializeField] private Color hoverColor = Color.white;
    [SerializeField] private Color priceColor = new Color32(240, 200, 110, 255);
    [SerializeField] private Color cantAffordColor = new Color32(220, 90, 90, 255);
    [SerializeField] private Color ownedColor = new Color32(142, 194, 143, 255);

    private ShopController controller;

    public void Configure(ShopItem shopItem, Image iconImage, TMP_Text name, TMP_Text price, Outline outline)
    {
        item = shopItem;
        icon = iconImage;
        nameLabel = name;
        priceLabel = price;
        frame = outline;
    }

    public void Bind(ShopController owner, Sprite placeholder)
    {
        controller = owner;
        GetComponent<Button>().onClick.AddListener(() => controller.OnCardClicked(this));
        if (item == null) return;
        nameLabel.text = item.displayName;
        icon.sprite = item.icon != null ? item.icon : placeholder;
        icon.preserveAspect = true;
        SetHover(false);
    }

    public void Refresh(PlayerLoadout loadout)
    {
        if (item == null || loadout == null) return;

        bool owned = loadout.Owns(item);
        bool equipped = loadout.IsEquipped(item);
        if (equipped)
        {
            priceLabel.text = "EQUIPPED";
            priceLabel.color = ownedColor;
        }
        else if (owned)
        {
            priceLabel.text = "OWNED";
            priceLabel.color = ownedColor;
        }
        else
        {
            priceLabel.text = item.price.ToString();
            priceLabel.color = loadout.scrap >= item.price ? priceColor : cantAffordColor;
        }

    }

    public void OnPointerEnter(PointerEventData eventData) => SetHover(true);
    public void OnPointerExit(PointerEventData eventData) => SetHover(false);
    public void OnSelect(BaseEventData eventData) => SetHover(true);
    public void OnDeselect(BaseEventData eventData) => SetHover(false);

    private void SetHover(bool on)
    {
        if (frame != null)
        {
            frame.effectColor = on ? hoverColor : frameColor;
            frame.effectDistance = on ? new Vector2(4f, -4f) : new Vector2(2f, -2f);
        }
    }
}
