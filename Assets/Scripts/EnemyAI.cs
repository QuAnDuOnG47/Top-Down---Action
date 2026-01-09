using System.Collections;
using System.Xml.Serialization;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private enum State
    {
        Roaming
    }
    private State currentState;
    private EnemyPathfinding enemyPathfinding;
    private void Awake()
    {
        enemyPathfinding = GetComponent<EnemyPathfinding>();
        currentState = State.Roaming;
    }

    private void Start()
    {
        StartCoroutine(RoamingRoutime());
    }

    private IEnumerator RoamingRoutime()
    {
        while(currentState == State.Roaming)
        {
            Vector2 roamPosition =  GetRoamingPosition();
            enemyPathfinding.MoveTo(roamPosition);
            yield return new WaitForSeconds(1f);
        }
    }

    private Vector2 GetRoamingPosition()
    {
        float randomX = Random.Range(-0.5f, 0.5f);
        float randomY = Random.Range(-0.5f, 0.5f);
        return new Vector2(randomX, randomY);
    }
}
