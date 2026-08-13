using UnityEngine;

public class animatake : MonoBehaviour
{
 
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    public GameObject bulletPrefab;
    public Transform firePointRight; // Empty a la derecha del gato
    public Transform firePointLeft;  // Empty a la izquierda del gato
    public float bulletSpeed = 10f;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("ataque");
            Shoot();
        }
    }

    void Shoot()
    {
        // Seleccionar firePoint seg�n flipX
        Transform activeFirePoint = spriteRenderer.flipX ? firePointLeft : firePointRight;

        // Direcci�n hacia el mouse
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mousePos - activeFirePoint.position).normalized;

        // Instanciar bala
        GameObject bullet = Instantiate(bulletPrefab, activeFirePoint.position, Quaternion.identity);
        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
        Collider2D bulletCollider = bullet.GetComponent<Collider2D>();
        Collider2D playerCollider = GetComponent<Collider2D>();

        // Ignorar colisi�n con el jugador
        if (bulletCollider != null && playerCollider != null)
        {
            Physics2D.IgnoreCollision(bulletCollider, playerCollider);
        }

        if (rbBullet != null)
        {
            rbBullet.linearVelocity = direction * bulletSpeed;
        }
    }
}
