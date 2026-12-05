using TMPro;
using UnityEngine;

public class BloodUI : MonoBehaviour
{
    private int targetBloodAmount = 0;
    private int displayedBloodAmount = 0;
    private float numberUpdateTimer = 0f;

    private const float TIME_BETWEEN_NUMBER_CHANGE = 0.015f;

    [SerializeField]
    private TextMeshProUGUI bloodNumberText;

    private void Awake()
    {
        BloodManager.OnNewBloodAmount += UpdateBloodNumber;

        SetDisplayBlood(displayedBloodAmount);
    }

    void OnDisable()
    {
        BloodManager.OnNewBloodAmount -= UpdateBloodNumber;
    }

    void Update()
    {
        CheckDisplayBloodUpdate();
    }

    private void CheckDisplayBloodUpdate()
    {
        if (targetBloodAmount == displayedBloodAmount)
        {
            return;
        }

        numberUpdateTimer += Time.deltaTime;

        if (numberUpdateTimer >= TIME_BETWEEN_NUMBER_CHANGE)
        {
            numberUpdateTimer = 0f;

            if (targetBloodAmount > displayedBloodAmount)
            {
                UpdateDisplayedBloodCount(1);
            }
            else
            {
                UpdateDisplayedBloodCount(-1);
            }
        }
    }

    private void UpdateDisplayedBloodCount(int countChange)
    {
        displayedBloodAmount += countChange;
        SetDisplayBlood(displayedBloodAmount);
    }

    private void SetDisplayBlood(int bloodNumber)
    {
        bloodNumberText.text = bloodNumber.ToString();
    }

    private void UpdateBloodNumber(object sender, int newBlood)
    {
        targetBloodAmount = newBlood;
        //Play SFX / VFX
        //Display floating text for amount gained / lost
    }
}
