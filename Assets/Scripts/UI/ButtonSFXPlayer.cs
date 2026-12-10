using UnityEngine;

public class ButtonSFXPlayer : MonoBehaviour
{
    [SerializeField]
    private SFXObject clickSFX;

    public void ClickSound()
    {
        AudioManager.PlaySFX(clickSFX, Camera.main.transform.position);
    }
}
