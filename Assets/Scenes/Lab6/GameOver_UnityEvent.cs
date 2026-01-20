using UnityEngine;

public class GameOver_UnityEvent : MonoBehaviour
{
    [Header("UI")]
    public GameObject gameOverText;

    // Hàm này sẽ được gọi từ UnityEvent (Inspector)
    public void GameOver()
    {
        Debug.Log("GameOver() called"); // LOG KIỂM TRA

        if (gameOverText != null)
        {
            gameOverText.SetActive(true);
        }
        else
        {
            Debug.LogWarning("GameOverText chưa được gán trong Inspector");
        }

        // Dừng game
        Time.timeScale = 0f;
    }
}
