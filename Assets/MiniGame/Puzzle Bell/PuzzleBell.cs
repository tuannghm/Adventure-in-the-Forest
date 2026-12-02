using UnityEngine;

public class PuzzleBell : MonoBehaviour
{
    [SerializeField] private Animator bellAnimator;
    [SerializeField] private int bellID;
    [SerializeField] private PuzzleBellManager manager;
    [SerializeField] private GameObject BellMess;

    public int BellID
    {
        get { return bellID; }
    }

    public void Start()
    {
        BellMess.SetActive(false);
    }
    private void Update()
    {
        if (BellMess.activeSelf && Input.GetMouseButtonDown(0))
        {
            BellMess.SetActive(false);

            GameStatus.isDialogueOpen = false;
        }
    }

    public void RingTheBell()
    {
        if (!GameStatus.isPressButton)
        {
            GameStatus.isDialogueOpen = true;
            BellMess.SetActive(true);
        }

        if (!GameStatus.isBeginPuzzleBell ||GameStatus.isFinishPuzzleBell
            ||GameStatus.isPlayingPattern|| manager.IsPuzzleFinished)
        {
            return;
        }
        
        PlayPuzzleBell();

        manager.RegisterInput(bellID);
    }

    public void PlayPuzzleBell()
    {
        bellAnimator.SetTrigger("Ring");
        SFX_Controller.Instance.BellSound();
    }
}