using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RitualPageUI : MonoBehaviour
{
    private bool ritualCompleted = false;
    private bool enoughAvailableBlood = false;
    private RitualSO ritual;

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

    public void SetupRitualPage(RitualSO ritual)
    {
        this.ritual = ritual;

        if (ritual.apocalypticRitual)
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
    }

    public void UpdateRitualPage()
    {
        if (!ritual)
        {
            return;
        }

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

        completedMarker.SetActive(ritualCompleted);

        enoughAvailableBlood = BloodManager.Instance.HasBloodAmount(ritual.bloodCost);

        //Update blood icon if not enough blood
    }

    // public bool CheckAvailableStatus()
    // {

    // }



    public bool GetRitualAvailability()
    {
        if (enoughAvailableBlood && !ritualCompleted)
        {
            return true;
        }

        return false;
    }

    public void SetRitualAccomplished()
    {
        //ritual had been done and is now greyed out
        ritualCompleted = true;
    }
}
