using UnityEngine;

public class ObjetoDanino : MonoBehaviour
{
    [Header("Configuración de Daño")]
    public int damageToPlayer = 10; // Cantidad de vida que le quitará al jugador

    // Se activa cuando el jugador entra en el área del objeto (pasa por encima)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica si el objeto que entró en el área tiene la etiqueta "Player"
        if (collision.CompareTag("Player"))
        {
            // Busca tu script 'vida' en el objeto del jugador
            vida playerHealth = collision.GetComponent<vida>();

            if (playerHealth != null)
            {
                // Aplica el daño directamente usando tu función existente
                playerHealth.TakeDamage(damageToPlayer);
            }
        }
    }
}
