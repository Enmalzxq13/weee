using UnityEngine;
using System.Collections;

public class spawnlago : MonoBehaviour
{
    [Header("Configuración del Objeto")]
    public GameObject objetoAPerseverar; // Arrastra aquí el Prefab del objeto que quieres aparecer

    [Header("Límites del Mapa (Posición al Azar)")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -5f;
    public float maxY = 5f;

    [Header("Tiempos")]
    public float tiempoEsperaAparicion = 11f;
    public float tiempoVidaObjeto = 10f;

    void Start()
    {
        // Iniciamos el bucle de generación infinita
        StartCoroutine(BucleGenerador());
    }

    IEnumerator BucleGenerador()
    {
        // Bucle infinito mientras el juego esté corriendo
        while (true)
        {
            // 1. Espera 11 segundos antes de hacer aparecer el objeto
            yield return new WaitForSeconds(tiempoEsperaAparicion);

            // 2. Calcula una posición al azar en los ejes X e Y (Z se mantiene en 0 para 2D)
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);
            Vector3 posicionAleatoria = new Vector3(randomX, randomY, 0f);

            // 3. Hace aparecer (Instanciar) el objeto en la posición calculada
            GameObject objetoClonado = Instantiate(objetoAPerseverar, posicionAleatoria, Quaternion.identity);

            // 4. Ordena destruir el objeto clonado exactamente 10 segundos después de su creación
            Destroy(objetoClonado, tiempoVidaObjeto);
        }
    }

    // Dibuja un rectángulo verde en la ventana de Escena para que veas el área donde pueden aparecer
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 centro = new Vector3((minX + maxX) / 2, (minY + maxY) / 2, 0);
        Vector3 tamano = new Vector3(maxX - minX, maxY - minY, 1);
        Gizmos.DrawWireCube(centro, tamano);
    }
}
