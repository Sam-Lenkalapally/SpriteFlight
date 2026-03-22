using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void JumperButton()
    {
        SceneManager.LoadScene("Endless Jumper");
    }
    public void CageButton()
    {
        SceneManager.LoadScene("Cage");
    }
    public void FlightButton()
    {
        SceneManager.LoadScene("Flight");
    }
    public void CreditsButton()
    {
        SceneManager.LoadScene("Credits");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
