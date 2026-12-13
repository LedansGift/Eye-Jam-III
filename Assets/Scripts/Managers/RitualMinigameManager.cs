using System.Collections;
using UnityEngine;

public class RitualMinigameManager : MonoBehaviour
{
    private float minigameStartDelay = 3f;
    private float minigameEndDelay = 5f;

    private RitualSO activeRitual;
    private RitualMinigame activeMinigame;

    private BloodRitualManager ritualManager;

    [SerializeField]
    private CanvasGroupFader fader;

    [SerializeField]
    private CanvasGroupFader redFlashFader;

    [SerializeField]
    private RitualResultsUI resultsUI;

    [SerializeField]
    private RitualMinigame[] ritualMinigames;

    [SerializeField]
    private SFXObject ritualEndSFX;

    private void Start()
    {
        fader.SetCanvasGroupAlpha(0f);
        fader.ToggleBlockRaycasts(false);
        redFlashFader.SetCanvasGroupAlpha(0f);

        BloodRitualManager.OnInitiateRitual += InitiateRitualSequence;
    }

    void OnDisable()
    {
        BloodRitualManager.OnInitiateRitual -= InitiateRitualSequence;
        StopAllCoroutines();
    }

    private void InitiateRitualSequence(object sender, RitualSO ritual)
    {
        if (!ritualManager)
        {
            ritualManager = sender as BloodRitualManager;
        }

        foreach (RitualMinigame minigame in ritualMinigames)
        {
            minigame.ResetMinigame();
        }

        fader.ToggleFade(true);
        fader.ToggleBlockRaycasts(true);

        activeRitual = ritual;

        activeMinigame = ritualMinigames[(int)ritual.ritualType];

        if (activeRitual.apocalypticRitual)
        {
            SaveManager.Instance.IncrementApocalypseCount();
            DisplayResults(this, 1f);
        }
        else
        {
            activeMinigame.OnMinigameFinished += DisplayResults;

            StartCoroutine(DelayedMinigameStart(activeMinigame));
        }
    }

    private IEnumerator DelayedMinigameStart(RitualMinigame ritualMinigame)
    {
        yield return new WaitForSeconds(minigameStartDelay);

        ritualMinigame.StartMinigame();
    }

    private void DisplayResults(object sender, float ritualEffectiveness)
    {
        activeMinigame.OnMinigameFinished -= DisplayResults;

        resultsUI.SetRitualResults(
            ritualEffectiveness,
            Mathf.RoundToInt(activeRitual.powerAdjust * ritualEffectiveness),
            Mathf.RoundToInt(activeRitual.presenceAdjust * ritualEffectiveness),
            Mathf.RoundToInt(activeRitual.threatAdjust * ritualEffectiveness)
        );

        StartCoroutine(DelayedMinigameFinish(ritualEffectiveness));
    }

    private IEnumerator DelayedMinigameFinish(float ritualEffectiveness)
    {
        redFlashFader.ToggleFade(true);

        AudioManager.PlaySFX(ritualEndSFX, Camera.main.transform.position);

        yield return new WaitForSeconds(2f);

        redFlashFader.ToggleFade(false);

        resultsUI.ToggleFader(true, activeRitual.apocalypticRitual);

        yield return new WaitForSeconds(minigameEndDelay);

        FinishMinigame(ritualEffectiveness);
    }

    private void FinishMinigame(float ritualEffectiveness)
    {
        resultsUI.ToggleFader(false, fader);
        fader.ToggleFade(false);
        fader.ToggleBlockRaycasts(false);

        ritualManager.FinishRitual(ritualEffectiveness);
    }
}
