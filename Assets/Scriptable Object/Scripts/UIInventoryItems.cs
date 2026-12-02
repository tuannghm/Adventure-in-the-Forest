using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIInventoryItems : MonoBehaviour
{
    [SerializeField] private Image itemImage;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private Image borderImage;


    public event Action<UIInventoryItems> OnItemClicked;
  
    public void Awake()
    {
        ResetData();
        Deselect();
    }

    public void Deselect()
    {
        borderImage.enabled = false;
    }

    public void Select()
    {
        borderImage.enabled = true;
    }

    public void ResetData()
    {
        this.itemImage.gameObject.SetActive(false);
    }
    public void SetData(Sprite sprite, int quantity)
    {
        if (itemImage != null)
        {
            this.itemImage.gameObject.SetActive(true);
            this.itemImage.sprite = sprite;
        }

        else
        {
            itemImage.gameObject.SetActive(false);
        }

        if (quantityText != null)
        {
            if (quantity > 1)
            {
                this.quantityText.text = quantity.ToString();
            }
            else
            {
                this.quantityText.text = "";
            }
        }
    }

    public void OnPointerClick(BaseEventData data)
    {
        PointerEventData pointerData = (PointerEventData)data;

        OnItemClicked?.Invoke(this);
    }
}
