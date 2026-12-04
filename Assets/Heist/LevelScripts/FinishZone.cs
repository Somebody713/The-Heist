
using UnityEngine;

public class FinishZone : MonoBehaviour
{
    [Header("Laser System")]
    [SerializeField] private Room4LaserSystem laserSystem;

    private bool gameFinished;

    private void OnTriggerEnter(Collider other)
    {
        if (gameFinished)
            return;

        Transform player = other.transform.root;

        if (!player.CompareTag("Player"))
            return;

        gameFinished = true;

        // Stop Room 4 lasers.
        if (laserSystem != null)
        {
            laserSystem.StopCycle();
        }

        Debug.Log("MISSION COMPLETE! YOU ESCAPED!");
        Time.timeScale = 0f;
    }
}
