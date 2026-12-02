using UnityEngine;

public class HideUiPositionOfMainGate : MonoBehaviour
{
    [SerializeField] private GameObject uiToHide; 

    public void HideUI()
    {
        uiToHide.transform.position = new Vector3(0, 999, 0);
    }
}
