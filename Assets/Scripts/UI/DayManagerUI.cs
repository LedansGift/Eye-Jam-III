using System;
using System.Collections;
using UnityEngine;

public class DayManagerUI : MonoBehaviour
{
    private DayManager dayManager;

    [SerializeField]
    private CanvasGroupFader confirmDayEndFader;

    [SerializeField]
    private CanvasGroupFader loadingScreenFader;

    [SerializeField]
    private Animator dayEndAnimator;

    [SerializeField]
    private SFXObject dayResultsSFX;

    private void Start()
    {
        DayManager.OnToggleConfirmationUI += ToggleConfirmationUI;
        DayManager.OnToggleLoadingScreenUI += ToggleLoadingScreenUI;

        confirmDayEndFader.SetCanvasGroupAlpha(0f);
        confirmDayEndFader.ToggleBlockRaycasts(false);

        loadingScreenFader.SetCanvasGroupAlpha(0f);
        loadingScreenFader.ToggleBlockRaycasts(false);
    }

    void OnDisable()
    {
        DayManager.OnToggleConfirmationUI -= ToggleConfirmationUI;
        DayManager.OnToggleLoadingScreenUI -= ToggleLoadingScreenUI;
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

    private void ToggleLoadingScreenUI(object sender, bool weekFailed)
    {
        loadingScreenFader.ToggleFade(true);
        loadingScreenFader.ToggleBlockRaycasts(true);

        StartCoroutine(DelayedAnimPlay(weekFailed));
    }

    private IEnumerator DelayedAnimPlay(bool weekFailed)
    {
        yield return new WaitForSeconds(3f);

        AudioManager.PlaySFX(dayResultsSFX, Camera.main.transform.position);

        if (weekFailed)
        {
            dayEndAnimator.SetTrigger("fail");
        }
        else
        {
            dayEndAnimator.SetTrigger("proceed");
        }
    }

    public void FinishWeek()
    {
        ScreenDarkenerUI.ToggleDarkness(true);

        dayManager.LoadNextScene();
    }

    public void RestartGame()
    {
        ScreenDarkenerUI.ToggleDarkness(true);

        dayManager.RestartGame();
    }
}
