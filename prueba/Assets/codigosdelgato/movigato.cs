using UnityEngine;

public class movigato : MonoBehaviour
{
     private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    public float speed = 5f;
    private Vector2 movement;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.gravityScale = 0;
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Capturar input
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        movement = new Vector2(moveX, moveY).normalized;

        // Parámetro Caminata: 1 si se mueve, 0 si está quieto
        animator.SetFloat("caminata", movement.sqrMagnitude);

        // Flip del sprite (mirar izquierda/derecha)
        if (moveX > 0) spriteRenderer.flipX = false;
        else if (moveX < 0) spriteRenderer.flipX = true;
    }

    void FixedUpdate()
    {
        // Movimiento físico
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}


