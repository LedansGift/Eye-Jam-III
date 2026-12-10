using System;
using TMPro;
using UnityEngine;

public class EnthrallGameplayUI : MonoBehaviour
{
    private bool timerStart = false;

    private float timer = 30f;

    [SerializeField]
    private TextMeshProUGUI timerText;

    [SerializeField]
    private EnthrallBloodUI bloodUI;

    // [SerializeField]
    // private TextMeshProUGUI bloodText;

    // [SerializeField]
    // private TextMeshProUGUI bloodTextOverlay;

    [SerializeField]
    private CanvasGroupFader uiFader;

    private void Start()
    {
        uiFader.SetCanvasGroupAlpha(0f);

        EnthrallMinigameManager.OnToggleMinigameUI += ToggleUI;
        EnthrallMinigameManager.OnStartTimerUI += StartTimer;
        EnthrallMinigameManager.OnGainBloodUI += UpdateBlood;
    }

    void OnDisable()
    {
        EnthrallMinigameManager.OnToggleMinigameUI -= ToggleUI;
        EnthrallMinigameManager.OnStartTimerUI -= StartTimer;
        EnthrallMinigameManager.OnGainBloodUI -= UpdateBlood;
    }

    void Update()
    {
        if (!timerStart)
        {
            return;
        }

        timer -= Time.deltaTime;

        timerText.text = timer.ToString("0");

        if (timer <= 0f)
        {
            timerStart = false;
        }
    }

    private void UpdateBlood(object sender, int bloodAmount)
    {
        // bloodText.text = bloodAmount.ToString();
        // bloodTextOverlay.text = bloodAmount.ToString();

        bloodUI.UpdateBloodNumber(bloodAmount);
    }

    private void StartTimer(object sender, float timerDuration)
    {
        timer = timerDuration;
        timerStart = true;
    }

    private void ToggleUI(object sender, bool toggle)
    {
        uiFader.ToggleFade(toggle);

        //Reset timer and blood UI values

        if (toggle)
        {
            //bloodText.text = "0";
            bloodUI.UpdateBloodNumber(0);
        }
    }
}
