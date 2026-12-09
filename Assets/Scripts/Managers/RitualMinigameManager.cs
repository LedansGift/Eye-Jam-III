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
    private RitualResultsUI resultsUI;

    [SerializeField]
    private RitualMinigame[] ritualMinigames;

    private void Start()
    {
        fader.SetCanvasGroupAlpha(0f);
        fader.ToggleBlockRaycasts(false);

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

        activeMinigame.OnMinigameFinished += DisplayResults;

        StartCoroutine(DelayedMinigameStart(activeMinigame));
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

        resultsUI.ToggleFader(true);
        StartCoroutine(DelayedMinigameFinish(ritualEffectiveness));
    }

    private IEnumerator DelayedMinigameFinish(float ritualEffectiveness)
    {
        yield return new WaitForSeconds(minigameEndDelay);

        FinishMinigame(ritualEffectiveness);
    }

    private void FinishMinigame(float ritualEffectiveness)
    {
        resultsUI.ToggleFader(false);
        fader.ToggleFade(false);
        fader.ToggleBlockRaycasts(false);

        ritualManager.FinishRitual(ritualEffectiveness);
    }
}
