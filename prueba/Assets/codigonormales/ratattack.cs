using UnityEngine;
using System.Collections; // Requerido para usar Corrutinas (IEnumerator)

public class ratattack : MonoBehaviour
{
    [Header("Configuración de Ataque")]
    public int damageToPlayer = 15; // Cantidad "X" de daño por cada golpe
    private float tiempoEntreAtaques = 1f; // Fijo a 1 segundo como solicitaste

    private Coroutine rutinaDano; // Guarda el control del bucle de daño continuo

    // 1. Se activa en el instante exacto en el que el enemigo toca al jugador
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica si el objeto con el que chocó tiene la etiqueta de tu jugador
        if (collision.gameObject.CompareTag("Player"))
        {
            // Intenta obtener tu script 'vida' desde el jugador
            vida playerHealth = collision.gameObject.GetComponent<vida>();

            if (playerHealth != null)
            {
                // Inicia el bucle que hace daño inmediato y repetitivo
                rutinaDano = StartCoroutine(HacerDanoContinuo(playerHealth));
            }
        }
    }

    // 2. Se activa en el momento en que el jugador salta o se aleja del enemigo
    private void OnCollisionExit2D(Collision2D collision)
    {
        // Si el jugador se separa del enemigo, detenemos el temporizador de daño de inmediato
        if (collision.gameObject.CompareTag("Player"))
        {
            if (rutinaDano != null)
            {
                StopCoroutine(rutinaDano);
                rutinaDano = null; // Limpia la referencia
            }
        }
    }

    // El bucle encargado de golpear al jugador en el tiempo correcto
    IEnumerator HacerDanoContinuo(vida playerHealth)
    {
        while (true)
        {
            // Aplica el daño interactuando directamente con tu función existente
            playerHealth.TakeDamage(damageToPlayer);

            // Espera exactamente 1 segundo antes de repetir el ciclo
            yield return new WaitForSeconds(tiempoEntreAtaques);
        }
    }

    // Medida de seguridad: Si el enemigo es destruido mientras tocaba al jugador, apaga la rutina
    private void OnDisable()
    {
        if (rutinaDano != null)
        {
            StopCoroutine(rutinaDano);
        }
    }
}
