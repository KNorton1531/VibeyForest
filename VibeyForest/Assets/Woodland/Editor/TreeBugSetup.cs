using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Finds places on tree trunks where a bug can rest.
static partial class Woodland
{
    const string TreeBugsName = "Tree bugs";
    // The furthest a tree can be from the middle of the trail, in metres.
    const float FurthestTree = 7;
    // Where the player is expected to stand, measured from the bark.
    const float LookDistance = 1.5f;
    const float EyeHeight = 1.6f;

    // Upgrade the saved scene without rebuilding anything else.
    [MenuItem("Forest/Install Tree Bugs")]
    public static void InstallTreeBugs()
    {
        bool unsaved = Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty);
        if (EditorApplication.isPlaying || unsaved)
        {
            throw new InvalidOperationException("Save changes and leave Play mode before installing tree bugs.");
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            throw new InvalidOperationException("Open the saved Woodland scene first.");
        }
        root = scene.GetRootGameObjects().Single(g => g.name == Owner).transform;
        if (root.Find(TreeBugsName))
        {
            Debug.Log("Tree bugs are already installed.");
            return;
        }
        if (!root.Find(BugsName))
        {
            throw new InvalidOperationException("Run Forest > Install Bugs first.");
        }
        AddTreeBugs(root.GetComponent<ForestTime>());
        SaveCampUpgrade(scene);
    }

    static void AddTreeBugs(ForestTime clock)
    {
        // Always the same places.
        random = new System.Random(2912);
        Trace();
        // The trees and grass are only pictures, so give them solid shapes while looking for places.
        GameObject shapes = new("Temporary shapes");
        List<TreePerch> perches = new();
        try
        {
            MeshCollider trees = AddShape(shapes, "Canopy");
            AddShape(shapes, "Granite and sedges");
            Physics.SyncTransforms();
            List<Vector3> marks = BirchMarks(trees.sharedMesh);
            foreach (CapsuleCollider trunk in root.GetComponentsInChildren<CapsuleCollider>())
            {
                if (trunk.name == "Birch" || trunk.name == "Pine")
                {
                    TreePerch perch = FindPerch(trunk, trees, marks);
                    if (perch != null)
                    {
                        perches.Add(perch);
                    }
                }
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(shapes);
        }
        // In order around the trail, so TreeBugs can spread them out.
        perches = perches.OrderBy(p => NearestOnRoute(p.spot)).ToList();

        TreeBugs bugs = Child(TreeBugsName, Vector3.zero).AddComponent<TreeBugs>();
        bugs.clock = clock;
        bugs.spawner = root.Find(BugsName).GetComponent<BugSpawner>();
        bugs.perches = perches.ToArray();
        Debug.Log("Found " + perches.Count + " trees for bugs to rest on.");
    }

    static MeshCollider AddShape(GameObject owner, string name)
    {
        MeshCollider shape = owner.AddComponent<MeshCollider>();
        shape.sharedMesh = root.Find(name).GetComponent<MeshFilter>().sharedMesh;
        return shape;
    }

    // The black marks on birch bark stick out a little, so they would cover a bug.
    static List<Vector3> BirchMarks(Mesh mesh)
    {
        Color32 black = C(0x443c38);
        Vector3[] corners = mesh.vertices;
        Color32[] colours = mesh.colors32;
        List<Vector3> found = new();
        for (int i = 0; i < corners.Length; i++)
        {
            Color32 colour = colours[i];
            if (colour.r == black.r && colour.g == black.g && colour.b == black.b && colour.a == black.a)
            {
                found.Add(corners[i]);
            }
        }
        return found;
    }

    static int NearestOnRoute(Vector3 spot)
    {
        int best = 0;
        for (int i = 1; i < route.Length; i++)
        {
            Vector2 place = new(spot.x, spot.z);
            if (Vector2.Distance(route[i], place) < Vector2.Distance(route[best], place))
            {
                best = i;
            }
        }
        return best;
    }

    static TreePerch FindPerch(CapsuleCollider trunk, MeshCollider trees, List<Vector3> marks)
    {
        Vector3 middle = trunk.transform.position;
        // Thin trunks are narrower than the bigger bugs.
        if (trunk.radius < .16f || Trail(middle.x, middle.z) > FurthestTree)
        {
            return null;
        }
        Vector2 path = route[NearestOnRoute(middle)];
        Vector3 toPath = new Vector3(path.x - middle.x, 0, path.y - middle.z).normalized;

        // Trunks have seven flat sides. Try the ones that face the trail, best first.
        List<Vector3> sides = new();
        for (int i = 0; i < 7; i++)
        {
            Vector3 side = Rad((i + .5f) * Mathf.PI * 2 / 7);
            if (Vector3.Dot(side, toPath) > .3f)
            {
                sides.Add(side);
            }
        }
        sides = sides.OrderByDescending(s => Vector3.Dot(s, toPath)).ToList();
        for (int i = 0; i < sides.Count * 5; i++)
        {
            // Five different heights on each side.
            Vector3 side = sides[i / 5];
            float height = R(1, 1.7f);
            Vector3 stand = P(middle.x + side.x * LookDistance, middle.z + side.z * LookDistance);
            Vector3 aim = new(middle.x, stand.y + height, middle.z);
            if (!FindBark(trunk, trees, aim, side, out RaycastHit bark))
            {
                continue;
            }
            // Check just above and below too, so no branch pokes through the bug.
            bool flatAbove = FindBark(trunk, trees, aim + Vector3.up * .16f, side, out _);
            bool flatBelow = FindBark(trunk, trees, aim - Vector3.up * .16f, side, out _);
            bool marked = marks.Any(m => Vector3.Distance(m, bark.point) < .27f);
            if (flatAbove && flatBelow && !marked && CanReach(P(path.x, path.y), stand, bark))
            {
                return new TreePerch { spot = bark.point, outward = bark.normal };
            }
        }
        return null;
    }

    // Looks straight at the trunk. False if leaves or a branch are in front of the bark.
    static bool FindBark(CapsuleCollider trunk, MeshCollider trees, Vector3 aim, Vector3 side, out RaycastHit hit)
    {
        Ray look = new(aim + side * LookDistance, -side);
        if (!trees.Raycast(look, out hit, LookDistance))
        {
            return false;
        }
        float fromMiddle = LookDistance - hit.distance;
        return fromMiddle < trunk.radius && Vector3.Dot(hit.normal, side) > .97f;
    }

    // The player has to be able to walk there from the trail, and see the bug when they do.
    static bool CanReach(Vector3 path, Vector3 stand, RaycastHit bark)
    {
        const float playerWidth = .32f;
        if (stand.y < .4f || Mathf.Abs(stand.y - path.y) > 2)
        {
            return false;
        }
        Vector3 from = path + Vector3.up;
        Vector3 way = stand + Vector3.up - from;
        bool blocked = Physics.SphereCast(from, playerWidth, way.normalized, out _, way.magnitude);
        bool crowded = Physics.CheckSphere(stand + Vector3.up, playerWidth);
        bool hidden = Physics.Linecast(stand + Vector3.up * EyeHeight, bark.point + bark.normal * Bug.TrunkSpace);
        return !blocked && !crowded && !hidden;
    }
}
