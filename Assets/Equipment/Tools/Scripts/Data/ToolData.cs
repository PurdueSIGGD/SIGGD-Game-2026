using UnityEngine;

[CreateAssetMenu(fileName = "ToolData", menuName = "Scriptable Objects/ToolData")]
public class ToolData : ScriptableObject
{
    [field: SerializeField, Tooltip("Name of the tool")]
    public string ToolName { get; private set; }
    [field: SerializeField, Tooltip("Cooldown in seconds of the tool")]
    public float Cooldown { get; private set; } = 0;
    [field: SerializeField, Tooltip("Tool item sprite")]
    public Sprite Sprite { get; private set; }

    public void SetCooldown(float newCooldown) => Cooldown = newCooldown;
}
