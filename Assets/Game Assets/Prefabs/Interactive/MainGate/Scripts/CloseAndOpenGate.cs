using UnityEngine;

public class CloseAndOpenGate : MonoBehaviour
{
    [SerializeField] private Animator mainGateAnimator;

    public void OpenGate()
    { 
       mainGateAnimator.SetTrigger("Open");
    }

}
