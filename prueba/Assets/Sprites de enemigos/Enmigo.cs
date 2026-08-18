using UnityEngine;
using System.Collections;

public class Enemigo2D : MonoBehaviour
{
    [Header("Configuración de Vida del Enemigo")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Configuración de Ataque")]
    public int damageToPlayer = 15;
    public int damageFromClick = 20;
    public float tiempoEntreAtaques = 1f;

    [Header("Configuración de Movimiento")]
    public float velocidadMovimiento = 3.5f;
    [HideInInspector] public bool estaPersiguiendo = false;

    [Header("Referencias")]
    public Animator animator;
    private bool estaMuerto = false;
    private Transform jugadorTransform;
    private Coroutine rutinaDano;
    private Rigidbody2D rb;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        GameObject jugadorObj = GameObject.FindGameObjectWithTag("Player");
        if (jugadorObj != null)
        {
            jugadorTransform = jugadorObj.transform;
        }
    }

    void FixedUpdate()
    {
        if (estaMuerto || !estaPersiguiendo || jugadorTransform == null) return;

        MoverHaciaJugador();
    }

    // Función que manda a llamar el script del Raycast para activar/desactivar el movimiento y la animación
    public void DefinirPersiguiendo(bool estado)
    {
        estaPersiguiendo = estado;

        if (animator != null)
        {
            animator.SetBool("corriendo", estado);
        }

        if (!estado && rb != null)
        {
            // Si deja de perseguir, detiene el avance horizontal de golpe
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    void MoverHaciaJugador()
    {
        float direccionX = jugadorTransform.position.x > transform.position.x ? 1 : -1;

        rb.linearVelocity = new Vector2(direccionX * velocidadMovimiento, rb.linearVelocity.y);

        // Voltea el sprite (Flip) horizontalmente
        if (direccionX > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (direccionX < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    private void OnMouseDown()
    {
        if (estaMuerto) return;
        TakeDamage(damageFromClick);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        if (currentHealth > 0 && animator != null)
        {
            animator.SetTrigger("recibirDano");
        }

        if (currentHealth <= 0 && !estaMuerto)
        {
            Die();
        }
    }

    void Die()
    {
        estaMuerto = true;

        if (rutinaDano != null) StopCoroutine(rutinaDano);
        if (rb != null) rb.linearVelocity = Vector2.zero;

        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null) collider.enabled = false;

        if (animator != null)
        {
            animator.SetBool("corriendo", false);
            animator.SetTrigger("morir");
        }

        Destroy(gameObject, 0.5f);
    }

    public bool EstaMuerto()
    {
        return estaMuerto;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (estaMuerto) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            vida playerHealth = collision.gameObject.GetComponent<vida>();
            if (playerHealth != null)
            {
                rutinaDano = StartCoroutine(HacerDanoConstante(playerHealth));
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (rutinaDano != null)
            {
                StopCoroutine(rutinaDano);
                rutinaDano = null;
            }
        }
    }

    IEnumerator HacerDanoConstante(vida playerHealth)
    {
        while (true)
        {
            playerHealth.TakeDamage(damageToPlayer);
            yield return new WaitForSeconds(tiempoEntreAtaques);
        }
    }
}
