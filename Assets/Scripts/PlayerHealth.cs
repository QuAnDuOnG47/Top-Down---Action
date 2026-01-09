using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerHealth : Singleton<PlayerHealth> 
// , ITarget
{
    [SerializeField] private int maxHealth = 5 ;
    [SerializeField] private float knockBackThurstAmount = 10f;
    [SerializeField] private float damageRecoveryTime = 1f;

    const string HEALTH_SILDER_TEXT = "HealSlide";

    private Slider healthSlider;

    private int currentHealth;
    public bool canTakeDamage = true;
    private KnockBack knockBack ;
    public Animator animator;

    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<Animator>();
        knockBack = GetComponent<KnockBack>();
    }
    void Start()
    {
        UpdateHealthSlider();
        currentHealth = maxHealth ;
        UpdateHealthSlider();
    }
    

    void OnCollisionStay2D(Collision2D other)
    {
        EnemyAI enemy = other.gameObject.GetComponent<EnemyAI>();
        if(enemy && canTakeDamage)
        {
            TakeDamage(1);
            knockBack.GetKnockBack(other.gameObject.transform,knockBackThurstAmount);
            StartCoroutine(DamageRecoveryRoutine());
        }
    }

    public void HealPlayer()
    {
        if(currentHealth < maxHealth)
        {
            currentHealth += 1 ;
            UpdateHealthSlider();
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if(!canTakeDamage) return;
        canTakeDamage = false;
        currentHealth -= damageAmount;
        animator.SetTrigger("Hurt");

        UpdateHealthSlider();
        CheckIfPlayerDead();

    }
    public void TakeDamageBullet(int damageAmount)
    {

        currentHealth -= damageAmount;
        animator.SetTrigger("Hurt");
        UpdateHealthSlider();
        CheckIfPlayerDead();
    }

    private void CheckIfPlayerDead()
    {
        if(currentHealth <= 0)
        {
            currentHealth = 0;
            UpdateHealthSlider();
            Debug.Log("Player Dead");
        }
    }

    IEnumerator DamageRecoveryRoutine()
    {
        yield return new WaitForSeconds(damageRecoveryTime);
        canTakeDamage = true;
    }

    private void UpdateHealthSlider()
    {
        if(healthSlider == null)
        {
            GameObject sliderOb = GameObject.Find(HEALTH_SILDER_TEXT);
            if(sliderOb != null)
            {
                healthSlider = sliderOb.GetComponent<Slider>();
            }
            if(healthSlider == null)
            {
                return;
            }
        }

        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
    }

    // public void TakeDamage(float amount)
    // {
    //     int damageInt = Mathf.CeilToInt (amount);
    //     currentHealth -= damageAmount;
    //     animator.SetTrigger("Hurt");
    //     UpdateHealthSlider();
    //     CheckIfPlayerDead();
    // }

    // public float GetCurrentHealth()
    // {
    //     return (float) currentHealth ;
    // }

    // public Transform GetTransform()
    // {
    //     return transform;
    // }
    
}
