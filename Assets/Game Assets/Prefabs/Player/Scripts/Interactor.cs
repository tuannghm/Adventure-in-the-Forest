using UnityEngine;

public class Interactor : MonoBehaviour
{
    [SerializeField] private Transform interactPoint;
    [SerializeField] private float interactPointRadius;

    //Layer Mask
    [SerializeField] private LayerMask interactableMaks;
    [SerializeField] private LayerMask gateInteractMask;
    [SerializeField] private LayerMask puzzleInteractMask;
    [SerializeField] private LayerMask puzzleBellInteractMask;
    [SerializeField] private LayerMask endGamePointMask;
    
    //Number Colliders
    [SerializeField] private int numfound;
    [SerializeField] private int numfoundDia;
    [SerializeField] private int numfoundPuzzle;
    [SerializeField] private int numfoundPuzzleBell;
    [SerializeField] private int endGamePoint;

    [SerializeField] private EndGame endGame;


    [SerializeField] private GateCemeteryInteraction gateCemeteryInteraction;
    private bool isOpenDia = false;

    private Interactable interactable;

    private readonly Collider[] colliders = new Collider[3];
    
    private readonly Collider[] gateHits = new Collider[1];

    private readonly Collider[] puzzleHits = new Collider[3];
   
    private readonly Collider[] endPoint = new Collider[1];

    [SerializeField] private InteractPrompt prompt;


    private void Update()
    {
        if (GameStatus.isInventoryOpen || GameStatus.isDialogueOpen 
            || GameStatus.UIMenuIsOpen || GameStatus.isOpenTutorial
            || GameStatus.isMapOpen || GameStatus.isQuestPaperOpen)
        {
            return;
        }
        else
        {
            
            numfound = Physics.OverlapSphereNonAlloc(interactPoint.position,
                interactPointRadius, colliders, (int)interactableMaks);
            
            numfoundDia = Physics.OverlapSphereNonAlloc(interactPoint.position,
                interactPointRadius, gateHits, (int)gateInteractMask);
            
            numfoundPuzzle = Physics.OverlapSphereNonAlloc(interactPoint.position,
                interactPointRadius, puzzleHits, (int)puzzleInteractMask);
            
            numfoundPuzzleBell = Physics.OverlapSphereNonAlloc(interactPoint.position,
                interactPointRadius, puzzleHits, (int)puzzleBellInteractMask);
            
            endGamePoint = Physics.OverlapSphereNonAlloc(interactPoint.position,
                interactPointRadius, endPoint, (int)endGamePointMask);


            if (numfound > 0)
            {
                interactable = colliders[0].GetComponent<Interactable>();
            }
            else if (numfoundPuzzle > 0)
            {
                interactable = puzzleHits[0].GetComponent<Interactable>();
            }
            else if (numfoundPuzzleBell > 0)
            {
                interactable = puzzleHits[0].GetComponent<Interactable>();
            }
            else if (endGamePoint > 0)
            {
                endGame.GameOver();
            }
            else if (numfoundDia > 0)
            {
                if (!isOpenDia)
                {
                    gateCemeteryInteraction.GateInteract();
                    isOpenDia = true;
                }
            }
            else
            {
                interactable = null;
                isOpenDia = false;
            }

            if (interactable != null)
            {
                if (numfoundPuzzle > 0)
                {
                    if (GameStatus.isFinishPuzzleStatue == true)
                    {
                        prompt.Hide();
                        return;
                    }
                }

                if (numfoundPuzzleBell > 0)
                {
                    if (GameStatus.isFinishPuzzleBell == true)
                    {
                        prompt.Hide();
                        return;
                    }
                }

                prompt.Show(interactable.UiPosition.position);

                if (Input.GetKeyDown(KeyCode.E))
                {
                    interactable.Interact(this);
                    
                    prompt.Hide();
                }
            }
            else
            {
                prompt.Hide();
            }
        }
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(interactPoint.position, interactPointRadius);
    }
}
