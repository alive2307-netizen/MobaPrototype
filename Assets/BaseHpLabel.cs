using UnityEngine;

public class BaseHpLabel : MonoBehaviour
{
    private BaseHealth baseHealth;
    private Camera mainCamera;
    private GUIStyle style;

    void Awake()
    {
        baseHealth = GetComponent<BaseHealth>();
    }

    void OnGUI()
    {
        if (baseHealth == null) return;
        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera == null) return;

        Vector3 screen = mainCamera.WorldToScreenPoint(transform.position + Vector3.up * 4f);
        if (screen.z < 0f) return;

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 22,
                fontStyle = FontStyle.Bold
            };
        }
        style.normal.textColor = baseHealth.isEnemyBase ? new Color(1f, 0.4f, 0.4f) : new Color(0.5f, 0.8f, 1f);

        string text = Mathf.CeilToInt(baseHealth.CurrentHealth) + " / " + Mathf.CeilToInt(baseHealth.MaxHealth);
        Rect rect = new Rect(screen.x - 90f, Screen.height - screen.y - 15f, 180f, 30f);
        GUI.Label(rect, text, style);
    }
}
