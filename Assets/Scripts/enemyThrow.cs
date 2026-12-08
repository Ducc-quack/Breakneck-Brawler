using UnityEngine;

public class enemyThrow : MonoBehaviour
{
    public float ThrowForce;
    public bool isThrowing = false;
    public enemyNavMesh enemyNavMesh;
    public GameObject player;
    public GameObject enemy;
    public playerController playerController;

    // Update is called once per frame
    public void DashThrow()
    {
        isThrowing = true;
        enemyNavMesh.agent.Warp(player.transform.position - enemy.transform.forward * 1.5f);
        playerController.isThrown = true;
        Rigidbody playerRB = player.GetComponent<Rigidbody>();
        playerRB.AddForce(enemy.transform.forward * ThrowForce, ForceMode.Impulse);
        isThrowing = false;
    }
}
