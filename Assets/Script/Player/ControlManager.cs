
using Lean.Touch;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlManager : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private float minSwipeDistance = 50f;

    private void OnEnable()
    {
        LeanTouch.OnFingerSwipe += HandleSwipe;
    }

    private void OnDisable()
    {
        LeanTouch.OnFingerSwipe -= HandleSwipe;
    }

    private void HandleSwipe(LeanFinger finger)
    {
        if (GameManager.CurrentGameState != GameState.PLAYING)
            return;

        Vector2 swipe = finger.SwipeScreenDelta;

        if (swipe.magnitude < minSwipeDistance)
            return;

        if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
        {
            // Horizontal
            playerMovement.ChangeLane(
                swipe.x > 0 ? 1 : -1
            );
        }
        else
        {
            // Vertical
            if (swipe.y > 0)
            {
                playerMovement.Jump();
            }
            else
            {
                playerMovement.FastFall();
            }
        }
    }

    private void Update()
    {
        if (GameManager.CurrentGameState != GameState.PLAYING)
            return;

        if (Keyboard.current[Key.W].wasPressedThisFrame || Keyboard.current[Key.UpArrow].wasPressedThisFrame)
            playerMovement.Jump();
        if (Keyboard.current[Key.A].wasPressedThisFrame || Keyboard.current[Key.LeftArrow].wasPressedThisFrame)
            playerMovement.ChangeLane(-1);
        if (Keyboard.current[Key.S].wasPressedThisFrame || Keyboard.current[Key.DownArrow].wasPressedThisFrame)
            playerMovement.FastFall();
        if (Keyboard.current[Key.D].wasPressedThisFrame || Keyboard.current[Key.RightArrow].wasPressedThisFrame)
            playerMovement.ChangeLane(1);
    }
}
