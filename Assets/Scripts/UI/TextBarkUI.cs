using TMPro;
using UnityEngine;

public class TextBarkUI : MonoBehaviour
{
    private bool barkActive = false;
    private float barkMovementSpeed = 0.5f;
    private float barkTimer;
    private float barkFadeThreshold = 0.5f;
    private float barkDisappearTime = 3f;

    private Vector2 moveDirection;

    [SerializeField]
    private TextMeshProUGUI barkTextMesh;

    [SerializeField]
    private CanvasGroupFader fader;

    private void Start()
    {
        fader.SetCanvasGroupAlpha(0f);
    }

    private void Update()
    {
        if (!barkActive)
        {
            return;
        }

        MoveBark();
    }

    private void MoveBark()
    {
        transform.position += (Vector3)moveDirection * barkMovementSpeed * Time.deltaTime;

        barkTimer += Time.deltaTime;

        if (barkTimer >= barkFadeThreshold * barkDisappearTime)
        {
            float faderValue = Mathf.Lerp(
                1f / barkFadeThreshold,
                0f,
                barkTimer / barkDisappearTime
            );

            fader.SetCanvasGroupAlpha(faderValue);
        }

        if (barkTimer > barkDisappearTime)
        {
            barkActive = false;
            fader.SetCanvasGroupAlpha(0f);
        }
    }

    public void SpawnBark(string barkText, Color barkColour, Vector2 barkMoveDirection)
    {
        barkTextMesh.text = barkText;
        barkTextMesh.color = barkColour;
        moveDirection = barkMoveDirection;

        fader.ToggleFade(true);

        barkActive = true;
        barkTimer = 0f;
    }
}
