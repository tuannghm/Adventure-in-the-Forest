using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;



public class UIInventoryPages : MonoBehaviour
{
    [SerializeField] private UIInventoryItems itemPrefab;
    [SerializeField] private RectTransform contentPanel;
    [SerializeField] private UIInventoryDescription itemDescription;

    private List<UIInventoryItems> listOfItems = new List<UIInventoryItems>();

   public event Action<int> OnDescriptionRequested;
    private void Awake()
    {
        Hide();
        itemDescription.ResetDescription();

    }

    public void InitializeInventoryUI(int inventorySize)
    {
        for (int i = 0; i < inventorySize; i++)
        {
            UIInventoryItems uiItem = Instantiate(itemPrefab, Vector3.zero, Quaternion.identity);
            uiItem.transform.SetParent(contentPanel, false);
            listOfItems.Add(uiItem);
            uiItem.OnItemClicked += HandleItemSelection;
        }
    }

    public void UpdateDate(int itemIndex, Sprite sprite, int quantityItems)
    {
      if (listOfItems.Count > itemIndex)
        {
            listOfItems[itemIndex].SetData(sprite, quantityItems);
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
        ResetSelection();
        
    }

    private void ResetSelection()
    {
        itemDescription.ResetDescription();
        DeselectAllItems();
    }

    private void DeselectAllItems()
    {
        foreach (UIInventoryItems item in listOfItems)
        {
            item.Deselect();
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void HandleItemSelection(UIInventoryItems inventoryItemUI)
    {
       int index = listOfItems.IndexOf(inventoryItemUI);
        if (index == -1)
            return;
        DeselectAllItems();
        OnDescriptionRequested?.Invoke(index);
        
    }

    internal void UpdateDescription(int itemIndex, Sprite itemImage, string name, object description)
    {
        itemDescription.SetDescription(itemImage, name, description.ToString());
        listOfItems[itemIndex].Select();
    }
}
