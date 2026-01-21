using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    private bool Paused = false;
    public GameObject PauseCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LoadScene()
    {
        SceneManager.LoadScene("Main Menu");

    }
    public void Resume()
    {
        PauseCanvas.SetActive(false);
        Paused = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))

        {
            if (Paused == true)
            {
                PauseCanvas.SetActive(false);
                Paused = false;
            }
            else
            {
                PauseCanvas.SetActive(true);
                Paused = true;
            }

        }
    }
}
