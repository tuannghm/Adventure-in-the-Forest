using UnityEngine;

public class ChestOfPuzzleStatueAnimator : MonoBehaviour
{

    [SerializeField] private Animator animator;

    private bool openedAnimation = false;

    public void OpenChest()
    {
        if (openedAnimation) return;

        openedAnimation = true;
        animator.SetTrigger("Open");
    }
}