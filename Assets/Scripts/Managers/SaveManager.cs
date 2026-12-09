using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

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
        Instance = this;

        transform.SetParent(null);

        DontDestroyOnLoad(this);
    }

    public void ResetSave()
    {
        bloodAmount = 0;
        power = 0;
        presence = 0;
        threat = 0;
        apocalypseCount = 0;
        soulCompromised = 0;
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
