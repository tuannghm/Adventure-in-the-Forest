using UnityEngine;

public class InteractionDirt : MonoBehaviour,Interactable
{
    [SerializeField] private string interactPrompt;
    public string InteractPrompt
    {
        get { return interactPrompt; }
    }

    [SerializeField] private Transform uiPosition;
    public Transform UiPosition
    {
        get { return uiPosition; }
    }

    [SerializeField] private GameObject Dirt;

    public bool Interact(Interactor interactor)
    {
        Dirt.SetActive(false);
        SFX_Controller.Instance.DiggingDirt();

        return true;
    }
}
