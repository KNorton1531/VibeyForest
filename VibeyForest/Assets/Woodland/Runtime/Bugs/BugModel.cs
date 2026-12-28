using System.Collections.Generic;
using UnityEngine;

// Builds a simple low-poly bug from code: a body, and two wings that flap or two rows of legs.
// The bug faces +Z. Its wingspan is 1, or its body length is 1 for beetles and crawling bugs.
public sealed class BugModel
{
    // The scenery shader makes surfaces with this alpha glow. It matches Woodland.Surface.Flame.
    const byte GlowSurface = 10;
    const byte PlainSurface = 255;

    readonly List<Vector3> points = new();
    readonly List<Color32> colours = new();
    readonly List<Mesh> meshes = new();
    readonly Transform parent;
    readonly Material material;
    // On crawling bugs these are the left and right legs.
    Transform leftWing;
    Transform rightWing;

    // How far the middle of a crawling bug sits above the ground, at full size 1.
    public float StandHeight { get; private set; }

    public BugModel(BugType type, Transform parent, Material material)
    {
        this.parent = parent;
        this.material = material;
        Color32 body = Colour(type.bodyColour, false);
        Color32 wing = Colour(type.wingColour, false);
        Color32 edge = Colour(type.edgeColour, type.glows);

        // Wing corners as (sideways, forwards), starting where the wing joins the body.
        switch (type.shape)
        {
            case BugShape.Butterfly:
                AddBody(.2f, -.24f, .035f, body, body);
                AddWings(wing, edge,
                    new Vector2[] { new(.02f, .08f), new(.36f, .34f), new(.5f, .3f), new(.44f, .02f), new(.03f, 0) },
                    new Vector2[] { new(.02f, .02f), new(.4f, 0), new(.36f, -.24f), new(.18f, -.32f), new(.02f, -.1f) });
                break;
            case BugShape.Moth:
                AddBody(.2f, -.24f, .06f, body, body);
                AddWings(wing, edge,
                    new Vector2[] { new(.03f, .12f), new(.48f, .1f), new(.5f, -.04f), new(.3f, -.14f), new(.03f, -.03f) },
                    new Vector2[] { new(.03f, 0), new(.32f, -.1f), new(.3f, -.26f), new(.12f, -.28f), new(.03f, -.12f) });
                break;
            case BugShape.Dragonfly:
                AddBody(.24f, 0, .06f, body, body);
                AddBody(.04f, -.5f, .025f, body, edge);
                AddWings(wing, edge,
                    new Vector2[] { new(.03f, .15f), new(.46f, .22f), new(.5f, .18f), new(.44f, .12f), new(.03f, .09f) },
                    new Vector2[] { new(.03f, .07f), new(.44f, .05f), new(.47f, 0), new(.4f, -.05f), new(.03f, 0) });
                break;
            case BugShape.Beetle:
                AddBody(.5f, -.5f, .22f, body, edge);
                AddWings(wing, wing,
                    new Vector2[] { new(.1f, .2f), new(.75f, .16f), new(.82f, 0), new(.6f, -.14f), new(.1f, .02f) });
                break;
            case BugShape.Woodlouse:
                // Overlapping plates.
                StandHeight = .2f;
                AddBody(.5f, .02f, .15f, edge, body);
                AddBody(.36f, -.2f, .21f, body, wing);
                AddBody(.12f, -.38f, .2f, wing, body);
                AddBody(-.1f, -.5f, .15f, body, edge);
                AddLegs(6, .3f, -.36f, .32f, edge);
                break;
            case BugShape.GroundBeetle:
                StandHeight = .2f;
                AddBody(.18f, -.5f, .2f, wing, edge);
                AddBody(.36f, .02f, .14f, body, body);
                AddBody(.5f, .26f, .09f, body, body);
                AddLegs(3, .26f, -.16f, .42f, body);
                break;
            case BugShape.LongBeetle:
                StandHeight = .12f;
                AddBody(.5f, .28f, .11f, body, body);
                AddBody(.36f, .08f, .12f, wing, wing);
                AddBody(.16f, -.5f, .12f, body, edge);
                AddLegs(3, .3f, .02f, .28f, wing);
                break;
            case BugShape.Centipede:
                StandHeight = .1f;
                for (int i = 0; i < 7; i++)
                {
                    float front = .5f - i * .135f;
                    Color32 colour = body;
                    if (i % 2 == 1)
                    {
                        colour = wing;
                    }
                    AddBody(front, front - .19f, .095f, colour, colour);
                }
                AddLegs(8, .4f, -.42f, .22f, edge);
                break;
            default:
                AddBody(.18f, -.3f, .06f, body, body);
                AddWings(wing, edge,
                    new Vector2[] { new(.03f, .08f), new(.44f, .06f), new(.5f, -.04f), new(.36f, -.12f), new(.03f, 0) });
                break;
        }
    }

    // 0 is flat. Bigger angles lift both wing tips.
    public void Flap(float angle)
    {
        rightWing.localRotation = Quaternion.Euler(0, 0, angle);
        leftWing.localRotation = Quaternion.Euler(0, 0, -angle);
    }

