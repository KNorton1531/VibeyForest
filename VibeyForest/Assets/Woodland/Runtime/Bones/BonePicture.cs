using UnityEngine;

// Draws a bone as a small pixel picture, either filling a card or in its place on the skeleton.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class BonePicture
{
    const int CardSize = 40;
    // Leaves room for the outline.
    const int Margin = 2;
    // Thin bones would vanish on a small card, so nothing is drawn thinner than this, in pixels.
    const float ThinnestRadius = .8f;

    static readonly Color light = new(.98f, .95f, .84f);
    static readonly Color middle = new(.89f, .82f, .67f);
    static readonly Color dark = new(.7f, .6f, .46f);
    static readonly Color outline = new(.2f, .15f, .13f);

    public static Texture2D DrawCard(BoneType bone)
    {
        return MakeTexture(CardPixels(bone), CardSize, CardSize);
    }

    public static Texture2D DrawOnSkeleton(BoneType bone)
    {
        return MakeTexture(SkeletonPixels(bone), BoneBook.PictureWidth, BoneBook.PictureHeight);
    }

    public static Color[] CardPixels(BoneType bone)
    {
        // Find the bone's edges, so it can fill the card.
        Rect area = Area(bone);
        float scale = (CardSize - Margin * 2) / Mathf.Max(area.width, area.height);
        Vector2 offset = Vector2.one * CardSize * .5f - area.center * scale;
        return Draw(bone, CardSize, CardSize, scale, offset);
    }

    public static Color[] SkeletonPixels(BoneType bone)
    {
        return Draw(bone, BoneBook.PictureWidth, BoneBook.PictureHeight, 1, Vector2.zero);
    }

    // The smallest box around every stroke.
    public static Rect Area(BoneType bone)
    {
        Vector2 lowest = Vector2.one * float.MaxValue;
        Vector2 highest = Vector2.one * float.MinValue;
        foreach (BonePart part in bone.parts)
        {
            Vector2 edge = Vector2.one * Mathf.Max(part.startWidth, part.endWidth) * .5f;
            foreach (Vector2 place in part.line)
            {
                lowest = Vector2.Min(lowest, place - edge);
                highest = Vector2.Max(highest, place + edge);
            }
        }
        return Rect.MinMaxRect(lowest.x, lowest.y, highest.x, highest.y);
    }

    static Texture2D MakeTexture(Color[] pixels, int width, int height)
    {
        Texture2D picture = new(width, height, TextureFormat.RGBA32, false);
        picture.filterMode = FilterMode.Point;
        picture.SetPixels(pixels);
        picture.Apply(false, true);
        return picture;
    }

    static Color[] Draw(BoneType bone, int width, int height, float scale, Vector2 offset)
    {
        Color[] pixels = new Color[width * height];
        foreach (BonePart part in bone.parts)
        {
            for (int i = 0; i < part.line.Length - 1; i++)
            {
                // How far along the whole stroke this piece starts and ends.
                float start = i / (part.line.Length - 1f);
                float end = (i + 1) / (part.line.Length - 1f);
                float startRadius = Mathf.Lerp(part.startWidth, part.endWidth, start) * .5f * scale;
                float endRadius = Mathf.Lerp(part.startWidth, part.endWidth, end) * .5f * scale;
                DrawPiece(part, part.line[i] * scale + offset, part.line[i + 1] * scale + offset,
                    Mathf.Max(startRadius, ThinnestRadius), Mathf.Max(endRadius, ThinnestRadius),
                    pixels, width, height);
            }
        }
        return AddOutline(pixels, width, height);
    }

    // One straight piece with round ends.
    static void DrawPiece(BonePart part, Vector2 a, Vector2 b, float startRadius, float endRadius,
        Color[] pixels, int width, int height)
    {
        float edge = Mathf.Max(startRadius, endRadius) + 1;
        int left = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - edge));
        int right = Mathf.Min(width - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + edge));
        int bottom = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - edge));
        int top = Mathf.Min(height - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + edge));
        Vector2 along = b - a;
        for (int y = bottom; y <= top; y++)
        {
            for (int x = left; x <= right; x++)
            {
                Vector2 pixel = new(x + .5f, y + .5f);
                float amount = Mathf.Clamp01(Vector2.Dot(pixel - a, along) / along.sqrMagnitude);
                Vector2 fromMiddle = pixel - (a + along * amount);
                float radius = Mathf.Lerp(startRadius, endRadius, amount);
                if (fromMiddle.magnitude <= radius)
                {
                    pixels[y * width + x] = Shade(part, fromMiddle / radius);
                }
            }
        }
    }

    // Light from the top left. The place goes from -1 to 1 across the bone.
    static Color Shade(BonePart part, Vector2 place)
    {
        if (part.hole)
        {
            return outline;
        }
        float facing = (place.y - place.x) * .7f;
        Color colour = middle;
        if (facing > .3f)
        {
            colour = light;
        }
        else if (facing < -.45f)
        {
            colour = dark;
        }
        if (part.far)
        {
            colour = Color.Lerp(colour, dark, .75f) * .85f;
            colour.a = 1;
        }
        return colour;
    }

    // A dark line around the bone, so pale bones still show on a pale card.
    static Color[] AddOutline(Color[] pixels, int width, int height)
    {
        Color[] result = (Color[])pixels.Clone();
        for (int y = 1; y < height - 1; y++)
        {
            for (int x = 1; x < width - 1; x++)
            {
                int index = y * width + x;
                bool besideBone = pixels[index - 1].a > 0 || pixels[index + 1].a > 0
                    || pixels[index - width].a > 0 || pixels[index + width].a > 0;
                if (pixels[index].a <= 0 && besideBone)
                {
                    result[index] = outline;
                }
            }
        }
        return result;
    }
}
