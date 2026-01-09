using UnityEngine;

public class BulletCircle : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 3f;
    [SerializeField] int numberBullet = 8;
    public GameObject bulletPrefab;
    public int damage = 1;

    public void ShootCircleBullet()
    {
        const float pi = Mathf.PI * 2f;
        float anglStep = pi / numberBullet;
        Vector3 enemyPos = transform.position;

        for(int i = 0 ; i < numberBullet ; i++)
        {
            float currentAngle = i * anglStep;

            float velX = Mathf.Cos(currentAngle);
            float velY = Mathf.Sin(currentAngle);

            Vector3 fireDirection = new Vector3(velX , velY , 0f).normalized * bulletSpeed ;
            SpawnBullet(enemyPos ,fireDirection );
        }
    }

    void SpawnBullet(Vector3 postision , Vector3 velocity)
    {
        GameObject bullet = Instantiate(bulletPrefab ,postision  , Quaternion.identity);

        if(bullet.TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = velocity ;
        }
    }
}
