using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class ShowImageButton : MonoBehaviour
{
    public String nextScene;
    public Image imageToShow; // drag your Image UI object here
    public GameObject button1;
    public Sprite[] imagini;
    private bool slideShiw = false;
    private int i = 0;
    private void Update()
    {
        if (slideShiw && Input.GetMouseButtonDown(0))
        {
            nextImage();
        }
    }
    
    public void ShowImage()
    {
        imageToShow.gameObject.SetActive(true); // makes the image visible
        button1.SetActive(false);
        slideShiw = true;
    }

    private void nextImage()
    {
        i++;
        if (i >= imagini.Length)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            imageToShow.sprite = imagini[i];
        }
    }
}