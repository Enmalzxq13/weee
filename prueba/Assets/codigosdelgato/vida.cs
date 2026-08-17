using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class vida : MonoBehaviour
{

    [Header("Vida")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("UI")]
    public Slider healthBar;
    public Image fillImage;
    public GameObject gameOverPanel;

    [Header("Referencias")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
        healthBar.interactable = false;
        gameOverPanel.SetActive(false);
        UpdateUI();
    }

    public void Heal(int amount)
    {

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateUI();
    }
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;
        UpdateUI();

        StartCoroutine(DamageFlash());

        if (currentHealth <= 0)
        {
            animator.SetTrigger("morir");
            GameOver();
        }
    }

    void UpdateUI()
    {
        healthBar.value = currentHealth;

        float healthPercent = (float)currentHealth / maxHealth;
        if (healthPercent > 0.6f)
            fillImage.color = Color.green;
        else if (healthPercent > 0.3f)
            fillImage.color = Color.yellow;
        else
            fillImage.color = Color.red;
    }


    IEnumerator DamageFlash()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = Color.white;
    }

    void GameOver()
    {
        Debug.Log("Game Over");
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}



