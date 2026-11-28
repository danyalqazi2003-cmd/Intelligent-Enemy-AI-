
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyPatrolChase : MonoBehaviour
{
    public Transform player;
    public Transform[] patrolPoints;

    public float detectionRadius = 6f;
    public float loseRadius = 9f;

    public float patrolSpeed = 2f;
    public float chaseSpeed = 3.5f;

    private NavMeshAgent agent;
    private Animator animator;

    private int waypointIndex = 0;

    private enum AIState
    {
        Patrol,
        Chase
    }

    private AIState currentState = AIState.Patrol;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            GameObject found =
                GameObject.FindGameObjectWithTag("Player");

            if (found != null)
                player = found.transform;
        }

        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            Debug.LogError("Please assign patrol points!");
            enabled = false;
            return;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("Enemy is not on NavMesh!");
            enabled = false;
            return;
        }

        agent.speed = patrolSpeed;
        GoToNextPoint();
    }

    void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        float distance = player == null ?
            Mathf.Infinity :
            Vector3.Distance(transform.position, player.position);

        if (currentState == AIState.Patrol &&
            distance <= detectionRadius)
        {
            currentState = AIState.Chase;
            agent.speed = chaseSpeed;
            Debug.Log("ENEMY: CHASE");
        }

        if (currentState == AIState.Chase &&
            distance >= loseRadius)
        {
            currentState = AIState.Patrol;
            agent.speed = patrolSpeed;
            GoToNextPoint();
            Debug.Log("ENEMY: PATROL");
        }

        if (currentState == AIState.Patrol)
        {
            if (!agent.pathPending &&
                agent.remainingDistance <= 0.3f)
            {
                waypointIndex =
                    (waypointIndex + 1) % patrolPoints.Length;

                GoToNextPoint();
            }
        }

        if (currentState == AIState.Chase && player != null)
        {
            agent.SetDestination(player.position);
        }

        if (animator != null)
        {
            animator.SetFloat(
                "Speed",
                agent.velocity.magnitude / chaseSpeed
            );
        }
    }

    void GoToNextPoint()
    {
        if (patrolPoints[waypointIndex] != null)
        {
            agent.SetDestination(
                patrolPoints[waypointIndex].position
            );
        }
    }
}
