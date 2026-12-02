using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueGate : MonoBehaviour
{
    //Data
    [SerializeField] private GameObject dialogueUI ;
    [SerializeField] private TMP_Text textNameChar; 
    [SerializeField] private TMP_Text textContentDia;   
    [SerializeField] private Image imageChar;
    [SerializeField] private GameObject endWall;

    [SerializeField] private CloseAndOpenGate closeAndOpenGate;
    [SerializeField] private HideAndShowKey hideAndShowKey;
    [SerializeField] private HideUiPositionOfMainGate hideUiPositionOfMainGate;

    [SerializeField] private string[] setNameChar; 
    [SerializeField] private Sprite[] setImageChar; 

    //Dialogue Set Up
    [SerializeField] private string[] firstDialogue;  
    [SerializeField] private int[] firstSpeakers;  

    [SerializeField] private string[] secondDialogue; 
    [SerializeField] private int[] secondSpeakers;  

    [SerializeField] private string[] notItemDialogue; 
    [SerializeField] private int[] notItemSpeakers;
   
    private string[] currentDialogue;
    private int[] currentSpeaker;

    //Flags Status
    private bool firstTime = true;
    private bool isRewardClaimed = false;
    private int number =0 ;

    private void Start()
    {
        endWall.SetActive(false);
    }
    public void ShowMessage()
    {
        if (GameStatus.UIEndGameIsOpen)
        { 
            return; 
        }

        GameStatus.isDialogueOpen = true;
        dialogueUI.SetActive(true);

        if (firstTime)
        {
            currentDialogue = firstDialogue;
            currentSpeaker = firstSpeakers;

            firstTime = false;
            Maker_Manager.Instance.RemoveMakerOfBaseKey();
        }
        else if (CheckAllItem())
        {
            SFX_Controller.Instance.KeySound();

            currentDialogue = secondDialogue;
            currentSpeaker = secondSpeakers;

            if (CheckSecretItem())
            { 
               GameStatus.hasBlueKey = true;
               RemoveSecretItem();
            }

            RemoveAllItem();
            isRewardClaimed = true;

        }
        else 
        {
            currentDialogue = notItemDialogue;
            currentSpeaker = notItemSpeakers;
        }

        number = 0;
        Skip();
    }


    public void Skip()
    {
        if (number < currentDialogue.Length)
        {
            int who = currentSpeaker[number];

            textNameChar.text = setNameChar[who];

            imageChar.sprite = setImageChar[who];

            textContentDia.text = currentDialogue[number];

            number++;
        }
        else
        {
            number = 0;
            dialogueUI.SetActive(false);
            if (isRewardClaimed)
            {
                StartCoroutine(VictoryCoroutine());
            }
            GameStatus.isDialogueOpen = false;
        }
    }

    public IEnumerator VictoryCoroutine()
    {
        while (GameStatus.isDialogueOpen)
        { 
          yield return null;
        }
        if (GameStatus.hasBlueKey)
        {
            hideAndShowKey.ShowBlueKey();
            hideAndShowKey.ShowYellowKey();
        }
        else
        {

            hideAndShowKey.ShowYellowKey();
        }


        closeAndOpenGate.OpenGate();
        OccurEndWall();

        SFX_Controller.Instance.HeavyIronGateSound();

        hideUiPositionOfMainGate.HideUI();

        GameStatus.isMainGateOpen = true;
    }

    private void Update()
    {
        if (dialogueUI.activeInHierarchy && Input.GetMouseButtonDown(0))
        {
            Skip();
        }
    }


    //Quest Requirement
    [SerializeField] private QuestRequirement[] questRequirement;
    [SerializeField] private QuestRequirement[] secretquestRequirement;
    [SerializeField] private InventorySO inventorySO;

    [System.Serializable]
    public struct QuestRequirement
    {
        public ItemSO itemSO;
        public int quantity;
    }
    public bool CheckAllItem()
    {
        foreach (var item in questRequirement)
        {
            if (!inventorySO.HasEnoughItem(item.itemSO, item.quantity))
            {
                return false;
            }
        }
        return true;
    }

    public void RemoveAllItem()
    {
        foreach (var item in questRequirement)
        {
            inventorySO.DeleteItem(item.itemSO, item.quantity);
        }
    }


    public struct SecretQuestRequirement
    {
        public ItemSO itemSO;
        public int quantity;
    }

    public bool CheckSecretItem()
    {
        foreach (var item in secretquestRequirement)
        {
            if (!inventorySO.HasEnoughItem(item.itemSO, item.quantity))
            {
                return false;
            }
        }
        return true;
    }

    public void RemoveSecretItem()
    {
        foreach (var item in secretquestRequirement)
        {
            inventorySO.DeleteItem(item.itemSO, item.quantity);
        }
    }

    public void OccurEndWall()
    { 
        endWall.SetActive(true);
    }
}
