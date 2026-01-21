using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ResumeScript : MonoBehaviour
{
    public GameObject ResumeCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LoadCage()
    {
        SceneManager.LoadScene("Cage");

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            ResumeCanvas.SetActive(true);
        }

    }
}