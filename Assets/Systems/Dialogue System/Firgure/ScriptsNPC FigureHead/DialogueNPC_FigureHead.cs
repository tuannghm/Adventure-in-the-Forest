using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueNPC_FigureHead : MonoBehaviour
{

    //Dialogue Data
    [SerializeField] private GameObject dialogSystem;
    [SerializeField] private TMP_Text textNameChar; 
    [SerializeField] private TMP_Text textContentDia;   
    [SerializeField] private Image imageChar;  

    [SerializeField] private string[] setNameChar; 
    [SerializeField] private Sprite[] setImageChar;

    //Dialogue Set Up
    [SerializeField] private string[] firstDialogue;  
    [SerializeField] private int[] firstSpeakers; 

    [SerializeField] private string[] secondDialogue;  
    [SerializeField] private int[] secondSpeakers;

    [SerializeField] private string[] idleDialogue; 
    [SerializeField] private int[] idleSpeakers;  

    [SerializeField] private string[] playingDialogue; 
    [SerializeField] private int[] playingSpeakers;  

    [SerializeField] private string[] openGateDialogue; 
    [SerializeField] private int[] openGateSpeakers;  

    [SerializeField] private string[] endDialogue; 
    [SerializeField] private int[] endSpeakers;

 
    private string[] currentMessage;   
    private int[] speakerIndex;

    //Status Flag
    private int number = 0;       
    public bool IsOpen => dialogSystem.activeSelf;
    private bool hasFinishedFirstDia = false;
    private bool idleDiaIsActive = false;

    //Check player has met NPc_Witch
    [SerializeField] private DialogueNPC_Witch hasMetNPC;

    //Gate Controller
    [SerializeField] private GateCemeteryController gateCemeteryController;

    public void Start()
    {
        YesNoUi.SetActive(false);
       
    }

    public void ShowMessage()
    {
        if (GameStatus.isInventoryOpen)
        {
            return;
        }
        else
        {
            dialogSystem.SetActive(true);
            GameStatus.isDialogueOpen = true;


            if (HikeAndSeekManager.Instance.theGameIsEnd)
            {
                currentMessage = endDialogue;
                speakerIndex = endSpeakers;
            }

            else if (!hasMetNPC.HasMetNPC())
            {
                currentMessage = idleDialogue;
                speakerIndex = idleSpeakers;

                idleDiaIsActive = true;

                //Maker_Manager.Instance.RemoveMakerOfFigureHead();
            }

            else if (hasFinishedFirstDia)
            {
                currentMessage = secondDialogue;
                speakerIndex = secondSpeakers;
            }
            else if (hasMetNPC.HasMetNPC())
            {
                currentMessage = firstDialogue;
                speakerIndex = firstSpeakers;

                Maker_Manager.Instance.RemoveMakerOfFigureHead();

                //if (Maker_Manager.Instance.makerOfFigureHead)
                //{
                //    Maker_Manager.Instance.RemoveMakerOfFigureHead();
                //}

                hasFinishedFirstDia = true;
                idleDiaIsActive = false;
            }

            number = 0;      
            Skip();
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

        else if (HikeAndSeekManager.Instance.theGameIsEnd)
        {
            CloseDialogue();
        }

        else if (isWarningOpen)
        {
            CloseDialogue();
            isWarningOpen = false;
        }
        else if (HikeAndSeekManager.Instance.isPlaying)
        {
            CloseDialogue();
        }
        else
        {
            if (idleDiaIsActive)
            {
                CloseDialogue();
            }

            else if (YesNoUi != null)
            {
                YesNoUi.SetActive(true);

            }
            else
            {
                CloseDialogue();
            }
        }
    }

    private void Update()
    {
        if (dialogSystem.activeInHierarchy && Input.GetMouseButtonDown(0))
        {
            Skip();
        }
    }

    private void CloseDialogue()
    {
        number = 0;
        dialogSystem.SetActive(false);
        GameStatus.isDialogueOpen = false;
    }


    //YesNoUI
    [SerializeField] private GameObject YesNoUi;
    public void OnClickYes() 
    {
        YesNoUi.SetActive(false);
        HikeAndSeekManager.Instance.StartGame();
        CloseDialogue();
    }

    public void OnClickNo() 
    {
        YesNoUi.SetActive(false);
        CloseDialogue();
    }


    //WarningDialogue
    [SerializeField] private string[] warningDialogue;
    [SerializeField] private int[] warningSpeakers;

    private bool isWarningOpen = false;

    public void warningDia()
    {
        if (!HikeAndSeekManager.Instance.isPlaying)
        {
            isWarningOpen = true;
            GameStatus.isDialogueOpen = true;
            dialogSystem.SetActive(true);

            currentMessage = warningDialogue;
            speakerIndex = warningSpeakers;

            number = 0;
            Skip();
        }
        else
        {
            return;
        }
    }

    public void PlayingGameDia()
    {
            GameStatus.isDialogueOpen = true;
            dialogSystem.SetActive(true);

            currentMessage = playingDialogue;
            speakerIndex = playingSpeakers;

            number = 0;
            Skip();
    }

    public IEnumerator OpenGateDia()
    {
        yield return new WaitForSeconds(1.8f);

        GameStatus.isDialogueOpen = true;
        dialogSystem.SetActive(true);

        currentMessage = openGateDialogue;
        speakerIndex = openGateSpeakers;

        number = 0;
        Skip();
    }
}
