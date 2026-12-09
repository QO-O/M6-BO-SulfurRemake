using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public int damage = 5;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.right * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //IHealth health = collision.gameObject.GetComponent<IHealth>();

        //if (health != null)
        //{
        //    health.TakeDamage(damage);
        //}

        //Destroy(gameObject);
        

    }
}