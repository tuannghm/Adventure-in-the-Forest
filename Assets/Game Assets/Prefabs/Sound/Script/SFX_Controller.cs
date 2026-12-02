using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SFX_Controller : MonoBehaviour
{
    public static SFX_Controller Instance;

    public AudioSource chestOpening;

    //Map
    public AudioSource mapOpen;
    public AudioSource mapClose;
    
    //Quest
    public AudioSource questPaperOpen;
    public AudioSource questPaperClose;

    //Statue
    public AudioSource statueRotation;


    //Bell
    public AudioSource buttonPress;
    public AudioSource bellSound;

    //PickUp
    public AudioSource pickUpItem;

    //Miner
    public AudioSource diggingDirt;

    //Key
    public AudioSource keySound;

    //Step
    public AudioSource stepSound;

    //Run
    public AudioSource runSound;
    
    //Inventory
    public AudioSource inventoryOpen;
    public AudioSource inventoryClose;

    //gateCemetery
    public AudioSource gateCemeteryOpen;

    //click
    public AudioSource clickSound;

    //setting button
    public AudioSource settingButtonSound;

    //Heavy Iron Gate 
    public AudioSource heavyIronGateSound;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        { 
         Destroy(gameObject);
        }
    }

    public void ChestOpeningPlay()
    { 
        chestOpening.Play();
    }

    public void MapOpen()
    {
        mapOpen.Play();
    }

    public void MapClose()
    {
        mapClose.Play();
    }

    public void QuestPaperOpen()
    {
        questPaperOpen.Play();
    }

    public void QuestPaperClose()
    {
        questPaperClose.Play();
    }

    public void StatueRotation()
    {
        statueRotation.Play();
    }

    public void PickUpItem()
    { 
        pickUpItem.Play();
    }

    public void ButtonPress()
    {
        buttonPress.Play();
    }

    public void BellSound()
    { 
        bellSound.Play();
    }

    public void DiggingDirt()
    {
       diggingDirt.Play();
    }

    public void KeySound()
    { 
       keySound.Play();
    }

    public void InventoryOpen()
    {
        inventoryOpen.Play();
    }

    public void InventoryClose()
    {
        inventoryClose.Play();
    }

    //Step and Run
    public void PlayStepSound()
    {
        if (!stepSound.isPlaying)
        {
            stepSound.Play();
        }
    }

    public void StopStepSound()
    {
        if (stepSound.isPlaying)
        {
            stepSound.Stop();
        }
    }

    public void PlayRunSound()
    {
        if (!runSound.isPlaying)
        {
            runSound.Play();
        }
    }

    public void StopRunSound()
    {
        if (runSound.isPlaying)
        {
            runSound.Stop();
        }
    }
    //----
    public void ClickSound()
    {
        clickSound.Play();
    }

    public void GateCemeteryOpen()
    {
        gateCemeteryOpen.Play();
    }

    public void SettingButtonSound()
    {
        settingButtonSound.Play();
    }

    public void HeavyIronGateSound()
    {
        heavyIronGateSound.Play();
    }
}
