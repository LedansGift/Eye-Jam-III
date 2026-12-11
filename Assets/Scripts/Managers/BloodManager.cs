using System;
using UnityEngine;

public class BloodManager : MonoBehaviour
{
    [SerializeField]
    private bool gameStartBloodAdd = true;

    private int currentBlood;
    private const int GAME_START_BLOOD = 100;
    private const int NEW_WEEK_BLOOD_BUDGET = 100;

    public static BloodManager Instance { get; private set; }
    public static EventHandler<int> OnNewBloodAmount;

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
        if (gameStartBloodAdd)
        {
            SetNewBloodAmount(GAME_START_BLOOD);
        }
        else
        {
            SetNewBloodAmount(SaveManager.Instance.GetBloodAmount() + NEW_WEEK_BLOOD_BUDGET);
        }
    }

    private void SetNewBloodAmount(int newBlood)
    {
        currentBlood = newBlood;
        OnNewBloodAmount?.Invoke(this, currentBlood);

        SaveManager.Instance.SetBloodAmount(currentBlood);
    }

    public bool HasBloodAmount(int bloodAmount)
    {
        return currentBlood >= bloodAmount;
    }

    public void AddBlood(int bloodAmount)
    {
        SetNewBloodAmount(currentBlood + bloodAmount);
    }

    public void SpendBlood(int bloodAmount)
    {
        SetNewBloodAmount(Mathf.Max(0, currentBlood - bloodAmount));
    }
}
