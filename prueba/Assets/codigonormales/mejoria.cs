using UnityEngine;

public class mejoria : MonoBehaviour
{
    public GameObject upgradePanel;
    private stats playerStats;

    void Start()
    {
        playerStats = FindObjectOfType<stats>();

        if (upgradePanel != null)
            upgradePanel.SetActive(false);
        else
            Debug.LogError(" No has asignado el panel de mejoras en el inspector.");
    }

    public void OpenUpgradeMenu()
    {
        if (upgradePanel == null) return;

        Time.timeScale = 0f; // pausa el juego
        upgradePanel.SetActive(true);
    }

    public void ApplyAttackUpgrade()
    {
        if (playerStats == null) return;

        playerStats.attack += 5;
        Debug.Log("Nuevo ataque: " + playerStats.attack);
        CloseUpgradeMenu();
    }

    public void ApplyHealthUpgrade()
    {
        if (playerStats == null) return;

        playerStats.maxHealth += 10;
        playerStats.currentHealth = playerStats.maxHealth;
        Debug.Log("Nueva vida máxima: " + playerStats.maxHealth);
        CloseUpgradeMenu();
    }

    private void CloseUpgradeMenu()
    {
        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        Time.timeScale = 1f; // reanuda el juego
    }
}


