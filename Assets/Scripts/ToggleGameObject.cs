using UnityEngine;

public class ToggleGameObject : MonoBehaviour
{
 

    public void Toggle()
    {
        this.gameObject.SetActive(!this.gameObject.activeSelf);
    }
}