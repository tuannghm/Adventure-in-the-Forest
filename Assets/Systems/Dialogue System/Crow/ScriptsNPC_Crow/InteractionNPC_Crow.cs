using UnityEngine;

public class InteractionNPC_Crow : MonoBehaviour, Interactable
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

    [SerializeField] private DialogueNPC_Crow dialogueNPC_Crow;

    public bool Interact(Interactor interactor)
    {
        if (dialogueNPC_Crow != null)
        {
            dialogueNPC_Crow.ShowMessage();
        }
        return true;
    }
}
