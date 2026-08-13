using UnityEngine;

public class movimiento : MonoBehaviour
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

        // En un juego top-down no queremos gravedad
        rb.gravityScale = 0;
        rb.freezeRotation = true; // evita que rote por colisiones
    }

    void Update()
    {
        // Capturar input en los dos ejes
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        movement = new Vector2(moveX, moveY).normalized;

        // Pasar valores al Animator
        animator.SetFloat("Horizontal", moveX);
        animator.SetFloat("Vertical", moveY);
        animator.SetFloat("Speed", movement.sqrMagnitude);

        // Voltear sprite según dirección horizontal
        if (moveX > 0)
            spriteRenderer.flipX = false; // mirando derecha
        else if (moveX < 0)
            spriteRenderer.flipX = true;  // mirando izquierda
    }

    void FixedUpdate()
    {
        // Aplicar movimiento en el ciclo de física
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}   