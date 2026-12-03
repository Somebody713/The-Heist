using UnityEngine;

public class Gate : MonoBehaviour
{
    public float depth = 3.2f;
    public float speed = 6f;

    Vector3 closedPos;
    float openUntil;
    bool open;

    void Start()
    {
        closedPos = transform.position;
    }

    public void OpenFor(float seconds)
    {
        openUntil = Time.time + seconds;
    }

    public void OpenForever()
    {
        open = true;
    }

    public void Close()
    {
        open = false;
        openUntil = 0;
    }

    void Update()
    {
        Vector3 target = closedPos;
        if (open || Time.time < openUntil)
            target = closedPos + Vector3.down * depth;

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }
}
