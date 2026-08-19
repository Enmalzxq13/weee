using UnityEngine;

public class ActivadorObjetoPorKills : MonoBehaviour
{
    [Header("Referencias Obligatorias")]
    public stats scriptStatsJugador; // Arrastra aquí el componente Stats del jugador

    [Header("Configuración del Objeto a Crear (2D)")]
    public GameObject objetoAInterpolar; // El Prefab del objeto que va a aparecer
    public Vector2 offsetPosicion = new Vector2(0f, 1.5f); // Desfase en X (Lados) e Y (Arriba/Abajo)

    private bool objetoYaCreado = false; // Evita que se duplique infinitamente el objeto

    void Update()
    {
        // Si no se han asignado las referencias o el objeto ya apareció, salimos para ahorrar recursos
        if (scriptStatsJugador == null || objetoAInterpolar == null || objetoYaCreado) return;

        // Comprobamos constantemente si las kills llegaron a 10 (killsToUpgrade)
        if (scriptStatsJugador.kills >= scriptStatsJugador.killsToUpgrade)
        {
            AparecerObjetoSobreJugador();
        }
    }

    void AparecerObjetoSobreJugador()
    {
        objetoYaCreado = true; // Marcamos como creado para que no se repita en el próximo Update

        // Calcula la posición 2D en base a la posición del jugador + el desfase
        float posX = scriptStatsJugador.transform.position.x + offsetPosicion.x;
        float posY = scriptStatsJugador.transform.position.y + offsetPosicion.y;

        // El eje Z se fuerza en 0f para evitar problemas de profundidad en cámaras 2D
        Vector3 posicionSpawn = new Vector3(posX, posY, 0f);

        // Crea el objeto en la escena 2D
        GameObject nuevoObjeto = Instantiate(objetoAInterpolar, posicionSpawn, Quaternion.identity);

        // Hace que el objeto sea HIJO del jugador para que herede su movimiento automáticamente
        nuevoObjeto.transform.SetParent(scriptStatsJugador.transform);

        // Garantiza que la posición local Z siga siendo cero respecto al jugador
        nuevoObjeto.transform.localPosition = new Vector3(nuevoObjeto.transform.localPosition.x, nuevoObjeto.transform.localPosition.y, 0f);
    }

    // Función pública por si deseas reiniciar esta habilidad en un cambio de nivel o reinicio
    public void ResetearActivador()
    {
        objetoYaCreado = false;
    }
}