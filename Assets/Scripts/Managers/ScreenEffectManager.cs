using System;
using System.Collections;
using UnityEngine;

public class ScreenEffectManager : MonoBehaviour
{
    public static ScreenEffectManager Instance { get; private set; }

    [SerializeField]
    private bool initialDarkState = true;

    [SerializeField]
    private Animator effectAnimator;

    [SerializeField]
    private CanvasGroupFader darknessFader;

    [SerializeField]
    private AudioClip screenFlashSFX;

    private Action OnEffectComplete;

    private void Awake()
    {
        if (initialDarkState)
        {
            darknessFader.SetCanvasGroupAlpha(1f);
        }
        else
        {
            darknessFader.SetCanvasGroupAlpha(0f);
        }

        if (Instance != null)
        {
            // Debug.LogError(
            //     "There's more than one CinematicManager! " + transform + " - " + Instance
            // );
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private IEnumerator DelayedEffectComplete(float delayTime)
    {
        //Debug.Log("Delay Started");
        yield return new WaitForSeconds(delayTime);

        if (OnEffectComplete != null)
        {
            OnEffectComplete();
            //Debug.Log("Delay Finished");
            //OnEffectComplete = null;
        }
    }

    public void PlayEffect(ScreenEffectSO screenEffect)
    {
        OnEffectComplete = screenEffect.onEffectComplete;

        // if (delayCoroutine != null)
        // {
        //     StopCoroutine(delayCoroutine);
        // }

        switch (screenEffect.screenEffect)
        {
            case ScreenEffect.screenShake:
                //Pulse Camera? Maybe just character sprite
                OnEffectComplete();
                break;
            case ScreenEffect.whiteFlash:
                effectAnimator?.SetTrigger("flash");
                AudioManager.PlaySFX(screenFlashSFX, 1f, 5, Camera.main.transform.position);
                OnEffectComplete();
                break;
            case ScreenEffect.fadeFromBlack:
                darknessFader?.ToggleFade(false);
                StartCoroutine(DelayedEffectComplete(2f));
                break;
            case ScreenEffect.fadeToBlack:
                darknessFader?.ToggleFade(true);
                StartCoroutine(DelayedEffectComplete(2f));
                break;

            default:
                break;
        }
    }
}
