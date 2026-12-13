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
    private Sprite positiveSprite;

    [SerializeField]
    private Sprite negativeSprite;

    [SerializeField]
    private GameObject completedMarker;

    [SerializeField]
    private TextMeshProUGUI ritualNameText;

    [SerializeField]
    private TextMeshProUGUI ritualDescriptionText;

    [SerializeField]
    private TextMeshProUGUI ritualCostText;

    [SerializeField]
    private Image powerArrow;

    [SerializeField]
    private TextMeshProUGUI ritualPowerText;

    [SerializeField]
    private Image presenceArrow;

    [SerializeField]
    private TextMeshProUGUI ritualPresenceText;

    [SerializeField]
    private Image threatArrow;

    [SerializeField]
    private TextMeshProUGUI ritualThreatText;

    private void SetAttributeText(
        TextMeshProUGUI textMesh,
        Image arrowImage,
        int attributeValue,
        bool percentage = true
    )
    {
        string preString = "+ ";
        arrowImage.transform.localEulerAngles = Vector3.zero;

        if (percentage)
        {
            arrowImage.sprite = negativeSprite;
            arrowImage.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
        }
        else
        {
            arrowImage.sprite = positiveSprite;
        }

        if (attributeValue < 0)
        {
            preString = "- ";

            if (percentage)
            {
                arrowImage.sprite = positiveSprite;
                arrowImage.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
            }
            else
            {
                arrowImage.sprite = negativeSprite;
            }
        }

        if (percentage)
        {
            textMesh.text =
                preString
                + Mathf.Abs(Mathf.RoundToInt(attributeValue * 0.5f)).ToString()
                + "% ~ "
                + Mathf.Abs(attributeValue).ToString()
                + "%";
        }
        else
        {
            textMesh.text =
                preString
                + Mathf.Abs(Mathf.RoundToInt(attributeValue * 0.5f)).ToString()
                + " ~ "
                + Mathf.Abs(attributeValue).ToString();
        }
    }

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

        if (ritual.apocalypticRitual)
        {
            ritualPowerText.text = ritual.powerAdjust.ToString();
            ritualPresenceText.text = ritual.presenceAdjust.ToString() + "%";
            ritualThreatText.text = ritual.threatAdjust.ToString() + "%";
        }
        else
        {
            SetAttributeText(ritualPowerText, powerArrow, ritual.powerAdjust, false);

            SetAttributeText(ritualPresenceText, presenceArrow, ritual.presenceAdjust);

            SetAttributeText(ritualThreatText, threatArrow, ritual.threatAdjust);
        }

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
