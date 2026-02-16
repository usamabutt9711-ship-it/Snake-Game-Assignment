using UnityEngine;
public enum InputMode
{
    Auto,
    Keyboard,
    Touch
}

public class SwipeInput : MonoBehaviour
{
    [Header("Swipe Settings")]
    public float swipeSensitivity = 0.02f;

    [Header("Keyboard Settings")]
    public float keyboardSensitivity = 1f;

    private float lastPosX;
    private float horizontal;

    public InputMode inputMode = InputMode.Auto;
    public float GetHorizontal()
    {
        return horizontal;
    }

    void Update()
    {
        switch (inputMode)
        {
            case InputMode.Keyboard:
                HandleKeyboardAndMouse();
                break;

            case InputMode.Touch:
                HandleTouch();
                break;

            case InputMode.Auto:
                if (Application.isMobilePlatform)
                    HandleTouch();
                else
                    HandleKeyboardAndMouse();
                break;
        }
    }

    void HandleTouch()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
                lastPosX = touch.position.x;

            if (touch.phase == TouchPhase.Moved)
            {
                float delta = touch.position.x - lastPosX;
                horizontal = delta * swipeSensitivity;
                lastPosX = touch.position.x;
            }
        }
        else
        {
            horizontal = 0;
        }
    }

    void HandleKeyboardAndMouse()
    {
        float keyInput = Input.GetAxis("Horizontal");

        if (Input.GetMouseButtonDown(0))
            lastPosX = Input.mousePosition.x;

        if (Input.GetMouseButton(0))
        {
            float delta = Input.mousePosition.x - lastPosX;
            horizontal = delta * swipeSensitivity;
            lastPosX = Input.mousePosition.x;
        }
        else
        {
            horizontal = keyInput * keyboardSensitivity;
        }
    }
}
