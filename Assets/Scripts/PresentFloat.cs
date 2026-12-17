using UnityEngine;

public class PresentFloat : MonoBehaviour
{
    public float floatHeight = 0.15f;
    public float floatSpeed = 3f;


    private Vector3 startPosition;
    private float phaseOffset;

    void Start()
    {
        startPosition = transform.position;
        phaseOffset = Random.Range(0.0f, Mathf.PI * 2.0f);
    }

    void Update()
    {
        float floatOffset = Mathf.Sin(Time.time * floatSpeed + phaseOffset) * floatHeight;

        transform.position = startPosition + new Vector3(0, floatOffset + floatHeight, 0);
    }
}
