using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DayManager : MonoBehaviour
{
    [SerializeField]
    private bool overrideDayChecks = false;

    [SerializeField]
    private EnvironmentInteractable dayEndInteract;

    [SerializeField]
    private VampireInteractManager interactManager;

    [SerializeField]
    private ContractManager contractManager;

    [SerializeField]
    private BloodWineSelectManager wineSelectManager;

    [SerializeField]
    private ChangeMusicSO badEndMusic;

    public static EventHandler<bool> OnToggleConfirmationUI;
    public static EventHandler<bool> OnToggleLoadingScreenUI;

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
        if (overrideDayChecks)
        {
            return true;
        }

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

    public virtual void EndDay()
    {
        bool weekFailed = AttributeManager.Instance.EvaluateAttributeFailConditions();

        if (weekFailed)
        {
            AudioManager.SetNewMusicTrack(badEndMusic);
        }

        OnToggleLoadingScreenUI?.Invoke(this, weekFailed);
    }

    private IEnumerator DelayedSceneLoad(int sceneNumber)
    {
        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene(sceneNumber);
    }

    public void LoadNextScene()
    {
        StartCoroutine(DelayedSceneLoad(SceneManager.GetActiveScene().buildIndex + 1));
    }

    public void RestartGame()
    {
        StartCoroutine(DelayedSceneLoad(0));
    }
}
