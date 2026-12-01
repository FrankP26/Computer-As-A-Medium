using UnityEngine;
using System.Collections;

public class SpawnHealthPack : MonoBehaviour
{
    public GameObject healthPackPrefab;
    public float spawnRangeX = 5f;
    public float spawnRangeY = 5f;

    void Start()
    {
        StartCoroutine(SpawnHealthPackNow());
    }

    IEnumerator SpawnHealthPackNow()
    {
        while (true)
        {
            Spawn();
            yield return new WaitForSeconds(5f);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Destroy(Instantiate(healthPackPrefab, spawnPosition, Quaternion.identity), 5f);
    }
}