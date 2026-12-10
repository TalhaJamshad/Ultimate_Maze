
using UnityEngine;
using UnityEngine.AI;

public class EnemyAi : MonoBehaviour
{
    [Header("Player Settings")]
    public Transform player;
    public float detectionRange = 10f;

    [Header("Attack Settings")]
    public float attackRange = 2f;
    public float damage = 20f;
    public float attackCooldown = 1.5f;

    [Header("Random Patrol Settings")]
    public float patrolRadius = 15f;
    public float patrolWaitTime = 2f;

    private NavMeshAgent agent;
    private float nextAttackTime;
    private float nextPatrolTime;

    private Vector3 patrolCenter;
    private bool hasPatrolDestination;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        patrolCenter = transform.position;

        if (agent == null)
        {
            Debug.LogError("NavMeshAgent missing on Enemy!");
            enabled = false;
            return;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("Enemy is not on NavMesh!");
            enabled = false;
            return;
        }

        PickRandomDestination();
    }

    void Update()
    {
        if (player == null) return;

        if (!agent.isOnNavMesh) return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            hasPatrolDestination = false;

            if (distance > attackRange)
            {
                ChasePlayer();
            }
            else
            {
                AttackPlayer();
            }
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        agent.isStopped = false;

        if (hasPatrolDestination)
        {
            if (!agent.pathPending &&
                agent.remainingDistance <= agent.stoppingDistance + 0.2f)
            {
                hasPatrolDestination = false;
                nextPatrolTime = Time.time + patrolWaitTime;
            }
        }
        else if (Time.time >= nextPatrolTime)
        {
            PickRandomDestination();
        }
    }

    void PickRandomDestination()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 randomPoint = patrolCenter +
                new Vector3(
                    Random.Range(-patrolRadius, patrolRadius),
                    0f,
                    Random.Range(-patrolRadius, patrolRadius)
                );

            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                randomPoint,
                out hit,
                3f,
                NavMesh.AllAreas))
            {
                agent.isStopped = false;
                agent.SetDestination(hit.position);

                hasPatrolDestination = true;
                return;
            }
        }

        nextPatrolTime = Time.time + patrolWaitTime;
    }

    void ChasePlayer()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    void AttackPlayer()
    {
        agent.isStopped = true;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                Time.deltaTime * 8f
            );
        }

        if (Time.time >= nextAttackTime)
        {
            Player_Health health =
                player.GetComponent<Player_Health>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }

            nextAttackTime = Time.time + attackCooldown;
        }
    }
}
