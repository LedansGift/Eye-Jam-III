using System;
using UnityEngine;

public class BloodRitualManager : MonoBehaviour
{
    private RitualSO activeRitual;

    [SerializeField]
    private EnvironmentInteractable ritualInteract;

    public static EventHandler<bool> OnToggleRitualUI;
    public static EventHandler<RitualType> OnInitiateRitual;

    void Start()
    {
        ritualInteract.OnEnvironmentInteracted += OpenRitualMenu;
    }

    void OnDisable()
    {
        ritualInteract.OnEnvironmentInteracted -= OpenRitualMenu;
    }

    private void OpenRitualMenu()
    {
        PlayerInteractor.Instance.SetInteractorBusy(true);
        OnToggleRitualUI?.Invoke(this, true);

        activeRitual = null;
    }

    private void CloseRitualMenu()
    {
        PlayerInteractor.Instance.DelayInteractorUnbusy();
        OnToggleRitualUI?.Invoke(this, false);
    }

    public void InitiateRitual(RitualSO ritual)
    {
        activeRitual = ritual;

        OnInitiateRitual?.Invoke(this, ritual.ritualType);
    }

    public void FinishRitual(float ritualEffectiveness)
    {
        //Display results of ritual

        // Use properties of active ritual to remove blood, adjust attribute stats, apocalypse info etc

        BloodManager.Instance.SpendBlood(activeRitual.bloodCost);
        AttributeManager.Instance.UpdatePowerValue(
            Mathf.RoundToInt(activeRitual.powerAdjust * ritualEffectiveness)
        );

        AttributeManager.Instance.UpdatePresenceValue(
            Mathf.RoundToInt(activeRitual.presenceAdjust * ritualEffectiveness)
        );
        AttributeManager.Instance.UpdateThreatValue(
            Mathf.RoundToInt(activeRitual.threatAdjust * ritualEffectiveness)
        );

        OnToggleRitualUI?.Invoke(this, true);

        //Back to Ritual menu
    }

    public void CancelRitual()
    {
        CloseRitualMenu();
    }
}
