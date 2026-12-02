using UnityEngine;

public class HideAndShowKey : MonoBehaviour
{
    [SerializeField] private GameObject yellow_Key;
    [SerializeField] private GameObject blue_Key;

    private void Start()
    {
        yellow_Key.SetActive(false);
        blue_Key.SetActive(false);
    }

    public void ShowYellowKey()
    {
        yellow_Key.SetActive(true);
    }

    public void ShowBlueKey()
    {
        blue_Key.SetActive(true);
    }

}
