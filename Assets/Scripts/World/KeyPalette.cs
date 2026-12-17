using UnityEngine;

public static class KeyPalette
{
    public static Color Get(string keyId)
    {
        switch (keyId)
        {
            case "Red":    return new Color(0.90f, 0.20f, 0.20f);
            case "Blue":   return new Color(0.25f, 0.45f, 0.95f);
            case "Green":  return new Color(0.25f, 0.80f, 0.35f);
            case "Yellow": return new Color(0.95f, 0.85f, 0.20f);
            case "Purple": return new Color(0.65f, 0.30f, 0.85f);
            case "Orange": return new Color(0.95f, 0.55f, 0.15f);
            default:       return Color.white;
        }
    }

    // For UI text: wraps the key name in a colour tag
    public static string Colored(string keyId)
    {
        return $"<color=#{ColorUtility.ToHtmlStringRGB(Get(keyId))}>{keyId}</color>";
    }
}
