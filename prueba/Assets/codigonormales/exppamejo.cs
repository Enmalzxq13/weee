using UnityEngine;

public class exppamejo : MonoBehaviour
{

    public int maxHealth = 50;
    public int currentHealth;
    

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("¡Enemigo derrotado!");
        Destroy(gameObject);
    }
}

