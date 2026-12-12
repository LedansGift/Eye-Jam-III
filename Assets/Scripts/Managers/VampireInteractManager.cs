using System;
using UnityEngine;

public class VampireInteractManager : MonoBehaviour
{
    [SerializeField]
    private bool openCastleOnConvoEnd = false;

    private int conversationIndex = 0;

    [SerializeField]
    private int requiredConversations = 1;

    [SerializeField]
    private EnvironmentInteractable vampireInteract;

    [SerializeField]
    private ConversationSO[] availableConversations;

    [SerializeField]
    private SFXObject conversationStartSFX;

    public static Action OnOpenCastle;

    private void Start()
    {
        vampireInteract.OnEnvironmentInteracted += TryStartConversation;
    }

    void OnDisable()
    {
        vampireInteract.OnEnvironmentInteracted -= TryStartConversation;
    }

    private void StartConversation(ConversationSO conversation)
    {
        PlayerInteractor.Instance.SetInteractorBusy(true);

        AudioManager.PlaySFX(conversationStartSFX, Camera.main.transform.position);

        CinematicManager.Instance.PlayCinematic(conversation, EndConversation);
    }

    private void EndConversation()
    {
        if (openCastleOnConvoEnd)
        {
            openCastleOnConvoEnd = false;
            OnOpenCastle?.Invoke();
        }

        PlayerInteractor.Instance.DelayInteractorUnbusy();

        conversationIndex++;
    }

    private void TryStartConversation()
    {
        if (conversationIndex >= availableConversations.Length)
        {
            //Popup saying the mirror remains quiet

            TextBarkManager.SpawnBark(
                vampireInteract.transform.position,
                Vector2.zero,
                "The mirror remains silent",
                Color.crimson
            );

            return;
        }

        StartConversation(availableConversations[conversationIndex]);
    }

    public void SetOpenCastleOnConversationEnd()
    {
        openCastleOnConvoEnd = true;
    }

    public bool AreRequiredConversationsFinished()
    {
        return conversationIndex >= requiredConversations;
    }
}
