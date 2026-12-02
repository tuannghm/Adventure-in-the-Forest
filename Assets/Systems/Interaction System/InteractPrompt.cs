using UnityEngine;

public class InteractPrompt : MonoBehaviour
{
    [SerializeField] private GameObject uiPanel;
    [SerializeField] private Transform _uiPosition;
    private void Start()
    {
        Hide();
    }
    public void Show(Vector3 position)
    {
        uiPanel.SetActive(true);
        _uiPosition.position = position;
    }

    public void Hide()
    {
        uiPanel.SetActive(false);
    }
}
