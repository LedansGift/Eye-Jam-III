using System;
using UnityEngine;

public enum WineType
{
    poor,
    fair,
    rich
}

public class BloodWineSelectManager : MonoBehaviour
{
    private int fairThreatIncrease = 10;
    private int richThreatIncrease = 25;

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
    }

    void OnDisable()
    {
        wineInteract.OnEnvironmentInteracted -= OpenWineSelect;
        minigameManager.OnMinigameFinished -= FinishMinigame;
    }

    private void OpenWineSelect()
    {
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
        //Fade to black then start minigame

        activeMinigameType = wineType;

        minigameManager.StartEnthrallMinigame(wineType);
    }

    private void FinishMinigame(object sender, int bloodCollected)
    {
        BloodManager.Instance.AddBlood(bloodCollected);

        if (activeMinigameType == WineType.fair)
        {
            AttributeManager.Instance.UpdateThreatValue(fairThreatIncrease);
        }
        else if (activeMinigameType == WineType.rich)
        {
            AttributeManager.Instance.UpdateThreatValue(richThreatIncrease);
        }

        CancelWineSelect();
    }
}
