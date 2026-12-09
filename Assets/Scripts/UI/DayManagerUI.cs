using System;
using UnityEngine;

public class DayManagerUI : MonoBehaviour
{
    private DayManager dayManager;

    [SerializeField]
    private CanvasGroupFader confirmDayEndFader;

    private void Start()
    {
        DayManager.OnToggleConfirmationUI += ToggleConfirmationUI;

        confirmDayEndFader.SetCanvasGroupAlpha(0f);
        confirmDayEndFader.ToggleBlockRaycasts(false);
    }

    void OnDisable()
    {
        DayManager.OnToggleConfirmationUI -= ToggleConfirmationUI;
    }

    public void EndDay()
    {
        if (!dayManager)
        {
            return;
        }

        dayManager.EndDay();
    }

    public void CancelEndDay()
    {
        if (!dayManager)
        {
            return;
        }

        dayManager.CancelEndDay();
    }

    private void ToggleConfirmationUI(object sender, bool toggle)
    {
        if (!dayManager)
        {
            dayManager = sender as DayManager;
        }

        confirmDayEndFader.ToggleFade(toggle);
        confirmDayEndFader.ToggleBlockRaycasts(toggle);
    }
}
