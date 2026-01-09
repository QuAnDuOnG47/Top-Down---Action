using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Destrucable : MonoBehaviour
{
    public Animator destroyedVFX;

    void Start()
    {
        destroyedVFX = GetComponent<Animator>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.GetComponent<DameSource>())
        {
            StartCoroutine(LoadAnimation());
            StartCoroutine(DestroyedVFXCoroutine());
            
        }
    }

    IEnumerator DestroyedVFXCoroutine()
    {
        
        destroyedVFX.SetTrigger("IsBroken");
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
        
        
    }
     IEnumerator LoadAnimation()
    {
        
        
        yield return new WaitForSeconds(0.25f);
        GetComponent<PickUpSpawner>().DropItems();
        
        
    }
    
}
