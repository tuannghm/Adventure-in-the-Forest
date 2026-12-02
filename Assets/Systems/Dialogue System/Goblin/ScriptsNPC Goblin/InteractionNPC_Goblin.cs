using UnityEngine;

public class InteractionNPC_Goblin : MonoBehaviour, Interactable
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

    [SerializeField] private DialogueNPC_Goblin dialogueNPC_Goblin;

    public bool Interact(Interactor interactor)
    {
        if (dialogueNPC_Goblin != null)
        {
            dialogueNPC_Goblin.ShowMessage();
        }
        return true; 
    }
}