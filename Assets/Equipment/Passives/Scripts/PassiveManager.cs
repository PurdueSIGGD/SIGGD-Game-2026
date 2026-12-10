using UnityEngine;

public class PassiveManager : MonoBehaviour
{
    private PassiveObject curPassive;

    void Start()
    {
        // huge switch statement to set the passive buffs
    }

    private void OnDestroy()
    {
        // undo whatever stats were changed maybe stored changed stats and changed amounts in a list
    }

    void Update()
    {
        
    }

    private void EquipPassive(PassiveObject newPassive)
    {
        
    }
}
