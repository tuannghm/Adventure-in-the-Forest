using UnityEngine;

public class Map_Controller : MonoBehaviour
{
    [SerializeField] private GameObject mapUIA;
    [SerializeField] private GameObject mapUIB;
    [SerializeField] private GameObject mapUIC;

    [SerializeField] private GameObject mapIcon;

    private bool isOpen = false;
    void Start()
    {
        CloseMapUI();
        mapIcon.SetActive(false);
    }

    void Update()
    {
        if (!Map_Manager.Instance.CheckItem())
        {
            return;
        }

        bool HideMapIcon = (GameStatus.isInventoryOpen 
         || GameStatus.isDialogueOpen || GameStatus.UIEndGameIsOpen
         || GameStatus.UIMenuIsOpen || GameStatus.isQuestPaperOpen
         || GameStatus.isOpenTutorial || GameStatus.isPlayingHASGlobal);

        mapIcon.SetActive(!HideMapIcon);

        if (HideMapIcon)
        {
            return;
        }
        
        if (Input.GetKeyDown(KeyCode.M))
        {
            ToggleMapUI();
        }

        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMapUI();
        }
    }

    public void ToggleMapUI()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            OpenMapUI();

            SFX_Controller.Instance.MapOpen();
        }
        else
        {
            CloseMapUI();

            SFX_Controller.Instance.MapClose();
        }
    }

    public void OpenMapUI()
    {
        mapUIA.SetActive(false);
        mapUIB.SetActive(false);
        mapUIC.SetActive(false);

        if (GameStatus.hasYellowKey)
        {
            mapUIC.SetActive(true);
        }
        else if (GameStatus.hasMeetGoblin)
        {
            mapUIB.SetActive(true);
        }
        else
        {
            mapUIA.SetActive(true);
        }

        GameStatus.isMapOpen = true;
    }

    public void CloseMapUI()
    {
        mapUIA.SetActive(false);
        mapUIB.SetActive(false);
        mapUIC.SetActive(false);

        GameStatus.isMapOpen = false;
    }

}
