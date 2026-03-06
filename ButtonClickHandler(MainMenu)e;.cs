using UnityEngine;

public class ButtonClickHandler : MonoBehaviour
{
    public void OnButtonClick()
    {
        Debug.Log("Кнопка нажата!");
        // Здесь будет SceneManager.LoadScene("Quiz");
    }

    public void ExitGame()
    {
        Debug.Log("Выход из игры");
        Application.Quit();
    }
}