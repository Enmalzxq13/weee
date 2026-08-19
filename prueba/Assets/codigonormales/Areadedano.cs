using UnityEngine;

public class Areadedano : MonoBehaviour
{
    [Header("Configuración de Ataque")]
    public int danoAlEnemigo = 25; // Cantidad de daño que le hará a la rata/enemigo

    // Se ejecuta automáticamente cuando un enemigo entra en el área del objeto
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Intenta obtener tu script 'enemigo' del objeto con el que chocó
        enemigo scriptEnemigo = collision.GetComponent<enemigo>();

        // Si el objeto realmente es un enemigo y tiene el script adjunto
        if (scriptEnemigo != null)
        {
            // Llama directamente a tu función para bajarle vida y registrar la kill si muere
            scriptEnemigo.TakeDamage(danoAlEnemigo);
        }
    }
}
