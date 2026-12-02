using UnityEngine;

public class AwardChest : MonoBehaviour
{

    //Reward Item
    [SerializeField] private ItemSO itemSO;
    [SerializeField] private int quantity;

    [SerializeField] private InventorySO inventorySO;
    [SerializeField] private GameObject uiDia;

    private void Update()
    {
        if ( uiDia.activeSelf && Input.GetMouseButtonDown(0))
        {
            uiDia.SetActive(false); 
            GameStatus.isDialogueOpen = false;
        }
    }

    public void Award()
    {
        if (GameStatus.firstOpenChestMiner == false)
        {
            inventorySO.AddItem(itemSO, quantity);

            uiDia.SetActive(true);

            GameStatus.isDialogueOpen = true;
            GameStatus.firstOpenChestMiner = true;
        }
    }
}
