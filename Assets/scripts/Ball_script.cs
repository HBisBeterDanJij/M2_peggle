using UnityEngine;

public class Ball_script : MonoBehaviour
{
    public int damage = 10;

    // Fires automatically when two Rigidbody2D objects collide!
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object we hit has an Enemy script
        EnemyScript enemy = collision.gameObject.GetComponent<EnemyScript>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            ScoreManager.Instance.AddScore(2);
        }
    }
}
