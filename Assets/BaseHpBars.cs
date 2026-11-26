using UnityEngine;

public class BaseHpBars : MonoBehaviour
{
    private const float BarWidth = 420f;
    private const float BarHeight = 22f;
    private const float Margin = 24f;

    private BaseHealth enemyBase;
    private BaseHealth playerBase;
    private GUIStyle labelStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        new GameObject("BaseHpBars").AddComponent<BaseHpBars>();
    }

    void Start()
    {
        foreach (BaseHealth b in FindObjectsByType<BaseHealth>(FindObjectsSortMode.None))
        {
            if (b.isEnemyBase) enemyBase = b;
            else playerBase = b;
        }
    }

    void OnGUI()
    {
        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 14,
                fontStyle = FontStyle.Bold
            };
            labelStyle.normal.textColor = Color.white;
        }

        float x = (Screen.width - BarWidth) / 2f;
        DrawBar(new Rect(x, Margin, BarWidth, BarHeight), enemyBase, new Color(0.9f, 0.15f, 0.15f), "Вражеская база");
        DrawBar(new Rect(x, Screen.height - Margin - BarHeight, BarWidth, BarHeight), playerBase, new Color(0.2f, 0.5f, 1f), "Ваша база");
    }

    void DrawBar(Rect rect, BaseHealth baseHealth, Color color, string title)
    {
        if (baseHealth == null) return;

        float ratio = Mathf.Clamp01(baseHealth.CurrentHealth / baseHealth.MaxHealth);

        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);

        GUI.color = color;
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * ratio, rect.height), Texture2D.whiteTexture);

        GUI.color = Color.white;
        string text = title + ": " + Mathf.CeilToInt(baseHealth.CurrentHealth) + " / " + Mathf.CeilToInt(baseHealth.MaxHealth);
        GUI.Label(rect, text, labelStyle);
    }
}
