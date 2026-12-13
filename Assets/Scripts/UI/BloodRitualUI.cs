using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BloodRitualUI : MonoBehaviour
{
    private int activeRitualPageIndex = 0;
    private float wheelSpinTime = 0.25f;
    private Vector3 targetRotation;
    private Vector3 wheelVelocity;

    private BloodRitualManager bloodRitualManager;

    //private RitualPageUI activePage;

    [SerializeField]
    private float angleBetweenPages = 20f;

    [SerializeField]
    private Color bloodAvailableColour;

    [SerializeField]
    private Color bloodUnavailableColour;

    [SerializeField]
    private CanvasGroupFader ritualFader;

    [SerializeField]
    private TextMeshProUGUI pageCounter;

    [SerializeField]
    private TextMeshProUGUI bloodCostText;

    [SerializeField]
    private TextMeshProUGUI bloodCostTextUnderlay;

    [SerializeField]
    private Button startRitualButton;

    [SerializeField]
    private RitualPageUI[] pageUIs;

    [SerializeField]
    private Transform pageUIHolder;

    [SerializeField]
    private RitualSO[] rituals;

    [SerializeField]
    private SFXObject papersMoveSFX;

    private void Start()
    {
        ritualFader.SetCanvasGroupAlpha(0f);
        ritualFader.ToggleBlockRaycasts(false);

        foreach (RitualPageUI pageUI in pageUIs)
        {
            pageUI.gameObject.SetActive(false);
        }

        for (int i = 0; i < rituals.Length; i++)
        {
            pageUIs[i].gameObject.SetActive(true);
            pageUIs[i].SetupRitualPage(rituals[i]);
            pageUIs[i].transform.eulerAngles = new Vector3(0f, 0f, -angleBetweenPages * i);
        }
    }

    private void OnEnable()
    {
        BloodRitualManager.OnToggleRitualUI += ToggleRitualUI;
    }

    private void OnDisable()
    {
        BloodRitualManager.OnToggleRitualUI -= ToggleRitualUI;
    }

    private void Update()
    {
        RotateRitualWheel();
    }

    private void RotateRitualWheel()
    {
        pageUIHolder.eulerAngles = Vector3.SmoothDamp(
            pageUIHolder.eulerAngles,
            targetRotation,
            ref wheelVelocity,
            wheelSpinTime
        );
    }

    private void ToggleRitualUI(object sender, bool toggle)
    {
        if (!bloodRitualManager)
        {
            bloodRitualManager = sender as BloodRitualManager;
        }

        ritualFader.ToggleFade(toggle);
        ritualFader.ToggleBlockRaycasts(toggle);

        AudioManager.PlaySFX(papersMoveSFX, Camera.main.transform.position);

        if (toggle)
        {
            UpdateRitualPages();
        }

        UpdateStartRitualButton();
        UpdatePageCounter();
        UpdateBloodCostText();
    }

    private void UpdateStartRitualButton()
    {
        startRitualButton.interactable = pageUIs[activeRitualPageIndex].GetRitualAvailability();
    }

    private void UpdateBloodCostText()
    {
        if (
            BloodManager.Instance
            && BloodManager.Instance.HasBloodAmount(rituals[activeRitualPageIndex].bloodCost)
        )
        {
            bloodCostText.color = bloodAvailableColour;
        }
        else
        {
            bloodCostText.color = bloodUnavailableColour;
        }

        bloodCostText.text = rituals[activeRitualPageIndex].bloodCost.ToString();
        bloodCostTextUnderlay.text = rituals[activeRitualPageIndex].bloodCost.ToString();
    }

    private void UpdateRitualPages()
    {
        foreach (RitualPageUI pageUI in pageUIs)
        {
            pageUI.UpdateRitualPage();
        }
    }

    private void UpdatePageCounter()
    {
        pageCounter.text = (activeRitualPageIndex + 1).ToString() + " / " + rituals.Length;
    }

    private void SetNewTargetRotation()
    {
        targetRotation = new Vector3(0f, 0f, angleBetweenPages * activeRitualPageIndex);
    }

    public void SelectNextRitual()
    {
        int newRitualIndex = (int)AdditionalMath.Modulus(activeRitualPageIndex + 1, rituals.Length);
        activeRitualPageIndex = newRitualIndex;
        SetNewTargetRotation();

        UpdateStartRitualButton();

        UpdatePageCounter();
        UpdateBloodCostText();
    }

    public void SelectPreviousRitual()
    {
        int newRitualIndex = (int)AdditionalMath.Modulus(activeRitualPageIndex - 1, rituals.Length);
        activeRitualPageIndex = newRitualIndex;
        SetNewTargetRotation();

        UpdateStartRitualButton();

        UpdatePageCounter();
        UpdateBloodCostText();
    }

    public void CommenceChosenRitual()
    {
        if (!bloodRitualManager)
        {
            Debug.Log("No Ritual Manager");
        }

        pageUIs[activeRitualPageIndex].SetRitualAccomplished();

        bloodRitualManager.InitiateRitual(rituals[activeRitualPageIndex]);
    }

    public void CancelRitual()
    {
        if (!bloodRitualManager)
        {
            Debug.Log("No Ritual Manager");
        }

        bloodRitualManager.CancelRitual();
    }
}
