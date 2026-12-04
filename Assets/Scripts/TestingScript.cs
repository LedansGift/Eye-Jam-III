using System.Collections;
using UnityEngine;

public class TestingScript : MonoBehaviour
{
    [SerializeField]
    private ConversationSO testConversation;

    [SerializeField]
    private EnvironmentInteractable environmentInteractable;

    void Start()
    {
        //StartCoroutine(DelayedTestConvo());

        environmentInteractable.OnEnvironmentInteracted += PlayConvo;
    }

    private IEnumerator DelayedTestConvo()
    {
        yield return new WaitForSeconds(1f);

        CinematicManager.Instance.PlayCinematic(testConversation, ConversationFinished);
    }

    private void PlayConvo()
    {
        CinematicManager.Instance.PlayCinematic(testConversation, ConversationFinished);
    }

    private void ConversationFinished()
    {
        Debug.Log("Conversation Finished!");
    }
}
