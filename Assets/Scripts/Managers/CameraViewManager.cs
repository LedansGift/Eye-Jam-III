using UnityEngine;

public class CameraViewManager : MonoBehaviour
{
    private InputManager inputManager;

    [SerializeField]
    private Transform viewTracker;

    [SerializeField]
    private float cameraLookaheadRatio;

    private void Start()
    {
        inputManager = InputManager.Instance;
    }

    private void Update()
    {
        SetTrackerPosition();
    }

    private void SetTrackerPosition()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(inputManager.MousePosition);
        Vector2 cameraTargetPosition =
            (mousePosition + (cameraLookaheadRatio - 1) * Vector2.zero) / cameraLookaheadRatio;

        viewTracker.position = cameraTargetPosition;
    }
}
