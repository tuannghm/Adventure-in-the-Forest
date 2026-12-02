
using UnityEngine;

public class InteractionChest_PuzzleBell : MonoBehaviour, Interactable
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

    [SerializeField] private ChestOfPuzzleBell chestOfPuzzleBell;
    public bool Interact(Interactor interactor)
    {
        if (chestOfPuzzleBell != null)
        {
            chestOfPuzzleBell.ShowMessage();
        }
        return true;
    }
}