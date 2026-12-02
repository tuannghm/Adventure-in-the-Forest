using UnityEngine;

public class InteractionChestPuzzleStatue : MonoBehaviour, Interactable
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

    [SerializeField] private ChestOfPuzzleStatue chestOfPuzzleStatue;
    public bool Interact(Interactor interactor)
    {
        if (chestOfPuzzleStatue != null)
        {
            chestOfPuzzleStatue.ShowMessage();
        }
        return true;
    }
}