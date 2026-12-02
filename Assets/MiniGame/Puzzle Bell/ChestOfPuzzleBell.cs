using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestOfPuzzleBell : MonoBehaviour
{

    [SerializeField] private InventorySO inventorySO;

    //Data
    [SerializeField] private GameObject uiDia;
    [SerializeField] private TMP_Text textContentDia;  
    [SerializeField] private Image imageItem;

    [SerializeField] private Sprite[] setImageItem = new Sprite[0];

    //Dialogue Data
    [SerializeField] private string[] firstDialogue;  
    [SerializeField] private int[] firstSpeakers; 

    [SerializeField] private string[] secondDialogue; 
    [SerializeField] private int[] secondSpeakers; 

    private string[] currentMessage;
    private int[] speakerIndex;

    int number = 0;

    //Reward Item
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
            uiDia.SetActive(true);

            GameStatus.isDialogueOpen = true;

            if (GameStatus.isOpenChest_PuzzleBell == false)
            {
                currentMessage = firstDialogue;
                speakerIndex = firstSpeakers;

            }

            else if (GameStatus.isOpenChest_PuzzleBell == true)
            {
                currentMessage = secondDialogue;
                speakerIndex = secondSpeakers;

                inventorySO.AddItem(itemSO, quantity);

                GameStatus.isFinishPuzzleBell = true;
                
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

            imageItem.sprite = setImageItem[who];

            textContentDia.text = currentMessage[number];

            number++;
        }
        else
        {
            number = 0;
            uiDia.SetActive(false);
            GameStatus.isDialogueOpen = false;

        }
    }

    private void Update()
    {
        if (uiDia.activeSelf && Input.GetMouseButtonDown(0))
        {
            Skip();
        }
    }
}
