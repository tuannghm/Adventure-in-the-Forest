using UnityEngine;

namespace moving
{
    public class moving : MonoBehaviour
    {
        private CharacterController controller;
        [SerializeField] private float minSpeed = 5f;
        [SerializeField] private float maxSpeed = 10f;
        [SerializeField] private float speedRotation = 15f;

        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float jumpHeight = 2f;
        private float yVelocity;

       
        private float currentAngle;
        private bool wasHoldingBack = false;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
       
            currentAngle = transform.eulerAngles.y;
        }

        private void Update()
        {
            if (!GameStatus.PlayerCanMove()) return;

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
         
            if (h != 0)
            {
                currentAngle += h * speedRotation * 10f * Time.deltaTime;
            }

            if (v < 0 && !wasHoldingBack)
            {
                currentAngle += 180f;
                wasHoldingBack = true;
            }
            else if (v >= 0)
            {
                wasHoldingBack = false;
            }

            Vector3 faceDir = Quaternion.Euler(0f, currentAngle, 0f) * Vector3.forward;

            Quaternion targetRotation = Quaternion.LookRotation(faceDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, speedRotation * Time.deltaTime);

            float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? maxSpeed : minSpeed;
            Vector3 finalMove = Vector3.zero;

            if (Mathf.Abs(v) > 0)
            {
                finalMove = faceDir * currentSpeed;
            }

            if (controller.isGrounded && yVelocity < 0) yVelocity = -2f;
            if (Input.GetButtonDown("Jump") && controller.isGrounded) yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            yVelocity += gravity * Time.deltaTime;

            finalMove.y = yVelocity;
            controller.Move(finalMove * Time.deltaTime);
        }
    }
}