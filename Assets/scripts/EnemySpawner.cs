using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 2.5f;
    public float spawnRangeX = 7.5f;
    public float launchSpeed = 10f; // Initial upward throw speed

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0f);

        // 1. Spawn the enemy and store a reference to it
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        // 2. Grab its Rigidbody2D and set the initial upward velocity
        Rigidbody2D rb = newEnemy.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Use rb.velocity if on Unity 2022 or older
            rb.linearVelocity = Vector2.up * launchSpeed;
        }
    }
}
