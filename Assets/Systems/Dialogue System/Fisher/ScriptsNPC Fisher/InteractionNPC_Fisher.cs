using UnityEngine;

public class InteractionNPC_Fisher : MonoBehaviour, Interactable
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

    [SerializeField] private DialogueNPC_Fisher dialogueNPC_Fisher;

    public bool Interact(Interactor interactor)
    {
        if (dialogueNPC_Fisher != null)
        {
            dialogueNPC_Fisher.ShowMessage();
        }
        return true;
    }
}
