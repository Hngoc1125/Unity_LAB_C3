using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth_Mini : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public UnityEvent<int> OnHealthChanged;
    public UnityEvent OnPlayerDead;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged.Invoke(currentHealth);
    }

    void Update()
    {
        if (isDead) return;

        // Nhấn H để test mất máu
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            isDead = true;

            OnHealthChanged.Invoke(currentHealth);
            OnPlayerDead.Invoke();
        }
        else
        {
            OnHealthChanged.Invoke(currentHealth);
        }
    }
}
