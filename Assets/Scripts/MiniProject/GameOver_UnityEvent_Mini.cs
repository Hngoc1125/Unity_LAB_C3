using UnityEngine;

public class GameOver_UnityEvent_Mini : MonoBehaviour
{
    public GameObject gameOverText;

    public void GameOver()
    {
        gameOverText.SetActive(true);
        Debug.Log("GAME OVER");
        Time.timeScale = 0f;
    }
}
