using UnityEngine;
using System.Collections;

public class AppleSpawner : MonoBehaviour
{
    public GameObject applePrefab;

    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = 6f;
    public float spawnTime = 1.5f;

    private bool isSpawning = false;

    public void StartSpawning()
    {
        if (!isSpawning)
        {
            isSpawning = true;
            StartCoroutine(SpawnApples());
        }
    }

    IEnumerator SpawnApples()
    {
        while (isSpawning)
        {
            if (Time.timeScale == 0f)
                yield break;

            float randomX = Random.Range(minX, maxX);
            Vector3 position = new Vector3(randomX, spawnY, 0);

            Instantiate(applePrefab, position, Quaternion.identity);

            yield return new WaitForSeconds(spawnTime);
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
        StopAllCoroutines();
    }
}