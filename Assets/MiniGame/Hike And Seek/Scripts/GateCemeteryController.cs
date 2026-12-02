using UnityEngine;

public class GateCemeteryController : MonoBehaviour
{
    [SerializeField] private GameObject gateCemeteryBlock;

    public void OpenGate()
    {
        if (gateCemeteryBlock != null)
        {
            gateCemeteryBlock.SetActive(false);
            
        }
    }
}