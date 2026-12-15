using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class enemyThrow : MonoBehaviour
{
    public float ThrowForce;
    public bool isThrowing = false;
    public float grabRange = 2f;
    public float maxDashDuration;
    public float dashSpeed;
    public enemyNavMesh enemyNavMesh;
    public GameObject player;
    public GameObject enemy; 
    public playerController playerController;

    // Update is called once per frame
    public IEnumerator StartDashThrow()
    {
        isThrowing = true;
        enemyNavMesh.isDashing = true;
        enemyNavMesh.isDashPunching = true;
        Vector3 enemyForward = enemy.transform.forward;
        float enemySpeed = enemyNavMesh.agent.speed;
        float timer = 0f;

        enemyNavMesh.agent.speed = dashSpeed;
        enemyNavMesh.agent.acceleration = 500f;
        enemyNavMesh.agent.updateRotation = false;

        Vector3 maxPoint = enemy.transform.position + enemyForward * 50;
        if (NavMesh.Raycast(enemy.transform.position, maxPoint, out NavMeshHit hit, NavMesh.AllAreas))
        {
            enemyNavMesh.agent.SetDestination(hit.position);
        }
        else
        {
            enemyNavMesh.agent.SetDestination(maxPoint);
        }

        while ((enemyNavMesh.agent.pathPending || enemyNavMesh.agent.remainingDistance > 0.5) && timer < maxDashDuration)
        {
            if (Vector3.Distance(enemy.transform.position, player.transform.position) <= grabRange)
            {
                playerController.isThrown = true;
                Rigidbody playerRB = player.GetComponent<Rigidbody>();
                playerRB.AddForce(enemyForward * ThrowForce, ForceMode.Impulse);
                break;
            }

            timer += Time.deltaTime;
            yield return null;
        }
        
        enemyNavMesh.agent.velocity = Vector3.zero;
        enemyNavMesh.agent.speed = enemySpeed;
        enemyNavMesh.agent.acceleration = 8f;
        enemyNavMesh.agent.updateRotation = true;
        isThrowing = false;
        enemy.transform.forward = enemyForward; 


    }
}
