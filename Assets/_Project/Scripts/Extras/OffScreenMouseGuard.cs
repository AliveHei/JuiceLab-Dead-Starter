using UnityEngine;

/// <summary>
/// EXTRA (not part of the assessed Before/After comparison).
/// When the mouse is outside the game window (or the window is unfocused) and no keyboard
/// key is held, the paddle stays where it is instead of chasing the clamped mouse position.
/// Keyboard control (A/D, arrows) always works.
/// Implemented without editing Paddle.cs: it records the paddle position before Paddle.Update
/// runs (execution order -1000) and restores it in LateUpdate when the mouse is off screen.
/// </summary>
[DefaultExecutionOrder(-1000)]
public class OffScreenMouseGuard : MonoBehaviour
{
    private Paddle paddle;
    private Vector3 positionBefore;

    private void Awake()
    {
        paddle = FindFirstObjectByType<Paddle>();
    }

    private void Update()
    {
        if (paddle != null) positionBefore = paddle.transform.position;
    }

    private void LateUpdate()
    {
        if (paddle == null) return;

        bool keyboardInUse = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f;
        if (keyboardInUse) return;

        if (MouseIsOffScreen()) paddle.transform.position = positionBefore;
    }

    private static bool MouseIsOffScreen()
    {
        Vector3 m = Input.mousePosition;
        return !Application.isFocused
            || m.x < 0f || m.y < 0f
            || m.x >= Screen.width || m.y >= Screen.height;
    }
}
