using UnityEngine;
using UnityEngine.InputSystem;

public class CustomUICursor : MonoBehaviour
{
    public RectTransform cursorImage;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        cursorImage.position = Mouse.current.position.ReadValue();
    }
}
