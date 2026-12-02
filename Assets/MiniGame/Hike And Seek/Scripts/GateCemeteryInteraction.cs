using UnityEngine;

public class GateCemeteryInteraction : MonoBehaviour
{
    [SerializeField] private DialogueNPC_FigureHead dialogueNPC_FigureHead;

    public void GateInteract()
    {
        if (dialogueNPC_FigureHead != null)
        {
            dialogueNPC_FigureHead.warningDia();
        }
    }
}
