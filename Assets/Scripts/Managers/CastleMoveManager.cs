using System;
using UnityEngine;

public class CastleMoveManager : MonoBehaviour
{
    private int currentPosition = 1;

    private float castleMoveTime = 0.5f;

    private float[] castleEnvironmentPositions = { 27.5f, 0f, -27.5f };
    private Vector2 castleMoveVelocity;

    private Vector3 castleTargetPosition = new Vector3();

    [SerializeField]
    private Transform castleTransform;

    [SerializeField]
    private Transform castleMover;

    [SerializeField]
    private EnvironmentInteractable leftMover;

    [SerializeField]
    private EnvironmentInteractable rightMover;

    [SerializeField]
    private SFXObject castleMoveSFX;

    void Awake()
    {
        EnthrallMinigameManager.OnToggleCastleVisuals += ToggleMovers;
        IntroManager.OnToggleCastleMovement += ToggleMovers;
        IntroManager.OnSetVampireRoom += SetVampireRoom;
    }

    private void Start()
    {
        leftMover.OnEnvironmentInteracted += TryMoveLeft;
        rightMover.OnEnvironmentInteracted += TryMoveRight;
    }

    void OnDisable()
    {
        leftMover.OnEnvironmentInteracted -= TryMoveLeft;
        rightMover.OnEnvironmentInteracted -= TryMoveRight;

        EnthrallMinigameManager.OnToggleCastleVisuals -= ToggleMovers;
        IntroManager.OnToggleCastleMovement -= ToggleMovers;
        IntroManager.OnSetVampireRoom -= SetVampireRoom;
    }

    private void Update()
    {
        MoveCastle();
    }

    private void MoveCastle()
    {
        castleTransform.position = Vector2.SmoothDamp(
            castleTransform.position,
            castleTargetPosition,
            ref castleMoveVelocity,
            castleMoveTime
        );
    }

    private void ResolveMoverButtons()
    {
        if (currentPosition <= 0)
        {
            leftMover.gameObject.SetActive(false);
        }
        else
        {
            leftMover.gameObject.SetActive(true);
        }

        if (currentPosition >= 2)
        {
            rightMover.gameObject.SetActive(false);
        }
        else
        {
            rightMover.gameObject.SetActive(true);
        }
    }

    private void TryMoveLeft()
    {
        if (currentPosition <= 0)
        {
            return;
        }

        currentPosition--;

        castleTargetPosition = new Vector3(castleEnvironmentPositions[currentPosition], 0f, 0f);

        AudioManager.PlaySFX(castleMoveSFX, Camera.main.transform.position);

        ResolveMoverButtons();
    }

    private void TryMoveRight()
    {
        if (currentPosition >= 2)
        {
            return;
        }

        currentPosition++;

        castleTargetPosition = new Vector3(castleEnvironmentPositions[currentPosition], 0f, 0f);

        AudioManager.PlaySFX(castleMoveSFX, Camera.main.transform.position);

        ResolveMoverButtons();
    }

    private void SetVampireRoom()
    {
        currentPosition = 2;
        castleTargetPosition = new Vector3(castleEnvironmentPositions[currentPosition], 0f, 0f);
        ResolveMoverButtons();
    }

    private void ToggleMovers(object sender, bool toggle)
    {
        castleMover.gameObject.SetActive(toggle);
    }
}
