using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResultManager : MonoBehaviour
{
    public Text resultText;
    public Text bestScoreText;

    void Start()
    {
        int score = PlayerPrefs.GetInt("LastScore", 0);
        int best = PlayerPrefs.GetInt("BestScore", 0);

        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt("BestScore", best);
        }

        resultText.text = "Ваш результат: " + score;
        bestScoreText.text = "Лучший результат: " + best;
    }

    public void Restart()
    {
        SceneManager.LoadScene("Quiz");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}