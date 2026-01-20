using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    public PlayerHealth player;
    public GameObject gameOverText;

    void OnEnable()
    {
        player.OnPlayerDead += ShowGameOver;
    }

    void OnDisable()
    {
        player.OnPlayerDead -= ShowGameOver;
    }

    void ShowGameOver()
    {
        gameOverText.SetActive(true);
        Time.timeScale = 0f; // Dừng game
    }
}