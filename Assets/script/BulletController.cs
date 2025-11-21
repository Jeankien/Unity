using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float speed = 5;
    private Vector3 direction;
    public float lifetime = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    public void SetDirection(Vector3 targetWorld)
    {
        targetWorld.y = transform.position.y;
        direction = (targetWorld - transform.position).normalized;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.name!="spawnpoint" && collision.gameObject.name!="SWAT Soldier" && collision.gameObject.name != "Bullet" && collision.gameObject.name != "Map"  && !collision.gameObject.name.StartsWith("mur"))
        {
        Destroy(collision.gameObject);
        }
            print("Col" + collision.gameObject.name); 
    }
}