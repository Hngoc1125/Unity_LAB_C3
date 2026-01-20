using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth_UnityEvent : MonoBehaviour
{
    public int maxHealth = 100;
    public int health;

    // UnityEvent – Subject
    public UnityEvent<int> OnHealthChanged;
    public UnityEvent OnPlayerDead;

    private bool isDead = false;

    void Start()
    {
        health = maxHealth;
    }

    void Update()
    {
        if (isDead) return;

        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10);
        }
    }

    void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            health = 0;
            isDead = true;

            OnHealthChanged.Invoke(health);
            OnPlayerDead.Invoke();
        }
        else
        {
            OnHealthChanged.Invoke(health);
        }
    }
}
