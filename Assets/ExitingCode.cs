using UnityEngine;

public class ExitOnMouseClick : MonoBehaviour
{
    public int mouseButton = 0; // 0 = left click, 1 = right click, 2 = middle click

    private void Update()
    {
        if (Input.GetMouseButtonDown(mouseButton))
        {
            Application.Quit();
        }
    }
}