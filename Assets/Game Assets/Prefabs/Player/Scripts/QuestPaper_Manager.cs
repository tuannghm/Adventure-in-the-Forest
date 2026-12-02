using UnityEngine;
public class QuestPaper_Manager : MonoBehaviour
{
    public static QuestPaper_Manager Instance;

    [SerializeField] private QuestRequirement[] questRequirement;
    [SerializeField] private InventorySO inventorySO;


    [System.Serializable]
    public struct QuestRequirement
    {
        public ItemSO itemSO;
        public int quantity;

    }

    private void Awake()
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

    public bool CheckItem()
    {
        foreach (var item in questRequirement)
        {
            if (!inventorySO.HasEnoughItem(item.itemSO, item.quantity))
            {
                return false;
            }
        }
        return true;
    }
}

