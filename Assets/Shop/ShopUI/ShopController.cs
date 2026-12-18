using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Runs the shop scene. Built by Tools > Space Jam > Build Shop Scene.
/// - Gleepglorp says a random line as soon as the shop opens (no Talk button).
/// - Clicking a card buys or equips it for P1 (no Buy button). P2 input comes later;
///   P2's strip is shown but read-only for now.
/// - READY loads the next scene.
/// </summary>
public class ShopController : MonoBehaviour
{
    [Header("Players")]
    [Tooltip("One loadout asset per player, P1 first. Leave only P1 to hide the P2 strip.")]
    [SerializeField] private PlayerLoadout[] loadouts;

    [Header("Scene")]
    [SerializeField] private string nextSceneName = "MasterScene";
    [SerializeField] private bool playShopMusic = true;

    [Header("Parts")]
    [SerializeField] private ShopItemCard[] cards;
    [SerializeField] private PlayerLoadoutStrip[] strips;
    [SerializeField] private Button readyButton;
    [SerializeField] private TMP_Text feedback;
    [SerializeField] private ShopKeeperDialogueManager shopkeeper;
    [SerializeField] private Sprite placeholderIcon;

    // The mouse shops for P1. Per-player input for P2 is not built yet.
    private const int ShoppingPlayer = 0;
    private Coroutine feedbackRoutine;

    public void Configure(ShopItemCard[] itemCards, PlayerLoadoutStrip[] playerStrips, Button readyBtn,
        TMP_Text feedbackText, ShopKeeperDialogueManager dialogue, Sprite placeholder,
        PlayerLoadout[] playerLoadouts)
    {
        cards = itemCards;
        strips = playerStrips;
        readyButton = readyBtn;
        feedback = feedbackText;
        shopkeeper = dialogue;
        placeholderIcon = placeholder;
        loadouts = playerLoadouts;
    }

    private void Start()
    {
        foreach (ShopItemCard card in cards) card.Bind(this, placeholderIcon);
        for (int i = 0; i < strips.Length; i++)
        {
            strips[i].gameObject.SetActive(i < loadouts.Length && loadouts[i] != null);
        }
        readyButton.onClick.AddListener(OnReady);
        if (feedback != null) feedback.text = "";

        foreach (PlayerLoadout loadout in loadouts)
            if (loadout != null) loadout.Changed += RefreshAll;
        RefreshAll();

        if (playShopMusic) AudioManager.PlayTrack(AudioEvents.Music.Misc_Music.Shop_Music);
        if (shopkeeper != null) shopkeeper.StartDialogue();
    }

    private void OnDestroy()
    {
        foreach (PlayerLoadout loadout in loadouts)
            if (loadout != null) loadout.Changed -= RefreshAll;
    }

    public void OnCardClicked(ShopItemCard card)
    {
        if (card.item == null || loadouts.Length <= ShoppingPlayer || loadouts[ShoppingPlayer] == null) return;
        AudioManager.PlayOneShot(AudioEvents.Sound_Effects.GUI.General.UI_Click);

        string who = "P" + (ShoppingPlayer + 1);
        switch (loadouts[ShoppingPlayer].Click(card.item))
        {
            case PlayerLoadout.ClickResult.Bought:
                ShowFeedback(who + " bought " + card.item.displayName + ".");
                break;
            case PlayerLoadout.ClickResult.Equipped:
                ShowFeedback(who + " equipped " + card.item.displayName + ".");
    }

    private void RefreshAll()
    {
        PlayerLoadout shopper = loadouts.Length > ShoppingPlayer ? loadouts[ShoppingPlayer] : null;
        foreach (ShopItemCard card in cards) card.Refresh(shopper);

        for (int i = 0; i < strips.Length && i < loadouts.Length; i++)
        {
            strips[i].Refresh(loadouts[i], placeholderIcon);
        }
    }

    private void ShowFeedback(string message)
    {
        if (feedback == null) return;
        if (feedbackRoutine != null) StopCoroutine(feedbackRoutine);
        feedbackRoutine = StartCoroutine(FeedbackRoutine(message));
    }

    private IEnumerator FeedbackRoutine(string message)
    {
        feedback.text = message;
        yield return new WaitForSeconds(2.5f);
        feedback.text = "";
    }
}
