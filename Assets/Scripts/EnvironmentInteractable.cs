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
    protected GameObject hoverOverVisual;

    [SerializeField]
    private SFXObject clickSFX;

    [SerializeField]
    private SFXObject hoverSFX;

    public Action OnEnvironmentInteracted;

    public Action OnEnvironmentEntered;
    public Action OnEnvironmentExited;

    private void Awake()
    {
        hoverOverVisual.SetActive(false);
    }

    void Start()
    {
        playerInteractor = PlayerInteractor.Instance;
    }

    public virtual void OnPointerClick(PointerEventData eventData)
    {
        if (playerInteractor.GetIsInteractorBusy())
        {
            return;
        }

        OnEnvironmentInteracted?.Invoke();
        hoverOverVisual.SetActive(false);

        if (clickSFX)
        {
            AudioManager.PlaySFX(clickSFX, Camera.main.transform.position);
        }
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        if (playerInteractor.GetIsInteractorBusy())
        {
            return;
        }

        OnEnvironmentEntered?.Invoke();
        hoverOverVisual.SetActive(true);

        if (hoverSFX)
        {
            AudioManager.PlaySFX(hoverSFX, Camera.main.transform.position);
        }
    }

    public virtual void OnPointerExit(PointerEventData eventData)
    {
        if (playerInteractor.GetIsInteractorBusy())
        {
            return;
        }

        OnEnvironmentExited?.Invoke();
        hoverOverVisual.SetActive(false);
    }
}
