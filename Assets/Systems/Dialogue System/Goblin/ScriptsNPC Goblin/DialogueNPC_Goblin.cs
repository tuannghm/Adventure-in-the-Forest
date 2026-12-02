using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueNPC_Goblin : MonoBehaviour
{
    //Dialogue Data
    [SerializeField] private GameObject dialogSystem;
    [SerializeField] private TMP_Text textNameChar; 
    [SerializeField] private TMP_Text textContentDia;   
    [SerializeField] private Image imageChar;  

    //Dialogue Set Up
    [SerializeField] private string[] setNameChar;  
    [SerializeField] private Sprite[] setImageChar; 

    [SerializeField] private string[] firstDialogue;
    [SerializeField] private int[] firstSpeakers;  
    [SerializeField] private string[] secondDialogue; 
    [SerializeField] private int[] secondSpeakers;  

    [SerializeField] private string[] comDialogue;
    [SerializeField] private int[] comSpeakers;

    [SerializeField] private string[] endDialogue;
    [SerializeField] private int[] endSpeakers;

    private string[] currentMessage;   
    private int[] speakerIndex;


    //Status Flag
    private bool firstTime = true;    
    private int number = 0;      
    public bool IsOpen => dialogSystem.activeSelf;
    private bool isRewardClaimed = false;

    //Reward Items
    [SerializeField] private ItemSO itemSO2;
    [SerializeField] private int quantity2;

    [SerializeField] private ItemSO itemSO;
    [SerializeField] private int quantity;


    public void ShowMessage()
    {
        if (GameStatus.isInventoryOpen || GameStatus.UIMenuIsOpen)
        {
            return;
        }
        else
        {
            dialogSystem.SetActive(true);
            GameStatus.isDialogueOpen = true;

            if (firstTime)
            {
                currentMessage = firstDialogue;
                speakerIndex = firstSpeakers;
   
                GameStatus.hasMeetGoblin = true;
                firstTime = false;

                Maker_Manager.Instance.RemoveMakerOfGoblin();
                inventorySO.AddItem(itemSO2, quantity2);
                if (firstTime == false)
                {
                    FogManager.Instance.RemoveFogOfGoblinV1();
                }
            }
            else if (isRewardClaimed)
            {
                currentMessage = endDialogue;
                speakerIndex = endSpeakers;

            }

            else if (CheckAllItem())
            {
                currentMessage = comDialogue;
                speakerIndex = comSpeakers;

                RemoveAllItem();
                inventorySO.AddItem(itemSO, quantity);

                isRewardClaimed = true;
                GameStatus.hasYellowKey =true;

                FogManager.Instance.RemoveFogOfGoblinV2();
            }
            else
            {
                currentMessage = secondDialogue;
                speakerIndex = secondSpeakers;
            }

            number = 0;       
            if (currentMessage != null && speakerIndex != null)
            {
                Skip();
            }
        }
    }

    public void Skip()
    {
        if (number < currentMessage.Length)
        {
            int who = speakerIndex[number];
            textNameChar.text = setNameChar[who];
            imageChar.sprite = setImageChar[who];
            textContentDia.text = currentMessage[number];
            number++;
        }
        else
        {
            number = 0;
            dialogSystem.SetActive(false);

            GameStatus.isDialogueOpen = false;
        }
    }
    private void Update()
    {
        if (dialogSystem.activeSelf && Input.GetMouseButtonDown(0))
        {
            Skip();
        }
    }


   

    //QuestRequirement
    [SerializeField] private QuestRequirement[] questRequirement;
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
}
