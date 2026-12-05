using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActiveRitualPageUI : MonoBehaviour
{
    [SerializeField]
    private Image backgroundImage;

    [SerializeField]
    private Color standardColour;

    [SerializeField]
    private Color unavailableColour;

    [SerializeField]
    private Color apocalypticColour;

    [SerializeField]
    private GameObject completedMarker;

    [SerializeField]
    private TextMeshProUGUI ritualNameText;

    [SerializeField]
    private TextMeshProUGUI ritualDescriptionText;

    [SerializeField]
    private TextMeshProUGUI ritualCostText;

    [SerializeField]
    private TextMeshProUGUI ritualPowerText;

    [SerializeField]
    private TextMeshProUGUI ritualPresenceText;

    [SerializeField]
    private TextMeshProUGUI ritualThreatText;

    public void SetupRitualPage(RitualSO ritual, bool enoughBlood, bool ritualCompleted)
    {
        if (ritualCompleted)
        {
            backgroundImage.color = unavailableColour;
        }
        else if (ritual.apocalypticRitual)
        {
            backgroundImage.color = apocalypticColour;
        }
        else
        {
            backgroundImage.color = standardColour;
        }

        ritualNameText.text = ritual.ritualName;
        ritualDescriptionText.text = ritual.ritualDescription;
        ritualCostText.text = ritual.bloodCost.ToString();
        ritualPowerText.text = ritual.powerAdjust.ToString();
        ritualPresenceText.text = ritual.presenceAdjust.ToString();
        ritualThreatText.text = ritual.threatAdjust.ToString();

        //Enable not enough blood marker

        completedMarker.SetActive(ritualCompleted);
    }
}
