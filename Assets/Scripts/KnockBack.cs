using System;
using System.Collections;
using UnityEngine;

public class KnockBack : MonoBehaviour
{
   public bool gettingKnockBack { get; private set; }
   [SerializeField] private float knockBackTime = 0.2f;
   private Rigidbody2D rb;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void GetKnockBack(Transform damageSource, float knockBackThrust)
    {
        gettingKnockBack = true;
        Vector2 knockBackDirection = (transform.position - damageSource.position).normalized;
        Vector2 knockBackForce = knockBackDirection * knockBackThrust;
        rb.AddForce(knockBackForce, ForceMode2D.Impulse);
        StartCoroutine(KnockBackCoroutine());
    }

    private IEnumerator KnockBackCoroutine()
    {
       yield return new WaitForSeconds(knockBackTime);
       rb.linearVelocity = Vector2.zero;
        gettingKnockBack = false;
    }    
}
