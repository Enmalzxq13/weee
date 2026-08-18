using UnityEngine;

public class stats : MonoBehaviour
{
    public int attack = 10;
    public int maxHealth = 100;
    public int currentHealth;

    public int kills = 0;
    public int killsToUpgrade = 10;

    private mejoria upgradeManager;

    void Start()
    {
        currentHealth = maxHealth;

        // Guardamos referencia al UpgradeManager
        upgradeManager = FindObjectOfType<mejoria>();
        if (upgradeManager == null)
        {
            Debug.LogError(" No se encontró el script 'mejoria' en la escena.");
        }
    }

    public void RegisterKill()
    {
        kills++;
        Debug.Log("Enemigos derrotados: " + kills);

        if (kills >= killsToUpgrade)
        {
            kills = 0; // reinicia el contador

            if (upgradeManager != null)
            {
                upgradeManager.OpenUpgradeMenu();
            }
        }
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
        Debug.Log("Jugador derrotado!");
        if (manager.instance != null)
        {
            manager.instance.GameOver();
        }
    }
}


