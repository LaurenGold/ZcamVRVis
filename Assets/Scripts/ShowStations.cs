/*using UnityEngine;

public class ShowStations : MonoBehaviour
{
   
    public void ShowSpheres()
    {
         this.gameObject.SetActive(true);
    }
}*/

using UnityEngine;

public class ShowStations : MonoBehaviour
{
    public Transform head;

    public float distance = 1.5f;
    public float heightOffset = -0.2f;

    private void OnEnable()
    {
        if (head == null || transform.childCount == 0)
            return;

        // Get the user's horizontal viewing direction
        Vector3 forward = head.forward;
        forward.y = 0;

        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.ProjectOnPlane(head.up, Vector3.up);

        forward.Normalize();

        // Rotate the selection menu
        transform.rotation = Quaternion.LookRotation(forward);

        // Calculate the center of the spheres
        Vector3 center = Vector3.zero;

        foreach (Transform sphere in transform)
        {
            center += sphere.position;
        }

        center /= transform.childCount;

        // Position the spheres in front of the user
        Vector3 target = head.position
                       + forward * distance
                       + Vector3.up * heightOffset;

        transform.position += target - center;
    }

    public void ShowSpheres(bool show)
    {
        gameObject.SetActive(show);
    }
}
