using UnityEngine;
using UnityEngine.UI;

public class QuizUI : MonoBehaviour
{
    public Text questionText;
    public Button[] answerButtons;

    private QuizManager quizManager;

    void Start()
    {
        quizManager = FindObjectOfType<QuizManager>();
    }

    public void DisplayQuestion(Question question)
    {
        questionText.text = question.questionText;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            Text btnText = answerButtons[i].GetComponentInChildren<Text>();
            if (btnText != null)
                btnText.text = question.answers[i];
        }
    }

    public void OnAnswerClicked(int index)
    {
        quizManager.Answer(index);
    }
}