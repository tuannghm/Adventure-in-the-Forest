using UnityEngine;

public class ChangeAnimation_Fisher : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject fishingRod;

    public void Start()
    {
        fishingRod.SetActive(false);
    }

    public void ChangeAnimation()
    {
        animator.SetTrigger("Stand");
        fishingRod.SetActive(true);
    }
}
