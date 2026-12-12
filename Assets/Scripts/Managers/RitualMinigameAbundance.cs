using System.Collections;
using UnityEngine;

public class RitualMinigameAbundance : RitualMinigame
{
    private bool rotationStarted = false;
    private int correctHitCounter = 0;
    private int maxCorrectHits = 15;

    private float introTime = 4f;

    private float rotateSpeed = 150f;
    private float minigameTimer = 0f;

    private float minigameDuration = 10f;
    private float angleErrorMargin = 15f;

    private float cardinalAngleSpacing = 90f;

    [SerializeField]
    private Transform rotatingElement;

    [SerializeField]
    private AnimationCurve rotateSpeedCurve;

    [SerializeField]
    private Animator minigameAnimator;

    [SerializeField]
    private ParticleSystem pulseFX;

    [SerializeField]
    private SFXObject pulseSFX;

    [SerializeField]
    private SFXObject failSFX;

    void Update()
    {
        if (rotationStarted)
        {
            RotateOrb();
        }
    }

    private void RotateOrb()
    {
        rotatingElement.eulerAngles -= new Vector3(
            0f,
            0f,
            rotateSpeed
                * rotateSpeedCurve.Evaluate(minigameTimer / minigameDuration)
                * Time.deltaTime
        );

        minigameTimer += Time.deltaTime;

        if (minigameTimer > minigameDuration)
        {
            StartCoroutine(FinishRotation());
        }
    }

    protected override void DelayedStart()
    {
        base.DelayedStart();

        SaveManager.Instance.SetAbundanceMinigamePlayed();

        StartCoroutine(MinigameIntroPlay());
    }

    public override void StartMinigame()
    {
        base.StartMinigame();

        rotationStarted = false;

        correctHitCounter = 0;
        minigameTimer = 0f;

        rotatingElement.eulerAngles = new Vector3();

        if (isTutorialActive)
        {
            return;
        }

        StartCoroutine(MinigameIntroPlay());
    }

    protected override void ProcessInput()
    {
        base.ProcessInput();

        if (!isMinigameActive || !rotationStarted)
        {
            return;
        }

        float evaluatedRotation = AdditionalMath.Modulus(
            rotatingElement.eulerAngles.z,
            cardinalAngleSpacing
        );

        if (
            (evaluatedRotation < angleErrorMargin)
            || (evaluatedRotation > (cardinalAngleSpacing - angleErrorMargin))
        )
        {
            SucceedTiming();
        }
        else
        {
            FailTiming();
        }
    }

    private void SucceedTiming()
    {
        correctHitCounter = Mathf.Min(correctHitCounter + 1, maxCorrectHits);
        Debug.Log("Hits: " + correctHitCounter);

        minigameAnimator.SetTrigger("pulse");
        pulseFX.Play();
        AudioManager.PlaySFX(pulseSFX, Camera.main.transform.position);
    }

    private void FailTiming()
    {
        correctHitCounter = Mathf.Max(correctHitCounter - 2, 0);
        minigameAnimator.SetTrigger("fail");
        AudioManager.PlaySFX(failSFX, Camera.main.transform.position);
    }

    private IEnumerator FinishRotation()
    {
        rotationStarted = false;

        ritualEffectiveness = Mathf.Clamp01((float)correctHitCounter / maxCorrectHits);

        yield return new WaitForSeconds(2f);

        FinishMinigame();
    }

    private IEnumerator MinigameIntroPlay()
    {
        yield return new WaitForSeconds(introTime);

        rotationStarted = true;
    }

    protected override bool HasTutorialPlayed()
    {
        return SaveManager.Instance.GetAbundanceMinigamePlayed();
    }
}
