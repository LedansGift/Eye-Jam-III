using UnityEngine;
using UnityEngine.UI;

public class AttributeUI : MonoBehaviour
{
    [SerializeField]
    private Slider powerSlider;

    [SerializeField]
    private Slider presenceSlider;

    [SerializeField]
    private Slider threatSlider;

    void Awake()
    {
        powerSlider.value = 0f;
        presenceSlider.value = 0f;
        threatSlider.value = 0f;

        AttributeManager.OnNewPowerValue += UpdatePowerSlider;
        AttributeManager.OnNewPresenceValue += UpdatePresenceSlider;
        AttributeManager.OnNewThreatValue += UpdateThreatSlider;
    }

    void OnDisable()
    {
        AttributeManager.OnNewPowerValue -= UpdatePowerSlider;
        AttributeManager.OnNewPresenceValue -= UpdatePresenceSlider;
        AttributeManager.OnNewThreatValue -= UpdateThreatSlider;
    }

    private void UpdatePowerSlider(object sender, float sliderPosition)
    {
        powerSlider.value = sliderPosition;
    }

    private void UpdatePresenceSlider(object sender, float sliderPosition)
    {
        presenceSlider.value = sliderPosition;
    }

    private void UpdateThreatSlider(object sender, float sliderPosition)
    {
        threatSlider.value = sliderPosition;
    }
}
