using UnityEngine;

public class SolHighlight : MonoBehaviour
{
    public SolManager solManager;
    public GameObject solMesh;

    public Renderer outlineRenderer;
    public Material hoverMaterial;
    public Material currentMaterial;

    private bool isHovered;

    public void HoverEnter()
    {
        isHovered = true;
    }

    public void HoverExit()
    {
        isHovered = false;
    }

    private void LateUpdate()
    {
        bool isCurrent = solManager.CurrentMesh == solMesh;

        outlineRenderer.gameObject.SetActive(isHovered || isCurrent);

        if (isHovered)
        {
            outlineRenderer.sharedMaterial = hoverMaterial;
        }
        else if (isCurrent)
        {
            outlineRenderer.sharedMaterial = currentMaterial;
        }
    }

    private void OnDisable()
    {
        isHovered = false;
    }
}