using UnityEngine;

public class Shoot_balls : MonoBehaviour
{
    public float ShootForce = 500f;
    public Vector3 Direction = new Vector3(0f, 1f, 0f);
    public Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            // Geeft een kracht in de opgegeven richting * sterkte
            rb.AddForce(Direction * ShootForce);

        }
    }
}
