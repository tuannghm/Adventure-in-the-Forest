using UnityEngine;

public class InteractionBell : MonoBehaviour, Interactable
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

    [SerializeField] private PuzzleBell puzzleBell;
    public bool Interact(Interactor interactor)
    {
        puzzleBell.RingTheBell();
        
        return true;
    }
}
