// UIManager.cs
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject inGamePanel, endGamePanel;
    public TextMeshProUGUI endGameText;

    private void Start()
    {
        endGamePanel.SetActive(false);
        inGamePanel.SetActive(true);
    }

    public void ShowEndGame(string message)
    {
        endGameText.text = message;
        endGamePanel.SetActive(true);
    }

    public void RestartTheGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}