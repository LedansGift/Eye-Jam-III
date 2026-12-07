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
    private Transform selectionGraphic;

    [SerializeField]
    private Transform[] selectionGraphicPositions;

    private void Awake()
    {
        selectFader.SetCanvasGroupAlpha(0f);
        selectFader.ToggleBlockRaycasts(false);

        BloodWineSelectManager.OnToggleSelectUI += ToggleUI;
    }

    void OnDisable()
    {
        BloodWineSelectManager.OnToggleSelectUI -= ToggleUI;
    }

    public void SelectWineType(int wineType)
    {
        confirmButton.interactable = true;
        activeSelection = wineType;

        selectionGraphic.position = selectionGraphicPositions[wineType].position;
        selectionGraphic.gameObject.SetActive(true);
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

        selectionGraphic.gameObject.SetActive(false);
    }
}
