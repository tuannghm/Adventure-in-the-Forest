using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueNPC_Witch : MonoBehaviour
{
    //Dialogue Data
    [SerializeField] private GameObject dialogSystem;
    [SerializeField] private TMP_Text textNameChar;
    [SerializeField] private TMP_Text textContentDia;
    [SerializeField] private Image imageChar;
    [SerializeField] private string[] setNameChar;
    [SerializeField] private Sprite[] setImageChar;

    //Dialogue Set Up
    [SerializeField] private string[] foundMeDialogue; 
    [SerializeField] private int[] foundMeSpeakers;

    [SerializeField] private string[] notEnoughDialogue; 
    [SerializeField] private int[] notEnoughSpeakers;

    [SerializeField] private string[] checkedDialogue; 
    [SerializeField] private int[] checkedSpeakers;

    [SerializeField] private string[] endDialogue;
    [SerializeField] private int[] endSpeakers;

    private string[] currentMessage;
    private int[] currentSpeakers;

    //Reward Items
    [SerializeField] private ItemSO itemSO;
    [SerializeField] private int quantity;

    [SerializeField] private ItemSO itemSO2;
    [SerializeField] private int quantity2;


    //Status Flag
    private bool firstTime = true;
    private bool isRewardClaimed = false;
    private bool hasMetNPC = false;
    private int number = 0;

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
                currentMessage = foundMeDialogue;
                currentSpeakers = foundMeSpeakers;

                hasMetNPC = true;
                firstTime = false;

                Maker_Manager.Instance.RemoveMakerOfWitch();

                inventorySO.AddItem(itemSO2, quantity2);
            }

            else if (isRewardClaimed)
            {
                currentMessage = endDialogue;
                currentSpeakers = endSpeakers;

            }

            else if (CheckAllItem())
            {
                currentMessage = checkedDialogue;
                currentSpeakers = checkedSpeakers;
                RemoveAllItem();

                inventorySO.AddItem(itemSO, quantity);

                isRewardClaimed = true;
            }

            else
            {
                currentMessage = notEnoughDialogue;
                currentSpeakers = notEnoughSpeakers;
            }

            number = 0;
            Skip(); 
        }
    }
    public void Skip()
    {
        if (number < currentMessage.Length)
        {
            int who = currentSpeakers[number];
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
            inventorySO.DeleteItem(item.itemSO, item.quantity );
        }
    }


    public bool HasMetNPC()
    {
        if (hasMetNPC)
        { 
            return true;
        }
        return false;
    }
}
