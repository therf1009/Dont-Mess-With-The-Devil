using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SlideshowController : MonoBehaviour
{
    [Header("UI Elements")]
    public Image displayImage;     // Image UI unde se afișează pozele
    public Sprite[] images;        // lista de imagini pentru slideshow
    public string nextScene;       // numele scenei următoare

    private int currentIndex = 0;
    private bool isSlideshowActive = true;

    private void Update()
    {
        if (isSlideshowActive && Input.GetMouseButtonDown(0))
        {
            ShowNextImage();
        }
    }

    // Funcție apelată de butonul de start
    public void StartSlideshow()
    {
        displayImage.gameObject.SetActive(true);
        displayImage.sprite = images[0];
        currentIndex = 0;
        isSlideshowActive = true;
    }

    // Afișează următoarea imagine sau trece la scena următoare
    private void ShowNextImage()
    {
        currentIndex++;
        if (currentIndex >= images.Length)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            displayImage.sprite = images[currentIndex];
        }
    }
}