using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class InventorySO : ScriptableObject
{
    
    [SerializeField] private List<InventorySlot> inventorySlot;
    [SerializeField] private int Size;

    public void Initialize()
    {
        if (inventorySlot == null)
        {
            inventorySlot = new List<InventorySlot>();
        }
        while (inventorySlot.Count < Size)
        {
            inventorySlot.Add(new InventorySlot(null, 0));
        }
    }

    public int AddItem(ItemSO item, int quantity)
    {
        if (item.IsStackable)
        {
            for (int i = 0; i < inventorySlot.Count; i++)
            {
                InventorySlot CurrentSlot = inventorySlot[i];
                if (CurrentSlot.Item == item && CurrentSlot.Quantity < item.MaxStackable)
                {
                    int spaceLeft = item.MaxStackable - CurrentSlot.Quantity;

                    if (quantity < spaceLeft)
                    {
                        CurrentSlot.Quantity += quantity;
                        return 0; 
                    }
                    else
                    {
                        CurrentSlot.Quantity = item.MaxStackable;
                        quantity -= spaceLeft;
                    }
                }
            }
        } 

        while (quantity > 0)
        {
            bool foundEmptySlot = false;
            for (int i = 0; i < inventorySlot.Count; i++)
            {
                InventorySlot CurrentSlot = inventorySlot[i];

                if (CurrentSlot.Item == null)
                {
                    CurrentSlot.Item = item;
                    int quantityToAdd;

                    if (item.IsStackable)
                    {
                        quantityToAdd = Mathf.Min(quantity, item.MaxStackable);
                    }
                    else
                    {
                        quantityToAdd = 1;
                    }

                    CurrentSlot.Quantity = quantityToAdd;
                    quantity -= quantityToAdd;

                    foundEmptySlot = true;
                    break;
                }
            }

            if (!foundEmptySlot)
            {
                return quantity;
            }
        }
        return 0;
    }

    public void DeleteItem(ItemSO itemSO, int quantity)
    {
        for (int i = 0; i < inventorySlot.Count; i++)
        {
            if (quantity <= 0)
            {
                break;
            } 

            InventorySlot currentSlot = inventorySlot[i];

            if (currentSlot.Item == itemSO)
            {
                if (currentSlot.Quantity > quantity)
                {
                    currentSlot.Quantity -= quantity;
                    quantity = 0;
                }
                else
                {
                    quantity -= currentSlot.Quantity; 

                    currentSlot.Item = null;
                    currentSlot.Quantity = 0;
                }
            }
        }
    }

    public int GetSize()
    {
        return Size;
    }

    public InventorySlot GetSlot(int index)
    {
        return inventorySlot[index];
    }

    public bool HasEnoughItem(ItemSO itemSO, int requiredQuantity)
    {
        int totalFound = 0;

        foreach (var slot in inventorySlot)
        {
            if (slot.Item == itemSO)
            {
                totalFound += slot.Quantity;
            }
        }

        if (totalFound >= requiredQuantity)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void ClearInventory()
    { 
        inventorySlot.Clear();
    }

    internal InventorySlot GetItemAt(int itemIndex)
    {
        return inventorySlot[itemIndex];
    }
}
