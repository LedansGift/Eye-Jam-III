using System.Collections;
using UnityEngine;

public class RitualMinigamePrecision : RitualMinigame
{
    private bool moveBar = false;

    private bool inputHeld = false;
    private float barStationaryTimeCount = 0f;
    private float barStationaryTimeDuration = 2f;
    private float minStationaryTime = 1.25f;
    private float maxStationaryTime = 2.25f;
    private float correctZoneTime = 0f;
    private float maxCorrectZoneTime = 6.5f;

    private float chantVolume = 0.2f;

    private float minigameTimer = 0f;

    private float minigameDuration = 10f;

    [SerializeField]
    private float distanceToBarForPoints = 0.5f;

    [SerializeField]
    private float barMoveTime = 0.5f;
    private float playerMoveTime = 0.3f;

    [SerializeField]
    private float playerTargetMoveSpeed = 10f;

    [SerializeField]
    private float playerTargetMaxVerticalMovement = 5f;

    private Vector3 barMovementVelocity;
    private Vector3 playerMovementVelocity;
    private Vector3 barMovementTarget;

    [SerializeField]
    private RectTransform correctBarTransform;

    [SerializeField]
    private RectTransform playerTargetTransform;

    [SerializeField]
    private RectTransform playerBallTransform;

    [SerializeField]
    private RectTransform topMaxDistanceBar;

    [SerializeField]
    private RectTransform bottomMaxDistanceBar;

    [SerializeField]
    private Animator minigameAnimator;

    [SerializeField]
    private AudioSource chantAudio;

    void Awake()
    {
        chantAudio.volume = 0f;
    }

    void Update()
    {
        if (!isMinigameActive || !moveBar)
        {
            return;
        }

        MoveCorrectBar();
        MovePlayerBall();
        TryAdjustBarPosition();
        UpdatePlayerTarget();
        CheckPlayerBallDistance();
    }

    private void MoveCorrectBar()
    {
        correctBarTransform.anchoredPosition = Vector3.SmoothDamp(
            correctBarTransform.anchoredPosition,
            barMovementTarget,
            ref barMovementVelocity,
            barMoveTime
        );
    }

    private void MovePlayerBall()
    {
        playerBallTransform.anchoredPosition = Vector3.SmoothDamp(
            playerBallTransform.anchoredPosition,
            playerTargetTransform.anchoredPosition,
            ref playerMovementVelocity,
            playerMoveTime
        );
    }

    private void TryAdjustBarPosition()
    {
        barStationaryTimeCount += Time.deltaTime;

        if (barStationaryTimeCount > barStationaryTimeDuration)
        {
            barStationaryTimeCount = 0f;
            barStationaryTimeDuration = Random.Range(minStationaryTime, maxStationaryTime);

            barMovementTarget = new Vector3(
                0f,
                Random.Range(
                    bottomMaxDistanceBar.anchoredPosition.y,
                    topMaxDistanceBar.anchoredPosition.y
                )
            );
        }
    }

    private void UpdatePlayerTarget()
    {
        float directionMult = 1f;

        if (!inputHeld)
        {
            directionMult = -1f;
        }

        //playerTargetTransform.rect.y = 5f;

        playerTargetTransform.anchoredPosition = new Vector3(
            0f,
            Mathf.Clamp(
                playerTargetTransform.anchoredPosition.y
                    + (directionMult * playerTargetMoveSpeed * Time.deltaTime),
                -playerTargetMaxVerticalMovement,
                playerTargetMaxVerticalMovement
            )
        );
    }

    private void CheckPlayerBallDistance()
    {
        if (
            Vector3.Distance(playerBallTransform.position, correctBarTransform.position)
            < distanceToBarForPoints
        )
        {
            correctZoneTime += Time.deltaTime;
            minigameAnimator.SetBool("active", true);
            chantAudio.volume = chantVolume;
        }
        else
        {
            minigameAnimator.SetBool("active", false);
            chantAudio.volume = 0f;
        }

        // Debug.Log(
        //     "Distance to bar: "
        //         + Vector3.Distance(playerBallTransform.position, correctBarTransform.position)
        // );

        minigameTimer += Time.deltaTime;

        if (minigameTimer > minigameDuration)
        {
            StartCoroutine(StopMinigame());
        }
    }

    public override void StartMinigame()
    {
        base.StartMinigame();

        minigameTimer = 0f;
        correctZoneTime = 0f;

        playerBallTransform.anchoredPosition = Vector3.zero;
        playerTargetTransform.anchoredPosition = Vector3.zero;
        correctBarTransform.anchoredPosition = Vector3.zero;

        barMovementTarget = correctBarTransform.anchoredPosition;

        inputHeld = false;

        moveBar = true;

        minigameAnimator.SetBool("active", false);
    }

    protected override void DelayedStart()
    {
        base.DelayedStart();

        SaveManager.Instance.SetPrecisionMinigamePlayed();
    }

    protected override void ProcessInput()
    {
        base.ProcessInput();

        if (!isMinigameActive)
        {
            return;
        }

        //Set input held based on mouse being down

        inputHeld = true;
    }

    protected override void ProcessMouseRelease()
    {
        if (!isMinigameActive)
        {
            return;
        }

        inputHeld = false;
    }

    private IEnumerator StopMinigame()
    {
        moveBar = false;

        ritualEffectiveness = correctZoneTime / maxCorrectZoneTime;

        minigameAnimator.SetBool("active", false);
        chantAudio.volume = 0f;

        yield return new WaitForSeconds(2f);

        FinishMinigame();
    }

    protected override bool HasTutorialPlayed()
    {
        return SaveManager.Instance.GetPrecisionMinigamePlayed();
    }
}
