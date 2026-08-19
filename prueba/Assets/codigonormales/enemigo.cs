using UnityEngine;

public class enemigo : MonoBehaviour
{

    public int maxHealth = 50;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log("Enemigo recibió " + amount + " de daño. Vida restante: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("¡Enemigo derrotado!");

        // Suma al contador del jugador
        stats player = FindObjectOfType<stats>();
        if (player != null)
        {
            player.RegisterKill();
            GetComponent<MovimientoYAnimacionEnemigo>().Morir();
        }

        Destroy(gameObject, 0.5f);
    }

}

