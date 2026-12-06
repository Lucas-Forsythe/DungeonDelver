
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndSceneManager : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1f;
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(2);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Quit");
    }
}

public static class EndGameData
{
    public static string summary = "Your inventory was empty.";
}
