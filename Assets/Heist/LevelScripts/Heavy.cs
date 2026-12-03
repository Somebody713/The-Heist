using UnityEngine;

// only moves when something with a Rigidbody mass of at least minMass pushes it
public class Heavy : MonoBehaviour
{
    public float minMass = 50;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.rigidbody != null && collision.rigidbody.mass >= minMass)
            rb.isKinematic = false;
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.rigidbody != null && collision.rigidbody.mass >= minMass)
            rb.isKinematic = true;
    }
}
