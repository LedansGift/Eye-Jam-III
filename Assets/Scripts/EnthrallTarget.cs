using System;
using UnityEngine;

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
    private Transform enthrallIndicator;

    [SerializeField]
    private EnthrallInteractable targetInteract;

    private void Start()
    {
        targetVisual.SetActive(false);
        enthrallIndicator.localScale = Vector3.zero;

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
        }
        else
        {
            enthrallMeter -= enthrallDecaySpeed * Time.deltaTime;
            enthrallMeter = Mathf.Max(enthrallMeter - enthrallDecaySpeed * Time.deltaTime, 0f);
        }

        //Update visual
        float enthrallRatio = enthrallMeter / enthrallThreshold;

        enthrallIndicator.localScale = new Vector3(enthrallRatio, enthrallRatio, 1f);

        if (enthrallMeter > enthrallThreshold)
        {
            enthralled = true;
            minigameSpawner.TargetEnthralled();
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
    }

    public void CleanupTarget()
    {
        DisableTarget();
        TargetExited();
    }
}
