    using UnityEngine;
    using UnityEngine.AI;

    public class enemyNavMesh : MonoBehaviour
    {
        public float turnSpeed;
        public float enemySpeed;
        public NavMeshAgent agent;
        public GameObject player;
        public LayerMask playerLayer;
        public bool playerTooClose, playerTooFar;
        public float chargeUpTimer;
        public float currentChargeTime;
        public float dashTimer;
        public float currentDashTimer;  
        public float maxRange, minRange;
        public enemyThrow enemyThrow;

        void Start()
        {
            agent.speed = enemySpeed;
            currentChargeTime = chargeUpTimer;
            currentDashTimer = dashTimer;
        }

        // Update is called once per frame
        void Update()
        {
            if (enemyThrow.isThrowing == true) return;
            playerTooFar = Physics.CheckSphere(transform.position, maxRange, playerLayer);
            playerTooClose = Physics.CheckSphere(transform.position, minRange, playerLayer);

            if (!playerTooClose && !playerTooFar) CloseDistance();
            if (!playerTooClose && playerTooFar) MiddleDistance();
            if (playerTooClose && playerTooFar) BackUp();
        }

        void CloseDistance()
        {
            currentDashTimer -= Time.deltaTime;

            if (currentDashTimer <= 0)
            {
                DashGrab();
            }
            else
            {
                agent.isStopped = false;
                agent.SetDestination(player.transform.position);        
                agent.updateRotation = true;

            }

        }

        void ThrowAttackActivate()
        {
            StartCoroutine(enemyThrow.StartDashThrow());
            currentDashTimer = dashTimer;
            currentChargeTime = chargeUpTimer;
        }

        void MiddleDistance()
        {
            agent.isStopped = false;        
            agent.updateRotation = false;

            Vector3 dirToPlayer = (player.transform.position - transform.position).normalized;
            dirToPlayer.y = 0f;
            
            Vector3 strafeDir = Vector3.Cross(dirToPlayer, Vector3.forward).normalized;

            Vector3 strafePos = transform.position + strafeDir * 5f;
            
            if (NavMesh.SamplePosition(strafePos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
            
            RotateToPlayer();
        }
        void BackUp()
        {
            currentDashTimer -= Time.deltaTime;
            if (currentDashTimer <= 0)
            {
                DashGrab();
            }
            else {agent.isStopped = false;
            Vector3 dirAwayFromPlayer = (transform.position - player.transform.position).normalized;
            Vector3 retreatPos = transform.position + dirAwayFromPlayer * 5f;
            agent.updateRotation = true;

            if (NavMesh.SamplePosition(retreatPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }}
        }

        void DashGrab()
        {
            currentChargeTime -= Time.deltaTime;
            agent.isStopped = true;
            agent.updateRotation = false;
            RotateToPlayer();
            if (currentChargeTime <= 0)
            {
                agent.isStopped = false;
                ThrowAttackActivate();
            } 
    }
        void RotateToPlayer()
        {
            Vector3 direction = (player.transform.position - transform.position).normalized;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, turnSpeed * Time.deltaTime);
            }
        }
    }
