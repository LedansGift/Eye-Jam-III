using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private bool timingMinigamePlayed = false;
    private bool precisionMinigamePlayed = false;
    private bool abundanceMinigamePlayed = false;
    private bool enthrallMinigamePlayed = false;

    private int bloodAmount = 0;

    private int power = 0;
    private int presence = 0;
    private int threat = 0;

    private int apocalypseCount = 0;

    private int soulCompromised = 0;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Debug.Log("New Instance Set");
        Instance = this;

        transform.SetParent(null);

        DontDestroyOnLoad(this);
    }

    public void ResetSave()
    {
        timingMinigamePlayed = false;
        precisionMinigamePlayed = false;
        abundanceMinigamePlayed = false;
        enthrallMinigamePlayed = false;

        bloodAmount = 0;
        power = 0;
        presence = 0;
        threat = 0;
        apocalypseCount = 0;
        soulCompromised = 0;
    }

    public bool GetTimingMinigamePlayed()
    {
        return timingMinigamePlayed;
    }

    public bool GetPrecisionMinigamePlayed()
    {
        return precisionMinigamePlayed;
    }

    public bool GetAbundanceMinigamePlayed()
    {
        return abundanceMinigamePlayed;
    }

    public bool GetEnthrallMinigamePlayed()
    {
        return enthrallMinigamePlayed;
    }

    public int GetBloodAmount()
    {
        return bloodAmount;
    }

    public int GetPower()
    {
        return power;
    }

    public int GetPresence()
    {
        return presence;
    }

    public int GetThreat()
    {
        return threat;
    }

    public int GetApocalypseCount()
    {
        return apocalypseCount;
    }

    public int GetSoulCompromised()
    {
        return soulCompromised;
    }

    public void SetTimingMinigamePlayed()
    {
        timingMinigamePlayed = true;
    }

    public void SetPrecisionMinigamePlayed()
    {
        precisionMinigamePlayed = true;
    }

    public void SetAbundanceMinigamePlayed()
    {
        abundanceMinigamePlayed = true;
    }

    public void SetEnthrallMinigamePlayed()
    {
        enthrallMinigamePlayed = true;
    }

    public void SetBloodAmount(int bloodAmount)
    {
        this.bloodAmount = bloodAmount;
    }

    public void SetPower(int power)
    {
        this.power = power;
    }

    public void SetPresence(int presence)
    {
        this.presence = presence;
    }

    public void SetThreat(int threat)
    {
        this.threat = threat;
    }

    public void IncrementApocalypseCount()
    {
        apocalypseCount++;
    }

    public void IncrementSoulCompromised()
    {
        soulCompromised++;
    }
}
