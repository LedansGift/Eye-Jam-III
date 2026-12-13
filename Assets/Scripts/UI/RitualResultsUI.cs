using TMPro;
using UnityEngine;

public class RitualResultsUI : MonoBehaviour
{
    [SerializeField]
    private CanvasGroupFader resultsFader;

    [SerializeField]
    private CanvasGroupFader apocalypseFader;

    [SerializeField]
    private TextMeshProUGUI ritualEffectivenessText;

    [SerializeField]
    private TextMeshProUGUI powerText;

    [SerializeField]
    private TextMeshProUGUI presenceText;

    [SerializeField]
    private TextMeshProUGUI threatText;

    void Start()
    {
        resultsFader.SetCanvasGroupAlpha(0f);
        apocalypseFader.SetCanvasGroupAlpha(0f);
    }

    public void SetRitualResults(
        float ritualEffectiveness,
        int powerAdjust,
        int presenceAdjust,
        int threatAdjust
    )
    {
        apocalypseFader.SetCanvasGroupAlpha(0f);

        ritualEffectivenessText.text = (ritualEffectiveness * 100f).ToString("0") + "%";

        powerText.text = powerAdjust.ToString();

        string presencePre = "+";

        if (presenceAdjust < 0)
        {
            presencePre = "";
        }

        presenceText.text = presencePre + presenceAdjust.ToString() + "%";

        string threatPre = "+";

        if (threatAdjust < 0)
        {
            threatPre = "";
        }

        threatText.text = threatPre + threatAdjust.ToString() + "%";
    }

    public void ToggleFader(bool toggle, bool apocalypse)
    {
        resultsFader.ToggleFade(toggle);

        if (apocalypse && toggle)
        {
            apocalypseFader.ToggleFade(true);
        }
    }
}
