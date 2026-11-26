using UnityEngine;

public class BaseHealing : MonoBehaviour
{
    public float healRadius = 4f;
    public float healAmount = 10f;
    public float healCooldown = 1f;
    private float nextHealTime = 0f;
    private PlayerHealth playerHealth;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerHealth = player.GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (playerHealth == null || Time.time < nextHealTime) return;

        float distance = Vector3.Distance(transform.position, playerHealth.transform.position);
        if (distance <= healRadius)
        {
            playerHealth.Heal(healAmount);
            nextHealTime = Time.time + healCooldown;
        }
    }
}
