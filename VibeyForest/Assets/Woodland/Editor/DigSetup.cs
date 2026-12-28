using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Finds places in the forest that can be dug up, and makes the glowing cracks and the hole.
static partial class Woodland
{
    const string DigName = "Dig spots";
    const int DigPlacesWanted = 24;
    const int CrackShapes = 5;
    // Metres from the nearest part of the trail.
    const float NearestDig = 5;
    const float FurthestDig = 14;
    // Metres from the middle of camp.
    const float DigCampSpace = 14;
    // How far a crack can reach from its middle, in metres.
    const float CrackReach = .65f;
    // Just above the ground, so they never flicker through each other.
    const float CrackHeight = .014f;

    // Upgrade the saved scene without rebuilding anything else. Replaces any dig spots that are already there.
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
        ForestTime clock = root.GetComponent<ForestTime>();
        if (!clock.walker.GetComponent<HeldTools>())
        {
            throw new InvalidOperationException("Run Forest/Install Held Tools first.");
        }
        material = root.Find("Lake").GetComponent<MeshRenderer>().sharedMaterial;
        Transform old = root.Find(DigName);
        if (old)
        {
            UnityEngine.Object.DestroyImmediate(old.gameObject);
        }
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
        List<Mesh> cracks = new();
        for (int i = 0; i < CrackShapes; i++)
        {
            cracks.Add(CrackMesh(i + 1));
        }
        Mesh hole = HoleMesh();
        Boulder(Vector3.zero, Vector3.one * .03f, C(0x6B4A30), 5);
        digs.clod = BakeMesh("Dirt clod");

