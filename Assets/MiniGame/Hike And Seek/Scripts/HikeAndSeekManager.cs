using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public class HikeAndSeekManager : MonoBehaviour
{
    public static HikeAndSeekManager Instance;

    //Data
    [SerializeField] private GameObject npc_FigureHead;
    [SerializeField] private GameObject player;
    [SerializeField] private Transform AnchorPlayerPoint;
    [SerializeField] private GateCemeteryController gateCemeteryController;
    [SerializeField] private Animator gateCemetery;
    [SerializeField] private GameObject invisibleWall;

    public GameObject[] uiMasks;
    [SerializeField] private Transform[] hidePoints;
    private int currentLevel = 0;

    private List<int> usedHidePoints = new List<int>(); 

    private Vector3 defaultPositionOfNpc;
    private Quaternion defaultRotationOfNpc;

    //Time
    [SerializeField] private float TimeLimit;
    private float time;

    //Static Flag
    public bool playGameFirstTime = false;
    public bool isPlaying = false;
    public bool theGameIsEnd = false;
    public bool isDiaOpen = false;
    public bool theLastDiaBeforeVictory = false;

    //Ui time
    [SerializeField] private GameObject uiTime;
    [SerializeField] private TMP_Text timeText;

    private void Awake()
    {
        Instance = this;
        foreach (var mask in uiMasks)
        {
            mask.SetActive(false);
        }
    }

    private void Start()
    {
        uiTime.SetActive(false);

        defaultPositionOfNpc = npc_FigureHead.transform.position;
        defaultRotationOfNpc = npc_FigureHead.transform.rotation;

        invisibleWall.SetActive(false);
    }
    public void StartGame()
    {
        invisibleWall.SetActive(true);
        StartCoroutine(StartGameRoutine());
    }

    IEnumerator StartGameRoutine()
    {
        if (FadeInFadeOut.Instance != null)
        {
            FadeInFadeOut.Instance.StartFadeOut();

            while (FadeInFadeOut.Instance.isFading) yield return null;
        }
        if (FadeInFadeOut.Instance != null)
        {
            FadeInFadeOut.Instance.StartFadeIn();
        }

        GameStatus.isPlayingHASGlobal = true;

        uiTime.SetActive(true);
        playGameFirstTime = true;
        isPlaying = true;

        time = TimeLimit;
        currentLevel = 0;

        StartNewRound();
    }

    private void Update()
  {
        if (isPlaying)
        {
            if (time >= 0)
            {
                time = time - Time.deltaTime;
      
                int minutes = Mathf.FloorToInt(time / 60);
                int seconds = Mathf.FloorToInt(time % 60);

                timeText.text = string.Format("{0:00} : {1:00}",minutes,seconds);

            }
            else if ( time < 0 )
            {
                uiTime.SetActive(false);
                time = 0;

                GameOver();
            }
        }
  }

    public void GameOver()
    {
        invisibleWall.SetActive(false);
        StartCoroutine(GameOverRoutine());
    }

    IEnumerator GameOverRoutine()
    {
        //GameStatus.isPlayingHASGlobal = false;

        isPlaying = false;

        if (FadeInFadeOut.Instance != null)
        {
            FadeInFadeOut.Instance.StartFadeOut();

            while (FadeInFadeOut.Instance.isFading) 
            yield return null;
        }

        ResetMiniGame();
        uiTime.SetActive(false);

        if (FadeInFadeOut.Instance != null)
        {
            FadeInFadeOut.Instance.StartFadeIn();
        }
    }

    public void ResetMiniGame()
    {
        foreach (var mask in uiMasks)
        {
            mask.SetActive(false);
        }

        GameStatus.isPlayingHASGlobal = false;

        usedHidePoints.Clear();

        npc_FigureHead.transform.position = defaultPositionOfNpc;
        npc_FigureHead.transform.rotation = defaultRotationOfNpc;

        if (player != null && AnchorPlayerPoint != null)
        {
            CharacterController characterController = player.GetComponent<CharacterController>();

            if (characterController != null) characterController.enabled = false;

            player.transform.position = AnchorPlayerPoint.position;
            player.transform.rotation = AnchorPlayerPoint.rotation;

            if (characterController != null) characterController.enabled = true;

        }
    }

    public void StartNewRound()
    {
        if (FadeInFadeOut.Instance != null)
        {
            FadeInFadeOut.Instance.StartFadeIn();
        }

        foreach (var mask in uiMasks)
        {
            mask.SetActive(false);
        }

        if (currentLevel < uiMasks.Length)
        {
            uiMasks[currentLevel].SetActive(true);
        }
            
        int randomIndex = Random.Range(0, hidePoints.Length);

        while (usedHidePoints.Contains(randomIndex))
        {
            randomIndex = Random.Range(0, hidePoints.Length);
        }

        usedHidePoints.Add(randomIndex);

        npc_FigureHead.transform.position = hidePoints[randomIndex].position;
    }

    public void HasFoundNPC()
    {
        currentLevel++;

        if (currentLevel >= uiMasks.Length)
        {
            theLastDiaBeforeVictory = true;
            isPlaying = false;
            theGameIsEnd = true;

            foreach (var mask in uiMasks) mask.SetActive(false);

            finishedGame();
        }
        else
        {
            StartNewRound();
        }
    }

    public void finishedGame()
    {
        invisibleWall.SetActive(false);
        StartCoroutine(FinishedGameRoutine());
    }

    IEnumerator FinishedGameRoutine()
    {
        if (FadeInFadeOut.Instance != null)
        {
            FadeInFadeOut.Instance.StartFadeOut();
            while (FadeInFadeOut.Instance.isFading) yield return null;
        }

        uiTime.SetActive(false);
       
        npc_FigureHead.transform.position = defaultPositionOfNpc;
        npc_FigureHead.transform.rotation = defaultRotationOfNpc;

        if (player != null && AnchorPlayerPoint != null)
        {
            CharacterController characterController = player.GetComponent<CharacterController>();
            if (characterController != null) characterController.enabled = false;

            player.transform.position = AnchorPlayerPoint.position;
            player.transform.rotation = AnchorPlayerPoint.rotation;

            if (characterController != null) characterController.enabled = true;
        }

        gateCemetery.SetTrigger("Open");
        SFX_Controller.Instance.GateCemeteryOpen();
        
        GameStatus.isPlayingHASGlobal = false;

        yield return new WaitForSeconds(0.5f);

        if (FadeInFadeOut.Instance != null)
        {
            FadeInFadeOut.Instance.StartFadeIn();
        }
        gateCemeteryController.OpenGate();

        usedHidePoints.Clear();
    }
}
