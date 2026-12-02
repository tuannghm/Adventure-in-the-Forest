using UnityEngine;

public class InteractionChest_Miner : MonoBehaviour, Interactable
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

    [SerializeField] private AwardChest awardChest;
    [SerializeField] private Animator chestAnimator;

    public bool Interact(Interactor interactor)
    {
        chestAnimator.SetTrigger("Open");
        SFX_Controller.Instance.ChestOpeningPlay();

        awardChest.Award();

        uiPosition.transform.position = new Vector3(0, 999, 0);
        return true;
    }
}