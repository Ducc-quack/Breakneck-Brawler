using UnityEngine;
using UnityEngine.AI;

public class enemyNavMesh : MonoBehaviour
{
    public float enemySpeed;
    public NavMeshAgent agent;
    public GameObject player;
    public LayerMask playerLayer;
    public bool playerTooClose, playerTooFar;

    public float maxRange, minRange;

    void Start()
    {
        agent.speed = enemySpeed;
    }

    // Update is called once per frame
    void Update()
    {
        playerTooFar = Physics.CheckSphere(transform.position, maxRange, playerLayer);
        playerTooClose = Physics.CheckSphere(transform.position, minRange, playerLayer);

        if (!playerTooClose && !playerTooFar) CloseDistance();
        if (!playerTooClose && playerTooFar) MiddleDistance();
        if (playerTooClose && playerTooFar) BackUp();
    }

    void CloseDistance()
    {
        agent.SetDestination(player.transform.position);
    }

    void MiddleDistance()
    {
        agent.SetDestination(transform.position);
    }
    void BackUp()
    {
        Vector3 dirAwayFromPlayer = (transform.position - player.transform.position).normalized;
        Vector3 retreatPos = transform.position + dirAwayFromPlayer * 5f;

        if (NavMesh.SamplePosition(retreatPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}
