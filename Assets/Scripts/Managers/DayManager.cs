using System;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    [SerializeField]
    private EnvironmentInteractable dayEndInteract;

    [SerializeField]
    private VampireInteractManager interactManager;

    [SerializeField]
    private ContractManager contractManager;

    [SerializeField]
    private BloodWineSelectManager wineSelectManager;

    public static EventHandler<bool> OnToggleConfirmationUI;

    private void Start()
    {
        dayEndInteract.OnEnvironmentInteracted += TryEndDay;
    }

    void OnDisable()
    {
        dayEndInteract.OnEnvironmentInteracted -= TryEndDay;
    }

    private bool IsDayCompletable()
    {
        if (!interactManager.AreRequiredConversationsFinished())
        {
            TextBarkManager.SpawnBark(
                dayEndInteract.transform.position,
                Vector2.zero,
                "Your mistress wishes to speak with you",
                Color.crimson
            );

            return false;
        }
        if (!contractManager.AreContractsFinished())
        {
            TextBarkManager.SpawnBark(
                dayEndInteract.transform.position,
                Vector2.zero,
                "You still have contracts to deal with",
                Color.crimson
            );

            return false;
        }

        if (!wineSelectManager.HasWineBeenHarvested())
        {
            TextBarkManager.SpawnBark(
                dayEndInteract.transform.position,
                Vector2.zero,
                "You can still create blood wine this week",
                Color.crimson
            );

            return false;
        }

        return true;
    }

    public void CancelEndDay()
    {
        PlayerInteractor.Instance.DelayInteractorUnbusy();
        OnToggleConfirmationUI?.Invoke(this, false);
    }

    public void TryEndDay()
    {
        if (!IsDayCompletable())
        {
            return;
        }

        PlayerInteractor.Instance.SetInteractorBusy(true);

        OnToggleConfirmationUI?.Invoke(this, true);
    }

    public void EndDay() { }
}
