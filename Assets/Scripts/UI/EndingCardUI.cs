using UnityEngine;

public class EndingCardUI : MonoBehaviour
{
    private EndingUI endingUI;

    [SerializeField]
    private Animator cardAnimator;

    [SerializeField]
    private CanvasGroupFader cardFader;

    void Start()
    {
        cardFader.SetCanvasGroupAlpha(0f);
        cardFader.ToggleBlockRaycasts(false);
    }

    public void ShowCard(EndingUI endingUI)
    {
        this.endingUI = endingUI;

        cardFader.SetCanvasGroupAlpha(1f);
        cardFader.ToggleBlockRaycasts(true);

        cardAnimator.SetTrigger("reveal");
    }

    public void FinishCard()
    {
        cardFader.ToggleFade(false);
        cardFader.ToggleBlockRaycasts(false);

        endingUI.ContinueEnding();
    }

    public void FinishGame()
    {
        endingUI.EndGame();
    }
}
