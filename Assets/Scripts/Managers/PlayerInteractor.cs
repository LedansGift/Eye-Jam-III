using System.Collections;
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    private bool interactorBusy = false;
    private bool gamePaused = false;

    public static PlayerInteractor Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            // Debug.LogError(
            //     "There's more than one CinematicManager! " + transform + " - " + Instance
            // );
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    public bool GetIsInteractorBusy()
    {
        return interactorBusy || gamePaused;
    }

    public void SetInteractorBusy(bool isBusy)
    {
        interactorBusy = isBusy;
    }

    public void SetGamePaused(bool paused)
    {
        gamePaused = paused;
    }

    private IEnumerator DelayedUnbusy()
    {
        yield return new WaitForSeconds(0.5f);
        SetInteractorBusy(false);
    }

    public void DelayInteractorUnbusy()
    {
        StartCoroutine(DelayedUnbusy());
    }
}
