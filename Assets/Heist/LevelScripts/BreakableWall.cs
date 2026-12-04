
using UnityEngine;

public class BreakableWall : MonoBehaviour
{
    [SerializeField] private GameObject rubblePrefab;

    private bool isBroken;

    private void OnCollisionEnter(Collision collision)
    {
        if (isBroken)
            return;

        if (collision.gameObject.CompareTag("Breakable"))
        {
            isBroken = true;

            Instantiate(
                rubblePrefab,
                collision.transform.position,
                collision.transform.rotation
            );

            Destroy(collision.gameObject);
        }
    }
}
