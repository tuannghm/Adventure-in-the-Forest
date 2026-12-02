using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManager : MonoBehaviour
{
    public GameObject setting;
    public GameObject menu;

    public void Start()
    {
        setting.SetActive(false);
        menu.SetActive(true);
    }
    private void OnEnable()
    {
        GameStatus.InMainMenu = true;
        StartCoroutine(CorouTineReturnMenu());
    }

    public IEnumerator CorouTineReturnMenu()
    {
        if (GameStatus.returnMenu)
        {
           
            yield return new WaitForSeconds(0.5f);
            FadeInFadeOut.Instance.StartFadeIn();
            while (FadeInFadeOut.Instance.isFading)
            {
                yield return null;
            }          
              GameStatus.returnMenu = false;
        }
    }
    public void StartGame()
    {
        SFX_Controller.Instance.ClickSound();

        GameStatus.ResetGameStatus();
        GameStatus.GameIsLoadScene = true;

        StartCoroutine(StartGameRoutine());
    }

    public IEnumerator StartGameRoutine()
    {
        if (FadeInFadeOut.Instance != null)
        {
            FadeInFadeOut.Instance.StartFadeOut();
          
            while (FadeInFadeOut.Instance.isFading)
            {
                yield return null;
            }
            
        }

        SceneManager.LoadScene("SampleScene");
        
    }

    public void Setting()
    {
        SFX_Controller.Instance.ClickSound();

        setting.SetActive(true);
        menu.SetActive(false);
    }

    public void BackToMenu()
    {
        SFX_Controller.Instance.ClickSound();

        setting.SetActive(false);
        menu.SetActive(true);
    }

    public void QuitGame()
    {
        SFX_Controller.Instance.ClickSound();

        Application.Quit();
    }
}
