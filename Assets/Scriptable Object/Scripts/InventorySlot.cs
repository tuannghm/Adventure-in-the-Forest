using UnityEngine;

[System.Serializable]
public class InventorySlot 
{
    [SerializeField] private int quantity;
    [SerializeField] private ItemSO item;

    public int Quantity
    { 
    get { return quantity; }
    set { quantity = value; }
    }

    public ItemSO Item
    { 
    get {return  item; }
    set { item = value; }
    }
    
    public InventorySlot(ItemSO _item , int _quantity)
    { 
       quantity = _quantity;
       item = _item;
    }

    public bool IsEmpty()
    {
        if ((quantity == 0) || (item == null))
        {
            return true;
        }
        else
        { 
            return false;
        }
    }

    public void Clear()
    { 
    item = null;
    quantity = 0;

    }
}
