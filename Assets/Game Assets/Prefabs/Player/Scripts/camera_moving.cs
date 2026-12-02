using UnityEngine;

public class camera_moving : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow")]
    [SerializeField] private float smooth = 8f;

    [Header("Rotate")]
    [SerializeField] private float rotateSpeed = 300f;
    [SerializeField] private bool hideCursorWhenRotate = true;

    [Header("Zoom")]
    [SerializeField] private float zoomSpeed = 4f;     
    [SerializeField] private float minDistance = 3f;  
    [SerializeField] private float maxDistance = 7f;   

    private Vector3 offset;
    public void ChangeSensitivity(float value)
    {
        rotateSpeed = value;
    }

    private void Start()
    {
        offset = transform.position - target.position;

        float initialDistance = offset.magnitude;
        if (initialDistance < minDistance) minDistance = initialDistance - 1f;
        if (initialDistance > maxDistance) maxDistance = initialDistance + 1f;
    }

    private void LateUpdate()
    {
        if (GameStatus.isDialogueOpen 
            || GameStatus.isInventoryOpen 
            || GameStatus.UIMenuIsOpen || GameStatus.UIEndGameIsOpen
            || GameStatus.isMapOpen || GameStatus.isQuestPaperOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        if (target == null) return;

        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X");

            Quaternion rotation = Quaternion.AngleAxis(
                mouseX * rotateSpeed * Time.deltaTime,
                Vector3.up
            );

            offset = rotation * offset;

            if (hideCursorWhenRotate)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
        else
        {
            if (hideCursorWhenRotate)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        float scrollInput = Input.GetAxis("Mouse ScrollWheel");

        if (Mathf.Abs(scrollInput) > 0.01f)
        {
            float currentDistance = offset.magnitude;
            currentDistance -= scrollInput * zoomSpeed;
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        
            offset = offset.normalized * currentDistance;
        }

        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smooth * Time.deltaTime
        );
        transform.LookAt(target.position);
    }
}
