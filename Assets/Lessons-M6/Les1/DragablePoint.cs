using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DragablePoint : MonoBehaviour
{
    [SerializeField] private InputActionAsset InputActionAsset;
    private InputActionMap InputActionMap;
    private InputAction leftMouseButton;

    private bool isDragging = false;
    private Camera mainCamera;
    private float grabRadius = 0.5f;

    private void OnEnable()
    {
        mainCamera = Camera.main;
        InputActionMap = InputActionAsset.FindActionMap("UI");
        leftMouseButton = InputActionMap.FindAction("Click");
        InputActionMap.Enable();
    }
    private void OnDisable()
    {
        InputActionMap.Disable();
    }

    private void Update()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, mainCamera.nearClipPlane));
        worldPos.z = transform.position.z;

        if (leftMouseButton.WasPressedThisFrame())
        {
            if (Vector2.Distance(worldPos, transform.position) <= grabRadius)
            {
                isDragging = true;
            }
        }

        if (leftMouseButton.WasReleasedThisFrame())
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector3 mousePosition = Mouse.current.position.ReadValue();
            mousePosition.z = Camera.main.nearClipPlane;
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            transform.position = worldPosition;
        }
    }
}
