using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AttributeUI : MonoBehaviour
{
    [SerializeField]
    private GameObject dangerSymbol;

    [SerializeField]
    private Slider powerSlider;

    [SerializeField]
    private Slider presenceSlider;

    [SerializeField]
    private TextMeshProUGUI presenceText;

    [SerializeField]
    private TextMeshProUGUI presenceTextUnderlay;

    [SerializeField]
    private Slider threatSlider;

    [SerializeField]
    private TextMeshProUGUI threatText;

    [SerializeField]
    private TextMeshProUGUI threatTextUnderlay;

    void Awake()
    {
        dangerSymbol.SetActive(false);

        powerSlider.value = 0f;
        presenceSlider.value = 0f;
        threatSlider.value = 0f;

        AttributeManager.OnNewPowerValue += UpdatePowerSlider;
        AttributeManager.OnNewPresenceValue += UpdatePresenceSlider;
        AttributeManager.OnNewThreatValue += UpdateThreatSlider;

        AttributeManager.OnToggleDanger += ToggleThreatSprite;
    }

    void OnDisable()
    {
        AttributeManager.OnNewPowerValue -= UpdatePowerSlider;
        AttributeManager.OnNewPresenceValue -= UpdatePresenceSlider;
        AttributeManager.OnNewThreatValue -= UpdateThreatSlider;

        AttributeManager.OnToggleDanger -= ToggleThreatSprite;
    }

    private void UpdatePowerSlider(object sender, float sliderPosition)
    {
        powerSlider.value = sliderPosition;
    }

    private void UpdatePresenceSlider(object sender, float sliderPosition)
    {
        presenceSlider.value = sliderPosition;

        presenceText.text = (sliderPosition * 100f).ToString("0") + "%";
        presenceTextUnderlay.text = (sliderPosition * 100f).ToString("0") + "%";
    }

    private void UpdateThreatSlider(object sender, float sliderPosition)
    {
        threatSlider.value = sliderPosition;
        threatText.text = (sliderPosition * 100f).ToString("0") + "%";
        threatTextUnderlay.text = (sliderPosition * 100f).ToString("0") + "%";
    }

    private void ToggleThreatSprite(object sender, bool toggle)
    {
        dangerSymbol.SetActive(toggle);
    }
}
