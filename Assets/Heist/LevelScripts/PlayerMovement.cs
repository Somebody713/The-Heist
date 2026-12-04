
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference sprint;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 7f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Animation")]
    [SerializeField] private float dampTime = 0.1f;

    private Rigidbody rb;
    private Animator animator;

    private Vector2 moveInput;
    private bool running;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        sprint.action.Enable();
    }

    private void OnDisable()
    {
        move.action.Disable();
        sprint.action.Disable();
    }

    private void Update()
    {
        moveInput = move.action.ReadValue<Vector2>();
        running = sprint.action.IsPressed();

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        float animationSpeed = moveInput.magnitude;

        if (running)
            animationSpeed *= 2f;

        animator.SetFloat("Speed", animationSpeed, dampTime, Time.deltaTime);
    }

    private void FixedUpdate()
    {
        Vector3 direction = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        float currentSpeed = running ? runSpeed : walkSpeed;

        Vector3 velocity = direction * currentSpeed;
        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime
                )
            );
        }
    }
}
