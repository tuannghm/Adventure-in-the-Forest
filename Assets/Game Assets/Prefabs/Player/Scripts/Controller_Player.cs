using UnityEngine;

public class Controller_Player : MonoBehaviour
{
    private CharacterController characterController;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Gravity")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundedGravity = -2f;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;
    private Animator animator;

    private float verticalVelocity;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Update()
    {
        if (GameStatus.isDialogueOpen || GameStatus.isInventoryOpen || GameStatus.UIMenuIsOpen 
           || GameStatus.UIEndGameIsOpen || GameStatus.isMapOpen || GameStatus.isQuestPaperOpen
           || GameStatus.GameIsLoadScene || GameStatus.isOpenTutorial)
        {
            animator.SetFloat("Speed", 0);

            SFX_Controller.Instance.StopStepSound();
            SFX_Controller.Instance.StopRunSound();

            ApplyGravityOnly();
            return;
        }

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 move = cameraForward * v + cameraRight * h;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedGravity;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        if (move.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move.normalized);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        Vector3 finalMove = move.normalized * currentSpeed;
        finalMove.y = verticalVelocity;

        characterController.Move(finalMove * Time.deltaTime);

        float speed = move.magnitude;
 
        if (isRunning && speed > 0.1f)
        {
            speed = 2f;
        }

        animator.SetFloat("Speed", speed);

        if (move.magnitude > 0.1f)
        {
            if (isRunning)
            {
                SFX_Controller.Instance.PlayRunSound();
                SFX_Controller.Instance.StopStepSound();
            }
            else
            {
                SFX_Controller.Instance.PlayStepSound();
                SFX_Controller.Instance.StopRunSound();
            }
        }
        else
        {
            SFX_Controller.Instance.StopStepSound();
            SFX_Controller.Instance.StopRunSound();
        }
    }

    private void ApplyGravityOnly()
    {
        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedGravity;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        Vector3 gravityMove = new Vector3(0f, verticalVelocity, 0f);
        characterController.Move(gravityMove * Time.deltaTime);
        
    }
}