using UnityEngine;
using UnityEngine.AI;

public class Navigator : MonoBehaviour
{
    public enum State { Patrol, Investigate, Pursue }

    [Header("Core")]
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Transform[] patrolPoints;
    [SerializeField] Transform player;

    [Header("Vision")]
    public float sightRange = 12f;
    public float fovDegrees = 90f;
    public LayerMask obstaclesMask;

    [Header("Investigate")]
    public float investigateTime = 3f;

    [Header("Debug")]
    public State state = State.Patrol;
    public Vector3 lastKnownPosition;
    public bool canSeePlayer;

    private int patrolPointIndex = 0;
    private bool patrolForward = true;
    private Transform currentPatrolPoint;
    private float investigateTimer;


    void Start()
    {
        if (patrolPoints.Length > 0)
        {
            currentPatrolPoint = patrolPoints[0];
            agent.SetDestination(currentPatrolPoint.position);
        }

        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
    }

    
    void Update()
    {
        switch (state)
        {
            case State.Patrol: PatrolUpdate(); break;
            case State.Investigate: InvestigateUpdate(); break;
            case State.Pursue: PursueUpdate(); break;
        }
    }

    //Patrol
    void PatrolUpdate()
    {
        canSeePlayer = CanSeePlayer();
        if (canSeePlayer)
        {
            state = State.Pursue;
            return;
        }

        float distance = Vector3.Distance(transform.position, currentPatrolPoint.position);
        if (distance < 1f)
        {
            if (patrolForward)
            {
                patrolPointIndex++;
                if (patrolPointIndex >= patrolPoints.Length)
                {
                    patrolPointIndex = patrolPoints.Length - 2;
                    patrolForward = false;
                }
            }
            else
            {
                patrolPointIndex--;
                if (patrolPointIndex < 0)
                {
                    patrolPointIndex = 1;
                    patrolForward = true;
                }
            }

            currentPatrolPoint = patrolPoints[patrolPointIndex];
            agent.SetDestination(currentPatrolPoint.position);
        }

        Debug.DrawLine(transform.position, currentPatrolPoint.position, Color.yellow);
    }

    //Investigate
    void InvestigateUpdate()
    {
        agent.isStopped = true;

        // Rotate toward last known position
        Vector3 dir = (lastKnownPosition - transform.position);
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, 200f * Time.deltaTime);
        }

        if (CanSeePlayer())
        {
            state = State.Pursue;
            agent.isStopped = false;
            return;
        }

        investigateTimer += Time.deltaTime;
        if (investigateTimer >= investigateTime)
        {
            investigateTimer = 0f;
            agent.isStopped = false;
            state = State.Patrol;
            agent.SetDestination(currentPatrolPoint.position);
        }
    }

    //Pursue
    void PursueUpdate()
    {
        if (CanSeePlayer())
        {
            lastKnownPosition = player.position;
            agent.isStopped = false;
            agent.SetDestination(player.position);

            if (Vector3.Distance(transform.position, player.position) < 1.5f)
            {
                GameManager.Instance?.OnPlayerCaught();
            }
        }
        else
        {
            // Lost sight, go to last known position
            agent.SetDestination(lastKnownPosition);

            if (!agent.pathPending && agent.remainingDistance < agent.stoppingDistance + 0.2f)
            {
                investigateTimer = 0f;
                state = State.Investigate;
            }
        }
    }

    public void OnHeard(Vector3 soundPos)
    {
        if (state == State.Pursue) return;
        lastKnownPosition = soundPos;
        agent.isStopped = false;
        agent.SetDestination(lastKnownPosition);
        state = State.Investigate;
        investigateTimer = 0f;
    }

    bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector3 toPlayer = player.position - transform.position;
        float dist = toPlayer.magnitude;
        if (dist > sightRange) return false;

        float cosHalfFov = Mathf.Cos((fovDegrees * 0.5f) * Mathf.Deg2Rad);
        if (Vector3.Dot(transform.forward, toPlayer.normalized) < cosHalfFov) return false;

        if (Physics.Raycast(transform.position + Vector3.up * 1.5f, toPlayer.normalized, out RaycastHit hit, dist, ~0))
        {
            if (!hit.collider.CompareTag("Player"))
                return false;
        }

        return true;
    }


}
