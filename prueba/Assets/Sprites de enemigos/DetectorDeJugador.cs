using UnityEngine;

public class DetectorDeJugador : MonoBehaviour
{
    [Header("Configuración de Visión")]
    public float rangoVision = 8f;
    public LayerMask capasObstaculos; // Capas que tapan la vista (Suelo, Paredes)

    private Transform jugadorTransform;
    private Enemigo2D enemigo;

    void Start()
    {
        enemigo = GetComponent<Enemigo2D>();

        // Busca al jugador por su Tag
        GameObject jugadorObj = GameObject.FindGameObjectWithTag("Player");
        if (jugadorObj != null)
        {
            jugadorTransform = jugadorObj.transform;
        }
    }

    void Update()
    {
        // Si el jugador no existe, o el enemigo está muerto, cancelamos la persecución
        if (jugadorTransform == null || enemigo == null || enemigo.EstaMuerto())
        {
            if (enemigo != null && enemigo.estaPersiguiendo) enemigo.DefinirPersiguiendo(false);
            return;
        }

        ControlarDeteccion();
    }

    void ControlarDeteccion()
    {
        // Calculamos la distancia real entre el enemigo y el jugador
        float distanciaAlJugador = Vector2.Distance(transform.position, jugadorTransform.position);

        if (distanciaAlJugador <= rangoVision)
        {
            Vector2 direccion = (jugadorTransform.position - transform.position).normalized;

            // SOLUCIÓN PROBLEMA 1 (Movimiento): Si se selecciona "Nothing" (valor de capa es 0), 
            // se ignora el Raycast y se detecta al jugador de forma directa y garantizada.
            if (capasObstaculos.value == 0)
            {
                if (!enemigo.estaPersiguiendo)
                {
                    enemigo.DefinirPersiguiendo(true);
                    ActualizarAnimacionCaminata(true); // SOLUCIÓN PROBLEMA 2 (Animación)
                }
                return;
            }

            // Si hay capas de obstáculos seleccionadas, lanza el Raycast para validar paredes
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direccion, rangoVision, capasObstaculos);

            if (hit.collider != null && hit.collider.CompareTag("Player"))
            {
                if (!enemigo.estaPersiguiendo)
                {
                    enemigo.DefinirPersiguiendo(true);
                    ActualizarAnimacionCaminata(true); // SOLUCIÓN PROBLEMA 2 (Animación)
                }
                return;
            }
        }

        // Si el jugador sale del rango de visión, detenemos al enemigo y su animación
        if (enemigo.estaPersiguiendo)
        {
            enemigo.DefinirPersiguiendo(false);
            ActualizarAnimacionCaminata(false); // SOLUCIÓN PROBLEMA 2 (Animación)
        }
    }

    // SOLUCIÓN PROBLEMA 2: Fuerza al componente Animator del enemigo a usar "caminando" en lugar de "corriendo"
    void ActualizarAnimacionCaminata(bool estado)
    {
        if (enemigo != null && enemigo.animator != null)
        {
            enemigo.animator.SetBool("caminando", estado);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoVision);
    }
}
