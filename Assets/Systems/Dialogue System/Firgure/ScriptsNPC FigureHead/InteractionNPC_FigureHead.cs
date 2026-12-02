using UnityEngine;

public class InteractionNPC_FigureHead : MonoBehaviour,Interactable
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

    [SerializeField] private GameObject npc_Ha;
    [SerializeField] private DialogueNPC_FigureHead dialogueManager;

    public bool Interact(Interactor interactor)
    {

        if (HikeAndSeekManager.Instance.isPlaying)
        {
            HikeAndSeekManager.Instance.HasFoundNPC();
            if (!HikeAndSeekManager.Instance.theGameIsEnd)
            {
                dialogueManager.PlayingGameDia();
            }
            else if ( HikeAndSeekManager.Instance.theLastDiaBeforeVictory)
            {

                StartCoroutine(npc_Ha.GetComponent<DialogueNPC_FigureHead>().OpenGateDia());
                HikeAndSeekManager.Instance.theLastDiaBeforeVictory = false;

            }
        }
        else
        {
            dialogueManager.ShowMessage();
        }
        return true;
    }
}
