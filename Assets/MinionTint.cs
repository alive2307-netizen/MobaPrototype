using UnityEngine;

public static class MinionTint
{
    public static void Apply(GameObject go, Color color)
    {
        Renderer renderer = go.GetComponentInChildren<Renderer>();
        if (renderer == null) return;

        Material material = renderer.material;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
    }
}
