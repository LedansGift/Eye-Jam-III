using System;
using UnityEngine;

public class AttributeManager : MonoBehaviour
{
    private int powerValue = 0;
    private int presenceValue = 0;
    private int threatValue = 0;

    private const int POWER_MAX = 300;
    private const int PRESENCE_MAX = 100;
    private const int PRESENCE_DANGER_THRESHOLD = 85;
    private const int THREAT_MAX = 100;
    private const int THREAT_DANGER_THRESHOLD = 85;

    public static AttributeManager Instance { get; private set; }

    public static EventHandler<float> OnNewPowerValue;
    public static EventHandler<float> OnNewPresenceValue;
    public static EventHandler<float> OnNewThreatValue;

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

    public void UpdatePowerValue(int amountChange)
    {
        powerValue = Mathf.Clamp(powerValue + amountChange, 0, POWER_MAX);

        OnNewPowerValue?.Invoke(this, (float)powerValue / POWER_MAX);
    }

    public void UpdatePresenceValue(int amountChange)
    {
        presenceValue = Mathf.Clamp(presenceValue + amountChange, 0, PRESENCE_MAX);

        OnNewPresenceValue?.Invoke(this, (float)presenceValue / PRESENCE_MAX);
    }

    public void UpdateThreatValue(int amountChange)
    {
        threatValue = Mathf.Clamp(threatValue + amountChange, 0, THREAT_MAX);

        OnNewThreatValue?.Invoke(this, (float)threatValue / THREAT_MAX);
    }
}
