using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Finds the places that can be dug up, and makes the cracks, holes and dirt they show.
static partial class Woodland
{
    const string DigName = "Dig spots";
    const int TrailDigs = 13;
    const int CampDigs = 3;
    // How far the cracked earth reaches from its middle, in metres.
    const float CrackRadius = .56f;

    // Upgrade the saved scene without rebuilding anything else.
    [MenuItem("Forest/Install Dig Spots")]
    public static void InstallDigSpots()
    {
        bool unsaved = Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty);
        if (EditorApplication.isPlaying || unsaved)
        {
            throw new InvalidOperationException("Save changes and leave Play mode before installing the dig spots.");
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            throw new InvalidOperationException("Open the saved Woodland scene first.");
        }
        root = scene.GetRootGameObjects().Single(g => g.name == Owner).transform;
        if (root.Find(DigName))
        {
            Debug.Log("The dig spots are already installed.");
            return;
        }
        ForestTime clock = root.GetComponent<ForestTime>();
        if (!clock.walker.GetComponent<HeldTools>())
        {
            throw new InvalidOperationException("Run Forest/Install Held Tools first.");
        }
        material = root.Find("Lake").GetComponent<MeshRenderer>().sharedMaterial;
        AddDigSpots();
        SaveCampUpgrade(scene);
    }

    static void AddDigSpots()
    {
        // Always the same places and shapes.
        random = new System.Random(3112);
        points.Clear();
        colors.Clear();
        Trace();
        Physics.SyncTransforms();
        List<Vector3> places = DigPlaces();

        CampSetup camp = root.Find(SetupName).GetComponent<CampSetup>();
        GameObject group = Child(DigName, Vector3.zero);
        DigSpots digs = group.AddComponent<DigSpots>();
        digs.camp = camp;
        digs.tools = camp.walker.GetComponent<HeldTools>();
        digs.catcher = root.Find(BugsName).GetComponent<BugCatcher>();
        digs.looks = new[] { CrackMesh(), HoleMesh("Dig hole small", .2f), HoleMesh("Dig hole big", .33f), DugMesh() };
        Boulder(Vector3.zero, Vector3.one * .035f, C(0x6B4A30), 5);
        digs.clod = BakeMesh("Dirt clod");

        List<DigSpot> spots = new();
        foreach (Vector3 place in places)
        {
            GameObject thing = Child("Dig spot " + (spots.Count + 1), place);
            thing.transform.SetParent(group.transform);
            thing.transform.rotation = Quaternion.FromToRotation(Vector3.up, GroundUp(place.x, place.z))
                * Quaternion.Euler(0, R(0, 360), 0);
            DigSpot spot = thing.AddComponent<DigSpot>();
            spot.shape = thing.AddComponent<MeshFilter>();
            spot.shape.sharedMesh = digs.looks[0];
            MeshRenderer renderer = thing.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            // DigSpots switches on the ones it picks each day.
            thing.SetActive(false);
            spots.Add(spot);
        }
        digs.spots = spots.ToArray();
        Debug.Log("Placed " + spots.Count + " dig spots.");
    }

    // ---------- Places ----------

    static List<Vector3> DigPlaces()
    {
        List<Vector3> stones = SceneryCorners();
        List<Vector3> spots = new();
        for (int i = 0; i < TrailDigs; i++)
        {
            // Spread them evenly around the loop, a step or two off the path.
            int along = i * route.Length / TrailDigs;
            bool found = false;
            for (int attempt = 0; attempt < 600 && !found; attempt++)
            {
                Vector2 path = route[(along + (int)R(-3, 4) + route.Length) % route.Length];
                Vector3 side = Rad(R(0, 6.28f)) * R(2, 4);
                found = TryDigPlace(new Vector2(path.x + side.x, path.y + side.z), path, stones, spots);
            }
            if (!found)
            {
                Debug.LogWarning("No room for one of the dig spots by the trail.");
            }
        }
        Vector3 camp = root.Find(SetupName).GetComponent<CampSetup>().campStart.position;
        for (int i = 0; i < CampDigs; i++)
        {
            bool found = false;
            for (int attempt = 0; attempt < 600 && !found; attempt++)
            {
                Vector3 around = Rad(R(0, 6.28f)) * R(5, 9);
                found = TryDigPlace(new Vector2(around.x, around.z), new Vector2(camp.x, camp.z), stones, spots);
            }
            if (!found)
            {
                Debug.LogWarning("No room for one of the dig spots near camp.");
            }
        }
        // In order around the trail, so DigSpots can spread them out.
        return spots.OrderBy(p => NearestOnRoute(p)).ToList();
    }

    // The player can always stand at walkFrom, so check the way from there.
    static bool TryDigPlace(Vector2 place, Vector2 walkFrom, List<Vector3> stones, List<Vector3> spots)
    {
        Vector3 spot = P(place.x, place.y);
        // Stones use the same rules for the path, water, trees, grass and camp.
        if (!IsGoodSpot(spot, spots, stones) || !IsClearOfCrates(spot) || !IsFlat(spot))
        {
            return false;
        }
        Vector3 from = P(walkFrom.x, walkFrom.y) + Vector3.up;
        Vector3 way = spot + Vector3.up - from;
        bool blocked = Physics.SphereCast(from, .32f, way.normalized, out _, way.magnitude);
        if (blocked || Mathf.Abs(way.y) > 2)
        {
            return false;
        }
        spots.Add(spot);
        return true;
    }

    static bool IsClearOfCrates(Vector3 spot)
    {
        const float space = 2;
        SupplyDrop drop = root.GetComponentInChildren<SupplyDrop>(true);
        foreach (Transform landing in drop.spots)
        {
            if (FlatDistance(spot, landing.position) < space)
            {
                return false;
            }
        }
        // Loose stones can be close enough to roll on top.
        foreach (LooseStone stone in root.GetComponentsInChildren<LooseStone>(true))
        {
            if (FlatDistance(spot, stone.transform.position) < 1.6f)
            {
                return false;
            }
        }
        Vector3 laptop = root.GetComponentInChildren<CampLaptop>(true).transform.position;
        Vector3 crate = root.Find(CrateName).position;
        return FlatDistance(spot, laptop) > space && FlatDistance(spot, crate) > space;
    }

    // The cracks are one flat sheet, so the ground can't bulge up through it.
    static bool IsFlat(Vector3 spot)
    {
        MeshCollider ground = root.Find("Moss and trail").GetComponent<MeshCollider>();
        Plane sheet = new(GroundUp(spot.x, spot.z), spot);
        for (int i = 0; i < 12; i++)
        {
            for (int ring = 1; ring <= 2; ring++)
            {
                Vector3 edge = spot + Rad(i * Mathf.PI / 6) * CrackRadius * ring * .5f;
                Ray down = new(edge + Vector3.up * 5, Vector3.down);
                if (!ground.Raycast(down, out RaycastHit hit, 10) || Mathf.Abs(sheet.GetDistanceToPoint(hit.point)) > .016f)
                {
                    return false;
                }
            }
        }
        return true;
    }

    // ---------- Shapes ----------

    // Dry earth with glowing cracks that wander out from the middle and split.
    static Mesh CrackMesh()
    {
        EarthPatch(CrackRadius, 0x8A6646, 0x6E4E35, .024f);
        const int arms = 5;
        for (int i = 0; i < arms; i++)
        {
            float angle = (i + R(-.25f, .25f)) * Mathf.PI * 2 / arms;
            Vector3 place = Vector3.zero;
            for (int step = 0; step < 4; step++)
            {
                angle += R(-.5f, .5f);
                Vector3 next = place + Rad(angle) * R(.1f, .14f);
                float start = Mathf.Lerp(.034f, .008f, step / 4f);
                float end = Mathf.Lerp(.034f, .008f, (step + 1) / 4f);
                Crack(place, next, start, end);
                if (step == 1 || step == 2)
                {
                    // A thin side crack, turning left and right in turn.
                    float turn = .9f;
                    if ((i + step) % 2 == 0)
                    {
                        turn = -.9f;
                    }
                    Crack(next, next + Rad(angle + turn) * R(.09f, .15f), end * .8f, .005f);
                }
                place = next;
            }
        }
        return BakeMesh("Glowing cracks");
    }

    // A dark split, a dim warm edge inside it and a bright line down the middle.
    static void Crack(Vector3 from, Vector3 to, float start, float end)
    {
        Strip(from, to, start + .036f, end + .026f, .028f, C(0x3A2618));
        Strip(from, to, start + .016f, end + .012f, .031f, C(0xA8561C, 1, Surface.Ember));
        Strip(from, to, start * .85f, end * .8f, .034f, C(0xFFD27A, 1, Surface.Ember));
    }

    // A flat line on the ground. Widths are measured from the middle to the edge.
    static void Strip(Vector3 from, Vector3 to, float start, float end, float height, Color colour)
    {
        Vector3 along = (to - from).normalized;
        Vector3 side = Vector3.Cross(Vector3.up, along);
        Vector3 up = Vector3.up * height;
        // Reach a little past both ends, so bends have no gaps.
        from -= along * start * .5f;
        to += along * end * .5f;
        Quad(from - side * start + up, to - side * end + up, to + side * end + up, from + side * start + up, colour);
    }

    // The hole can't cut into the real ground, so a ring of dirt around a dark middle stands in for it.
    static Mesh HoleMesh(string name, float radius)
    {
        EarthPatch(CrackRadius, 0x7C5A3D, 0x5F432D, .024f);
        // What's left of the glow shows around the hole.
        for (int i = 0; i < 6; i++)
        {
            Vector3 outward = Rad((i + R(-.2f, .2f)) * Mathf.PI / 3);
            Crack(outward * radius, outward * (radius + .16f), .02f, .006f);
        }
        Disc(radius, .038f, C(0x2B1B12));
        Disc(radius * .62f, .04f, C(0x150D09));
        const int lumps = 11;
        for (int i = 0; i < lumps; i++)
        {
            Vector3 place = Rad((i + R(-.2f, .2f)) * Mathf.PI * 2 / lumps) * (radius + .03f);
            Vector3 size = new Vector3(1, .7f, 1) * R(.24f, .34f) * (radius + .1f);
            Boulder(place + Vector3.up * .02f, size, C(0x6B4A30, R(.8f, 1.2f)), 5);
        }
        return BakeMesh(name);
    }

    // Filled in again. No glow, so there's nothing left to find.
    static Mesh DugMesh()
    {
        EarthPatch(CrackRadius * .9f, 0x5A402B, 0x49331F, .024f);
        for (int i = 0; i < 16; i++)
        {
            Vector3 place = Rad(R(0, 6.28f)) * R(.05f, .4f);
            Boulder(place + Vector3.up * .015f, new Vector3(1, .45f, 1) * R(.05f, .1f), C(0x5A402B, R(.8f, 1.15f)), 5);
        }
        return BakeMesh("Dug over earth");
    }

    static void Disc(float radius, float height, Color colour)
    {
        const int sides = 12;
        Vector3 up = Vector3.up * height;
        for (int i = 0; i < sides; i++)
        {
            Tri(up, up + Rad(i * Mathf.PI * 2 / sides) * radius, up + Rad((i + 1) * Mathf.PI * 2 / sides) * radius, colour);
        }
    }

    // Small squares with a ragged edge, like the dirt under loose stones.
    static void EarthPatch(float radius, int inside, int edge, float height)
    {
        const float square = .08f;
        int count = Mathf.CeilToInt(radius / square) + 1;
        for (int i = -count; i < count; i++)
        {
            for (int j = -count; j < count; j++)
            {
                Vector3 middle = new((i + .5f) * square, height, (j + .5f) * square);
                float distance = new Vector2(middle.x, middle.z).magnitude / radius;
                if (distance > R(.85f, 1))
                {
                    continue;
                }
                int earth = inside;
                if (distance > .72f)
                {
                    earth = edge;
                }
                Vector3 x = Vector3.right * square * .5f;
                Vector3 z = Vector3.forward * square * .5f;
                Quad(middle - x - z, middle - x + z, middle + x + z, middle + x - z, C(earth, R(.88f, 1.12f)));
            }
        }
    }
}
