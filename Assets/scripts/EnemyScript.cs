using System;
using System.Collections;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public float floatSpeed = 1.5f;
    public int health = 30;

    [Header("Hit Tween")]
    public Transform visualTransform; // Drag the "Visual" child here
    public float punchScale = 1.5f;  // How big it pops (1.35 = 135% size)
    public float tweenDuration = 0.15f;

    private Rigidbody2D rb;
    private Vector3 originalScale;
    private Coroutine punchCoroutine;

    [SerializeField] private int scoreValue = 100;
    public static event Action<string, int> onEnemyHit;




    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (visualTransform != null)
        {
            originalScale = visualTransform.localScale;
        }
    }

    void FixedUpdate()
    {
        if (rb.linearVelocity.y < floatSpeed)
        {
            rb.AddForce(Vector2.up * 5f);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
            return;
        }

        // Trigger the visual scale pop if the enemy survived the hit
        if (visualTransform != null)
        {
            if (punchCoroutine != null)
            {
                StopCoroutine(punchCoroutine);
            }
            punchCoroutine = StartCoroutine(PunchScaleRoutine());
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            onEnemyHit?.Invoke(gameObject.tag, scoreValue);
        }
    }

    IEnumerator PunchScaleRoutine()
    {
        Vector3 targetScale = originalScale * punchScale;
        float halfDuration = tweenDuration * 0.5f;
        float timer = 0f;

        // 1. Scale up quickly
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;
            visualTransform.localScale = Vector3.Lerp(originalScale, targetScale, timer / halfDuration);
            yield return null;
        }

        // 2. Ease back down to normal size
        timer = 0f;
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;
            visualTransform.localScale = Vector3.Lerp(targetScale, originalScale, timer / halfDuration);
            yield return null;
        }

        visualTransform.localScale = originalScale;
    }
}
