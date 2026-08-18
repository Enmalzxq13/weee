using UnityEngine;

public class stats : MonoBehaviour
{

    [Header("Stats del jugador")]
    public int attack = 10;
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Kills")]
    public int kills = 0;
    public int killsToUpgrade = 10;

    private mejoria upgradeManager;

    void Start()
    {
        currentHealth = maxHealth;
        upgradeManager = FindObjectOfType<mejoria>();
    }

    public void RegisterKill()
    {
        kills++;
        Debug.Log("Enemigos derrotados: " + kills);



        if (kills >= killsToUpgrade)
        {
            kills = 0;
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
