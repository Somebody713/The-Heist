using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public string pressedByTag = "Player";
    public Gate gate;
    public float openSeconds = 0; // 0 = open while something stands on it

    int count;

    void Start()
    {
        SetColor(Color.red);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(pressedByTag)) return;

        count++;
        SetColor(Color.green);

        if (gate == null) return;
        if (openSeconds > 0) gate.OpenFor(openSeconds);
        else gate.OpenForever();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(pressedByTag)) return;

        count--;
        if (count > 0) return;
        SetColor(Color.red);

        if (gate != null && openSeconds == 0) gate.Close();
    }

    void SetColor(Color c)
    {
        Renderer r = GetComponent<Renderer>();
        r.material.color = c;
        r.material.SetColor("_EmissionColor", c);
    }
}
