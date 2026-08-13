using UnityEngine;

public class zonacuracion : MonoBehaviour
{

    public GameObject heartPrefab;
    public float spawnInterval = 5f;
    public Vector2 areaMin = new Vector2(-5, -5);
    public Vector2 areaMax = new Vector2(5, 5);

    void Start()
    {
        InvokeRepeating("SpawnHeart", 2f, spawnInterval);
    }

    void SpawnHeart()
    {
        float x = Random.Range(areaMin.x, areaMax.x);
        float y = Random.Range(areaMin.y, areaMax.y);
        Vector2 pos = new Vector2(x, y);

        Instantiate(heartPrefab, pos, Quaternion.identity);
    }
}


