using UnityEngine;

public class InteractionNPC_Witch : MonoBehaviour,Interactable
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

    [SerializeField] private DialogueNPC_Witch dialogueNPC_Witch;

    public bool Interact(Interactor interactor)
    {
        if (dialogueNPC_Witch != null)
        {
           dialogueNPC_Witch.ShowMessage();
        }
        return true; 
    }
}
