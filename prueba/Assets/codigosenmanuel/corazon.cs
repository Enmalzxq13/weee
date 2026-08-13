using UnityEngine;

public class corazon : MonoBehaviour
{
    vida Vida = new();

    public int healAmount = 20;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            zonacuracion health = other.GetComponent<zonacuracion>();
            if (health != null)
            {
                Vida.Heal(healAmount);
            }
            Destroy(gameObject);
        }

    }

    
}


