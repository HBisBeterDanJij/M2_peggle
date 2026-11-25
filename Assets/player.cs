using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float screenLimitX = 8f;


    public GameObject ballPrefab;
    public Transform dropPoint;
    public float shootForce = 8f; // Adjust this in the Inspector to change launch power

    void Update()
    {
        MovePlayer();

        // Shoot toward mouse on Left Click or Spacebar
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            ShootBall();
        }
    }

    void MovePlayer()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        Vector3 newPosition = transform.position + Vector3.right * moveInput * moveSpeed * Time.deltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, -screenLimitX, screenLimitX);
        transform.position = newPosition;
    }

    void ShootBall()
    {
        if (ballPrefab == null || dropPoint == null) return;

        // 1. Convert mouse pixel coordinates to 2D world coordinates
        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = Mathf.Abs(Camera.main.transform.position.z); // Distance from camera (usually 10)
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;

        // 2. Calculate direction from DropPoint to Mouse (normalized so distance doesn't change speed)
        Vector2 shootDirection = (mouseWorldPos - dropPoint.position).normalized;

        // 3. Spawn the ball and apply launch velocity
        GameObject newBall = Instantiate(ballPrefab, dropPoint.position, Quaternion.identity);
        Rigidbody2D rb = newBall.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            // Note: Use rb.velocity if you are on Unity 2022 or older
            rb.linearVelocity = shootDirection * shootForce;
        }
    }
}
