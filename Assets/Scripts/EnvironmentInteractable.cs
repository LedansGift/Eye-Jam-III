using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnvironmentInteractable
    : MonoBehaviour,
        IPointerClickHandler,
        IPointerEnterHandler,
        IPointerExitHandler
{
    private PlayerInteractor playerInteractor;

    [SerializeField]
    private GameObject hoverOverVisual;

    public Action OnEnvironmentInteracted;

    private void Awake()
    {
        hoverOverVisual.SetActive(false);
    }

    void Start()
    {
        playerInteractor = PlayerInteractor.Instance;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (playerInteractor.GetIsInteractorBusy())
        {
            return;
        }

        OnEnvironmentInteracted?.Invoke();
        hoverOverVisual.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (playerInteractor.GetIsInteractorBusy())
        {
            return;
        }

        hoverOverVisual.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (playerInteractor.GetIsInteractorBusy())
        {
            return;
        }

        hoverOverVisual.SetActive(false);
    }
}
