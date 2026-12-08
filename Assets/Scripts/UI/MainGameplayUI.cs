using System;
using UnityEngine;

public class MainGameplayUI : MonoBehaviour
{
    [SerializeField]
    private CanvasGroupFader uiFader;

    private static EventHandler<bool> OnToggleUI;

    private void Awake()
    {
        OnToggleUI += ToggleUIEvent;
    }

    void OnDisable()
    {
        OnToggleUI -= ToggleUIEvent;
    }

    private void ToggleUIEvent(object sender, bool toggle)
    {
        uiFader.ToggleFade(toggle);
    }

    public static void ToggleGameplayUI(bool toggle)
    {
        OnToggleUI?.Invoke(null, toggle);
    }
}
