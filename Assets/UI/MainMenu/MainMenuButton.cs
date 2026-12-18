using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Makes mouse hover select the button, so the mouse and keyboard/gamepad share one highlight.
/// </summary>
[RequireComponent(typeof(Selectable))]
public class MainMenuButton : MonoBehaviour, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        GetComponent<Selectable>().Select();
    }
}
