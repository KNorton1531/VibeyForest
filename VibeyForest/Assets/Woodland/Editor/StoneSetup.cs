using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Adds the loose stones that can hide bugs.
static partial class Woodland
{
    const string StonesName = "Loose stones";
    const string PatchName = "Dirt under stones";
    // How far the dirt shows around each stone, in metres.
    const float DirtRim = .14f;
    const int TrailStones = 15;
    const int CampStones = 3;

    // Upgrade the saved scene without rebuilding anything else.
    [MenuItem("Forest/Install Stones")]
    public static void InstallStones()
    {
        bool unsaved = Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty);
        if (EditorApplication.isPlaying || unsaved)
        {
            throw new InvalidOperationException("Save changes and leave Play mode before installing stones.");
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            throw new InvalidOperationException("Open the saved Woodland scene first.");
        }
        root = scene.GetRootGameObjects().Single(g => g.name == Owner).transform;
        Transform installed = root.Find(StonesName);
        if (installed && installed.Find(PatchName))
        {
            Debug.Log("Stones are already installed.");
            return;
        }
        if (!root.Find(BugsName))
        {
            throw new InvalidOperationException("Run Forest > Install Bugs first.");
        }
        if (installed)
        {
            // The first version had no dirt, and some stones sat in the grass. Place them again.
            UnityEngine.Object.DestroyImmediate(installed.gameObject);
        }
        material = root.Find("Lake").GetComponent<MeshRenderer>().sharedMaterial;
        AddStones(root.GetComponent<ForestTime>());
        SaveCampUpgrade(scene);
    }

    static void AddStones(ForestTime clock)
    {
        // Always the same places.
        random = new System.Random(2812);
        Trace();
        Physics.SyncTransforms();
        List<Vector3> bigStones = SceneryCorners();
        List<Vector3> spots = new();
        for (int i = 0; i < TrailStones; i++)
        {
            // Spread them evenly around the loop, a step or two off the path.
            int along = (i * 2 + 1) * route.Length / (TrailStones * 2);
            TryPlaces(spots, bigStones, () =>
            {
                Vector2 middle = route[(along + (int)R(-2, 3) + route.Length) % route.Length];
                Vector3 side = Rad(R(0, 6.28f)) * R(1.7f, 3.4f);
                return new Vector2(middle.x + side.x, middle.y + side.z);
            });
        }
        for (int i = 0; i < CampStones; i++)
        {
            TryPlaces(spots, bigStones, () =>
            {
                Vector3 around = Rad(R(0, 6.28f)) * R(4.5f, 8);
                return new Vector2(around.x, around.z);
            });
        }

        GameObject group = Child(StonesName, Vector3.zero);
        StoneField field = group.AddComponent<StoneField>();
        field.clock = clock;
        field.grabber = clock.walker.GetComponent<CampGrabber>();
        field.spawner = root.Find(BugsName).GetComponent<BugSpawner>();
        Transform props = root.Find(PropsName);
        Transform rock = props.Find("Medium granite (9 kg)");
        List<LooseStone> stones = new();
        for (int i = 0; i < spots.Count; i++)
        {
            stones.Add(AddStone(group.transform, rock, spots[i], i + 1));
        }
        // The rocks by the campfire look the same, so they can hide bugs too.
        foreach (string name in new[] { "Small granite (3 kg)", "Medium granite (9 kg)", "Heavy granite (28 kg)" })
        {
            GameObject campRock = props.Find(name).gameObject;
            LooseStone stone = campRock.GetComponent<LooseStone>();
            if (!stone)
            {
                stone = campRock.AddComponent<LooseStone>();
            }
            stones.Add(stone);
        }
        field.stones = stones.ToArray();
        AddDirt(group.transform, stones);
        Debug.Log("Placed " + spots.Count + " loose stones.");
    }

    // One mesh with a small patch of damp earth under every stone. It has no collider.
    static void AddDirt(Transform group, List<LooseStone> stones)
    {
        points.Clear();
        colors.Clear();
        MeshCollider ground = root.Find("Moss and trail").GetComponent<MeshCollider>();
        foreach (LooseStone stone in stones)
        {
            Vector3 size = stone.GetComponent<MeshFilter>().sharedMesh.bounds.extents;
            float radius = Mathf.Max(size.x, size.z) * stone.transform.localScale.x + DirtRim;
            DirtPatch(ground, stone.transform.position, radius);
        }
        Transform owner = root;
        root = group;
        try
        {
            Bake(PatchName, false, false);
        }
        finally
        {
            root = owner;
        }
    }

    // Small squares with a ragged edge, like the stepped edges of the trail.
    static void DirtPatch(MeshCollider ground, Vector3 middle, float radius)
    {
        const float square = .07f;
        int count = Mathf.CeilToInt(radius / square) + 1;
        for (int i = -count; i < count; i++)
        {
            for (int j = -count; j < count; j++)
            {
                float x = (i + .5f) * square;
                float z = (j + .5f) * square;
                float distance = Mathf.Sqrt(x * x + z * z) / radius;
                if (distance > R(.9f, 1.04f))
                {
                    continue;
                }
                // Darkest and dampest in the middle.
                int earth = 0x3E2B1E;
                if (distance > .72f)
                {
                    earth = 0x5A402B;
                }
                float left = middle.x + i * square;
                float back = middle.z + j * square;
                Quad(OnGround(ground, left, back), OnGround(ground, left, back + square),
                    OnGround(ground, left + square, back + square), OnGround(ground, left + square, back),
                    C(earth, R(.85f, 1.15f)));
            }
        }
    }

    // Just above the surface, so the dirt and the ground never flicker through each other.
    static Vector3 OnGround(MeshCollider ground, float x, float z)
    {
        Ray down = new(new Vector3(x, 60, z), Vector3.down);
        if (!ground.Raycast(down, out RaycastHit hit, 120))
        {
            throw new InvalidOperationException("A loose stone is off the edge of the ground.");
        }
        return hit.point + Vector3.up * .015f;
    }

    static LooseStone AddStone(Transform group, Transform rock, Vector3 spot, int number)
    {
        // The rock mesh is .37 m across from its middle.
        float scale = R(.72f, 1);
        Vector3 up = GroundUp(spot.x, spot.z);
        GameObject stone = new("Loose stone " + number);
        stone.transform.SetParent(group);
        // Its pointed underside sits in the ground, so it looks settled.
        stone.transform.position = spot + up * .07f * scale;
        stone.transform.rotation = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0, R(0, 360), 0);
        stone.transform.localScale = Vector3.one * scale;
        Mesh mesh = rock.GetComponent<MeshFilter>().sharedMesh;
        stone.AddComponent<MeshFilter>().sharedMesh = mesh;
        stone.AddComponent<MeshRenderer>().sharedMaterial = rock.GetComponent<MeshRenderer>().sharedMaterial;
        MeshCollider collider = stone.AddComponent<MeshCollider>();
        collider.sharedMesh = mesh;
        collider.convex = true;
        float kilograms = Mathf.Round(6 * scale * scale * scale * 2) / 2;
        CampBody(stone, kilograms).isKinematic = true;
        return stone.AddComponent<LooseStone>();
    }

    static void TryPlaces(List<Vector3> spots, List<Vector3> bigStones, Func<Vector2> choose)
    {
        for (int i = 0; i < 400; i++)
        {
            Vector2 place = choose();
            Vector3 spot = P(place.x, place.y);
            if (IsGoodSpot(spot, spots, bigStones))
            {
                spots.Add(spot);
                return;
            }
        }
        Debug.LogWarning("No room for one of the loose stones.");
    }

    static bool IsGoodSpot(Vector3 spot, List<Vector3> spots, List<Vector3> bigStones)
    {
        // Off the path, out of the water and on fairly flat ground.
        if (Trail(spot.x, spot.z) < 1.5f || spot.y < .4f || GroundUp(spot.x, spot.z).y < .94f)
        {
            return false;
        }
        foreach (Vector3 other in spots)
        {
            if (FlatDistance(spot, other) < 3)
            {
                return false;
            }
        }
        // Clear of trees and solid rocks.
        foreach (Collider thing in Physics.OverlapSphere(spot + Vector3.up * .4f, .9f))
        {
            if (thing.name != "Moss and trail")
            {
                return false;
            }
        }
        // Small scenery stones and grass have no colliders, so check their shapes instead.
        foreach (Vector3 corner in bigStones)
        {
            if (FlatDistance(spot, corner) < .62f)
            {
                return false;
            }
        }
        return IsClearOfCampSetup(spot);
    }

    static bool IsClearOfCampSetup(Vector3 spot)
    {
        CampSetup setup = root.GetComponentInChildren<CampSetup>(true);
        if (FlatDistance(spot, setup.campStart.position) < 2 || FlatDistance(spot, setup.shoreStart.position) < 3)
        {
            return false;
        }
        foreach (CampSupply supply in setup.Everything())
        {
            float space = 1.6f;
            if (supply.finishedCollider == setup.tent)
            {
                space = 3.4f;
            }
            if (FlatDistance(spot, supply.ghost.transform.position) < space
                || FlatDistance(spot, supply.home.position) < space)
            {
                return false;
            }
        }
        foreach (Transform unpackSpot in setup.unpackSpots)
        {
            if (FlatDistance(spot, unpackSpot.position) < 1.2f)
            {
                return false;
            }
        }
        // The straight way up from the boat, for anyone dragging the backpack across open ground.
        Vector3 start = setup.backpack.home.position;
        Vector3 way = setup.backpack.ghost.transform.position - start;
        start.y = 0;
        way.y = 0;
        Vector3 flat = new(spot.x, 0, spot.z);
        float along = Mathf.Clamp01(Vector3.Dot(flat - start, way) / way.sqrMagnitude);
        return Vector3.Distance(flat, start + way * along) > 1.5f;
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0;
        b.y = 0;
        return Vector3.Distance(a, b);
    }

    // Corners of every fixed rock and clump of grass in the scenery mesh.
    static List<Vector3> SceneryCorners()
    {
        Mesh mesh = root.Find("Granite and sedges").GetComponent<MeshFilter>().sharedMesh;
        Vector3[] corners = mesh.vertices;
        Color32[] surfaces = mesh.colors32;
        List<Vector3> found = new();
        for (int i = 0; i < corners.Length; i++)
        {
            if (surfaces[i].a == (byte)Surface.Stone || surfaces[i].a == (byte)Surface.Grass)
            {
                found.Add(corners[i]);
            }
        }
        return found;
    }
}
