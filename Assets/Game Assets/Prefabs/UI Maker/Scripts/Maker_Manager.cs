using UnityEngine;

public class Maker_Manager : MonoBehaviour
{
     public static Maker_Manager Instance;

    //Maker
    public GameObject makerOfGoblin;
    public GameObject makerOfWitch;
    public GameObject makerOfFigureHead;
    public GameObject makerOfCrow;
    public GameObject makerOfFisher;
    public GameObject makerOfBaseKey;

    void Awake()
    { 
        if (Instance == null)
        { 
        Instance = this;
        }
        else
        {
            Destroy(gameObject);    
        }
        
    }

    public void Start()
    {
        makerOfGoblin.SetActive(true);
        makerOfWitch.SetActive(true);
        makerOfFigureHead.SetActive(true);
        makerOfCrow.SetActive(true);
        makerOfFisher.SetActive(true);
        makerOfBaseKey.SetActive(true);
     
    }


    public void RemoveMakerOfGoblin()
    {
        makerOfGoblin.SetActive(false);
    }
    public void RemoveMakerOfWitch()
    {
        makerOfWitch.SetActive(false);
    }
    public void RemoveMakerOfFigureHead()
    {
        makerOfFigureHead.SetActive(false);
    }
    public void RemoveMakerOfCrow()
    {
        makerOfCrow.SetActive(false);
    }
    public void RemoveMakerOfFisher()
    {
        makerOfFisher.SetActive(false);
    }

    public void RemoveMakerOfBaseKey()
    {
        makerOfBaseKey.SetActive(false);
    } 

}
