using UnityEngine;

public class MovimientoYAnimacionEnemigo : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 3f;
    public float rangoDeteccion = 7f;

    [Header("Referencias")]
    public Animator animator; // Arrastra tu Animator aquí

    private Transform jugador;
    private Rigidbody2D rb;
    private bool estaMuerto = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        // Busca automáticamente al jugador en la escena por su Tag
        GameObject jugadorObj = GameObject.FindGameObjectWithTag("Player");
        if (jugadorObj != null)
        {
            jugador = jugadorObj.transform;
        }
    }

    void Update()
    {
        if (estaMuerto || jugador == null) return;

        // Medimos la distancia horizontal entre el enemigo y el jugador
        float distancia = Vector2.Distance(transform.position, jugador.position);

        if (distancia <= rangoDeteccion)
        {
            // Activa la animación de correr en el Animator
            if (animator != null) animator.SetBool("corriendo", true);
        }
        else
        {
            // Si el jugador se aleja, el enemigo se queda quieto (Idle)
            if (animator != null) animator.SetBool("corriendo", false);
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    void FixedUpdate()
    {
        // Las físicas y movimientos se calculan aquí para evitar tirones en 2D
        if (estaMuerto || jugador == null) return;

        float distancia = Vector2.Distance(transform.position, jugador.position);

        if (distancia <= rangoDeteccion)
        {
            MoverYVoltear();
        }
    }

    void MoverYVoltear()
    {
        // Determina la dirección hacia el jugador (-1 Izquierda, 1 Derecha)
        float direccionX = jugador.position.x > transform.position.x ? 1 : -1;

        // Aplica velocidad horizontal al Rigidbody2D manteniendo su gravedad (eje Y)
        rb.linearVelocity = new Vector2(direccionX * velocidad, rb.linearVelocity.y);

        // VOLTEAR EN X (Flip): Invierte la escala horizontal del enemigo
        if (direccionX > 0)
        {
            // Mirando a la derecha (Escala original positiva)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (direccionX < 0)
        {
            // Mirando a la izquierda (Escala invertida negativa)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    // Función pública para activar la muerte (puedes llamarla desde tu script de vida del enemigo)
    public void Morir()
    {
        if (estaMuerto) return;

        estaMuerto = true;

        // Detiene el movimiento físico de inmediato
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // Desactiva el colisionador para que el cadáver no estorbe al jugador ni reciba clics
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Envía los parámetros al Animator
        if (animator != null)
        {
            animator.SetBool("corriendo", false);
            animator.SetTrigger("morir"); // Dispara el Trigger de muerte
        }

        // Destruye el objeto después de 1 segundo (ajusta el tiempo según dure tu animación)
        Destroy(gameObject, 1f);
    }
}
