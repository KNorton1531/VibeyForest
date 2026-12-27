using UnityEngine;

// Shared look for the small on-screen panels, so they match each other.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
static class GameHud
{
    public static readonly Color Ink = new(.052f, .125f, .14f);
    public static readonly Color Cream = new(.96f, .93f, .82f);
    public static readonly Color Muted = new(.68f, .8f, .77f);
    public static readonly Color Accent = new(.99f, .77f, .42f);

    static GUIStyle style;

    // Grows on large windows and shrinks on narrow ones, so panels never run into each other.
    public static float Scale()
    {
        float forHeight = Mathf.Clamp(Screen.height / 800f, 1, 1.65f);
        float forWidth = Screen.width / 800f;
        return Mathf.Min(forHeight, forWidth);
    }

    public static void Fill(Rect area, Color colour, float alpha)
    {
        colour.a *= alpha;
        Color old = GUI.color;
        GUI.color = colour;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = old;
    }

    // A dark panel with a thin border and stepped corners, like an old handheld menu.
    public static void Panel(Rect area, float alpha)
    {
        const float step = 3;
        Fill(new Rect(area.x + step, area.y, area.width - step * 2, area.height), Ink, .9f * alpha);
        Fill(new Rect(area.x, area.y + step, step, area.height - step * 2), Ink, .9f * alpha);
        Fill(new Rect(area.xMax - step, area.y + step, step, area.height - step * 2), Ink, .9f * alpha);

        Fill(new Rect(area.x + step * 2, area.y + step, area.width - step * 4, 1), Muted, .55f * alpha);
        Fill(new Rect(area.x + step * 2, area.yMax - step - 1, area.width - step * 4, 1), Muted, .55f * alpha);
        Fill(new Rect(area.x + step, area.y + step * 2, 1, area.height - step * 4), Muted, .55f * alpha);
        Fill(new Rect(area.xMax - step - 1, area.y + step * 2, 1, area.height - step * 4), Muted, .55f * alpha);
    }

    public static void Text(Rect area, string text, int size, Color colour, float alpha, TextAnchor anchor)
    {
        colour.a *= alpha;
        GUIStyle label = Style(size, anchor);
        label.normal.textColor = colour;
        GUI.Label(area, text, label);
    }

    public static float TextWidth(string text, int size)
    {
        return Style(size, TextAnchor.UpperLeft).CalcSize(new GUIContent(text)).x;
    }

    static GUIStyle Style(int size, TextAnchor anchor)
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.padding = new RectOffset();
            style.wordWrap = false;
        }
        style.fontSize = size;
        style.alignment = anchor;
        return style;
    }
}
