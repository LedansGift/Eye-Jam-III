using System.Collections;
using UnityEngine;

public class RitualMinigameManager : MonoBehaviour
{
    private float minigameStartDelay = 3f;
    private RitualMinigame activeMinigame;

    private BloodRitualManager ritualManager;

    [SerializeField]
    private CanvasGroupFader fader;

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

    private void InitiateRitualSequence(object sender, RitualType ritualType)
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

        activeMinigame = ritualMinigames[(int)ritualType];

        activeMinigame.OnMinigameFinished += FinishMinigame;

        StartCoroutine(DelayedMinigameStart(activeMinigame));
    }

    private IEnumerator DelayedMinigameStart(RitualMinigame ritualMinigame)
    {
        yield return new WaitForSeconds(minigameStartDelay);

        ritualMinigame.StartMinigame();
    }

    private void FinishMinigame(object sender, float ritualEffectiveness)
    {
        activeMinigame.OnMinigameFinished -= FinishMinigame;

        fader.ToggleFade(false);
        fader.ToggleBlockRaycasts(false);

        ritualManager.FinishRitual(ritualEffectiveness);
    }
}
