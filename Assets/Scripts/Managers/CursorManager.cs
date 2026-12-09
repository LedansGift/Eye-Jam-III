using System;
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    [SerializeField]
    private Texture2D defaultCursorTexture;

    [SerializeField]
    private Texture2D enthrallCursorTexture;

    private static EventHandler<bool> OnToggleEnthrallCursor;

    private void Start()
    {
        if (defaultCursorTexture)
        {
            SetCursorTexture(defaultCursorTexture);
        }

        OnToggleEnthrallCursor += SetEnthrallCursorEvent;
    }

    void OnDisable()
    {
        OnToggleEnthrallCursor -= SetEnthrallCursorEvent;
    }

    private void SetCursorTexture(Texture2D texture)
    {
        Cursor.SetCursor(texture, Vector2.zero, CursorMode.Auto);
    }

    private void SetEnthrallCursorEvent(object sender, bool toggle)
    {
        if (toggle && enthrallCursorTexture)
        {
            SetCursorTexture(enthrallCursorTexture);
        }
        else if (!toggle && defaultCursorTexture)
        {
            SetCursorTexture(defaultCursorTexture);
        }
        else
        {
            SetCursorTexture(null);
        }
    }

    public static void SetEnthrallCursor(bool toggle)
    {
        OnToggleEnthrallCursor?.Invoke(null, toggle);
    }
}
