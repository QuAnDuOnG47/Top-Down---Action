using UnityEngine;
using System.Collections;

public class PickUp : MonoBehaviour
{
    private enum PickUpType
    {
        Coin,
        Health
    }
    [SerializeField] PickUpType pickUpType;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<PlayerControll>())
        {
            DetectPickUpType();
            Destroy(gameObject);
        }
    }
    void DetectPickUpType()
    {
        switch (pickUpType)
        {
            case PickUpType.Coin:

                CoinManager.Instance.UpdateCoin();
                break;

            case PickUpType.Health:
                Debug.Log("Health");
                PlayerHealth.Instance.HealPlayer();
                break;
        }
    }

   
}
