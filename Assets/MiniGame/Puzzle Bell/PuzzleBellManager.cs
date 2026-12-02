using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleBellManager : MonoBehaviour
{
    [SerializeField] private PuzzleBell[] puzzleBells;
    [SerializeField] private float timeBetweenBells = 1f;
    [SerializeField] private GameObject[] uiPosition;
    [SerializeField] private ChestOfPuzzleBellAnimator chestOfPuzzleBellAnimator;

    private List<int> correctPattern = new List<int>();
    private List<int> playerInput = new List<int>();


    private bool isPuzzleFinished = false;
    public bool IsPuzzleFinished
    {
        get { return isPuzzleFinished; }
    }

    public void StartPuzzle()
    {
        if (GameStatus.isPlayingPattern || isPuzzleFinished)
        {
            return;
        }
        GameStatus.isPressButton = true;
        GameStatus.isBeginPuzzleBell = true;

        playerInput.Clear();
        GeneratePattern();

        StartCoroutine(PlayPattern());
    }

    private void GeneratePattern()
    {
        correctPattern.Clear();

        correctPattern.Add(3);
        correctPattern.Add(1);
        correctPattern.Add(2);
        correctPattern.Add(5);
        correctPattern.Add(4);
    }

    private IEnumerator PlayPattern()
    {
        GameStatus.isPlayingPattern = true;

        foreach (int bellID in correctPattern)
        {
            yield return new WaitForSeconds(1f);

            puzzleBells[bellID - 1].PlayPuzzleBell();

            yield return new WaitForSeconds(timeBetweenBells);
        }

        GameStatus.isPlayingPattern = false;
    }

    public void RegisterInput(int bellID)
    {
        if (GameStatus.isPlayingPattern || isPuzzleFinished)
            return;

        playerInput.Add(bellID);
        int currentIndex = playerInput.Count - 1;

        if (playerInput[currentIndex] != correctPattern[currentIndex])
        {
            playerInput.Clear();
            return;
        }

        if (playerInput.Count == correctPattern.Count)
        {
            chestOfPuzzleBellAnimator.OpenChest();
            SFX_Controller.Instance.ChestOpeningPlay();

            isPuzzleFinished = true;
            GameStatus.isOpenChest_PuzzleBell = true;

            foreach (GameObject ui in uiPosition)
            {
                ui.transform.position = new Vector3(0, 999, 0);
            }
        }
    }
}