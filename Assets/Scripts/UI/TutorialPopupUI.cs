using System;
using UnityEngine;

public class TutorialPopupUI : MonoBehaviour
{
    private Action OnCloseTutorial;

    [SerializeField]
    private CanvasGroupFader tutorialFader;

    void Start()
    {
        tutorialFader.SetCanvasGroupAlpha(0f);
        tutorialFader.ToggleBlockRaycasts(false);
    }

    public void OpenTutorial(Action onCloseTutorial)
    {
        tutorialFader.ToggleFade(true);
        tutorialFader.ToggleBlockRaycasts(true);

        OnCloseTutorial = onCloseTutorial;
    }

    public void CloseTutorial()
    {
        tutorialFader.ToggleFade(false);
        tutorialFader.ToggleBlockRaycasts(false);

        OnCloseTutorial();
    }
}
