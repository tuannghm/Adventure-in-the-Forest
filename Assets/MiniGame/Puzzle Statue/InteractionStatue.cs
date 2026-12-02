using UnityEngine;

public class InteractionStatue : MonoBehaviour, Interactable
{
    [SerializeField] private RotationStatue rotationStatue;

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

    public bool Interact(Interactor interactor)
    {
        rotationStatue.Rotate();
        return true;
    }
}