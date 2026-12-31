using PlayerSystem;
using UnityEngine;

public class ToolUser : MonoBehaviour
{
    [SerializeField] private Transform armRotatePoint;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject SecondaryToolObject; // holds the reference for what tool should be used on runtime, in the future a equipment manager will hold all of these secondary objects and just call equip passing in a new object but thats for shop team

    private GameObject activeTool;
    private Tool secondaryTool;

    private PlayerInputHandler input;

    private PlayerStats playerStats;

    void Awake()
    {
        input = GetComponentInParent<PlayerInputHandler>();
        playerStats = GetComponentInParent<PlayerStats>();

        EquipTool(SecondaryToolObject);
    }

    void OnEnable()
    {
        input.UseToolPressed += HandleUse;
        input.UseToolAltPressed += HandleUseAlt;

        playerStats.OnToolDataChanged += HandleToolDataChanged;
    }

    void OnDisable()
    {
        input.UseToolPressed -= HandleUse;
        input.UseToolAltPressed -= HandleUseAlt;

        playerStats.OnToolDataChanged -= HandleToolDataChanged;
    }

    private void HandleToolDataChanged()
    {
        secondaryTool = activeTool.GetComponent<Tool>();

        // set the tool data to the updated data from playerStats
        secondaryTool.SetToolData(playerStats.GetToolData());
    }

    public void SetTool(Tool tool)
    {
        secondaryTool = tool;
    }

    void HandleUse()
    {
        if (secondaryTool != null) {
            secondaryTool.Use();
        }
    }

    void HandleUseAlt() {
        if (secondaryTool != null) {
            secondaryTool.UseAlt();
        }
    }

    public void EquipTool(GameObject newTool)
    {
        if (newTool == null) return;
        if (activeTool != null) Destroy(activeTool);

        activeTool = Instantiate(newTool, transform);

        secondaryTool = activeTool.GetComponent<Tool>();

        // send the current tool data into playerStats so any passive modifiers are applied properly
        playerStats.SetToolData(secondaryTool.GetToolData());

        // then override the new secondaryTool data with the updated data from playerStats
        secondaryTool.SetToolData(playerStats.GetToolData());

        // might not actually be needed depends on if we make a "shooter for the misc"
        WeaponPrefabTransformHolder holder = GetComponent<WeaponPrefabTransformHolder>();

        if (secondaryTool is ProjectileTool projectileTool)
        {
            projectileTool.Equip(firePoint, armRotatePoint);
        }
        // else if (SecondaryTool is MeleeTool) // will need to be added eventually   
    }

    public Tool GetTool()
    {
        return secondaryTool;
    }
}
