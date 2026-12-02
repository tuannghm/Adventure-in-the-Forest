using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class EndGame : MonoBehaviour
{
    [SerializeField] private GameObject endGameUi;
    [SerializeField] private GameObject two_Star;
    [SerializeField] private GameObject three_Star;

    private void Start()
    {
        two_Star.SetActive(false);
        three_Star.SetActive(false);
        endGameUi.SetActive(false);
    }

    public void GameOver()
    {
        endGameUi.SetActive(true);
        if (GameStatus.hasBlueKey)
        {
            three_Star.SetActive(true);
            two_Star.SetActive(false);
        }
        else
        {

            two_Star.SetActive(true);
            three_Star.SetActive(false);
        }

        GameStatus.UIEndGameIsOpen = true;
    }

    public void ReplayGame()
    {
        StartCoroutine(ReplayCoroutine());
    }

    public IEnumerator ReplayCoroutine()
    {
        GameStatus.isDialogueOpen = false;
        GameStatus.isInventoryOpen = false;

        FadeInFadeOut.Instance.StartFadeOut();

        while (FadeInFadeOut.Instance.isFading)
        {
            yield return null;
        }

        GameStatus.GameIsLoadScene = true;
        GameStatus.UIEndGameIsOpen = false;

        string currentSceneName = SceneManager.GetActiveScene().name;

        SceneManager.LoadScene(currentSceneName);

        GameStatus.ResetGameStatus();
    }

    public void MainMenuButton()
    {
        StartCoroutine(ReturnMainMenu());
    }

    public IEnumerator ReturnMainMenu()
    {
        
        GameStatus.returnMenu = true;
        GameStatus.UIEndGameIsOpen = false;

        FadeInFadeOut.Instance.StartFadeOut();

        while (FadeInFadeOut.Instance.isFading)
        {
            yield return null;
        }
        SceneManager.LoadScene("StartScene");
    }
}
