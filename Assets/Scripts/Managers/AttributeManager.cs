using System;
using System.Collections;
using UnityEngine;

public class AttributeManager : MonoBehaviour
{
    private int powerValue = 0;
    private int presenceValue = 0;
    private int threatValue = 0;

    private const int POWER_MAX = 400;
    private const int PRESENCE_MAX = 100;
    private const int PRESENCE_DANGER_THRESHOLD = 70;
    private const int THREAT_MAX = 100;
    private const int THREAT_DANGER_THRESHOLD = 70;

    public static AttributeManager Instance { get; private set; }

    public static EventHandler<float> OnNewPowerValue;
    public static EventHandler<float> OnNewPresenceValue;
    public static EventHandler<float> OnNewThreatValue;

    public static EventHandler<bool> OnToggleDanger;

    private void Awake()
    {
        if (Instance != null)
        {
            // Debug.LogError(
            //     "There's more than one CinematicManager! " + transform + " - " + Instance
            // );
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(DelayedStart());
    }

    private IEnumerator DelayedStart()
    {
        yield return null;

        SetPower(SaveManager.Instance.GetPower());
        SetPresence(SaveManager.Instance.GetPresence());
        SetThreat(SaveManager.Instance.GetThreat());
    }

    public bool EvaluateAttributeFailConditions()
    {
        if (
            (presenceValue >= PRESENCE_DANGER_THRESHOLD) && (threatValue >= THREAT_DANGER_THRESHOLD)
        )
        {
            return true;
        }

        return false;
    }

    private void SetPower(int newPower)
    {
        powerValue = Mathf.Clamp(newPower, 0, POWER_MAX);

        //Debug.Log("Set Power: " + newPower);

        OnNewPowerValue?.Invoke(this, (float)powerValue / POWER_MAX);
    }

    private void SetPresence(int newPresence)
    {
        presenceValue = Mathf.Clamp(newPresence, 0, PRESENCE_MAX);

        OnNewPresenceValue?.Invoke(this, (float)presenceValue / PRESENCE_MAX);
    }

    private void SetThreat(int newThreat)
    {
        threatValue = Mathf.Clamp(newThreat, 0, THREAT_MAX);

        OnNewThreatValue?.Invoke(this, (float)threatValue / THREAT_MAX);
    }

    private void EvaluateDanger()
    {
        if (EvaluateAttributeFailConditions())
        {
            OnToggleDanger?.Invoke(this, true);
        }
        else
        {
            OnToggleDanger?.Invoke(this, false);
        }
    }

    public void UpdatePowerValue(int amountChange)
    {
        SetPower(powerValue + amountChange);

        SaveManager.Instance.SetPower(powerValue);
    }

    public void UpdatePresenceValue(int amountChange)
    {
        SetPresence(presenceValue + amountChange);

        SaveManager.Instance.SetPresence(presenceValue);

        EvaluateDanger();
    }

    public void UpdateThreatValue(int amountChange)
    {
        SetThreat(threatValue + amountChange);

        SaveManager.Instance.SetThreat(threatValue);

        EvaluateDanger();
    }
}
