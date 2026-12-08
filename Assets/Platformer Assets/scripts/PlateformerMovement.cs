using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float knockbackForce = 10f; 
    public float moveDir = 0;

    private Rigidbody2D rb;

    private bool isGrounded = false;
    private bool onPlateform = false; 
    private bool gettingKnockback = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer;
    public LayerMask plateformLayer;

    private Animator animator;
    private SpriteRenderer sprite;

    private Vector3 spawnLocation;

    public GameObject sfxPlayer; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position; 
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1; //left
        if (Input.GetKey(KeyCode.D)) moveDir = 1; //right

        if (
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || //pressing none
            (Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) //pressing both
          ) moveDir = 0;

        if(gettingKnockback) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        
        if (rb.linearVelocity.x < 0) sprite.flipX = true;
        else if (rb.linearVelocity.x > 0) sprite.flipX = false; 

        animator.SetFloat("Speed", Mathf.Abs( rb.linearVelocity.x));
        if(isGrounded || onPlateform) animator.SetBool("IsJump" = false);
        else animator.SetBool("IsJump" = true);

        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlateform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if(transform.position.y < -7)
        {
            transform.position = spawnLocation;
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlateform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, plateformLayer);

        Collider2D plateform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, plateformLayer);
        if (onPlateform) transform.SetParent(plateform.position);
        else transform.SetParent(null);

        if (isGrounded) gettingKnockback = false; 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Enemy") && (isGrounded || onPlateform))
        {
            gettingKnockback = true; 
            if(collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
            }
            else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);
            }
        }
    }
}
