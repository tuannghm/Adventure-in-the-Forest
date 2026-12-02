using UnityEngine;

public class QuestPaper_Controller : MonoBehaviour
{
    [SerializeField] private GameObject questPaperUI;

    private bool isOpen = false;
    void Start()
    {
        CloseQuestUI();
    }

    void Update()
    {

        if (!QuestPaper_Manager.Instance.CheckItem())
        {
            return;
        }
        if (GameStatus.isInventoryOpen || GameStatus.isDialogueOpen || GameStatus.UIMenuIsOpen
           || GameStatus.isMapOpen || GameStatus.isOpenTutorial || GameStatus.isPlayingHASGlobal)
        {
            return;
        }
      
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ToggleQuestUI();
        }

        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleQuestUI();
        }

    }

    private void ToggleQuestUI()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            OpenQuestUI();

            SFX_Controller.Instance.QuestPaperOpen();
        }
        else
        {
            CloseQuestUI();

            SFX_Controller.Instance.QuestPaperClose();
        }
    }

    public void OpenQuestUI()
    {
        questPaperUI.SetActive(true);
        GameStatus.isQuestPaperOpen = true;
    }

    public void CloseQuestUI()
    {
        questPaperUI.SetActive(false);
        GameStatus.isQuestPaperOpen = false;
    }

}
