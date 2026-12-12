using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndingUI : MonoBehaviour
{
    private int endingIndex = 0;

    private EndingManager endingManager;

    private List<EndingCard> endings;

    [SerializeField]
    private CanvasGroupFader fader;

    [SerializeField]
    private EndingCardUI[] endingCards;

    [SerializeField]
    private EndingCardUI finalCard;

    void Start()
    {
        EndingManager.OnShowEnding += ShowEnding;

        fader.SetCanvasGroupAlpha(0f);
        fader.ToggleBlockRaycasts(false);
    }

    void OnDisable()
    {
        EndingManager.OnShowEnding -= ShowEnding;
    }

    private void ShowEnding(object sender, List<EndingCard> endings)
    {
        endingManager = sender as EndingManager;

        this.endings = endings;

        fader.ToggleFade(true);
        fader.ToggleBlockRaycasts(true);

        StartCoroutine(DelayedEndingPlay());
    }

    private void BeginEndings()
    {
        endingCards[(int)endings[endingIndex]].ShowCard(this);
    }

    private void ShowFinalCard()
    {
        finalCard.ShowCard(this);
    }

    private IEnumerator DelayedEndingPlay()
    {
        yield return new WaitForSeconds(3f);

        BeginEndings();
    }

    public void ContinueEnding()
    {
        endingIndex++;

        if (endingIndex >= endings.Count)
        {
            ShowFinalCard();
            return;
        }

        endingCards[(int)endings[endingIndex]].ShowCard(this);
    }

    public void EndGame()
    {
        endingManager.RestartGame();
    }
}
