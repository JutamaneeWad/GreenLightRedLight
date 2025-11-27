using UnityEngine;

public class Player : MonoBehaviour
{
    Rigidbody2D rb;
    public int thrust;
    public float max_velo = 20;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent <Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W) && rb.linearVelocity.magnitude < max_velo)
        {
            rb.AddForce(new Vector2(0, 1) * thrust);
        }
        if (Input.GetKey(KeyCode.S) && rb.linearVelocity.magnitude < max_velo)
        {
            rb.AddForce(new Vector2(0, -1) * thrust);
        }
        if (Input.GetKey(KeyCode.A) && rb.linearVelocity.magnitude < max_velo)
        {
            rb.AddForce(new Vector2(-1, 0) * thrust);
        }
        if (Input.GetKey(KeyCode.D) && rb.linearVelocity.magnitude < max_velo)
        {
            rb.AddForce(new Vector2(1, 0) * thrust);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Human")
        {

        }
        Debug.Log("I collided with" + other);
    }


}
