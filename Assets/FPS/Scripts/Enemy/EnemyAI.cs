using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 15f;
    public float attackRange = 10f;
    public Transform[] patrolPoints;
    public float patrolWaitTime = 1f;

    [Header("Shooting")]
    public EnemyGun enemyGun; // Silahı referans olarak Inspector'dan ata!
    public float shootCooldown = 1.5f; // Saldırı aralığı (sn)
    private float shootTimer = 0f;

    private NavMeshAgent agent;
    private Animator animator;
    private bool isDead = false;

    private int currentPatrolIndex = 0;
    private float waitTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        if (patrolPoints.Length > 0)
            agent.SetDestination(patrolPoints[0].position);
    }

    void Update()
    {
        if (isDead) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            animator.SetBool("isPlayerInRange", true);
            animator.SetBool("isWalking", false);

            if (distanceToPlayer > attackRange)
            {
                agent.isStopped = false;
                agent.updateRotation = true;
                agent.SetDestination(player.position);
            }
            else
            {
                agent.isStopped = true;
                agent.updateRotation = false;

                // Oyuncuya dön
                Vector3 lookDir = player.position - transform.position;
                lookDir.y = 0;
                if (lookDir != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(lookDir);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 7f);
                }

                // Ateş etme işlemi
                shootTimer += Time.deltaTime;
                if (enemyGun != null && shootTimer >= shootCooldown)
                {
                    enemyGun.TryShootAtPlayer(player);
                    shootTimer = 0f;
                }
            }
        }
        else
        {
            animator.SetBool("isPlayerInRange", false);
            agent.isStopped = false;
            agent.updateRotation = true;

            if (patrolPoints.Length == 0)
                return;

            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                waitTimer += Time.deltaTime;
                animator.SetBool("isWalking", false);
                if (waitTimer >= patrolWaitTime)
                {
                    currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                    agent.SetDestination(patrolPoints[currentPatrolIndex].position);
                    waitTimer = 0f;
                }
            }
            else
            {
                if (agent.velocity.magnitude > 0.1f)
                    animator.SetBool("isWalking", true);
                else
                    animator.SetBool("isWalking", false);
            }
        }
    }

    public void Die()
    {
        isDead = true;
        agent.isStopped = true;
        animator.SetBool("isDead", true);
        Destroy(gameObject, 3f);
    }
}
