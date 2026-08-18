using UnityEngine;
using System.Collections; 

public class ObjetoDanino : MonoBehaviour
{
    [Header("Configuración de Daño")]
    public int damageToPlayer = 10; 
    public float tiempoEntreAtaques = 1f;

    private Coroutine rutinaDano; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            vida playerHealth = collision.GetComponent<vida>();

            if (playerHealth != null)
            {
                rutinaDano = StartCoroutine(HacerDanoConstante(playerHealth));
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (rutinaDano != null)
            {
                StopCoroutine(rutinaDano);
                rutinaDano = null;
            }
        }
    }
    IEnumerator HacerDanoConstante(vida playerHealth)
    {
        while (true)
        {
            playerHealth.TakeDamage(damageToPlayer);
            yield return new WaitForSeconds(tiempoEntreAtaques);
        }
    }
}
