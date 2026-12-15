using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public int damage = 5;
    public int lifeTime = 50;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.right * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {

        //IHealth health = collision.gameObject.GetComponent<IHealth>();

        //if (health != null)
        //{
        //    health.TakeDamage(damage);
        //}

        //BulletHole()

        Destroy(gameObject);

        
        

    }
    private void Impact()
    {
        //Base base = collission.gameObject.GetComponent<Base>();

    }
}