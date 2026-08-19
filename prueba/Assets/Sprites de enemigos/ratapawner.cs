using UnityEngine;
using System.Collections;

public class ratapawner : MonoBehaviour
{
    [Header("Configuración del Objeto")]
    public GameObject objetoAPerseverar; // Prefab del objeto

    [Header("Límites del Mapa")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -5f;
    public float maxY = 5f;

    [Header("Tiempos del Spawner")]
    public float tiempoTotalFuncionamiento = 90f; // Tiempo "X" de duración del spawner
    private float tiempoEntreApariciones = 5f;    // Cada cuántos segundos aparece

    private float tiempoTranscurrido = 0f;

    void Start()
    {
        StartCoroutine(BucleGeneradorLimitado());
    }

    IEnumerator BucleGeneradorLimitado()
    {
        // El bucle se detiene cuando el tiempo transcurrido llega al tiempo total (90s)
        while (tiempoTranscurrido < tiempoTotalFuncionamiento)
        {
            // Calcula posición al azar
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);
            Vector3 posicionAleatoria = new Vector3(randomX, randomY, 0f);

            // Crea el objeto (ahora se queda en la escena permanentemente)
            Instantiate(objetoAPerseverar, posicionAleatoria, Quaternion.identity);

            // Espera 5 segundos antes de la siguiente repetición
            yield return new WaitForSeconds(tiempoEntreApariciones);

            // Suma el tiempo esperado al contador global
            tiempoTranscurrido += tiempoEntreApariciones;
        }

        Debug.Log("GeneradorTiempoLimitado: Se cumplió el tiempo límite de 90 segundos. Spawner apagado.");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 centro = new Vector3((minX + maxX) / 2, (minY + maxY) / 2, 0);
        Vector3 tamano = new Vector3(maxX - minX, maxY - minY, 1);
        Gizmos.DrawWireCube(centro, tamano);
    }
}