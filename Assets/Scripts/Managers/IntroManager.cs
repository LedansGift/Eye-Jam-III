using System;
using System.Collections;
using UnityEngine;

public class IntroManager : MonoBehaviour
{
    private float delayedStartDuration = 2f;

    public static EventHandler<bool> OnToggleCastleMovement;

    public static Action OnSetVampireRoom;

    public static EventHandler OnStartIntro;

    void Awake()
    {
        VampireInteractManager.OnOpenCastle += OpenCastle;
    }

    void OnDisable()
    {
        VampireInteractManager.OnOpenCastle -= OpenCastle;
    }

    private void Start()
    {
        OnSetVampireRoom?.Invoke();
        OnToggleCastleMovement?.Invoke(this, false);

        SaveManager.Instance.ResetSave();

        MainGameplayUI.ToggleGameplayUI(false);

        PlayerInteractor.Instance.SetInteractorBusy(true);

        StartCoroutine(DelayedStart());
    }

    private IEnumerator DelayedStart()
    {
        yield return new WaitForSeconds(delayedStartDuration);

        OnStartIntro?.Invoke(this, EventArgs.Empty);
    }

    public void StartDay()
    {
        PlayerInteractor.Instance.DelayInteractorUnbusy();
    }

    private void OpenCastle()
    {
        OnToggleCastleMovement?.Invoke(this, true);
    }
}
