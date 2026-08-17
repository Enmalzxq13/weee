using UnityEngine;

public class corazon : MonoBehaviour
{

    public int healAmount = 15; // cantidad que cura

    private void OnTriggerEnter2D(Collider2D collision)
    {
        vida player = collision.GetComponent<vida>();
        if (player != null)
        {
            player.Heal(healAmount);
            Destroy(gameObject); // elimina el corazón al recogerlo
        }
    }
}
