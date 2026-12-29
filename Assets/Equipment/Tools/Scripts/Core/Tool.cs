using UnityEngine;

public abstract class Tool : MonoBehaviour
{
    [SerializeField] protected ToolData data;

    [SerializeField] float nextUseTime = 0;

    public void Use()
    {
        if (Time.time < nextUseTime) return;
        nextUseTime = Time.time + data.Cooldown;
        OnUse();
    }

    // getters and setters for tool data so that the Equip tool method can change it in accordance with what the current passive changes
    public void SetToolData(ToolData newToolData)
    {
        Debug.Log("HELLO?");
        data = newToolData;
    }

    public ToolData GetToolData()
    {
        return data;
    }

    public virtual void UseAlt() {}

    protected abstract void OnUse();

    // base equip method thatll get a definition in ProjectileTool and MeleeTool
    public virtual void Equip() {}
}
