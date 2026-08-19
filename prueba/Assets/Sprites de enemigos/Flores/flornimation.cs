using UnityEngine;

public class flornimation : MonoBehaviour
{
    [Header("Referencias")]
    public Animator animator; // Arrastra aquí el Animator de este objeto

    void Start()
    {
        // Si no se asignó en el inspector, intenta buscar el Animator en el mismo objeto
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    // 1. Se activa en el instante en que el jugador entra en contacto (pisa/toca el objeto)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica si el objeto que lo tocó tiene la etiqueta "Player"
        if (collision.CompareTag("Player"))
        {
            if (animator != null)
            {
                // Enciende el parámetro Bool para cambiar a la nueva animación
                animator.SetBool("enContacto", true);
            }
        }
    }

    // 2. Se activa en el instante en que el jugador se aleja y deja de hacer contacto
    private void OnTriggerExit2D(Collider2D collision)
    {
        // Verifica si el objeto que se retiró es el jugador
        if (collision.CompareTag("Player"))
        {
            if (animator != null)
            {
                // Apaga el parámetro Bool para regresar a la animación original
                animator.SetBool("enContacto", false);
            }
        }
    }
}
