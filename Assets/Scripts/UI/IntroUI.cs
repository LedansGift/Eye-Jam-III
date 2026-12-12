using System;
using UnityEngine;

public class IntroUI : MonoBehaviour
{
    private IntroManager introManager;

    [SerializeField]
    private CanvasGroupFader fader;

    [SerializeField]
    private Animator introAnimator;

    void Awake()
    {
        fader.SetCanvasGroupAlpha(1f);
        fader.ToggleBlockRaycasts(true);

        IntroManager.OnStartIntro += StartIntro;
    }

    void OnDisable()
    {
        IntroManager.OnStartIntro -= StartIntro;
    }

    private void StartIntro(object sender, EventArgs e)
    {
        introManager = sender as IntroManager;

        introAnimator.SetTrigger("reveal");
    }

    public void EndIntro()
    {
        fader.ToggleFade(false);
        fader.ToggleBlockRaycasts(false);

        introManager.StartDay();
    }
}
