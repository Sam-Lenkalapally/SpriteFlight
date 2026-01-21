using TMPro;
using UnityEngine;
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public TextMeshProUGUI scoreText;
    int score = 0;

    private void Awake()
    {
        Instance = this;
    }
    public void AddPoint()
    {
        score++;
        scoreText.text = "Score: " + score;

    }
}