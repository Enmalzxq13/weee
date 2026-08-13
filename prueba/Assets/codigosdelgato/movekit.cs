using UnityEngine;

public class movekit : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;

    public float speed = 5f;
    private Vector2 movement;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0;
    }

    void Update()
    {
       
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        movement = new Vector2(moveX, moveY).normalized;

        animator.SetBool("caminata", movement.magnitude > 0);
    }

   
}


