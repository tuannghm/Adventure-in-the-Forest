using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UIInventoryDescription : MonoBehaviour
{

    [SerializeField] private Image itemImage;
    [SerializeField] private TextMeshProUGUI itemTitle;
    [SerializeField] private TextMeshProUGUI itemDescription;

    public void ResetDescription()
    { 
        this.itemImage.gameObject.SetActive(false);
        this.itemTitle.text = " ";
        this.itemDescription.text = " ";
    }
    public void SetDescription(Sprite image, string title, string description)
    {
        this.itemImage.gameObject.SetActive(true);
        this.itemImage.sprite = image;
        this.itemTitle.text = title;
        this.itemDescription.text = description;
    }
    
}
