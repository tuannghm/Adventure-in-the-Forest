using UnityEngine;

public interface Interactable
{
   public string InteractPrompt
    { 
        get ;
    }

    public Transform UiPosition
    { 
           get;
    }
    public bool Interact (Interactor interactor);


}
