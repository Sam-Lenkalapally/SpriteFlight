using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
//variables:
public class LoseSceen : MainMenu
{
    [Tooltip("Prefex text to be displayed before previous record")]
    [SerializeField] string HighScore_Prefix;
    [Tooltip("Refrence to text display for previous record")]
    [SerializeField] TextMeshProUGUI HighScore_Display;

    [Space]
    [Tooltip("Prefex text to be displayed before new record")]
    [SerializeField] string Score_Prefix;
    [Tooltip("Refrence to text display for new record")]
    [SerializeField] TextMeshProUGUI Score_Display;
    //displaying the texts for scores
    public void SetText(int HighScore, int Score)
    {
        HighScore_Display.text = HighScore_Prefix + HighScore;
        Score_Display.text = Score_Prefix + Score;
    }

    // Update is called once per frame
     public void Menu()
    {
        MakeCODA("Are you sure you want to return to the main menu?", () => LoadScene("MainMenu"));
    }



}

