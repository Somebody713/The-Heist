
using UnityEngine;
using System.Collections;

public class Room4LaserSystem : MonoBehaviour
{
    [Header("Laser Container")]
    [SerializeField] private Transform laserContainer;

    [Header("Laser Timing")]
    [SerializeField] private float warningTime = 3f;
    [SerializeField] private float activeTime = 3f;
    [SerializeField] private float inactiveTime = 6f;

    private Renderer[] laserVisuals;

    private bool activated;
    private bool finished;

    private void Awake()
    {
        if (laserContainer == null)
        {
            Debug.LogError("Assign the Lasers container!", this);
            return;
        }

        laserVisuals =
            laserContainer.GetComponentsInChildren<Renderer>(true);
    }

    private void Start()
    {
        SetLasersVisible(false);

        if (laserVisuals != null)
        {
            Debug.Log("Found " + laserVisuals.Length +
                      " laser renderers.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activated || finished)
            return;

        Transform player = other.transform.root;

        if (!player.CompareTag("Player"))
            return;

        activated = true;

        Debug.Log("Room 4 activated!");

        StartCoroutine(LaserCycle());
    }

    private IEnumerator LaserCycle()
    {
        // Initial warning period.
        SetLasersVisible(false);
        Debug.Log("WARNING: LASERS INCOMING");

        yield return new WaitForSeconds(warningTime);

        while (!finished)
        {
            // Lasers appear.
            SetLasersVisible(true);
            Debug.Log("LASERS ON");

            yield return new WaitForSeconds(activeTime);

            if (finished)
                break;

            // Lasers disappear.
            SetLasersVisible(false);
            Debug.Log("LASERS OFF");

            yield return new WaitForSeconds(inactiveTime);
        }

        SetLasersVisible(false);
    }

    private void SetLasersVisible(bool visible)
    {
        if (laserVisuals == null)
            return;

        foreach (Renderer laser in laserVisuals)
        {
            if (laser != null)
                laser.enabled = visible;
        }
    }

    public void StopCycle()
    {
        finished = true;

        StopAllCoroutines();

        SetLasersVisible(false);

        Debug.Log("Laser cycle stopped.");
    }
}
