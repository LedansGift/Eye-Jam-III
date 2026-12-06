using System.Collections;
using UnityEngine;

public class RitualMinigamePrecision : RitualMinigame
{
    private bool moveBar = false;

    private bool inputHeld = false;
    private float barStationaryTimeCount = 0f;
    private float barStationaryTimeDuration = 2f;
    private float minStationaryTime = 1.5f;
    private float maxStationaryTime = 2.5f;
    private float correctZoneTime = 0f;
    private float maxCorrectZoneTime = 5f;

    private float minigameTimer = 0f;

    private float minigameDuration = 999f;

    private float distanceToBarForPoints = 1f;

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
    private Transform correctBarTransform;

    [SerializeField]
    private Transform playerTargetTransform;

    [SerializeField]
    private Transform playerBallTransform;

    [SerializeField]
    private Transform topMaxDistanceBar;

    [SerializeField]
    private Transform bottomMaxDistanceBar;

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
        correctBarTransform.position = Vector3.SmoothDamp(
            correctBarTransform.position,
            barMovementTarget,
            ref barMovementVelocity,
            barMoveTime
        );
    }

    private void MovePlayerBall()
    {
        playerBallTransform.position = Vector3.SmoothDamp(
            playerBallTransform.position,
            playerTargetTransform.position,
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
                Random.Range(bottomMaxDistanceBar.position.y, topMaxDistanceBar.position.y)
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

        playerTargetTransform.position = new Vector3(
            0f,
            Mathf.Clamp(
                playerTargetTransform.position.y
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

        playerBallTransform.position = Vector3.zero;
        playerTargetTransform.position = Vector3.zero;
        correctBarTransform.position = Vector3.zero;

        barMovementTarget = correctBarTransform.position;

        inputHeld = false;

        moveBar = true;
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

        yield return new WaitForSeconds(2f);

        FinishMinigame();
    }
}
