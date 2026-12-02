using UnityEngine;

public class Interaction : MonoBehaviour, Interactable
{
    [SerializeField] private PickUpSystem pickupSystem;
    [SerializeField] private string interactPrompt;

    public string InteractPrompt
    {
        get { return interactPrompt; }
    }

    [SerializeField] private Transform uiPosition;
    public Transform UiPosition
    { 
    get { return uiPosition; }
    } 

    public bool Interact(Interactor interactor)
    {
        Inventory_Controller controller = interactor.GetComponent<Inventory_Controller>();
        if (controller == null) return false;

        pickupSystem.Pickup(controller.InventoryData);

        return true; 
    }
}