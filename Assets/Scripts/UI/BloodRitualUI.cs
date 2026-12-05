using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BloodRitualUI : MonoBehaviour
{
    private int activeRitualIndex = 0;
    private BloodRitualManager bloodRitualManager;
    private RitualSO activeRitual;

    [SerializeField]
    private CanvasGroupFader ritualFader;

    [SerializeField]
    private TextMeshProUGUI pageCounter;

    [SerializeField]
    private ActiveRitualPageUI activePageUI;

    [SerializeField]
    private RitualSO[] ritualPages;

    private List<bool> ritualCompletedCheck = new List<bool>();

    private void Start()
    {
        ritualFader.SetCanvasGroupAlpha(0f);
        ritualFader.ToggleBlockRaycasts(false);

        foreach (RitualSO ritual in ritualPages)
        {
            ritualCompletedCheck.Add(false);
        }
    }

    private void OnEnable()
    {
        BloodRitualManager.OnToggleRitualUI += ToggleRitualUI;
    }

    private void OnDisable()
    {
        BloodRitualManager.OnToggleRitualUI -= ToggleRitualUI;
    }

    private void ToggleRitualUI(object sender, bool toggle)
    {
        if (!bloodRitualManager)
        {
            bloodRitualManager = sender as BloodRitualManager;
        }

        ritualFader.ToggleFade(toggle);
        ritualFader.ToggleBlockRaycasts(toggle);

        UpdateDisplayedRitual(ritualPages[activeRitualIndex]);
    }

    private void UpdateDisplayedRitual(RitualSO ritual)
    {
        activeRitual = ritual;

        activePageUI.SetupRitualPage(
            activeRitual,
            BloodManager.Instance.HasBloodAmount(ritual.bloodCost),
            ritualCompletedCheck[activeRitualIndex]
        );

        UpdatePageCounter();

        //Test if enough blood
        //Check if available
        //Set all fields to match Ritual SO details
    }

    private void UpdatePageCounter()
    {
        pageCounter.text = (activeRitualIndex + 1).ToString() + " / " + ritualPages.Length;
    }

    public void SelectNextRitual()
    {
        int newRitualIndex = (int)AdditionalMath.Modulus(activeRitualIndex + 1, ritualPages.Length);
        activeRitualIndex = newRitualIndex;
        UpdateDisplayedRitual(ritualPages[newRitualIndex]);
    }

    public void SelectPreviousRitual()
    {
        int newRitualIndex = (int)AdditionalMath.Modulus(activeRitualIndex - 1, ritualPages.Length);
        activeRitualIndex = newRitualIndex;
        UpdateDisplayedRitual(ritualPages[newRitualIndex]);
    }

    public void CommenceChosenRitual()
    {
        if (!bloodRitualManager)
        {
            Debug.Log("No Ritual Manager");
        }

        ritualCompletedCheck[activeRitualIndex] = true;

        bloodRitualManager.InitiateRitual(activeRitual);
    }

    public void CancelRitual()
    {
        if (!bloodRitualManager)
        {
            Debug.Log("No Ritual Manager");
        }

        bloodRitualManager.CancelRitual();
    }
}
