using UnityEngine;

public class Interaction_Gate : MonoBehaviour,Interactable
{
    [SerializeField] private DialogueGate dialogueGate;
    [SerializeField] private string interactPrompt;

    public string InteractPrompt => interactPrompt;

    [SerializeField] private Transform uiPosition;

    public Transform UiPosition => uiPosition;
    public bool Interact(Interactor interactor)
    {

        if (GameStatus.isMainGateOpen)
        {
            return false;
        }

        dialogueGate.ShowMessage();
        return true;
    }

}
