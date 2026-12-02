using UnityEngine;

public class BillboardMaster : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform targetToFollow; 
    [SerializeField] private Vector3 offset = new Vector3(0f, 2f, 0f); 

    private Transform mainCameraTransform;

    void Start()
    {
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        if (targetToFollow != null)
        {
            transform.position = targetToFollow.position + offset;
        }

        if (mainCameraTransform != null)
        {
            transform.rotation = mainCameraTransform.rotation;
        }
    }
}