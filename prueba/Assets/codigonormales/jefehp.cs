using UnityEngine;

public class jefehp : MonoBehaviour
{
        
    public int maxHealth = 200;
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
        Debug.Log("¡Jefe derrotado!");
        if (manager.instance != null)
        {
            manager.instance.Victory(); // muestra el panel de victoria
        }
        Destroy(gameObject);
    }
}

