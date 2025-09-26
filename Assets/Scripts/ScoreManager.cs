using UnityEngine;
using TMPro; // Use this if you’re using TextMeshPro
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI winText;
    int score = 0;
    public void addScore(int input)
    {
        if (input == 1)
        {
            score = score + input;
            scoreText.text = score.ToString() + "Points";
            if (score == 1)
            { // for testing purpose
                winText.text = "You Win!";
                SceneManager.LoadScene("Level2");
            }
        }
        else if (input == 0)
        {
            winText.text = "Game Over!";
        }
    }
}