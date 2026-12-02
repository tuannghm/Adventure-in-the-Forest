using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class ESCManager : MonoBehaviour
{
    [SerializeField] private GameObject UiESC;
    [SerializeField] private GameObject ESCMenu;
    [SerializeField] private GameObject settingUI;

    bool isOpen = false;

    private void Start()
    {
        UiESC.SetActive(false);
        ESCMenu.SetActive(false);
        settingUI.SetActive(false);
    }

    private void Update()
    {

        bool HideSetting = (GameStatus.isDialogueOpen)
         || (GameStatus.isInventoryOpen) || (GameStatus.isOpenTutorial)
         || (GameStatus.InMainMenu) || (GameStatus.UIEndGameIsOpen)
         || (GameStatus.isMapOpen) || (GameStatus.isQuestPaperOpen);
         
        UiESC.SetActive(!HideSetting);

        if (HideSetting)
        { 
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {  
            ESCPress();
        }
    }

    public void ESCPress()
    {
        

        isOpen = !isOpen;
        if (isOpen)
        {
            SFX_Controller.Instance.SettingButtonSound();

            GameStatus.UIMenuIsOpen = true;
            ESCMenu.SetActive(isOpen);

        }
        else if (!settingUI.activeSelf)
        {
            GameStatus.UIMenuIsOpen = false;
            ESCMenu.SetActive(false);
        }
        else
        {
            settingUI.SetActive(false);
            GameStatus.UIMenuIsOpen = false;
        }
            
    }

    public void ContinueButton()
    {
        SFX_Controller.Instance.ClickSound();

        ESCMenu.SetActive(false);
        isOpen = false;

        GameStatus.UIMenuIsOpen = false;
    }

    public void MainMenuButton()
    {
        StartCoroutine(ReturnMainMenu());
    }

    public IEnumerator ReturnMainMenu()
    {
            GameStatus.returnMenu = true;
            FadeInFadeOut.Instance.StartFadeOut();

            while (FadeInFadeOut.Instance.isFading)
            {
                yield return null;
            }

            SceneManager.LoadScene("StartScene");
        }
    
    public void SettingButton()
    {
        SFX_Controller.Instance.ClickSound();

        settingUI.SetActive(true);
        ESCMenu.SetActive(false);
    }

    public void BackToESCMenu()
    {
        SFX_Controller.Instance.ClickSound();

        settingUI.SetActive(false);
        ESCMenu.SetActive(true);
    }
}
