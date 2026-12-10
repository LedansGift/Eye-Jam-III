using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BloodUI : MonoBehaviour
{
    protected int targetBloodAmount = 0;
    protected int displayedBloodAmount = 0;

    private int MAX_BLOOD = 250;

    private float numberUpdateTimer = 0f;
    private float bloodSliderAdjustSpeed = 0.2f;

    private const float TIME_BETWEEN_NUMBER_CHANGE = 0.015f;

    [SerializeField]
    protected Transform barkSpawnPoint;

    [SerializeField]
    private TextMeshProUGUI bloodNumberText;

    [SerializeField]
    private TextMeshProUGUI bloodNumberTextOverlay;

    [SerializeField]
    private Slider bloodSlider;

    protected virtual void Awake()
    {
        BloodManager.OnNewBloodAmount += UpdateBloodNumber;
    }

    private void Start()
    {
        SetDisplayBlood(displayedBloodAmount);
    }

    protected virtual void OnDisable()
    {
        BloodManager.OnNewBloodAmount -= UpdateBloodNumber;
    }

    void Update()
    {
        CheckDisplayBloodUpdate();
        UpdateBloodSlider();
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

    private void UpdateBloodSlider()
    {
        float targetBloodRatio = Mathf.Clamp01((float)targetBloodAmount / MAX_BLOOD);

        if (bloodSlider.value == targetBloodRatio)
        {
            return;
        }

        bloodSlider.value = Mathf.MoveTowards(
            bloodSlider.value,
            targetBloodRatio,
            bloodSliderAdjustSpeed * Time.deltaTime
        );
    }

    private void UpdateDisplayedBloodCount(int countChange)
    {
        displayedBloodAmount += countChange;
        SetDisplayBlood(displayedBloodAmount);
    }

    private void SetDisplayBlood(int bloodNumber)
    {
        bloodNumberText.text = bloodNumber.ToString();
        bloodNumberTextOverlay.text = bloodNumber.ToString();
    }

    private void UpdateBloodNumber(object sender, int newBlood)
    {
        targetBloodAmount = newBlood;
        //Play SFX / VFX
        //Display floating text for amount gained / lost

        int bloodChange = targetBloodAmount - displayedBloodAmount;

        Color textColour = Color.softGreen;

        if (bloodChange < 0)
        {
            textColour = Color.crimson;
        }

        TextBarkManager.SpawnBark(
            barkSpawnPoint.position,
            Vector2.up,
            bloodChange.ToString(),
            textColour,
            TextBarkSize.small
        );
    }
}
