using UnityEngine;

public class MoveScript : MonoBehaviour
{
    public float moveSpeed = 8f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        Vector3 newPosition = transform.position + Vector3.right * moveInput * moveSpeed * Time.deltaTime;
        transform.position = newPosition;
    }
}
