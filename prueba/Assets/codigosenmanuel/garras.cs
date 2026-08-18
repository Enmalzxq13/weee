using UnityEngine;

public class Garras : MonoBehaviour
{
    public float lifeTime = 2f;
    public int damage = 10; // daño que hace la garra

    void Start()
    {
        // Se destruye sola después de X segundos
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Evitar que se destruya al chocar con el jugador
        if (collision.gameObject.CompareTag("Player")) return;

        // Si choca con un enemigo, le aplica daño
        enemigo enemy = collision.gameObject.GetComponent<enemigo>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        // Destruir la garra al chocar con cualquier cosa
        Destroy(gameObject);
    }
}








