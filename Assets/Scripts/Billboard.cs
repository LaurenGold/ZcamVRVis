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
        // Face the camera
        transform.rotation = head.rotation;

        // Find the top of the sphere
        Vector3 target = sphereRenderer.bounds.center;
        target.y = sphereRenderer.bounds.max.y
                   + gap + textRenderer.bounds.extents.y;

        // Correct the offset from the text pivot
        transform.position += target - textRenderer.bounds.center;
    }
}