using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


/* Class: WinCanvas
 * Original Author: Zev S.
 * Contributers: [Your Name]
 * Created: 11/27/24
 * Last Modified: 12/2/2024
 * 
 * Purpose: Manages the Win Screen for Jumper game
 * Inherets from MainMenu
 */

public class WinCanvas : MainMenu
{
    [Tooltip("Prefex text to be displayed before previous record")]
    [SerializeField] string OldRecord_Prefix;
    [Tooltip("Refrence to text display for previous record")]
    [SerializeField] TextMeshProUGUI OldRecord_Display;

    [Space]
    [Tooltip("Prefex text to be displayed before new record")]
    [SerializeField] string NewRecord_Prefix;
    [Tooltip("Refrence to text display for new record")]
    [SerializeField] TextMeshProUGUI NewRecord_Display;

    /// <summary>
    /// Sets text on screen based on records.
    /// </summary>
    /// <param name="oldRecord">Previous high score which was beaten</param>
    /// <param name="newRecord">New high score (current score)</param>
    public void SetText(int oldRecord,int newRecord)
    {
        OldRecord_Display.text = OldRecord_Prefix+ oldRecord;
        NewRecord_Display.text= NewRecord_Prefix+ newRecord;

    }

    /// <summary>
    /// Click event for returnin to main menu. Called in Unity. 
    /// Creates CODA menu before taking action.
    /// </summary>
    public void Menu()
    {
        MakeCODA("Are you sure you want to return to the main menu?", () => LoadScene("MainMenu"));
    }
}
