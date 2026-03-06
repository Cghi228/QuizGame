using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    public List<Question> questions;
    public QuizUI quizUI;

    private int currentQuestion = 0;
    private int score = 0;

    void Start()
    {
        LoadQuestions();
        ShowQuestion();
    }

    void LoadQuestions()
    {
        questions = new List<Question>
        {
            new Question
            {
                questionText = "В какой игре есть Марио?",
                answers = new string[] { "Sonic", "GTA", "Super Mario", "Minecraft" },
                correctAnswer = 2
            }
        };
    }

    void ShowQuestion()
    {
        quizUI.DisplayQuestion(questions[currentQuestion]);
    }

    public void Answer(int index)
    {
        if (index == questions[currentQuestion].correctAnswer)
        {
            score++;
        }

        currentQuestion++;

        if (currentQuestion >= questions.Count)
        {
            FinishQuiz();
        }
        else
        {
            ShowQuestion();
        }
    }

    void FinishQuiz()
    {
        PlayerPrefs.SetInt("LastScore", score);
        SceneManager.LoadScene("Result");
    }
}
