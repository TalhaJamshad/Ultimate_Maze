
using UnityEngine;

public class CrystalCollectible : MonoBehaviour
{
    [Header("Animation Settings")]
    public float rotationSpeed = 60f;
    public float floatHeight = 0.2f;
    public float floatSpeed = 2f;

    public static int CollectedCount = 0;

    private Vector3 startPosition;
    private bool collected = false;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCount()
    {
        CollectedCount = 0;
    }

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );

        float newY = startPosition.y +
            Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        transform.position = new Vector3(
            startPosition.x,
            newY,
            startPosition.z
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        collected = true;
        CollectedCount++;

        Debug.Log(
            "Crystal Collected: " +
            CollectedCount + "/3"
        );

        Destroy(gameObject);
    }
}
