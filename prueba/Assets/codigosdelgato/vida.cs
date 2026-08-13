using UnityEngine;

public class vida : MonoBehaviour
{

    public int maxHealth = 100;
    public int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log("Curado +" + amount + ". Vida actual: " + currentHealth);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log("Daño -" + amount + ". Vida actual: " + currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("Jugador muerto");
        }
    }
}



