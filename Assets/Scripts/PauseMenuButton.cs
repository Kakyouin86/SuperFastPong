using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// (2026-12-24 #PONG-PAUSE1) On a button of the pause: the mouse over it selects it, so only one button is lit at a time (the
/// one under the mouse or the one picked with the keys). It plays the hover and click sounds of PauseMenu.
/// (2026-12-24 #SFX-RELEASE1) The click is heard when the mouse button comes up, together with the action. Held down, or
/// released outside the button, it is silent. With Enter, Space or the gamepad, both come with the press.
/// </summary>
[RequireComponent(typeof(Button))]
public class PauseMenuButton : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    [Tooltip("The pause menu this button belongs to (Pause Menu Canvas): it plays the sounds.")]
    public PauseMenu menu;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        // (2026-12-28 #MENU-PRESS1, #MENU-BLINK1) A press is seen before it does its action; EXIT blinks while its sound lasts. The sound
        // is heard at once: its listener goes after Hold.
        GameButtonPress.Hold(button, menu.clickSound != null ? menu.clickSound.length : 0f, "Exit");
        button.onClick.AddListener(menu.PlayClick);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button.IsInteractable() && EventSystem.current != null && EventSystem.current.currentSelectedGameObject != gameObject)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData eventData)
    {
        menu.ButtonSelected(gameObject);
    }
}
