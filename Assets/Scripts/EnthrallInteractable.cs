using UnityEngine;
using UnityEngine.EventSystems;

public class EnthrallInteractable : EnvironmentInteractable
{
    private bool interactableActive = false;

    public override void OnPointerClick(PointerEventData eventData) { }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (!interactableActive)
        {
            return;
        }

        OnEnvironmentEntered?.Invoke();
        hoverOverVisual.SetActive(true);
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        if (!interactableActive)
        {
            return;
        }

        OnEnvironmentExited?.Invoke();
        hoverOverVisual.SetActive(false);
    }

    public void ToggleActive(bool toggle)
    {
        interactableActive = toggle;
    }
}
