using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BloodWineSelectUI : MonoBehaviour
{
    private int activeSelection = -1;
    private BloodWineSelectManager selectManager;

    [SerializeField]
    private CanvasGroupFader selectFader;

    [SerializeField]
    private Button confirmButton;

    [SerializeField]
    private TextMeshProUGUI bloodText;

    [SerializeField]
    private TextMeshProUGUI presenceText;

    [SerializeField]
    private TextMeshProUGUI threatText;

    [SerializeField]
    private GameObject detailBox;

    [SerializeField]
    private GameObject[] selectionGraphics;

    private void Awake()
    {
        selectFader.SetCanvasGroupAlpha(0f);
        selectFader.ToggleBlockRaycasts(false);

        detailBox.SetActive(false);

        ResetSelectionGraphics();

        BloodWineSelectManager.OnToggleSelectUI += ToggleUI;
    }

    void OnDisable()
    {
        BloodWineSelectManager.OnToggleSelectUI -= ToggleUI;
    }

    private void ResetSelectionGraphics()
    {
        foreach (GameObject selection in selectionGraphics)
        {
            selection.SetActive(false);
        }
    }

    private void UpdateDetailBox()
    {
        if (activeSelection > 1)
        {
            bloodText.text = "High";
            presenceText.text = "+20%";
            threatText.text = "+20%";
        }
        else if (activeSelection > 0)
        {
            bloodText.text = "Fair";
            presenceText.text = "+10%";
            threatText.text = "+10%";
        }
        else
        {
            bloodText.text = "Low";
            presenceText.text = "+0%";
            threatText.text = "+0%";
        }
    }

    public void SelectWineType(int wineType)
    {
        confirmButton.interactable = true;
        activeSelection = wineType;

        UpdateDetailBox();

        detailBox.SetActive(true);

        ResetSelectionGraphics();

        selectionGraphics[wineType].SetActive(true);
    }

    public void ConfirmSelection()
    {
        if (!selectManager)
        {
            Debug.Log("No Select Manager Found");
            return;
        }

        if (activeSelection < 0)
        {
            //Display bark of "choose a wine type"
            return;
        }

        selectManager.SelectWineType((WineType)activeSelection);
    }

    public void CloseMenu()
    {
        if (!selectManager)
        {
            Debug.Log("No Select Manager Found");
            return;
        }

        selectManager.CancelWineSelect();
    }

    private void ToggleUI(object sender, bool toggle)
    {
        if (!selectManager)
        {
            selectManager = sender as BloodWineSelectManager;
        }

        selectFader.ToggleFade(toggle);
        selectFader.ToggleBlockRaycasts(toggle);

        confirmButton.interactable = false;
        activeSelection = -1;

        if (!toggle)
        {
            detailBox.SetActive(false);
        }

        ResetSelectionGraphics();
    }
}
