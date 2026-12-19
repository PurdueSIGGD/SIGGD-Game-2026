using PlayerSystem;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Drives the HUD health bar. The frame sprite (scope_health_UI) sits on this object,
/// and the fill is a child rect stretched across the frame's dark channel. When the
/// player's health changes, the fill's right edge (anchorMax.x) is tweened with
/// PrimeTween between emptyX and fullX.
/// </summary>
public class HealthBarUI : MonoBehaviour
{
    [Tooltip("Which registered player this bar shows (0 = player 1).")]
    [SerializeField] private int playerIndex = 0;

    [Tooltip("The fill rect inside the frame's dark channel.")]
    [SerializeField] private RectTransform fill;

    [Tooltip("Optional: the fill's Image, tinted with lowHealthColor when health is low.")]
    [SerializeField] private Image fillImage;

    [SerializeField] private Color fullHealthColor = new Color32(0x8E, 0xC2, 0x8F, 0xFF);
    [SerializeField] private Color lowHealthColor = new Color32(0xE0, 0x4A, 0x3A, 0xFF);
    [Tooltip("At or below this fraction of max health the fill uses lowHealthColor.")]
    [SerializeField, Range(0f, 1f)] private float lowHealthThreshold = 0.34f;

    [Tooltip("Seconds the fill takes to slide to a new value. 0 = instant.")]
    [SerializeField] private float tweenDuration = 0.35f;
    [SerializeField] private Ease tweenEase = Ease.OutCubic;

    private float emptyX;
    private float fullX;
    private float lastFraction = -1f;
    private Tween fillTween;
    private Tween colorTween;

    void Awake()
    {
        if (fill == null) return;
        // The fill's authored anchors span the whole channel (full health).
        emptyX = fill.anchorMin.x;
        fullX = fill.anchorMax.x;
    }

    void OnDisable()
    {
        fillTween.Stop();
        colorTween.Stop();
        lastFraction = -1f;
    }

    void Update()
    {
        if (fill == null) return;

        float fraction = 1f;
        Player player = playerIndex >= 0 && playerIndex < PlayerRegistry.Players.Length
            ? PlayerRegistry.Players[playerIndex]
            : null;
        if (player != null && player.Health != null && player.Health.MaxHealth > 0f)
        {
            fraction = Mathf.Clamp01(player.Health.CurrentHealth / player.Health.MaxHealth);
        }

        if (Mathf.Approximately(fraction, lastFraction)) return;
        bool firstUpdate = lastFraction < 0f;
        lastFraction = fraction;

        Vector2 target = new Vector2(Mathf.Lerp(emptyX, fullX, fraction), fill.anchorMax.y);
        Color targetColor = fraction <= lowHealthThreshold ? lowHealthColor : fullHealthColor;

        fillTween.Stop();
        colorTween.Stop();

        if (firstUpdate || tweenDuration <= 0f)
        {
            fill.anchorMax = target;
            if (fillImage != null) fillImage.color = targetColor;
            return;
        }

        fillTween = Tween.UIAnchorMax(fill, target, tweenDuration, tweenEase);
        if (fillImage != null)
        {
            colorTween = Tween.Color(fillImage, targetColor, tweenDuration, tweenEase);
        }
    }
}
