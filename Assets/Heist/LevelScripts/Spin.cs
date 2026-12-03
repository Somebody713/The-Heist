using UnityEngine;

public class Spin : MonoBehaviour
{
    public float speed = 60;

    void Update()
    {
        transform.Rotate(0, speed * Time.deltaTime, 0);
    }
}
