using UnityEngine;

public class Billboard : MonoBehaviour
{
    public Renderer sphereRenderer;
    public float gap = 0.05f;

    private Transform head;
    private Renderer textRenderer;

    private void Start()
    {
        head = Camera.main.transform;
        textRenderer = GetComponent<Renderer>();
    }

    private void LateUpdate()
    {
        // Face the camera horizontally without tilting
        Vector3 forward = head.forward;
        forward.y = 0;

        if (forward.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(
                forward, Vector3.up);
        }

        // Find the top of the sphere
        Vector3 target = sphereRenderer.bounds.center;
        target.y = sphereRenderer.bounds.max.y
                   + gap + textRenderer.bounds.extents.y;

        // Correct the offset from the text pivot
        transform.position += target - textRenderer.bounds.center;
    }
}