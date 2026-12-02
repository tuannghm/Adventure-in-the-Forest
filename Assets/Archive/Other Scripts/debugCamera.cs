using UnityEngine;

public class CameraDebug : MonoBehaviour
{
    private void OnDisable()
    {
        Debug.Log("Camera bị Disable: " + gameObject.name);
    }

    private void OnDestroy()
    {
        Debug.Log("Camera bị Destroy: " + gameObject.name);
    }
}