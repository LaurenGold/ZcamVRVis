using UnityEngine;

public class WristMenuToggle : MonoBehaviour
{
    public GameObject menuPanel;
    public void ToggleMenu()
    {
        menuPanel.SetActive(!menuPanel.activeSelf);
    }
}
