    using UnityEngine;
    using UnityEngine.AI;

    public class SpearBossNavMesh : MonoBehaviour
    {
        public float turnSpeed;
        public float enemySpeed;
        public NavMeshAgent agent;
        public GameObject player;
        public LayerMask playerLayer;
        public bool playerTooClose, playerTooFar;
        public Animator animator;
        public float maxRange, minRange;
        public EnemySpears enemySpears;

        void Start()
        {
            agent.speed = enemySpeed;
            agent.updateRotation = false;
            animator = GetComponentInChildren<Animator>();
        }

        // Update is called once per frame
        void Update()
        {
            UpdateAnimations();
            RotateToPlayer();
            if (enemySpears.isFiring == true) return;
            if (enemySpears.isCharging == true) return;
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
            agent.isStopped = false;        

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
            agent.isStopped = false;
            Vector3 dirAwayFromPlayer = (transform.position - player.transform.position).normalized;
            Vector3 retreatPos = transform.position + dirAwayFromPlayer * 5f;
            agent.updateRotation = true;

            if (NavMesh.SamplePosition(retreatPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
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

        void UpdateAnimations()
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
            animator.SetBool("isCharging", enemySpears.isCharging);
        }
    }
