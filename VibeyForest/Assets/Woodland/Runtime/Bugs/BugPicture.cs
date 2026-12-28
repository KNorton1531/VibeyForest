using UnityEngine;

// Draws a small pixel picture of a bug from above, using the same model as the one in the world.
public static class BugPicture
{
    const int Size = 40;
    // Leaves room for the outline.
    const int Margin = 2;

    public static Texture2D Draw(BugType bug)
    {
        // Build the model switched off, so it never shows up in the world.
        GameObject holder = new("Bug picture");
        holder.SetActive(false);
        BugModel model = new(bug, holder.transform, null);
        MeshFilter[] parts = holder.GetComponentsInChildren<MeshFilter>(true);

        // Find the bug's edges, so it can fill the picture.
        Bounds bounds = parts[0].sharedMesh.bounds;
        foreach (MeshFilter part in parts)
        {
            bounds.Encapsulate(part.sharedMesh.bounds);
        }
        float scale = (Size - Margin * 2) / Mathf.Max(bounds.size.x, bounds.size.z);

        Color[] pixels = new Color[Size * Size];
        float[] heights = new float[Size * Size];
        for (int i = 0; i < heights.Length; i++)
        {
            heights[i] = float.MinValue;
        }
        foreach (MeshFilter part in parts)
        {
            // BugModel gives every triangle its own three points, in order.
            Vector3[] points = part.sharedMesh.vertices;
            Color[] colours = part.sharedMesh.colors;
            for (int i = 0; i < points.Length; i += 3)
            {
                Vector3 a = ToPicture(points[i], bounds.center, scale);
                Vector3 b = ToPicture(points[i + 1], bounds.center, scale);
                Vector3 c = ToPicture(points[i + 2], bounds.center, scale);
                DrawTriangle(a, b, c, colours[i], pixels, heights);
            }
        }
        model.Clear();
        Object.Destroy(holder);

        Texture2D picture = new(Size, Size, TextureFormat.RGBA32, false);
        picture.filterMode = FilterMode.Point;
        picture.SetPixels(AddOutline(pixels));
        picture.Apply(false, true);
        return picture;
    }

    // X and Y are the place in the picture. Z is how high up that part of the bug is.
    static Vector3 ToPicture(Vector3 point, Vector3 middle, float scale)
    {
        Vector3 moved = (point - middle) * scale;
        return new Vector3(moved.x + Size * .5f, moved.z + Size * .5f, moved.y);
    }

    static void DrawTriangle(Vector3 a, Vector3 b, Vector3 c, Color colour, Color[] pixels, float[] heights)
    {
        float area = Side(a, b, c.x, c.y);
        if (Mathf.Abs(area) < .001f)
        {
            return;
        }
        // The model's colours are linear, so change them back for the screen.
        colour = colour.gamma;
        colour *= Brightness(a, b, c);
        colour.a = 1;

        int left = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))));
        int right = Mathf.Min(Size - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
        int bottom = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y))));
        int top = Mathf.Min(Size - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
        for (int y = bottom; y <= top; y++)
        {
            for (int x = left; x <= right; x++)
            {
                // How close this pixel is to each corner. All three are positive inside the triangle.
                float nearA = Side(b, c, x + .5f, y + .5f) / area;
                float nearB = Side(c, a, x + .5f, y + .5f) / area;
                float nearC = Side(a, b, x + .5f, y + .5f) / area;
                if (nearA < 0 || nearB < 0 || nearC < 0)
                {
                    continue;
                }
                float height = nearA * a.z + nearB * b.z + nearC * c.z;
                int index = y * Size + x;
                if (height > heights[index])
                {
                    heights[index] = height;
                    pixels[index] = colour;
                }
            }
        }
    }

    // Positive on one side of the line from start to end, and negative on the other.
    static float Side(Vector3 start, Vector3 end, float x, float y)
    {
        return (end.x - start.x) * (y - start.y) - (end.y - start.y) * (x - start.x);
    }

    // Light from the top left, so rounded shells don't look flat.
    static float Brightness(Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 facing = Vector3.Cross(b - a, c - a).normalized;
        if (facing.z < 0)
        {
            facing = -facing;
        }
        Vector3 light = new Vector3(-.45f, .45f, .77f);
        return .7f + .3f * Mathf.Clamp01(Vector3.Dot(facing, light));
    }

    // A dark line around the bug, so pale wings still show on a pale card.
    static Color[] AddOutline(Color[] pixels)
    {
        Color[] result = (Color[])pixels.Clone();
        for (int y = 1; y < Size - 1; y++)
        {
            for (int x = 1; x < Size - 1; x++)
            {
                int index = y * Size + x;
                bool besideBug = pixels[index - 1].a > 0 || pixels[index + 1].a > 0
                    || pixels[index - Size].a > 0 || pixels[index + Size].a > 0;
                if (pixels[index].a <= 0 && besideBug)
                {
                    result[index] = new Color(.16f, .13f, .12f, 1);
                }
            }
        }
        return result;
    }
}
