using UnityEngine;

public class RotationStatue : MonoBehaviour
{
    [SerializeField] private GameObject statue;
    [SerializeField] private int correctDirection;

    private int currentDirection = 0;
    private bool isCorrect = false;

    public bool IsCorrect
    { 
        get { return isCorrect; }
    }

    public void Rotate()
    {
        if (GameStatus.isOpenChest == true)
        {
            return;
        }

        statue.transform.Rotate(0, 90, 0);
        currentDirection += 1;

        SFX_Controller.Instance.StatueRotation();

        if (currentDirection > 3)
        {
            currentDirection = 0;
        }

        if (currentDirection == correctDirection)
        {
            isCorrect = true;
        }
        else
        { 
            isCorrect = false;
        }
    }
}
