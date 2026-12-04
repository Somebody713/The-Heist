
using UnityEngine;

public class LaserDamage : MonoBehaviour
{
    [Header("Checkpoint")]
    [SerializeField] private Transform checkpoint;

    [Header("Damage Settings")]
    [SerializeField] private float hitCooldown = 0.5f;

    private float nextHitTime;

    private void OnTriggerEnter(Collider other)
    {
        Transform player = other.transform.root;

        if (!player.CompareTag("Player"))
            return;

        if (checkpoint == null)
        {
            Debug.LogError("Checkpoint 4 is not assigned!", this);
            return;
        }

        if (Time.time < nextHitTime)
            return;

        nextHitTime = Time.time + hitCooldown;

        Rigidbody playerRb = player.GetComponent<Rigidbody>();

        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;

            playerRb.position = checkpoint.position;
            playerRb.rotation = checkpoint.rotation;
        }
        else
        {
            player.SetPositionAndRotation(
                checkpoint.position,
                checkpoint.rotation
            );
        }

        Debug.Log("Player hit a laser! Returned to Checkpoint 4.");
    }
}
