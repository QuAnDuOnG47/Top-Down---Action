using UnityEngine;

public class Shooter : MonoBehaviour
{

    public enum Shootting
    {
        TargetedShoot,
        CircularBurst
    }
    public Shootting currentMode = Shootting.TargetedShoot;
    [SerializeField] private GameObject bulletPrefabs;
    [SerializeField] private GameObject bulletPrefabsCircle;
    public Transform bulletPos;
    public float shootRange = 5f;
    public float timeLoad = 0.5f;
    private float fireCoolDown;
    public Animator anim;

    public int numberBullet = 12;
    public float angle = 360f;


    
    private Transform Player;

    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player").transform;
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        if(Player == null) return;
        float distance = Vector2.Distance(transform.position , Player.position);
        
        if (distance <= shootRange)    
        {
            if (Time.time > fireCoolDown)
            {
                anim.SetTrigger("Attack");
                
                fireCoolDown = Time.time + 1f / timeLoad;
            }
        }
            
    }
        public void Shoot()
    {
        if(Player == null) return;
        switch (currentMode)
        {
            case Shootting.TargetedShoot:
            FireTargetShoot();
            break;

            case Shootting.CircularBurst:
            CircularBurst();
            break;
        }
    }

    public void FireTargetShoot()
    {
        
        if(Player == null) return;
        Vector2 dir = (Player.position - bulletPos.position).normalized;
        float angle = Mathf.Atan2(dir.y , dir.x) * Mathf.Rad2Deg;
        GameObject bullet = Instantiate(bulletPrefabs , bulletPos.position , Quaternion.Euler(0,0,angle));
        Bullet bulletScripts = bullet.GetComponent<Bullet>();
        if(bulletScripts != null)
        {
            bulletScripts.SetDirection(dir);
        }
    }

    public void CircularBurst()
    {
        const float pi = Mathf.PI * 2f;
        float anglStep = pi / numberBullet;
    

        for(int i = 0 ; i < numberBullet ; i++)
        {
            float currentAngle = i * anglStep;

            float velX = Mathf.Cos(currentAngle);
            float velY = Mathf.Sin(currentAngle);
        
            Vector2 fireDirection = new Vector3(velX , velY).normalized * Mathf.Rad2Deg ;
            GameObject bullet = Instantiate(bulletPrefabsCircle , bulletPos.position , Quaternion.identity);
            Bullet bulletScripts = bullet.GetComponent<Bullet>();
            if(bulletScripts != null)
            {
                bulletScripts.SetDirection(fireDirection);
    
            }
        }
    }
}
