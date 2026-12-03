using UnityEngine;
using UnityEngine.AI;

public class Guard : MonoBehaviour
{
    public Transform[] patrolPoints = new Transform[0];
    public float walkSpeed = 1.5f;
    public float runSpeed = 3.5f;
    public float seeDistance = 4f;

    NavMeshAgent agent;
    Transform target;
    float chaseStart;
    int next;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GoToNextPoint();
    }

    void Update()
    {
        if (target == null)
            Patrol();
        else
            ChaseTarget();
    }

    void Patrol()
    {
        agent.speed = walkSpeed;
        if (!agent.pathPending && agent.remainingDistance < 0.3f)
            GoToNextPoint();

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        Vector3 toPlayer = player.transform.position - transform.position;
        if (toPlayer.magnitude < seeDistance && Vector3.Angle(transform.forward, toPlayer) < 60)
        {
            target = player.transform;
            chaseStart = Time.time;
        }
    }

    void ChaseTarget()
    {
        if (!target.gameObject.activeInHierarchy || Time.time - chaseStart > 6)
        {
            StopChase();
            return;
        }

        agent.speed = runSpeed;
        agent.destination = target.position;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            StopChase();
    }

    void StopChase()
    {
        target = null;
        GoToNextPoint();
    }

    void GoToNextPoint()
    {
        if (patrolPoints.Length == 0) return;
        agent.destination = patrolPoints[next].position;
        next = (next + 1) % patrolPoints.Length;
    }
}
