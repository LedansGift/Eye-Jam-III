using System;
using UnityEngine;

public class ScreenDarkenerUI : MonoBehaviour
{
    [SerializeField]
    private bool fadeInOnStart = true;

    [SerializeField]
    private CanvasGroupFader uiFader;

    private static EventHandler<bool> OnToggleUI;

    private void Awake()
    {
        OnToggleUI += ToggleUIEvent;

        if (fadeInOnStart)
        {
            uiFader.SetCanvasGroupAlpha(1f);
            uiFader.ToggleFade(false);
        }
        else
        {
            uiFader.SetCanvasGroupAlpha(0f);
        }
    }

    void OnDisable()
    {
        OnToggleUI -= ToggleUIEvent;
    }

    private void ToggleUIEvent(object sender, bool toggle)
    {
        uiFader.ToggleFade(toggle);
    }

    public static void ToggleDarkness(bool toggle)
    {
        OnToggleUI?.Invoke(null, toggle);
    }
}
