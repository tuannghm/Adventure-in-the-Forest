using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueNPC_Fisher: MonoBehaviour
{
    //Data
    [SerializeField] private GameObject dialogSystem;
    [SerializeField] private TMP_Text textNameChar;
    [SerializeField] private TMP_Text textContentDia;   
    [SerializeField] private Image imageChar;   
    [SerializeField] private ChangeAnimation_Fisher changeAnimation_Fisher;

    [SerializeField] private string[] setNameChar;
    [SerializeField] private Sprite[] setImageChar;  

    //Dialogue Data
    [SerializeField] private string[] firstDialogue; 
    [SerializeField] private int[] firstSpeakers; 

    [SerializeField] private string[] comDialogue;
    [SerializeField] private int[] comSpeakers;

    [SerializeField] private string[] endDialogue;
    [SerializeField] private int[] endSpeakers;

    private string[] currentMessage;   
    private int[] speakerIndex;

    //Flag Status
    private bool firstTime = true;    
    private int number = 0;     

    private bool questGiven = false;
    private bool isRewardClaimed = false;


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
            
            if (isRewardClaimed)
            {
                currentMessage = endDialogue;
                speakerIndex = endSpeakers;

            }
            else if (firstTime)
            {
                currentMessage = firstDialogue;
                speakerIndex = firstSpeakers;

                firstTime = false;
                GameStatus.isHasMeetFisher = true;

                Maker_Manager.Instance.RemoveMakerOfFisher();
            }

            else if (CheckAllItem())
            {
                currentMessage = comDialogue;
                speakerIndex = comSpeakers;

                RemoveAllItem();

                inventorySO.AddItem(itemSO, quantity);
                isRewardClaimed = true;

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

            if (isRewardClaimed)
            {
                changeAnimation_Fisher.ChangeAnimation();
            }
            if (!questGiven)
            {
                questGiven = true;
            }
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


    //Reward Item
    [SerializeField] private ItemSO itemSO;
    [SerializeField] private int quantity;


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
