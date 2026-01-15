using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

/* Class: UI_Score
 * Original Author: Zev S.
 * Contributers: [Your Name]
 * Created: 11/27/24
 * Last Modified: 12/5/2025
 * 
 * Purpose: Tracks and displays score
 */

public class UI_Score : MonoBehaviour
{
    /// <summary>
    /// Singleton rerfrence to score
    /// </summary>
    public static UI_Score Instance;

    [Tooltip("Text field to display score")]
    [SerializeField] TextMeshProUGUI ScoreDisplay;
    /// <summary>
    /// Internal track of current score
    /// </summary>
    int Score;

    /// <summary>
    /// Returns current score
    /// </summary>
    public int GetScore => Score;

    /// <summary>
    /// Adds value to score
    /// </summary>
    /// <param name="value"></param>
    /// <returns>Returns new current score</returns>
    public int AddScore(int value)
    {
        Score += value;
        UpdateScore(Score);
        return Score;
    }

    /// <summary>
    /// Updates score display to show value
    /// </summary>
    /// <param name="value"></param>
    private void UpdateScore(int value)
    {
        ScoreDisplay.text = "Score: "+ value.ToString();
    }

    private void Awake()
    {
        //Sets singlton instance
        Instance = this;
    }
}
