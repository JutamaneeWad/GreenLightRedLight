using UnityEngine;

public class NPC : MonoBehaviour
{
    private float speed = 1f;
    private bool hasLineOfSight = false;

    private GameObject Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {
        
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        RaycastHit2D ray = Physics2D.Raycast(transform.position, Player.transform.position - transform.position);
        if(ray.collider != null)
        {
            hasLineOfSight = ray.collider.CompareTag("Player");
            if(hasLineOfSight)
            {
                Debug.DrawRay(transform.position, Player.transform.position - transform.position, Color.green);
            }
            else
            {
                Debug.DrawRay(transform.position, Player.transform.position - transform.position, Color.red);
            }

        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log(other.attachedRigidbody.linearVelocity.magnitude);
            if (other.attachedRigidbody.linearVelocity.magnitude != 1f)
            {
                //Debug.Log("Take Damage");
                if(hasLineOfSight)
                {
                    Destroy(other.gameObject);
                }
            }
        }
    }
}
