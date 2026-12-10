using UnityEngine;

public class VampireInteractManager : MonoBehaviour
{
    private int conversationIndex = 0;

    [SerializeField]
    private int requiredConversations = 1;

    [SerializeField]
    private EnvironmentInteractable vampireInteract;

    [SerializeField]
    private ConversationSO[] availableConversations;

    [SerializeField]
    private SFXObject conversationStartSFX;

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
        PlayerInteractor.Instance.DelayInteractorUnbusy();

        conversationIndex++;
    }

    private void TryStartConversation()
    {
        if (conversationIndex >= availableConversations.Length)
        {
            //Popup saying the mirror remains quiet
            return;
        }

        StartConversation(availableConversations[conversationIndex]);
    }

    public bool AreRequiredConversationsFinished()
    {
        return conversationIndex >= requiredConversations;
    }
}