    // Swings the two rows of legs back and forth, one forwards while the other goes back.
    public void Walk(float angle)
    {
        rightWing.localRotation = Quaternion.Euler(0, angle, 0);
        leftWing.localRotation = Quaternion.Euler(0, angle, 0);
    }

    // Meshes made from code stay in memory until they are destroyed.
    public void Clear()
    {
        foreach (Mesh mesh in meshes)
        {
            Object.Destroy(mesh);
        }
        meshes.Clear();
    }

    static Color32 Colour(int hex, bool glows)
    {
        byte red = (byte)((hex >> 16) & 255);
        byte green = (byte)((hex >> 8) & 255);
        byte blue = (byte)(hex & 255);
        Color colour = new Color32(red, green, blue, 255);
        // The scenery shader expects linear colours.
        Color32 result = colour.linear;
        if (glows)
        {
            result.a = GlowSurface;
        }
        else
        {
            result.a = PlainSurface;
        }
        return result;
    }

    // A long gem shape. The tail half can have its own colour.
    void AddBody(float front, float back, float radius, Color32 headColour, Color32 tailColour)
    {
        const int sides = 6;
        Vector3 nose = new(0, 0, front);
        Vector3 tail = new(0, 0, back);
        float middle = Mathf.Lerp(front, back, .45f);
        for (int i = 0; i < sides; i++)
        {
            Vector3 a = RingPoint(i, sides, radius, middle);
            Vector3 b = RingPoint(i + 1, sides, radius, middle);
            Triangle(nose, b, a, headColour);
            Triangle(tail, a, b, tailColour);
        }
        MakePart("Body");
    }

    static Vector3 RingPoint(int index, int sides, float radius, float z)
    {
        float angle = index * Mathf.PI * 2 / sides;
        return new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, z);
    }

    void AddWings(Color32 wing, Color32 edge, params Vector2[][] shapes)
    {
        foreach (Vector2[] shape in shapes)
        {
            AddWing(shape, 1, wing, edge);
        }
        rightWing = MakePart("Right wing");
        foreach (Vector2[] shape in shapes)
        {
            AddWing(shape, -1, wing, edge);
        }
        leftWing = MakePart("Left wing");
    }

    // Side is 1 for the right wing and -1 for the left wing.
    void AddWing(Vector2[] shape, int side, Color32 wing, Color32 edge)
    {
        const float edgeStart = .7f;
        Vector3 joint = WingPoint(shape[0], side);
        for (int i = 1; i < shape.Length - 1; i++)
        {
            Vector3 outerA = WingPoint(shape[i], side);
            Vector3 outerB = WingPoint(shape[i + 1], side);
            Vector3 innerA = Vector3.Lerp(joint, outerA, edgeStart);
            Vector3 innerB = Vector3.Lerp(joint, outerB, edgeStart);
            WingTriangle(joint, innerA, innerB, side, wing);
            WingTriangle(innerA, outerA, outerB, side, edge);
            WingTriangle(innerA, outerB, innerB, side, edge);
        }
    }

    // Thin triangles that reach from the body down to the ground on each side.
    void AddLegs(int pairs, float front, float back, float reach, Color32 colour)
    {
        AddLegRow(pairs, front, back, reach, 1, colour);
        rightWing = MakePart("Right legs");
        AddLegRow(pairs, front, back, reach, -1, colour);
        leftWing = MakePart("Left legs");
    }

    void AddLegRow(int pairs, float front, float back, float reach, int side, Color32 colour)
    {
        const float halfWidth = .025f;
        for (int i = 0; i < pairs; i++)
        {
            float z = Mathf.Lerp(front, back, i / (pairs - 1f));
            Vector3 top = new(0, 0, z + halfWidth);
            Vector3 bottom = new(0, 0, z - halfWidth);
            // Front legs lean forwards and back legs lean backwards.
            Vector3 foot = new(reach * side, -StandHeight, z * 1.15f);
            WingTriangle(top, foot, bottom, side, colour);
        }
    }

    static Vector3 WingPoint(Vector2 point, int side)
    {
        return new Vector3(point.x * side, 0, point.y);
    }

    void WingTriangle(Vector3 a, Vector3 b, Vector3 c, int side, Color32 colour)
    {
        // The left wing is a mirror image, so swap two corners to keep it facing up.
        if (side > 0)
        {
            Triangle(a, b, c, colour);
        }
        else
        {
            Triangle(a, c, b, colour);
        }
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

    // Turns the triangles added so far into an object, then starts a new list.
    Transform MakePart(string name)
    {
        int[] order = new int[points.Count];
        for (int i = 0; i < order.Length; i++)
        {
            order[i] = i;
        }
        Mesh mesh = new();
        mesh.name = name;
        mesh.SetVertices(points);
        mesh.SetColors(colours);
        mesh.SetTriangles(order, 0);
        mesh.RecalculateNormals();
        meshes.Add(mesh);
        points.Clear();
        colours.Clear();

        GameObject part = new(name);
        part.transform.SetParent(parent, false);
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = part.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        // Keeps the surface markings fixed to the bug while it moves.
        MaterialPropertyBlock properties = new();
        properties.SetFloat("_PropLocalDetail", 1);
        renderer.SetPropertyBlock(properties);
        return part.transform;
    }
}
