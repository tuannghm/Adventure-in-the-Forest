using UnityEngine;

public class PuzzelManager : MonoBehaviour
{
    [SerializeField] private RotationStatue[] statues;
    [SerializeField] private GameObject[] UiPosition;
    [SerializeField] private ChestOfPuzzleStatueAnimator chestOfPuzzleStatueAnimator;

    private void Update()
    {
        if (GameStatus.isOpenChest == true)
        {
            return;
        }
        CheckCorrect();
    }

    public void CheckCorrect()
    {
        foreach (var checkCorrect in statues)
        {
            if (checkCorrect.IsCorrect == false)
            {
                return;
            }
        }

        chestOfPuzzleStatueAnimator.OpenChest();

        SFX_Controller.Instance.ChestOpeningPlay();

        GameStatus.isOpenChest = true;

        foreach (var position in UiPosition)
        {
            position.transform.position = new Vector3(0, 999, 0);
        }
    }
}
        
