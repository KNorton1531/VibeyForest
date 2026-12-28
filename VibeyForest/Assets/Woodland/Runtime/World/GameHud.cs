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

    // Centred text that is easy to read over the world.
    public static void ShadowText(Rect area, string text, int size, Color colour, float alpha)
    {
        Rect shadow = new(area.x + 1, area.y + 1, area.width, area.height);
        Text(shadow, text, size, Color.black, alpha * .85f, TextAnchor.MiddleCenter);
        Text(area, text, size, colour, alpha, TextAnchor.MiddleCenter);
    }

    // Text that carries on to the next line when it reaches the edge.
    public static void Paragraph(Rect area, string text, int size, Color colour)
    {
        GUIStyle label = Style(size, TextAnchor.UpperLeft);
        label.wordWrap = true;
        label.normal.textColor = colour;
        GUI.Label(area, text, label);
        // The style is shared, and everything else stays on one line.
        label.wordWrap = false;
    }

    // Progress around the centre dot while holding left click, with what it does underneath.
    public static void WorkRing(float progress, string prompt)
    {
        float scale = Scale();
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Vector2 middle = new(Screen.width / scale * .5f, Screen.height / scale * .5f);

        // A ring of square dots that fills clockwise from the top.
        const int dots = 20;
        const float radius = 20;
        for (int i = 0; i < dots; i++)
        {
            float angle = i * Mathf.PI * 2 / dots;
            float x = middle.x + Mathf.Sin(angle) * radius;
            float y = middle.y - Mathf.Cos(angle) * radius;
            Color colour = Muted;
            float strength = .6f;
            if (progress * dots > i)
            {
                colour = Accent;
                strength = 1;
            }
            Fill(new Rect(x - 2.5f, y - 2.5f, 5, 5), Color.black, .6f);
            Fill(new Rect(x - 1.5f, y - 1.5f, 3, 3), colour, strength);
        }
        Rect label = new(middle.x - 150, middle.y + radius + 9, 300, 20);
        Text(new Rect(label.x + 1, label.y + 1, label.width, label.height), prompt, 14, Color.black, .85f,
            TextAnchor.MiddleCenter);
        Text(label, prompt, 14, Cream, 1, TextAnchor.MiddleCenter);
        GUI.matrix = oldMatrix;
    }

    // A short line under the centre dot, for things that only need a click.
    public static void AimText(string text)
    {
        float scale = Scale();
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Rect area = new(Screen.width / scale * .5f - 150, Screen.height / scale * .5f + 14, 300, 20);
        ShadowText(area, text, 14, Cream, 1);
        GUI.matrix = oldMatrix;
    }

    // A small pixel picture. Each # is one filled square.
    public static void Icon(string[] rows, float x, float y, float size, Color colour)
    {
        for (int row = 0; row < rows.Length; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                if (rows[row][column] == '#')
                {
                    Fill(new Rect(x + column * size, y + row * size, size, size), colour, 1);
                }
            }
        }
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
