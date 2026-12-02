using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueNPC_Crow: MonoBehaviour
{
    //Data
    [SerializeField] private GameObject dialogSystem;
    [SerializeField] private TMP_Text textNameChar; 
    [SerializeField] private TMP_Text textContentDia;
    [SerializeField] private Image imageChar; 
    
    [SerializeField] private string[] setNameChar; 
    [SerializeField] private Sprite[] setImageChar;

    //Dialogue Data
    [SerializeField] private string[] firstDialogue;  
    [SerializeField] private int[] firstSpeakers; 
   
    [SerializeField] private string[] secondDialogue;  
    [SerializeField] private int[] secondSpeakers; 
   
    [SerializeField] private string[] comDialogue;
    [SerializeField] private int[] comSpeakers;

    [SerializeField] private string[] endDialogue;
    [SerializeField] private int[] endSpeakers;

    [SerializeField] private string[] isMeetFisherDia;
    [SerializeField] private int[] isMeetFisherSpeakers;


    private string[] currentMessage;   
    private int[] speakerIndex;

    //Flags Status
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
            
            if (!GameStatus.isHasMeetFisher)
            {
                currentMessage = isMeetFisherDia;
                speakerIndex = isMeetFisherSpeakers;
            }          
            else if (isRewardClaimed)
            {
                currentMessage = endDialogue;
                speakerIndex = endSpeakers;

            }
            else if (firstTime)
            {
                currentMessage = firstDialogue;
                speakerIndex = firstSpeakers;

                firstTime = false;

                Maker_Manager.Instance.RemoveMakerOfCrow();
            }
            else if (CheckAllItem())
            {
                currentMessage = comDialogue;
                speakerIndex = comSpeakers;

                RemoveAllItem();

                for (int i = 0; i < itemSO.Length; i++)
                {
                    inventorySO.AddItem(itemSO[i], quantity[i]);
                }
                isRewardClaimed = true;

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
    [SerializeField] private ItemSO[] itemSO;
    [SerializeField] private int[] quantity;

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
