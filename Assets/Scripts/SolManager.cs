using UnityEngine;
using UnityEngine.UI;

public class SolManager : MonoBehaviour
{
    public Transform planetMeshes;
    public Toggle solSelectionToggle;

    private GameObject currentMesh;
    public GameObject CurrentMesh => currentMesh;
    private void Start()
    {
        foreach (Transform mesh in planetMeshes)
        {
            if (mesh.gameObject.activeSelf)
            {
                currentMesh = mesh.gameObject;
                break;
            }
        }
    }

    public void ChangeSol(GameObject newMesh)
    {
        if (newMesh == null || newMesh == currentMesh)
            return;

        if (currentMesh != null)
            currentMesh.SetActive(false);

        newMesh.SetActive(true);
        currentMesh = newMesh;

        // Close the sol selection menu
        if (solSelectionToggle != null)
            solSelectionToggle.isOn = false;
    }
}