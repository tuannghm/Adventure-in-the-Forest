 using UnityEngine;

 public class Inventory_Controller : MonoBehaviour
 {
     [SerializeField] private UIInventoryPages inventoryUI; 
     [SerializeField] private InventorySO inventoryData;
     [SerializeField] private GameObject inventoryIcon;
     public InventorySO InventoryData
     { 
          get { return inventoryData; }
     }

     private bool isOpen = false;

     public bool IsOpen 
     { 
          get { return isOpen; } 
     }

      public void Awake()
      {
          inventoryData.ClearInventory();
      }

      private void Start()
      {
          inventoryData.Initialize();
          prepareUI();
      }

      private void prepareUI()
      {
          inventoryUI.InitializeInventoryUI(inventoryData.GetSize());
          this.inventoryUI.OnDescriptionRequested += HandleDescriptionRequest;
      }
      
      private void HandleDescriptionRequest(int itemIndex)
      {
          InventorySlot inventoryItem = inventoryData.GetItemAt(itemIndex);
      
          if (inventoryItem == null || inventoryItem.IsEmpty())
          {
              return;
          }

          ItemSO item = inventoryItem.Item;
          inventoryUI.UpdateDescription(itemIndex, item.ItemImage,item.name, item.ItemDescription);
      }

      private void Update()
      {
        bool HideInventoryIcon = (GameStatus.isDialogueOpen)
         || (GameStatus.UIMenuIsOpen) || (GameStatus.isOpenTutorial)
         || (GameStatus.InMainMenu) || (GameStatus.UIEndGameIsOpen)
         || (GameStatus.isMapOpen) || (GameStatus.isQuestPaperOpen)
         || (GameStatus.isPlayingHASGlobal);
          
          inventoryIcon.SetActive(!HideInventoryIcon);

          if (HideInventoryIcon)
          {
              return;
          }
          
          if (Input.GetKeyDown(KeyCode.I))
          {
              ToggleInventory();
          }

          if (isOpen && Input.GetKeyDown(KeyCode.Escape))
          {
              ToggleInventory();
          }
      } 

     public void ToggleInventory()
     {
         isOpen = !isOpen;
 
         if (isOpen) 
         {
             RefreshInventoryUI(); 

             inventoryUI.Show();
             SFX_Controller.Instance.InventoryOpen();

             GameStatus.isInventoryOpen = true;
         }
         else 
         {
             inventoryUI.Hide();
             SFX_Controller.Instance.InventoryClose();

            GameStatus.isInventoryOpen = false;
         }
     }
     
     private void RefreshInventoryUI()
     {
         for (int i = 0; i < inventoryData.GetSize(); i++)
         {
             InventorySlot slot = inventoryData.GetSlot(i);

             if (slot.IsEmpty())
             {
                 inventoryUI.UpdateDate(i, null, 0);
             }
             else
             {
                 inventoryUI.UpdateDate(i, slot.Item.ItemImage, slot.Quantity);
             }
         }
     }
 }
