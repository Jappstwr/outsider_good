using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public float MovementSpeed;
    public float SprintMultiplier;

    private float initialSpeed;
    private float movementDirectionY = 0;
    private float movementDirectionX = 0;
    private Input_Handler movement;
    private Rigidbody2D rb;

    void Start()
    {
        initialSpeed = MovementSpeed;
        rb ??= GetComponent<Rigidbody2D>();
        movement = new Input_Handler();
        movement.Enable();
    }
    void Update()
    {

    }

    private void FixedUpdate()
    {
        if (movement.Movement.Sprint.IsPressed())
        {
            MovementSpeed = initialSpeed * SprintMultiplier;
        }
        else
        {
            MovementSpeed = initialSpeed;
        }

            movementDirectionX = movement.Movement.Horizontal.ReadValue<float>();

        movementDirectionY = movement.Movement.Vertical.ReadValue<float>();

        Vector3 direction = new Vector3(movementDirectionX, movementDirectionY, 0);
        rb.linearVelocity = direction.normalized * MovementSpeed;
    }
}
