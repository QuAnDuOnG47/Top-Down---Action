using UnityEngine;

public class PickUpSpawner : MonoBehaviour
{
    [SerializeField] GameObject coinPrefab , healthPrefab;

    public void DropItems()
    {
        int randomNum = Random.Range(1,5);

        if(randomNum == 1)
        {
            Instantiate(healthPrefab , transform.position , Quaternion.identity);
        }
        else
        {
            Instantiate(coinPrefab , transform.position,Quaternion.identity);
        }
        
        
    }
}
