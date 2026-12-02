using UnityEditor;
using UnityEngine;

[CreateAssetMenu]
public class ItemSO : ScriptableObject 
{
    
    public int ID => GetInstanceID();

    [SerializeField] private string itemName;
    public string ItemName { get { return itemName; } }


    [SerializeField][TextArea] private string itemDescription;
    public string ItemDescription { get { return itemDescription; } }
  


    [SerializeField] private Sprite itemImage;
    public Sprite ItemImage { get { return itemImage; } }
   

    
    [SerializeField] public bool isStackable;
    public bool IsStackable { get { return isStackable; } }
 

    [SerializeField] private int maxStackable = 1;
    public int MaxStackable 
    {
        get { return maxStackable; }
        private set { maxStackable = value; }
    }
}

