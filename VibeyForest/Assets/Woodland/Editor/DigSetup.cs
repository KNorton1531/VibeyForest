using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Finds places in the forest that can be dug up, and makes the glowing cracks.
static partial class Woodland
{
    const string DigName = "Dig spots";
    // Stops early when the next place would be too close to another.
    const int DigPlacesWanted = 24;
    const int FewestDigPlaces = 16;
    const float DigSpace = 6;
    const int CrackShapes = 5;
    // Metres from the nearest part of the trail.
    const float NearestDig = 5;
    const float FurthestDig = 14;
    // Metres from the middle of camp.
    const float DigCampSpace = 14;
    // How far a crack can reach from its middle, in metres.
    const float CrackReach = 1.2f;
    // The opening sits just above the ground, higher than any bump under it.
    const float CrackHeight = .035f;
    const float CrackBump = .028f;
    const float CrackDepth = .48f;
    // The strip of cut earth along the edge.
    const float CrackLip = .03f;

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
        digs.material = material;
        List<Mesh> openings = new();
        List<Mesh> walls = new();
        for (int i = 0; i < CrackShapes; i++)
        {
            MakeCrack(i + 1, openings, walls);
        }
        Mesh sparks = SparksMesh();
        Material mark = HoleMaterial("Hole mark", "Vibey/Hole Mark");
        Material open = HoleMaterial("Hole open", "Vibey/Hole Open");
        Material wall = HoleMaterial("Hole walls", "Vibey/Hole Walls");
        Material spark = HoleMaterial("Hole sparks", "Vibey/Hole Sparks");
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
            GameObject crack = new("Crack");
            crack.transform.SetParent(thing.transform, false);
            spot.crack = crack.transform;
            int shape = spots.Count % CrackShapes;
            // Drawn twice, once to mark the opening and once to clear it.
            AddCrackPart(crack, "Opening", openings[shape], mark, open);
            spot.walls = AddCrackPart(crack, "Walls", walls[shape], wall);
            spot.sparks = AddCrackPart(crack, "Sparks", sparks, spark);
            // DigSpots switches on the ones it picks each day.
            thing.SetActive(false);
            spots.Add(spot);
        }
        digs.spots = spots.ToArray();
        Debug.Log("Placed " + spots.Count + " dig spots.");
    }

    static MeshRenderer AddCrackPart(GameObject crack, string name, Mesh mesh, params Material[] materials)
    {
        GameObject part = new(name);
        part.transform.SetParent(crack.transform, false);
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = part.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = materials;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return renderer;
    }

    static Material HoleMaterial(string name, string shader)
    {
        string path = Gen + name + ".mat";
        Material made = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!made)
        {
            made = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(made, path);
        }
        return made;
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
        if (good.Count == 0)
        {
            throw new InvalidOperationException("Found nowhere to dig.");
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
            if (bestSpace < DigSpace)
            {
                break;
            }
            kept.Add(best);
        }
        if (kept.Count < FewestDigPlaces)
        {
            throw new InvalidOperationException("Only found " + kept.Count + " places to dig.");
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
        // The bare brown patches that Canopy.shader draws in spring would look like dirt around the crack.
        if (Mathf.Sin(.72f * spot.x) + Mathf.Cos(1.2f * spot.z) > .4f)
        {
            return false;
        }
        if (GroundUp(spot.x, spot.z).y < .9f || trunks.Count(t => FlatDistance(t, spot) < 6) < 2)
        {
            return false;
        }
        // Clear of trunks, rocks and loose stones.
        foreach (Collider thing in Physics.OverlapSphere(spot + Vector3.up * .4f, 1.4f))
        {
            if (thing.name != "Moss and trail")
            {
                return false;
            }
        }
        foreach (Vector3 corner in scenery)
        {
            if (FlatDistance(spot, corner) < CrackReach)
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
            if (FlatDistance(spot, landing.position) < 2.5f)
            {
                return false;
            }
        }
        return true;
    }

    // The opening is one flat sheet, so the ground has to be flat enough that it can't bulge up through it.
    static bool IsFlat(Vector3 spot)
    {
        MeshCollider ground = root.Find("Moss and trail").GetComponent<MeshCollider>();
        Plane sheet = new(GroundUp(spot.x, spot.z), spot);
        for (int i = 0; i < 12; i++)
        {
            for (int ring = 0; ring <= 4; ring++)
            {
                Vector3 edge = spot + Rad(i * Mathf.PI / 6) * CrackReach * ring * .25f;
                Ray down = new(edge + Vector3.up * 5, Vector3.down);
                if (!ground.Raycast(down, out RaycastHit hit, 10) || Mathf.Abs(sheet.GetDistanceToPoint(hit.point)) > CrackBump)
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

    // The flat opening of the crack being made. The walls go straight into the shared lists.
    static readonly List<Vector3> opening = new();

    // A jagged middle with 8 to 10 bent arms. Makes the flat opening and the walls that hang below it.
    static void MakeCrack(int number, List<Mesh> openings, List<Mesh> walls)
    {
        opening.Clear();
        int arms = 8 + number % 3;
        // The edge of the middle has a corner between every two arms.
        List<Vector3> corners = new();
        List<Vector3> floor = new();
        List<float> angles = new();
        for (int i = 0; i < arms; i++)
        {
            float angle = (i + R(-.16f, .16f)) * Mathf.PI * 2 / arms;
            angles.Add(angle);
            corners.Add(Rad(angle) * R(.28f, .38f) + Vector3.up * CrackHeight);
            floor.Add(Rad(angle) * R(.19f, .25f) + Vector3.down * CrackDepth * R(.88f, 1));
        }
        Vector3 top = Vector3.up * CrackHeight;
        Vector3 bottom = Vector3.down * CrackDepth;
        int first = random.Next(arms);
        for (int i = 0; i < arms; i++)
        {
            int next = (i + 1) % arms;
            Vector3 left = corners[i];
            Vector3 right = corners[next];
            Vector3 deep = (left + right) * .5f;
            deep.y = -CrackDepth * R(.7f, .85f);
            opening.AddRange(new[] { top, left, right });
            // The middle, down to its floor.
            WallFace(bottom, floor[i], floor[next]);
            WallFace(floor[i], floor[next], deep);
            WallFace(Lower(left), floor[i], deep);
            WallFace(Lower(right), floor[next], deep);

            float end = angles[next];
            if (end < angles[i])
            {
                end += Mathf.PI * 2;
            }
            // Long arms with short ones between them. Every third one splits in two.
            float length = R(.46f, .62f);
            int bends = 1;
            if ((i + first) % 2 == 0)
            {
                length = R(.76f, .88f);
                bends = 2;
            }
            CrackArm(left, right, deep, (angles[i] + end) * .5f, length, bends, (i + first) % 3 == 0);
        }
        Mesh inside = BakeMesh("Crack walls " + number);
        for (int i = 0; i < opening.Count; i += 3)
        {
            Tri(opening[i], opening[i + 1], opening[i + 2], Color.white);
        }
        openings.Add(BakeMesh("Crack opening " + number));
        walls.Add(inside);
    }

    // One piece of an arm, and then the rest of it. Both walls slope down to a line along the middle.
    static void CrackArm(Vector3 left, Vector3 right, Vector3 deep, float heading, float length, int bends, bool splits)
    {
        Vector3 start = (left + right) * .5f;
        if (bends == 0)
        {
            // The sharp end.
            Vector3 tip = start + Rad(heading) * length;
            opening.AddRange(new[] { left, tip, right });
            Lip(left, tip);
            Lip(right, tip);
            WallFace(Lower(left), Lower(tip), deep);
            WallFace(Lower(right), Lower(tip), deep);
            return;
        }
        float piece = length * R(.3f, .42f);
        Vector3 middle = start + Rad(heading) * piece;
        Vector3 side = Rad(heading + Mathf.PI * .5f) * Vector3.Distance(left, right) * R(.34f, .42f);
        Vector3 nextLeft = middle - side;
        Vector3 nextRight = middle + side;
        Vector3 nextDeep = middle;
        nextDeep.y = deep.y * R(.6f, .75f);
        opening.AddRange(new[] { left, nextLeft, nextRight, left, nextRight, right });
        Lip(left, nextLeft);
        Lip(right, nextRight);
        WallPiece(Lower(left), Lower(nextLeft), deep, nextDeep);
        WallPiece(Lower(right), Lower(nextRight), deep, nextDeep);
        float turn = R(.5f, .85f);
        if (random.Next(2) == 0)
        {
            turn = -turn;
        }
        float rest = length - piece;
        if (splits && bends == 1)
        {
            // A corner in the middle, with half of the arm on each side of it.
            Vector3 fork = middle + Rad(heading) * .03f;
            Vector3 leftDeep = (nextLeft + fork) * .5f;
            Vector3 rightDeep = (nextRight + fork) * .5f;
            leftDeep.y = nextDeep.y * .8f;
            rightDeep.y = nextDeep.y * .8f;
            opening.AddRange(new[] { nextLeft, fork, nextRight });
            WallFace(Lower(nextLeft), leftDeep, nextDeep);
            WallFace(Lower(nextRight), rightDeep, nextDeep);
            WallFace(Lower(fork), leftDeep, nextDeep);
            WallFace(Lower(fork), rightDeep, nextDeep);
            CrackArm(nextLeft, fork, leftDeep, heading - R(.35f, .55f), rest * R(.8f, 1), 0, false);
            CrackArm(fork, nextRight, rightDeep, heading + R(.35f, .55f), rest * R(.55f, .8f), 0, false);
        }
        else
        {
            CrackArm(nextLeft, nextRight, nextDeep, heading + turn, rest, bends - 1, splits);
        }
    }

    static Vector3 Lower(Vector3 edge)
    {
        return edge + Vector3.down * CrackLip;
    }

    // A thin strip of cut earth that the light doesn't reach. It shows how thick the ground is.
    static void Lip(Vector3 a, Vector3 b)
    {
        // Split where the wall below is split, so no gaps show between them.
        Vector3 middle = (a + b) * .5f;
        Quad(a, middle, Lower(middle), Lower(a), WallColour(1.7f, 0));
        Quad(middle, b, Lower(b), Lower(middle), WallColour(1.7f, 0));
    }

    static void WallPiece(Vector3 topStart, Vector3 topEnd, Vector3 deepStart, Vector3 deepEnd)
    {
        WallFace(topStart, topEnd, deepEnd);
        WallFace(topStart, deepEnd, deepStart);
    }

    // One side, broken into four flat chunks.
    static void WallFace(Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 facing = Vector3.Cross(b - a, c - a).normalized;
        if (facing.y < 0)
        {
            facing = -facing;
        }
        // Sides turned different ways get a different shade, so the corners between them show.
        float shade = .86f + .3f * Vector3.Dot(facing, new Vector3(.8f, 0, .6f));
        Vector3 ab = (a + b) * .5f;
        Vector3 bc = (b + c) * .5f;
        Vector3 ca = (c + a) * .5f;
        WallChunk(a, ab, ca, shade);
        WallChunk(ab, b, bc, shade);
        WallChunk(ca, bc, c, shade);
        WallChunk(ab, bc, ca, shade);
    }

    static void WallChunk(Vector3 a, Vector3 b, Vector3 c, float shade)
    {
        Tri(a, b, c, WallColour(shade * R(.9f, 1.1f), LightAt((a + b + c) / 3)));
    }

    // The light comes from deep in the middle. It fades on the way up and out along the arms.
    static float LightAt(Vector3 place)
    {
        float near = Mathf.Clamp01(1 - new Vector2(place.x, place.z).magnitude / .8f);
        float deep = Mathf.Clamp01(-place.y / CrackDepth);
        return Mathf.Clamp01(near * (.42f + .9f * deep));
    }

    // Halved, because a saved colour can't be brighter than 1. The shader doubles it again.
    static Color WallColour(float shade, float light)
    {
        return new Color(shade * .5f, 0, 0, light);
    }

    // Every corner of a spark starts at the same point. The shader spreads them out into a square.
    // The heights are spread over the whole climb, so Unity knows how much room the sparks need.
    static Mesh SparksMesh()
    {
        const int count = 12;
        for (int i = 0; i < count; i++)
        {
            Vector3 place = Rad(R(0, Mathf.PI * 2)) * R(.02f, .2f) + Vector3.up * i * 1.3f / (count - 1);
            float seed = R();
            Color lowLeft = new(0, 0, seed);
            Color lowRight = new(1, 0, seed);
            Color highLeft = new(0, 1, seed);
            Color highRight = new(1, 1, seed);
            points.AddRange(new[] { place, place, place, place, place, place });
            colors.AddRange(new Color32[] { lowLeft, highLeft, highRight, lowLeft, highRight, lowRight });
        }
        return BakeMesh("Crack sparks");
    }
}
