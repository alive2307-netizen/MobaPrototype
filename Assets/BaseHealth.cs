using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool isEnemyBase = false; // Галочка, чтобы понять, чья это база

    void Start()
    {
        currentHealth = maxHealth;
        gameObject.AddComponent<BaseHpLabel>();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log(gameObject.name + " получила урон. Осталось: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public static Transform FindPlayerBase()
    {
        foreach (BaseHealth b in FindObjectsByType<BaseHealth>(FindObjectsSortMode.None))
        {
            if (!b.isEnemyBase) return b.transform;
        }
        return null;
    }

    public static Transform FindEnemyBase()
    {
        foreach (BaseHealth b in FindObjectsByType<BaseHealth>(FindObjectsSortMode.None))
        {
            if (b.isEnemyBase) return b.transform;
        }
        return null;
    }

    void Die()
    {
        // Если это база врага — мы победили
        if (isEnemyBase)
        {
            Debug.Log("ПОБЕДА!");
            if (GameManager.Instance != null) GameManager.Instance.FinishMatch(true);
        }
        // Если это наша база — мы проиграли
        else
        {
            Debug.Log("ПОРАЖЕНИЕ!");
            if (GameManager.Instance != null) GameManager.Instance.FinishMatch(false);
        }
    }
}