using System;
using System.Collections;
using UnityEngine;

public enum WineType
{
    poor,
    fair,
    rich
}

public class BloodWineSelectManager : MonoBehaviour
{
    private bool wineHarvested = false;
    private int fairThreatIncrease = 10;
    private int richThreatIncrease = 20;

    private float minigameStartDelay = 4f;

    private WineType activeMinigameType;

    [SerializeField]
    private EnvironmentInteractable wineInteract;

    [SerializeField]
    private EnthrallMinigameManager minigameManager;
    public static EventHandler<bool> OnToggleSelectUI;

    private void Start()
    {
        wineInteract.OnEnvironmentInteracted += OpenWineSelect;
        minigameManager.OnMinigameFinished += FinishMinigame;

        wineHarvested = false;
    }

    void OnDisable()
    {
        wineInteract.OnEnvironmentInteracted -= OpenWineSelect;
        minigameManager.OnMinigameFinished -= FinishMinigame;
    }

    private void OpenWineSelect()
    {
        if (wineHarvested)
        {
            //Popup bark for wine has been harvested this week already
            TextBarkManager.SpawnBark(
                wineInteract.transform.position,
                Vector2.zero,
                "Wine has already been harvested this week",
                Color.crimson
            );
            return;
        }

        PlayerInteractor.Instance.SetInteractorBusy(true);
        OnToggleSelectUI?.Invoke(this, true);
    }

    public void CancelWineSelect()
    {
        PlayerInteractor.Instance.DelayInteractorUnbusy();
        OnToggleSelectUI?.Invoke(this, false);
    }

    public void SelectWineType(WineType wineType)
    {
        activeMinigameType = wineType;

        ScreenDarkenerUI.ToggleDarkness(true);

        MainGameplayUI.ToggleGameplayUI(false);

        OnToggleSelectUI?.Invoke(this, false);

        StartCoroutine(DelayedMinigameStart(wineType));
    }

    private IEnumerator DelayedMinigameStart(WineType wineType)
    {
        yield return new WaitForSeconds(minigameStartDelay);

        ScreenDarkenerUI.ToggleDarkness(false);

        minigameManager.StartEnthrallMinigame(wineType);
    }

    private void FinishMinigame(object sender, int bloodCollected)
    {
        BloodManager.Instance.AddBlood(bloodCollected);

        if (activeMinigameType == WineType.fair)
        {
            AttributeManager.Instance.UpdatePresenceValue(fairThreatIncrease);
            AttributeManager.Instance.UpdateThreatValue(fairThreatIncrease);
        }
        else if (activeMinigameType == WineType.rich)
        {
            AttributeManager.Instance.UpdatePresenceValue(richThreatIncrease);
            AttributeManager.Instance.UpdateThreatValue(richThreatIncrease);
        }

        MainGameplayUI.ToggleGameplayUI(true);

        wineHarvested = true;

        CancelWineSelect();
    }

    public bool HasWineBeenHarvested()
    {
        return wineHarvested;
    }
}
