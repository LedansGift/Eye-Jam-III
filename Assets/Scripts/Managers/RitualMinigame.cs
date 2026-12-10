using System;
using UnityEngine;

public abstract class RitualMinigame : MonoBehaviour
{
    protected bool isMinigameActive = false;
    protected float ritualEffectiveness = 0f;

    protected const float RITUAL_EFFECTIVENESS_MIN = 0.5f;
    protected const float RITUAL_EFFECTIVENESS_MAX = 1f;

    [SerializeField]
    protected CanvasGroupFader minigameFader;

    public EventHandler<float> OnMinigameFinished;

    private void Start()
    {
        InputManager.Instance.OnAdvanceAction += ProcessInput;
        InputManager.Instance.OnMouseReleaseAction += ProcessMouseRelease;
    }

    void OnDisable()
    {
        InputManager.Instance.OnAdvanceAction -= ProcessInput;
        InputManager.Instance.OnMouseReleaseAction -= ProcessMouseRelease;

        StopAllCoroutines();
    }

    protected virtual float DetermineRitualEffectiveness(float ritualEffectiveness)
    {
        return Mathf.Clamp(
            AdditionalMath.Remap(
                ritualEffectiveness,
                0f,
                1f,
                RITUAL_EFFECTIVENESS_MIN,
                RITUAL_EFFECTIVENESS_MAX
            ),
            RITUAL_EFFECTIVENESS_MIN,
            RITUAL_EFFECTIVENESS_MAX
        );
    }

    protected virtual void ProcessInput()
    {
        if (!isMinigameActive)
        {
            return;
        }
    }

    public virtual void StartMinigame()
    {
        minigameFader.ToggleFade(true);
        minigameFader.ToggleBlockRaycasts(true);

        ritualEffectiveness = 0f;

        isMinigameActive = true;
    }

    protected virtual void ProcessMouseRelease() { }

    protected virtual void FinishMinigame()
    {
        isMinigameActive = false;

        minigameFader.ToggleFade(false);
        minigameFader.ToggleBlockRaycasts(false);

        OnMinigameFinished?.Invoke(this, DetermineRitualEffectiveness(ritualEffectiveness));
    }

    public virtual void ResetMinigame()
    {
        minigameFader.SetCanvasGroupAlpha(0f);
        minigameFader.ToggleBlockRaycasts(false);
    }
}
