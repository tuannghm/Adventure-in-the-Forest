using UnityEngine;

public class PickUpSystem : MonoBehaviour
{
    [SerializeField] private ItemSO _itemSO;
    public ItemSO _ItemSO
    { 
    get { return _itemSO; }
        private set { _itemSO = value; }
    }

    [SerializeField] public int quantity = 1;
    public int Quantity
    { 
     get { return  quantity; }
        private set { quantity = value; }
    }

    public void DestroyItem()
    {
        GetComponent<Collider>().enabled = false;
        Destroy(gameObject);

    }

    public void Pickup(InventorySO inventory)
    {
        int remainder = inventory.AddItem(_ItemSO, Quantity);

        SFX_Controller.Instance.PickUpItem();

        if (remainder <= 0)
        {
            DestroyItem();
        }
        else
        {
            Quantity = remainder;
        }
    }
}

