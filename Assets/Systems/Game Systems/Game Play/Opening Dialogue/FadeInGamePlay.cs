using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FadeInGamePlay : MonoBehaviour
{
    //Data
    [SerializeField] private GameObject dialogUI;
    [SerializeField] private TMP_Text textNameChar; 
    [SerializeField] private TMP_Text textContentDia;   
    [SerializeField] private Image imageChar; 

    [SerializeField] private string[] setNameChar; 
    [SerializeField] private Sprite[] setImageChar; 


    //Dialogye Data
    [SerializeField] private string[] firstDialogue;  
    [SerializeField] private int[] firstSpeakers;

    [SerializeField] private string[] secondDialogue; 
    [SerializeField] private int[] secondSpeakers;

    private string[] currentMessage; 
    private int[] speakerIndex;

    //---Status Flag---
    int number = 0;
    bool SecondDiaisOpen = false;



    private void Start()
    {
        dialogUI.SetActive(false);
    }

    private void OnEnable()
    {
        GameStatus.InMainMenu = false;

        GameStatus.UIMenuIsOpen = false;

        GameStatus.UIEndGameIsOpen = false;
        
            StartCoroutine(WaitAndStart());
        
    }

    public IEnumerator WaitAndStart()
    {
        yield return null;

        StartDia();
    }

    public void StartDia()
    {
        StartCoroutine(StartDiaCoroutine());
    }

    public IEnumerator StartDiaCoroutine()
    {
        GameStatus.isDialogueOpen = true;

        if (!SecondDiaisOpen)
        {
            yield return new WaitForSeconds(1.0f);
 
            dialogUI.SetActive(true); 

            currentMessage = firstDialogue;
            speakerIndex = firstSpeakers;


            number = 0;
            Skip(); 
        }

        while (GameStatus.GameIsLoadScene)
        {
            yield return null;
        }
   
         yield return new WaitForSeconds(0.75f);
         FadeInFadeOut.Instance.StartFadeIn();

         yield return new WaitForSeconds(1.5f);

        if (SecondDiaisOpen)
        {
            GameStatus.GameIsLoadScene = true;
            GameStatus.isDialogueOpen = true;

            dialogUI.SetActive(true);

            currentMessage = secondDialogue;
            speakerIndex = secondSpeakers;

            number = 0;
            Skip();

            while (GameStatus.GameIsLoadScene)
            {
                yield return null;
            }

            GameStatus.isDialogueOpen = false;
            SecondDiaisOpen = false;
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
            
            GameStatus.GameIsLoadScene = false;
            number = 0;
            dialogUI.SetActive(false);
            SecondDiaisOpen = true;


        }
    }

     private void Update()
     {
           if (dialogUI.activeSelf && Input.GetMouseButtonDown(0))
           {
              Skip();
           }
     }
}
