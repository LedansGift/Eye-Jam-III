using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public void StartGame()
    {
        SaveManager.Instance.ResetSave();
    }
}
