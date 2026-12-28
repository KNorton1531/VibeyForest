using System.Collections.Generic;
using UnityEngine;

// Builds the bone that pops out of the ground, from the same strokes as its picture. Its longest side is 1.
public sealed class BoneModel
{
    const int Sides = 5;
    // How far apart the two sides of the animal are, in the picture's own size.
    const float FarSide = 9;

    readonly List<Vector3> points = new();
    readonly List<Color32> colours = new();

    // Whoever asks for the mesh has to destroy it afterwards.
    public Mesh Make(BoneType bone)
    {
        Rect area = BonePicture.Area(bone);
        float scale = 1 / Mathf.Max(area.width, area.height);
        foreach (BonePart part in bone.parts)
        {
            float depth = 0;
            Color32 colour = Colour(0xEFE4C8);
            if (part.far)
            {
                depth = FarSide;
                colour = Colour(0xC9B68F);
            }
            if (part.hole)
            {
                AddHole(part, area.center, scale);
                continue;
            }
            for (int i = 0; i < part.line.Length - 1; i++)
            {
                float start = i / (part.line.Length - 1f);
                float end = (i + 1) / (part.line.Length - 1f);
                AddPiece(Place(part.line[i], depth, area.center, scale),
                    Place(part.line[i + 1], depth, area.center, scale),
                    Mathf.Lerp(part.startWidth, part.endWidth, start) * .5f * scale,
                    Mathf.Lerp(part.startWidth, part.endWidth, end) * .5f * scale, colour);
            }
        }

        int[] order = new int[points.Count];
        for (int i = 0; i < order.Length; i++)
        {
            order[i] = i;
        }
        Mesh mesh = new();
        mesh.name = bone.name;
        mesh.SetVertices(points);
        mesh.SetColors(colours);
        mesh.SetTriangles(order, 0);
        mesh.RecalculateNormals();
        points.Clear();
        colours.Clear();
        return mesh;
    }

    static Vector3 Place(Vector2 place, float depth, Vector2 middle, float scale)
    {
        return new Vector3(place.x - middle.x, place.y - middle.y, depth) * scale;
    }

    // A dark peg through the bone, so it shows from both sides.
    void AddHole(BonePart part, Vector2 middle, float scale)
    {
        const float depth = 9;
        Vector3 front = Place(part.line[0], -depth, middle, scale);
        Vector3 back = Place(part.line[0], depth, middle, scale);
        AddPiece(front, back, part.startWidth * .5f * scale, part.startWidth * .5f * scale, Colour(0x33261F));
    }

    // One straight piece with a pointed cap at each end.
    void AddPiece(Vector3 start, Vector3 end, float startRadius, float endRadius, Color32 colour)
    {
        Vector3 along = (end - start).normalized;
        Vector3 across = Vector3.Cross(along, Vector3.forward).normalized;
        if (across == Vector3.zero)
        {
            across = Vector3.right;
        }
        Vector3 up = Vector3.Cross(across, along);
        Vector3 startTip = start - along * startRadius * .6f;
        Vector3 endTip = end + along * endRadius * .6f;
        for (int i = 0; i < Sides; i++)
        {
            Vector3 a = Around(i, across, up);
            Vector3 b = Around(i + 1, across, up);
            Triangle(start + a * startRadius, end + a * endRadius, end + b * endRadius, colour);
            Triangle(start + a * startRadius, end + b * endRadius, start + b * startRadius, colour);
            Triangle(startTip, start + a * startRadius, start + b * startRadius, colour);
            Triangle(endTip, end + b * endRadius, end + a * endRadius, colour);
        }
    }

    static Vector3 Around(int index, Vector3 across, Vector3 up)
    {
        float angle = index * Mathf.PI * 2 / Sides;
        return across * Mathf.Cos(angle) + up * Mathf.Sin(angle);
    }

    void Triangle(Vector3 a, Vector3 b, Vector3 c, Color32 colour)
    {
        points.Add(a);
        points.Add(b);
        points.Add(c);
        colours.Add(colour);
        colours.Add(colour);
        colours.Add(colour);
    }

    static Color32 Colour(int hex)
    {
        byte red = (byte)((hex >> 16) & 255);
        byte green = (byte)((hex >> 8) & 255);
        byte blue = (byte)(hex & 255);
        // The scenery shader expects linear colours. An alpha of 255 is a plain surface.
        Color colour = new Color32(red, green, blue, 255);
        return colour.linear;
    }
}
