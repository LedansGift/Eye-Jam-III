using System;
using System.Collections.Generic;
using UnityEngine;

public enum EndingCard
{
    vampLowPower,
    vampMediumPower,
    vampHighPower,
    semiApocalypse,
    fullApocalypse,
    lowPresence,
    highPresence,
    soulLost,
    unsatisfactoryWork,
    satisfactoryWork,
    vampNoPower
}

public class EndingManager : DayManager
{
    private const int POWER_MEDIUM_THRESHOLD = 250;
    private const int POWER_HIGH_THRESHOLD = 350;
    private const int PRESENCE_HIGH_THRESHOLD = 70;

    public static EventHandler<List<EndingCard>> OnShowEnding;

    [SerializeField]
    private ChangeMusicSO endingMusic;

    public override void EndDay()
    {
        bool weekFailed = AttributeManager.Instance.EvaluateAttributeFailConditions();

        if (weekFailed)
        {
            OnToggleLoadingScreenUI?.Invoke(this, weekFailed);
        }
        else
        {
            ResolveEnding();
        }
    }

    private void ResolveEnding()
    {
        bool apocalypseAvoided = false;
        bool greatPowerGained = false;
        bool goodPowerGained = false;
        bool lowProfileObserved = false;

        List<EndingCard> endingCards = new List<EndingCard>();

        if (SaveManager.Instance.GetPower() <= 0)
        {
            endingCards.Add(EndingCard.vampNoPower);
            OnShowEnding?.Invoke(this, endingCards);
            return;
        }

        if (SaveManager.Instance.GetPower() >= POWER_HIGH_THRESHOLD)
        {
            endingCards.Add(EndingCard.vampHighPower);
            greatPowerGained = true;
        }
        else if (SaveManager.Instance.GetPower() >= POWER_MEDIUM_THRESHOLD)
        {
            endingCards.Add(EndingCard.vampMediumPower);
            goodPowerGained = true;
        }
        else
        {
            endingCards.Add(EndingCard.vampLowPower);
        }

        if (SaveManager.Instance.GetApocalypseCount() >= 2)
        {
            endingCards.Add(EndingCard.fullApocalypse);
        }
        else if (SaveManager.Instance.GetApocalypseCount() >= 1)
        {
            endingCards.Add(EndingCard.semiApocalypse);
        }
        else
        {
            apocalypseAvoided = true;

            if (goodPowerGained)
            {
                if (
                    (SaveManager.Instance.GetPresence() + SaveManager.Instance.GetThreat())
                    >= (PRESENCE_HIGH_THRESHOLD * 2)
                )
                {
                    endingCards.Add(EndingCard.highPresence);
                }
                else
                {
                    endingCards.Add(EndingCard.lowPresence);

                    lowProfileObserved = true;
                }
            }
        }

        if (SaveManager.Instance.GetSoulCompromised() > 0)
        {
            endingCards.Add(EndingCard.soulLost);
        }
        else
        {
            if (apocalypseAvoided && (greatPowerGained || (goodPowerGained && lowProfileObserved)))
            {
                endingCards.Add(EndingCard.satisfactoryWork);
            }
            else
            {
                endingCards.Add(EndingCard.unsatisfactoryWork);
            }
        }

        AudioManager.SetNewMusicTrack(endingMusic);

        OnShowEnding?.Invoke(this, endingCards);
    }
}
