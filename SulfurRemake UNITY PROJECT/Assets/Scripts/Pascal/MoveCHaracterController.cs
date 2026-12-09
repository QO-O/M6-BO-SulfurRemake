using UnityEngine;

public class MoveCharacterController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField]private float moveSpeed;

    [SerializeField]private float groundDrag;

    [SerializeField]private float jumpForce;
    [SerializeField]private float jumpCooldown;
    [SerializeField]private float airMultiplier;
    bool readyToJump = true;

    [Header("Keybinds")]
    [SerializeField]private KeyCode jumpkey = KeyCode.Space;

    [Header("Ground Check")]
    [SerializeField]private float playerHeight;
    [SerializeField]private LayerMask whatIsGround;
    bool grounded;

    [SerializeField]private Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 MoveDirection;

    Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    private   void Update()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);

        MyInput();
        SpeedControl();

        if (grounded)
        {
            rb.linearDamping = groundDrag;   
        }
        else
        {
            rb.linearDamping = 0;
        }
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }
    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        if(Input.GetKey(jumpkey) && readyToJump && grounded)
        {
            readyToJump = false;

            Jump();

            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void MovePlayer()
    {
        MoveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        if(grounded)
            rb.AddForce(10f * moveSpeed * MoveDirection.normalized, ForceMode.Force);
        
        else if(!grounded)
            rb.AddForce(10f * airMultiplier * moveSpeed * MoveDirection.normalized, ForceMode.Force);
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if(flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);

        Debug.Log("jump");
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

}
