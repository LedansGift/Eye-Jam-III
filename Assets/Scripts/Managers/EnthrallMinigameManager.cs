using System;
using System.Collections;
using UnityEngine;

public class EnthrallMinigameManager : MonoBehaviour
{
    private bool minigameActive = false;

    private int bloodHarvested = 0;

    private int BLOOD_PER_ENTHRALL_POOR = 5;
    private int BLOOD_PER_ENTHRALL_FAIR = 10;
    private int BLOOD_PER_ENTHRALL_RICH = 15;

    private float minigameDuration = 40f;
    private float minigameTimer = 0f;

    private WineType activeMinigame;

    [SerializeField]
    private GameObject[] minigameBackgrounds;

    [SerializeField]
    private EnthrallMinigameSpawner[] minigameSpawners;

    [SerializeField]
    protected TutorialPopupUI tutorialPopup;

    public EventHandler<int> OnMinigameFinished;

    public static EventHandler<bool> OnToggleCastleVisuals;

    public static EventHandler<bool> OnToggleMinigameUI;
    public static EventHandler<float> OnStartTimerUI;
    public static EventHandler<int> OnGainBloodUI;

    void Start()
    {
        foreach (EnthrallMinigameSpawner spawner in minigameSpawners)
        {
            spawner.SetupSpawner(this);
        }

        foreach (GameObject background in minigameBackgrounds)
        {
            background.SetActive(false);
        }
    }

    void Update()
    {
        if (!minigameActive)
        {
            return;
        }

        UpdateTimer();
    }

    private void UpdateTimer()
    {
        minigameTimer += Time.deltaTime;

        if (minigameTimer > minigameDuration)
        {
            FinishEnthrallMinigame();
        }
    }

    public void StartEnthrallMinigame(WineType wineType)
    {
        bloodHarvested = 0;
        minigameTimer = 0f;
        activeMinigame = wineType;

        minigameBackgrounds[(int)wineType].SetActive(true);

        OnToggleMinigameUI?.Invoke(this, true);
        OnToggleCastleVisuals?.Invoke(this, false);

        if (SaveManager.Instance.GetEnthrallMinigamePlayed() && tutorialPopup)
        {
            EnthrallStart();
        }
        else
        {
            tutorialPopup.OpenTutorial(EnthrallStart);
            SaveManager.Instance.SetEnthrallMinigamePlayed();
        }
    }

    private void EnthrallStart()
    {
        minigameActive = true;
        OnStartTimerUI?.Invoke(this, minigameDuration);
        minigameSpawners[(int)activeMinigame].StartSpawner();

        CursorManager.SetEnthrallCursor(true);
    }

    public void EnthrallTarget()
    {
        switch (activeMinigame)
        {
            case WineType.poor:
                bloodHarvested += BLOOD_PER_ENTHRALL_POOR;
                break;
            case WineType.fair:
                bloodHarvested += BLOOD_PER_ENTHRALL_FAIR;
                break;
            case WineType.rich:
                bloodHarvested += BLOOD_PER_ENTHRALL_RICH;
                break;
        }

        OnGainBloodUI?.Invoke(this, bloodHarvested);
    }

    private void FinishEnthrallMinigame()
    {
        minigameActive = false;
        minigameSpawners[(int)activeMinigame].StopSpawner();

        StartCoroutine(DelayedMinigameFinish());
    }

    private IEnumerator DelayedMinigameFinish()
    {
        ScreenDarkenerUI.ToggleDarkness(true);

        yield return new WaitForSeconds(5f);

        OnToggleCastleVisuals?.Invoke(this, true);

        minigameBackgrounds[(int)activeMinigame].SetActive(false);

        minigameSpawners[(int)activeMinigame].CleanupSpawner();

        OnToggleMinigameUI?.Invoke(this, false);

        CursorManager.SetEnthrallCursor(false);

        ScreenDarkenerUI.ToggleDarkness(false);

        OnMinigameFinished?.Invoke(this, bloodHarvested);
    }
}
