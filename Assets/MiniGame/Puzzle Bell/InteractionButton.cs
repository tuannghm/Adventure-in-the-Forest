using UnityEngine;

public class InteractionButton : MonoBehaviour, Interactable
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


    [SerializeField] private Animator buttonAnimation;

    [SerializeField] private PuzzleBellManager puzzleManager;
    public bool Interact(Interactor interactor)
    {
        buttonAnimation.SetTrigger("Press");
        SFX_Controller.Instance.ButtonPress();

        puzzleManager.StartPuzzle();
        return true;
    }
}
