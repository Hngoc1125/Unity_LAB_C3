using UnityEngine;
using TMPro;

public class HealthUI : MonoBehaviour
{
    public PlayerHealth player;
    public TextMeshProUGUI healthText;

    void Start()
    {
        // Đăng ký lắng nghe event
        player.OnHealthChanged += UpdateHealthUI;

        // Hiển thị ban đầu
        UpdateHealthUI(player.health);
    }

    void UpdateHealthUI(int hp)
    {
        healthText.text = "HP: " + hp;
    }

    void OnDestroy()
    {
        // Huỷ đăng ký (best practice)
        player.OnHealthChanged -= UpdateHealthUI;
    }
}