        List<DigSpot> spots = new();
        foreach (Vector3 place in places)
        {
            GameObject thing = Child("Dig spot " + (spots.Count + 1), place);
            thing.transform.SetParent(group.transform);
            // Flat against the slope, and turned a different way each time.
            thing.transform.rotation = Quaternion.FromToRotation(Vector3.up, GroundUp(place.x, place.z))
                * Quaternion.Euler(0, R(0, 360), 0);
            DigSpot spot = thing.AddComponent<DigSpot>();
            spot.crack = AddFlatShape(thing, cracks[spots.Count % CrackShapes]);
            GameObject middle = new("Hole");
            middle.transform.SetParent(thing.transform, false);
            AddFlatShape(middle, hole);
            spot.hole = middle.transform;
            // DigSpots switches on the ones it picks each day.
            thing.SetActive(false);
            spots.Add(spot);
        }
        digs.spots = spots.ToArray();
        Debug.Log("Placed " + spots.Count + " dig spots.");
    }

    static MeshRenderer AddFlatShape(GameObject thing, Mesh mesh)
    {
        thing.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = thing.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return renderer;
    }

    // ---------- Places ----------

    // Collects every good place in the forest, then keeps the ones that are furthest from each other.
    static List<Vector3> DigPlaces()
    {
        List<Vector3> scenery = SceneryCorners();
        List<Vector3> trunks = new();
        foreach (CapsuleCollider trunk in root.GetComponentsInChildren<CapsuleCollider>())
        {
            if (trunk.name == "Birch" || trunk.name == "Pine")
            {
                trunks.Add(trunk.transform.position);
            }
        }
        List<Vector3> good = new();
        foreach (Vector2Int square in WalkableSquares())
        {
            Vector3 spot = SquareMiddle(square);
            if (IsGoodDigPlace(spot, trunks, scenery))
            {
                good.Add(spot);
            }
        }
        if (good.Count < DigPlacesWanted)
        {
            throw new InvalidOperationException("Only found " + good.Count + " places to dig.");
        }

        List<Vector3> kept = new() { good[random.Next(good.Count)] };
        while (kept.Count < DigPlacesWanted)
        {
            Vector3 best = good[0];
            float bestSpace = 0;
            foreach (Vector3 spot in good)
            {
                float space = kept.Min(k => FlatDistance(k, spot));
                if (space > bestSpace)
                {
                    best = spot;
                    bestSpace = space;
                }
            }
            kept.Add(best);
        }
        Debug.Log("Kept " + kept.Count + " of " + good.Count + " good places to dig.");
        // In order around the island, so DigSpots can spread them out.
        return kept.OrderBy(p => NearestOnRoute(p)).ToList();
    }

    static bool IsGoodDigPlace(Vector3 spot, List<Vector3> trunks, List<Vector3> scenery)
    {
        float trail = Trail(spot.x, spot.z);
        float camp = new Vector2(spot.x, spot.z).magnitude;
        // The beach and the bank above it have no trees.
        bool nearWater = Shore(spot.x) - spot.z < 8 || spot.y < 1;
        if (trail < NearestDig || trail > FurthestDig || camp < DigCampSpace || nearWater)
        {
            return false;
        }
        if (GroundUp(spot.x, spot.z).y < .9f || trunks.Count(t => FlatDistance(t, spot) < 6) < 2)
        {
            return false;
        }
        // Clear of trunks, rocks and loose stones.
        foreach (Collider thing in Physics.OverlapSphere(spot + Vector3.up * .4f, 1.1f))
        {
            if (thing.name != "Moss and trail")
            {
                return false;
            }
        }
        foreach (Vector3 corner in scenery)
        {
            if (FlatDistance(spot, corner) < CrackReach + .15f)
            {
                return false;
            }
        }
        return IsClearOfCampSetup(spot) && IsClearOfLandings(spot) && IsFlat(spot);
    }

    static bool IsClearOfLandings(Vector3 spot)
    {
        SupplyDrop drop = root.GetComponentInChildren<SupplyDrop>(true);
        foreach (Transform landing in drop.spots)
        {
            if (FlatDistance(spot, landing.position) < 2)
            {
                return false;
            }
        }
        return true;
    }

    // A crack is one flat sheet, so the ground has to be flat enough that it can't bulge up through it.
    static bool IsFlat(Vector3 spot)
    {
        MeshCollider ground = root.Find("Moss and trail").GetComponent<MeshCollider>();
        Plane sheet = new(GroundUp(spot.x, spot.z), spot);
        for (int i = 0; i < 12; i++)
        {
            for (int ring = 0; ring <= 2; ring++)
            {
                Vector3 edge = spot + Rad(i * Mathf.PI / 6) * CrackReach * ring * .5f;
                Ray down = new(edge + Vector3.up * 5, Vector3.down);
                if (!ground.Raycast(down, out RaycastHit hit, 10) || Mathf.Abs(sheet.GetDistanceToPoint(hit.point)) > .01f)
                {
                    return false;
                }
            }
        }
        return true;
    }

    // ---------- Walking there ----------

    const float WalkSquare = .5f;

    static Vector3 SquareMiddle(Vector2Int square)
    {
        return P(square.x * WalkSquare, square.y * WalkSquare);
    }

    // Spreads out from camp one square at a time, and only onto squares where the player fits.
    // So there is always a way on foot to everything it returns.
    static List<Vector2Int> WalkableSquares()
    {
        CharacterController body = root.GetComponent<ForestTime>().walker.GetComponent<CharacterController>();
        Vector3 camp = root.Find(SetupName).GetComponent<CampSetup>().campStart.position;
        Vector2Int start = new(Mathf.RoundToInt(camp.x / WalkSquare), Mathf.RoundToInt(camp.z / WalkSquare));
        Vector2Int[] ways = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        List<Vector2Int> found = new() { start };
        HashSet<Vector2Int> seen = new() { start };
        // The list grows while this goes through it.
        for (int i = 0; i < found.Count; i++)
        {
            foreach (Vector2Int way in ways)
            {
                Vector2Int next = found[i] + way;
                if (seen.Add(next) && PlayerFits(next, body))
                {
                    found.Add(next);
                }
            }
        }
        return found;
    }

    static bool PlayerFits(Vector2Int square, CharacterController body)
    {
        Vector3 place = SquareMiddle(square);
        // The same edges as the ground, in case a wall has a gap.
        bool outside = Mathf.Abs(place.x) > 59 || place.z < -47;
        bool steep = GroundUp(place.x, place.z).y < Mathf.Cos((body.slopeLimit - 5) * Mathf.Deg2Rad);
        if (outside || steep || place.y < .3f)
        {
            return false;
        }
        // A little wider than the player, so squeezing between two squares is never too tight.
        float width = body.radius + .12f;
        Vector3 feet = place + Vector3.up * (width + .05f);
        Vector3 head = place + Vector3.up * (body.height - width);
        foreach (Collider thing in Physics.OverlapCapsule(feet, head, width, Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            if (thing.name != "Moss and trail" && thing != body)
            {
                return false;
            }
        }
        return true;
    }

    // ---------- Shapes ----------

    // One jagged line through the middle, with two or three long forks.
    static Mesh CrackMesh(int number)
    {
        List<Vector3> right = CrackPath(Vector3.zero, 0, CrackReach * R(.8f, .95f));
        List<Vector3> left = CrackPath(Vector3.zero, 180, CrackReach * R(.8f, .95f));
        // The middle belongs to both sides, so the line has no gap.
        CrackLine(right, 0);
        CrackLine(left, 0);
        CrackFork(right, 1, R(35, 55), R(.28f, .38f));
        CrackFork(left, 2, R(30, 50), R(.2f, .3f));
        if (number % 2 == 0)
        {
            CrackFork(left, 1, R(-60, -40), R(.22f, .32f));
        }
        return BakeMesh("Forest crack " + number);
    }

    // Leaves the line at one of its corners.
    static void CrackFork(List<Vector3> line, int corner, float turn, float length)
    {
        Vector3 along = line[corner + 1] - line[corner];
        float heading = Mathf.Atan2(along.z, along.x) * Mathf.Rad2Deg;
        float faded = corner / (line.Count - 1f);
        CrackLine(CrackPath(line[corner], heading + turn, length), faded);
    }

    // Short straight steps that turn one way and then the other. Heading is in degrees.
    static List<Vector3> CrackPath(Vector3 start, float heading, float length)
    {
        const int steps = 6;
        List<Vector3> path = new() { start };
        float side = 1;
        if (R() < .5f)
        {
            side = -1;
        }
        Vector3 place = start;
        for (int i = 0; i < steps; i++)
        {
            float angle = (heading + side * R(12, 38)) * Mathf.Deg2Rad;
            place += new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * length / steps * R(.8f, 1.25f);
            path.Add(place);
            side = -side;
        }
        return path;
    }

    // Faded is 0 in the glowing middle and 1 at a dark tip. Forks start partway.
    static void CrackLine(List<Vector3> path, float faded)
    {
        // The dark split, then the glow inside it.
        CrackLayer(path, faded, .021f, .003f, false);
        CrackLayer(path, faded, .015f, 0, true);
    }

    static void CrackLayer(List<Vector3> path, float faded, float widest, float thinnest, bool glow)
    {
        // Two pieces for each step, so the colour fades smoothly.
        List<Vector3> line = new();
        for (int i = 0; i < path.Count - 1; i++)
        {
            line.Add(path[i]);
            line.Add((path[i] + path[i + 1]) * .5f);
        }
        line.Add(path[path.Count - 1]);

        for (int i = 0; i < line.Count - 1; i++)
        {
            float start = Mathf.Lerp(faded, 1, i / (line.Count - 1f));
            float end = Mathf.Lerp(faded, 1, (i + 1) / (line.Count - 1f));
            Vector3 startSide = CrackSide(line, i) * Mathf.Lerp(widest, thinnest, start);
            Vector3 endSide = CrackSide(line, i + 1) * Mathf.Lerp(widest, thinnest, end);
            Vector3 up = Vector3.up * CrackHeight;
            Color colour = C(0x2A1C14, 1, Surface.Ember);
            if (glow)
            {
                up += Vector3.up * .003f;
                float heat = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.15f, .7f, (start + end) * .5f));
                if (heat <= 0)
                {
                    continue;
                }
                colour = Color.Lerp(colour, C(0xF0A83C, 1, Surface.Ember), heat);
                colour.a = (byte)Surface.Ember / 255f;
            }
            Quad(line[i] - startSide + up, line[i + 1] - endSide + up, line[i + 1] + endSide + up,
                line[i] + startSide + up, colour);
        }
    }

    // Points across the line. Corners use the direction halfway between both pieces, so they have no gaps.
    static Vector3 CrackSide(List<Vector3> line, int index)
    {
        Vector3 before = line[Mathf.Max(0, index - 1)];
        Vector3 after = line[Mathf.Min(line.Count - 1, index + 1)];
        return Vector3.Cross(Vector3.up, (after - before).normalized);
    }

    // A small ragged gap in the ground. It can't cut into the real ground, so the dark middle makes it look deep.
    static Mesh HoleMesh()
    {
        const int sides = 11;
        List<Vector3> edge = new();
        for (int i = 0; i < sides; i++)
        {
            Vector3 place = Rad(i * Mathf.PI * 2 / sides) * R(.13f, .19f);
            // Longer than it is wide, along the crack.
            place.z *= .75f;
            edge.Add(place);
        }
        Vector3 up = Vector3.up * (CrackHeight + .006f);
        for (int i = 0; i < sides; i++)
        {
            Vector3 a = edge[i];
            Vector3 b = edge[(i + 1) % sides];
            Tri(up, up + a, up + b, C(0x4A3222));
            Vector3 deeper = Vector3.up * .003f;
            Tri(up + deeper, up + deeper + a * .72f, up + deeper + b * .72f, C(0x1A110C));
        }
        return BakeMesh("Dig hole");
    }
}
