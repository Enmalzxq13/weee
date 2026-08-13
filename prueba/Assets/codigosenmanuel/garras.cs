using UnityEngine;

public class garras : MonoBehaviour
{
    public float lifeTime = 2f;

    void Start()
    {
        // Se destruye sola después de X segundos
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Evitar que se destruya al chocar con el jugador
        if (collision.gameObject.CompareTag("Player")) return;

        // Destruir al chocar con cualquier otra cosa
        Destroy(gameObject);
    }
}







