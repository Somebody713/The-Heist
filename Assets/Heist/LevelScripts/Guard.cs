
using UnityEngine;
using UnityEngine.AI;

public class Guard : MonoBehaviour
{
    public Transform[] patrolPoints = new Transform[0];
    public Transform checkpoint;

    public float walkSpeed = 1.5f;
    public float runSpeed = 3.5f;
    public float seeDistance = 4f;

    private NavMeshAgent agent;
    private Transform target;
    private float chaseStart;
    private int next;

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

        if (toPlayer.magnitude < seeDistance &&
            Vector3.Angle(transform.forward, toPlayer) < 60f)
        {
            target = player.transform;
            chaseStart = Time.time;
        }
    }

    void ChaseTarget()
    {
        if (!target.gameObject.activeInHierarchy ||
            Time.time - chaseStart > 6f)
        {
            StopChase();
            return;
        }

        agent.speed = runSpeed;
        agent.destination = target.position;
    }

    void OnCollisionEnter(Collision collision)
    {
        HandlePlayerHit(collision.gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        HandlePlayerHit(other.gameObject);
    }

    void HandlePlayerHit(GameObject hitObject)
    {
        Rigidbody playerRb = hitObject.GetComponentInParent<Rigidbody>();

        GameObject player = playerRb != null
            ? playerRb.gameObject
            : hitObject.transform.root.gameObject;

        if (!player.CompareTag("Player")) return;
        if (checkpoint == null) return;

        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;
            playerRb.position = checkpoint.position;
            playerRb.rotation = checkpoint.rotation;
        }
        else
        {
            player.transform.SetPositionAndRotation(
                checkpoint.position,
                checkpoint.rotation
            );
        }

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
