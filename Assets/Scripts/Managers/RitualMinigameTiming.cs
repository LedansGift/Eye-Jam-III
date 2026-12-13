using System;
using System.Collections;
using UnityEngine;

public class RitualMinigameTiming : RitualMinigame
{
    private bool daggerAttack = false;
    private bool daggerCooldown = false;
    private int timesAttacked = 0;
    private int attacksAllowed = 3;
    private float daggerMoveTime = 0.35f;
    private float daggerCooldownTime = 0.5f;
    private float distanceForMovementSwap = 0.1f;
    private Vector3 movementVelocity;

    [SerializeField]
    private Transform leftMaxDistance;

    [SerializeField]
    private Transform rightMaxDistance;

    [SerializeField]
    private Transform hitTarget;

    private Transform movementTarget;

    [SerializeField]
    private Transform ritualDaggerTransform;

    [SerializeField]
    private Animator daggerAnimator;

    [SerializeField]
    private SFXObject stabSFX;

    [SerializeField]
    private ParticleSystem bloodFX;

    void Update()
    {
        if (isMinigameActive && !daggerAttack)
        {
            MoveDagger();
        }
    }

    private void MoveDagger()
    {
        ritualDaggerTransform.position = Vector3.SmoothDamp(
            ritualDaggerTransform.position,
            movementTarget.position,
            ref movementVelocity,
            daggerMoveTime
        );

        if (
            Vector3.Distance(ritualDaggerTransform.position, movementTarget.position)
            < distanceForMovementSwap
        )
        {
            Debug.Log("Swap");
            SwapKnifeDirection();
        }
    }

    private void SwapKnifeDirection()
    {
        if (movementTarget == leftMaxDistance)
        {
            movementTarget = rightMaxDistance;
        }
        else
        {
            movementTarget = leftMaxDistance;
        }
    }

    protected override void DelayedStart()
    {
        base.DelayedStart();

        SaveManager.Instance.SetTimingMinigamePlayed();
    }

    public override void StartMinigame()
    {
        base.StartMinigame();

        timesAttacked = 0;

        daggerAttack = false;
        daggerCooldown = false;

        ritualDaggerTransform.position = leftMaxDistance.position;
        movementTarget = rightMaxDistance;
    }

    protected override void ProcessInput()
    {
        base.ProcessInput();

        if (!isMinigameActive)
        {
            return;
        }

        if (!daggerAttack && !daggerCooldown)
        {
            StartCoroutine(PerformDaggerAttack());
        }
    }

    private float CalculateDaggerAccuracy()
    {
        float distanceToTarget = Mathf.Abs(hitTarget.position.x - ritualDaggerTransform.position.x);

        return Mathf.Clamp01(
            Mathf.Pow(
                AdditionalMath.Remap(distanceToTarget, rightMaxDistance.position.x, 0f, 0f, 1f),
                2f
            )
        );
    }

    private float EvaluateOverallAccuracy()
    {
        return ritualEffectiveness / attacksAllowed;
    }

    private IEnumerator PerformDaggerAttack()
    {
        daggerAttack = true;
        daggerCooldown = true;

        daggerAnimator.SetTrigger("thrust");

        AudioManager.PlaySFX(stabSFX, Camera.main.transform.position);

        bloodFX.Play();

        timesAttacked++;

        //Play dagger animation
        ritualEffectiveness += CalculateDaggerAccuracy();

        Debug.Log("Accuracy: " + CalculateDaggerAccuracy());

        yield return new WaitForSeconds(2f);

        if (timesAttacked < 3)
        {
            daggerAttack = false;

            yield return new WaitForSeconds(daggerCooldownTime);

            daggerCooldown = false;
        }
        else
        {
            // Play animation of ritual happening
            yield return new WaitForSeconds(1f);
            // When it finished, call finished minigame
            ritualEffectiveness = EvaluateOverallAccuracy();
            FinishMinigame();
            //Finish Minigame
        }
    }

    protected override bool HasTutorialPlayed()
    {
        return SaveManager.Instance.GetTimingMinigamePlayed();
    }
}
