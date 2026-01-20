using TMPro;
using UnityEngine;

public class HealthUI_UnityEvent : MonoBehaviour
{
    public TextMeshProUGUI healthText;

    public void UpdateHealth(int hp)
    {
        healthText.text = "HP: " + hp;
    }
}
