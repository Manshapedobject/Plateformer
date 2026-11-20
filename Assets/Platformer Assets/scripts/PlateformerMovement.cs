using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float moveDir = 0;

    private Rigidbody2D rb;

    private bool isGrounded = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1; //left
        if (Input.GetKey(KeyCode.D)) moveDir = 1; //right

        if (
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || //pressing none
            (Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) //pressing both
          ) moveDir = 0;

        rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y); 

        if(Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}
