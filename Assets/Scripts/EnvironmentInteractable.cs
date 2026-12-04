using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnvironmentInteractable
    : MonoBehaviour,
        IPointerClickHandler,
        IPointerEnterHandler,
        IPointerExitHandler
{
    [SerializeField]
    private GameObject hoverOverVisual;

    public Action OnEnvironmentInteracted;

    private void Awake()
    {
        hoverOverVisual.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnEnvironmentInteracted?.Invoke();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hoverOverVisual.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverOverVisual.SetActive(false);
    }
}
