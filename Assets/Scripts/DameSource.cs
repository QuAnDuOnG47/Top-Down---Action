using UnityEngine;

public class DameSource : MonoBehaviour
{
    [SerializeField] private int dameAmount = 1;
    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        enemyHealth?.TakeDamage(dameAmount);
    }
}
