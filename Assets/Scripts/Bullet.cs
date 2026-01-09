using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float bulletSpeed = 5f; // toc do dan
    public float lifeTime = 5f; // thoi gian ban bay
    public int damage = 1; // sat thuong dan
    private Vector2 moveDir;

    void Start()
    {
        Destroy(gameObject , lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(moveDir * bulletSpeed * Time.deltaTime,Space.World);
    }

    private void OnTriggerEnter2D( Collider2D other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (other.CompareTag("Player"))
        {
            player.TakeDamageBullet(damage);
            Destroy(gameObject);
        }
    }

    public void SetDirection(Vector2 dir)
    {
        moveDir = dir.normalized;
    }
}
