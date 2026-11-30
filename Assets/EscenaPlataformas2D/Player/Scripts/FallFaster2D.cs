using UnityEngine;

public class FallFaster2D : MonoBehaviour
{
    //Referencia a componentes
    Rigidbody2D rb;
    PlayerStats stats;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<PlayerStats>();
    }

    private void FixedUpdate()
    {
        if (rb.linearVelocity.y < 0f)
            rb.AddForce(Physics.gravity * (stats.FallMultiplier - 1f),
                ForceMode2D.Force);
    }
}
