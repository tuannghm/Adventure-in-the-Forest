using UnityEngine;

public class Tutorial_Controller : MonoBehaviour
{
    [SerializeField] private GameObject tutorialpaper;
    [SerializeField] private GameObject tutorialIcon;
    private bool isOpen = false;

    void Start()
    {
        tutorialpaper.SetActive(false);
    }


    void Update()
    {
        bool HideIcon = (GameStatus.isInventoryOpen
         || GameStatus.isDialogueOpen || GameStatus.UIEndGameIsOpen
         || GameStatus.UIMenuIsOpen || GameStatus.isQuestPaperOpen
         || GameStatus.isMapOpen || GameStatus.isPlayingHASGlobal);
         
        tutorialIcon.SetActive(!HideIcon);

        if (HideIcon)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            ToggleTutorialUI();
        }

        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleTutorialUI();
        }
    }

    public void ToggleTutorialUI()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            tutorialpaper.SetActive(true);

            GameStatus.isOpenTutorial = true;
        }
        else
        {
            tutorialpaper.SetActive(false);

            GameStatus.isOpenTutorial = false;
        }
    }
}
