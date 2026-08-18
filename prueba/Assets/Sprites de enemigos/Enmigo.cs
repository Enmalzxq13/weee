using UnityEngine;

public class Enemigo2D : MonoBehaviour
{
    [Header("Configuración de Vida del Enemigo")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Configuración de Ataque")]
    public int damageToPlayer = 15; // Cantidad "X" de daño que le hará al jugador
    public int damageFromClick = 20; // Daño que recibe el enemigo por cada clic

    [Header("Referencias de Animación")]
    public Animator animator; // Arrastra aquí el Animator del enemigo desde el Inspector
    private bool estaMuerto = false; // Evita que se repita la lógica de muerte

    void Start()
    {
        currentHealth = maxHealth;

        // Intenta obtener el Animator automáticamente si no se asignó en el Inspector
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    // 1. Detecta el clic del ratón sobre el enemigo para hacerle daño
    private void OnMouseDown()
    {
        // Si ya está muerto, no debe seguir recibiendo daño ni clics
        if (estaMuerto) return;

        TakeDamage(damageFromClick);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        // Dispara el Trigger de la animación de recibir daño si aún sigue vivo
        if (currentHealth > 0 && animator != null)
        {
            animator.SetTrigger("recibirDano"); // Asegúrate de que el Trigger en Unity se llame exactamente igual
        }

        if (currentHealth <= 0 && !estaMuerto)
        {
            Die();
        }
    }

    void Die()
    {
        estaMuerto = true;

        // Desactivamos el Collider para que el enemigo no siga chocando ni reciba clics mientras muere
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        // Dispara la animación de muerte
        if (animator != null)
        {
            animator.SetTrigger("morir"); // Asegúrate de que el Trigger en Unity se llame exactamente igual
        }

        // NOTA: Si tu animación de muerte dura un tiempo, destruimos el objeto después de un breve retraso.
        // Cambia el '0.5f' por la duración exacta en segundos de tu animación de muerte.
        Destroy(gameObject, 0.5f);
    }

    // 2. Hace daño al jugador cuando entra en contacto físico con él
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Si el enemigo está muerto, no debería hacer daño al jugador
        if (estaMuerto) return;

        // Verifica si el objeto con el que chocó tiene la etiqueta "Player"
        if (collision.gameObject.CompareTag("Player"))
        {
            // Busca tu script 'vida' en el objeto del jugador
            vida playerHealth = collision.gameObject.GetComponent<vida>();

            if (playerHealth != null)
            {
                // Llama directamente a tu función para aplicarle daño e iniciar tus efectos
                playerHealth.TakeDamage(damageToPlayer);
            }
        }
    }
}
