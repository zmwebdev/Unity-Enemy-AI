using UnityEngine;

/// <summary>
/// Simple Idle Behavior - Enemy geldirik egoten da
/// Ikasleak Idle portaera bakarka ulertzeko
///
/// Students learn what Idle behavior does in isolation
/// </summary>
public class SimpleIdleBehavior : MonoBehaviour
{
    [Header("Idle Settings")]
    [SerializeField] private float idleDuration = 3f; // Zenbat denbora idle
    [SerializeField] private bool rotateWhileIdle = true; // Biratu idle dagoenean?
    [SerializeField] private float rotationSpeed = 30f; // Biraketa abiadura (degrees/second)

    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = true;

    private float idleTimer = 0f;
    private float rotationDirection = 1f; // 1 edo -1

    private void Start()
    {
        if (showDebugInfo)
        {
            Debug.Log("SimpleIdleBehavior started - Enemy will stay idle");
        }

        // Random biraketa norabidea
        rotationDirection = Random.Range(0, 2) == 0 ? 1f : -1f;
    }

    private void Update()
    {
        // Idle timer inkrementatu
        idleTimer += Time.deltaTime;

        // Biratu idle dagoenean (optional)
        if (rotateWhileIdle)
        {
            float rotation = rotationSpeed * rotationDirection * Time.deltaTime;
            transform.Rotate(0, rotation, 0);
        }

        // Idle denbora bukatu denean, berriz hasi
        if (idleTimer >= idleDuration)
        {
            if (showDebugInfo)
            {
                Debug.Log($"Idle duration finished ({idleDuration}s). Restarting idle...");
            }

            idleTimer = 0f;

            // Aldatu biraketa norabidea
            rotationDirection *= -1f;
        }
    }

    private void OnDrawGizmos()
    {
        if (!showDebugInfo) return;

        // Marraztu idle status
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, 0.5f);

        // Begiratu norabide-a erakutsi
        Gizmos.color = Color.cyan;
        Vector3 lookDirection = transform.forward * 2f;
        Gizmos.DrawLine(transform.position + Vector3.up, transform.position + Vector3.up + lookDirection);
    }
}
