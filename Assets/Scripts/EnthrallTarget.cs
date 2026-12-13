using System;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class EnthrallTarget : MonoBehaviour
{
    private bool targetActive = false;
    private bool enthrallActive = false;
    private bool enthralled = false;

    private float enthrallMeter = 0f;

    private Vector2 movementDirection = Vector2.right;

    private EnthrallMinigameSpawner minigameSpawner;

    private float targetMovementSpeed = 3f;

    [SerializeField]
    private bool hostileTarget = false;

    [SerializeField]
    private float targetMovementSpeedMin = 3f;

    [SerializeField]
    private float targetMovementSpeedMax = 4f;

    [SerializeField]
    private float enthrallDecaySpeed = 2f;

    [SerializeField]
    private float enthrallThreshold = 3f;

    [SerializeField]
    private GameObject targetVisual;

    [SerializeField]
    private SpriteRenderer enthrallIndicator;

    [SerializeField]
    private EnthrallInteractable targetInteract;

    [SerializeField]
    private AudioSource enthrallAudioLoop;

    private void Start()
    {
        targetVisual.SetActive(false);
        enthrallIndicator.color = new Color(1f, 1f, 1f, 0f);

        DisableTarget();

        targetInteract.OnEnvironmentEntered += TargetEntered;
        targetInteract.OnEnvironmentExited += TargetExited;
    }

    void OnDisable()
    {
        targetInteract.OnEnvironmentEntered -= TargetEntered;
        targetInteract.OnEnvironmentExited -= TargetExited;
    }

    void Update()
    {
        if (!targetActive)
        {
            return;
        }

        MoveTarget();

        if (enthralled)
        {
            enthrallAudioLoop.volume = 0f;
            return;
        }

        UpdateEnthrallMeter();
    }

    private void MoveTarget()
    {
        transform.position += (Vector3)movementDirection * targetMovementSpeed * Time.deltaTime;
    }

    private void UpdateEnthrallMeter()
    {
        if (enthrallActive)
        {
            enthrallMeter += Time.deltaTime;
            enthrallAudioLoop.volume = 1f;
        }
        else
        {
            enthrallMeter -= enthrallDecaySpeed * Time.deltaTime;
            enthrallMeter = Mathf.Max(enthrallMeter - enthrallDecaySpeed * Time.deltaTime, 0f);
            enthrallAudioLoop.volume = 0f;
        }

        //Update visual
        float enthrallRatio = enthrallMeter / enthrallThreshold;

        //enthrallIndicator.localScale = new Vector3(enthrallRatio, enthrallRatio, 1f);
        enthrallIndicator.color = new Color(1f, 1f, 1f, enthrallRatio);

        if (enthrallMeter > enthrallThreshold)
        {
            enthralled = true;
            minigameSpawner.TargetEnthralled(hostileTarget);
        }
    }

    private void TargetEntered()
    {
        enthrallActive = true;
    }

    private void TargetExited()
    {
        enthrallActive = false;
    }

    public void SetupTarget(EnthrallMinigameSpawner minigameSpawner)
    {
        this.minigameSpawner = minigameSpawner;
    }

    public void ActivateTarget(Vector3 spawnPosition, Vector2 movementDirection)
    {
        targetActive = true;
        enthrallActive = false;
        enthralled = false;
        enthrallMeter = 0f;

        targetMovementSpeed = Random.Range(targetMovementSpeedMin, targetMovementSpeedMax);

        targetInteract.ToggleActive(true);
        targetVisual.SetActive(true);

        if (movementDirection.x < 0)
        {
            targetVisual.transform.localScale = new Vector3(-2f, 2f, 1f);
        }
        else
        {
            targetVisual.transform.localScale = new Vector3(2f, 2f, 1f);
        }

        transform.position = spawnPosition;
        this.movementDirection = movementDirection;
    }

    private void DisableTarget()
    {
        targetActive = false;
        targetInteract.ToggleActive(false);
        targetVisual.SetActive(false);

        enthrallAudioLoop.volume = 0f;
    }

    public void CleanupTarget()
    {
        DisableTarget();
        TargetExited();
    }
}
