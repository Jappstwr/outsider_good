using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] public PlayerInput playerInput; 
    //InputAction UpAction;
    //string UpActionName = "Up";
    //InputAction DownAction;
    //string DownActionName = "Down";
    //InputAction LeftAction;
    //string LeftActionName = "Left";
    //InputAction RightAction;
    //string RightActionName = "Right";

    InputAction moveAction;
    string moveActionName = "Movement";


    public float moveSpeed = 5f;
    Vector2 moveInput;
    Vector2 currentVelocity; 
    Rigidbody2D rb; 

    void Start()
    {
        moveAction = playerInput.actions.FindAction(moveActionName); 

        rb = GetComponent<Rigidbody2D>(); 

    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        MovePlayer();
    }
    private void FixedUpdate()
    {
      
    }

    private void MovePlayer()
    {
        Vector2 targetVelocity = moveInput * moveSpeed;

        currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, 15f * Time.fixedDeltaTime);

        rb.linearVelocity = currentVelocity; 
    }
}
