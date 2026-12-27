using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;
using V = UnityEngine.Vector3;

// Builds the opening: a boat on the shore, three supplies to carry and their places at camp.
static partial class Woodland
{
    const string SetupName = "Camp setup";

    // Upgrade the saved scene without rebuilding the trail, trees or terrain.
    [MenuItem("Forest/Install Camp Setup")]
    public static void InstallCampSetup()
    {
        bool unsaved = Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty);
        if (EditorApplication.isPlaying || unsaved)
        {
            throw new InvalidOperationException("Save changes and leave Play mode before installing camp setup.");
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            throw new InvalidOperationException("Open the saved Woodland scene first.");
        }
        root = scene.GetRootGameObjects().Single(g => g.name == Owner).transform;
        if (root.Find(SetupName))
        {
            Debug.Log("Camp setup is already installed.");
            return;
        }
        if (!root.Find(PropsName))
        {
            throw new InvalidOperationException("Run Forest/Install Camp Physics first.");
        }
        material = root.Find("Canvas and lantern").GetComponent<MeshRenderer>().sharedMaterial;
        AddCampSetup(root.GetComponent<ForestTime>());
        SaveCampUpgrade(scene);
    }

    static void AddCampSetup(ForestTime clock)
    {
        Transform owner = root;
        Transform props = root.Find(PropsName);
        Transform oldCanvas = root.Find("Canvas and lantern");
        Transform tentBlock = root.Find("Tent");
        GameObject hangingLantern = clock.movingLantern.parent.gameObject;
        Material ghostMaterial = GhostMaterial();

        Transform group = Child(SetupName, V.zero).transform;
        var setup = group.gameObject.AddComponent<CampSetup>();
        setup.clock = clock;
        setup.walker = clock.walker;
        setup.grabber = clock.walker.GetComponent<CampGrabber>();
        setup.campStart = Child("Camp start", clock.walker.transform.position).transform;
        setup.campStart.rotation = clock.walker.transform.rotation;
        setup.shoreStart = Child("Shore start", P(24.5f, 56.3f) + V.up * .06f).transform;
        setup.shoreStart.rotation = Quaternion.Euler(0, 232, 0);

        points.Clear();
        colors.Clear();
        random = new System.Random(1976);
        root = group;
        try
        {
            setup.campStart.SetParent(group);
            setup.shoreStart.SetParent(group);

            // The tent and stone ring used to share one mesh. Split them so the tent can be hidden.
            V tentMiddle = tentBlock.position - V.up;
            GameObject tent = Child("Finished tent", tentMiddle);
            CampTent();
            Mesh tentMesh = BakeMesh("Canvas and lantern", tentMiddle);
            oldCanvas.GetComponent<MeshFilter>().sharedMesh = tentMesh;
            oldCanvas.SetParent(tent.transform);
            oldCanvas.localPosition = V.zero;
            tentBlock.SetParent(tent.transform);
            setup.tent = tentBlock.GetComponent<BoxCollider>();
            V ring = P(2.9f, 1.5f);
            CampRing();
            Bake("Stone ring", origin: ring);

            GameObject fire = Campfire(ring);
            RowingBoat();
            GameObject tentGhost = Ghost("Tent outline", tentMiddle, tentMesh, ghostMaterial);
            GameObject fireGhost = Ghost("Fire outline", ring,
                fire.GetComponent<MeshFilter>().sharedMesh, ghostMaterial);
            GameObject lanternGhost = Ghost("Lantern outline", hangingLantern.transform.position,
                hangingLantern.GetComponent<MeshFilter>().sharedMesh, ghostMaterial);

            // Supplies live with the other movable props so the grabber can find them.
            root = props;
            CampSupply rolledTent = Supply(RolledTent(), "Tent", 8, 2.2f, 22.95f, 54.9f, 65);
            Connect(rolledTent, tentGhost, tent);
            CampSupply lantern = Supply(CarriedLantern(), "Lantern", 2.4f, 1.1f, 22.5f, 53.9f, 20);
            Connect(lantern, lanternGhost, hangingLantern);
            CampSupply firewood = Supply(Firewood(), "Firewood", 5, 1.3f, 23.4f, 54.05f, 100);
            Connect(firewood, fireGhost, fire);
            setup.supplies = new[] { rolledTent, lantern, firewood };
            setup.lantern = lantern;
        }
        finally
        {
            root = owner;
        }
        root.GetComponent<ForestPreview>().camp = setup;
    }

    static void Connect(CampSupply supply, GameObject ghost, GameObject finished)
    {
        supply.ghost = ghost;
        supply.finished = finished;
        // The clearing starts empty.
        finished.SetActive(false);
    }

    static Material GhostMaterial()
    {
        var ghost = AssetDatabase.LoadAssetAtPath<Material>(Gen + "Ghost.mat");
        if (!ghost)
        {
            ghost = new Material(Shader.Find("Vibey/Ghost"));
            AssetDatabase.CreateAsset(ghost, Gen + "Ghost.mat");
        }
        return ghost;
    }

    static GameObject Ghost(string name, V position, Mesh mesh, Material ghostMaterial)
    {
        GameObject go = Child(name, position);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = ghostMaterial;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }

    // Props are modelled around their own middle, then stood on the ground.
    static CampSupply Supply(GameObject go, string label, float kg, float snap, float x, float z, float yaw)
    {
        var box = go.GetComponent<BoxCollider>();
        float restHeight = box.size.y * .5f - box.center.y;
        V up = V.Cross(P(x, z + .3f) - P(x, z - .3f), P(x + .3f, z) - P(x - .3f, z)).normalized;
        go.transform.rotation = Quaternion.FromToRotation(V.up, up) * Quaternion.Euler(0, yaw, 0);
        go.transform.position = P(x, z) + up * (restHeight + .03f);
        CampBody(go, kg).maxDepenetrationVelocity = 2;
        var supply = go.AddComponent<CampSupply>();
        supply.label = label;
        supply.snapDistance = snap;
        return supply;
    }

    // Two halves, because Stem only closes its far end.
    static void Roll(V middle, V half, float radius, Color tint, int sides)
    {
        Stem(middle, middle + half, radius, radius, tint, sides);
        Stem(middle, middle - half, radius, radius, tint, sides);
    }

    static GameObject RolledTent()
    {
        Roll(V.zero, V.right * .48f, .19f, C(0xda8343), 9);
        Roll(V.zero, V.right * .5f, .09f, C(0xffb762), 7);
        foreach (float x in new[] { -.27f, .27f })
        {
            Roll(V.right * x, V.right * .035f, .205f, C(0x613d30), 9);
        }
        Roll(new V(0, .2f, .06f), V.right * .42f, .022f, C(0xefd197), 5);
        GameObject go = Bake("Rolled tent");
        ColliderBox(go, V.zero, new(1, .4f, .4f));
        return go;
    }

    static GameObject CarriedLantern()
    {
        // The same lantern as the one at camp, unlit and without its chain.
        LanternBody(V.down * .23f, C(0xb9c4a6));
        GameObject go = Bake("Carried lantern");
        ColliderBox(go, V.zero, new(.38f, .59f, .38f));
        return go;
    }

    static GameObject Firewood()
    {
        for (int i = 0; i < 5; i++)
        {
            // Three logs below and two on top.
            V middle = new(0, -.065f, (i - 1) * .145f);
            if (i > 2)
            {
                middle = new(.02f, .065f, (i - 3.5f) * .145f);
            }
            Roll(middle, V.right * R(.29f, .33f), .074f, C(0x614335, R(.85f, 1.2f)), 6);
            Roll(middle, V.right * .335f, .052f, C(0xd0a36c, R(.9f, 1.1f)), 6);
        }
        foreach (float x in new[] { -.17f, .17f })
        {
            Stem(new V(x, .15f, -.14f), new V(x, .15f, .14f), .017f, .017f, C(0xefd197), 4);
            Stem(new V(x, .15f, -.14f), new V(x, -.1f, -.225f), .017f, .017f, C(0xefd197), 4);
            Stem(new V(x, .15f, .14f), new V(x, -.1f, .225f), .017f, .017f, C(0xefd197), 4);
        }
        GameObject go = Bake("Firewood bundle");
        ColliderBox(go, V.zero, new(.67f, .29f, .45f));
        return go;
    }

    static GameObject Campfire(V ring)
    {
        for (int i = 0; i < 6; i++)
        {
            V side = Rad(i * PI / 3 + .2f);
            Stem(side * .43f + V.up * .05f, side * -.05f + V.up * R(.5f, .6f), .07f, .05f,
                C(0x614335, R(.8f, 1.15f)), 6);
        }
        GameObject fire = Bake("Campfire logs");
        fire.transform.position = ring;
        for (int i = 0; i < 5; i++)
        {
            V foot = Rad(i * PI * .4f) * .17f;
            Stem(foot, foot * .3f + V.up * R(.42f, .66f), .12f, 0, C(0xffdf78, 1, Surface.Flame), 5);
        }
        Stem(V.zero, V.up * .86f, .16f, 0, C(0xffdf78, 1, Surface.Flame), 6);
        GameObject flames = Bake("Campfire flames", shadow: false);
        flames.transform.SetParent(fire.transform);
        flames.transform.localPosition = V.up * .08f;
        fire.AddComponent<CampFire>().flames = flames.transform;
        return fire;
    }

    // Half width and height of the boat's rim, from the stern to the bow.
    static readonly V[] boatRim =
    {
        new(.48f, .50f, -1.70f), new(.63f, .46f, -.95f), new(.68f, .45f, -.1f),
        new(.58f, .49f, .75f), new(.34f, .56f, 1.4f), new(.03f, .66f, 1.8f)
    };

    static V BoatSide(int station, int side, float height, float inset)
    {
        V rim = boatRim[station];
        // The hull narrows towards a flat bottom.
        float width = Max(.012f, rim.x * Lerp(.62f, 1, height) - inset);
        float bow = Clamp01((rim.z - .75f) / 1.05f);
        float floor = .16f * bow * bow;
        return new V(side * width, Lerp(floor + inset, rim.y, height), rim.z);
    }

    static void RowingBoat()
    {
        Color outside = C(0x3f7f86);
        Color stripe = C(0xe8dcc0);
        Color wood = C(0xa9754a);
        Color trim = C(0x613d30);
        foreach (int side in new[] { -1, 1 })
        {
            for (int i = 0; i < boatRim.Length - 1; i++)
            {
                BoatPanel(i, side, 0, .7f, 0, outside);
                BoatPanel(i, side, .7f, 1, 0, stripe);
                BoatPanel(i, -side, 0, 1, .045f, wood);
                Stem(BoatSide(i, side, 1, .02f), BoatSide(i + 1, side, 1, .02f), .04f, .04f, trim, 5);
            }
        }
        for (int i = 0; i < boatRim.Length - 1; i++)
        {
            Quad(BoatSide(i, -1, 0, 0), BoatSide(i, 1, 0, 0), BoatSide(i + 1, 1, 0, 0),
                BoatSide(i + 1, -1, 0, 0), outside);
            Quad(BoatSide(i, -1, 0, .045f), BoatSide(i + 1, -1, 0, .045f), BoatSide(i + 1, 1, 0, .045f),
                BoatSide(i, 1, 0, .045f), wood);
        }
        // Flat board across the stern.
        Quad(BoatSide(0, -1, 0, 0), BoatSide(0, -1, 1, 0), BoatSide(0, 1, 1, 0), BoatSide(0, 1, 0, 0), stripe);
        Stem(BoatSide(0, -1, 1, 0), BoatSide(0, 1, 1, 0), .04f, .04f, trim, 5);
        BoatSeat(-1.05f, .56f, wood);
        BoatSeat(.25f, .56f, wood);
        foreach (int side in new[] { -1, 1 })
        {
            // Oars rest along the seats.
            V handle = new(side * .22f, .41f, -1.45f);
            V blade = new(side * .16f, .45f, .95f);
            Stem(handle, blade, .024f, .024f, stripe, 5);
            Quad(blade + new V(-.075f, .02f, -.05f), blade + new V(-.075f, .03f, .42f),
                blade + new V(.075f, .03f, .42f), blade + new V(.075f, .02f, -.05f), stripe);
        }
        GameObject boat = Bake("Rowing boat", ground: true);

        // Pulled up the beach with the bow towards the trail.
        const float x = 21.85f, z = 56.15f;
        V forward = Quaternion.Euler(0, 192, 0) * V.forward;
        V uphill = P(x + forward.x, z + forward.z) - P(x - forward.x, z - forward.z);
        boat.transform.rotation = Quaternion.LookRotation(uphill, V.up) * Quaternion.Euler(0, 0, 5);
        boat.transform.position = P(x, z) - V.up * .02f;
    }

    static void BoatPanel(int station, int side, float low, float high, float inset, Color tint)
    {
        // Inside panels pass the opposite side, so their faces point into the boat.
        int edge = side;
        if (inset > 0)
        {
            edge = -side;
        }
        V a = BoatSide(station, edge, low, inset);
        V b = BoatSide(station, edge, high, inset);
        V c = BoatSide(station + 1, edge, high, inset);
        V d = BoatSide(station + 1, edge, low, inset);
        if (side > 0)
        {
            Quad(a, b, c, d, tint);
        }
        else
        {
            Quad(d, c, b, a, tint);
        }
    }

    static void BoatSeat(float z, float halfWidth, Color tint)
    {
        const float top = .37f, half = .13f, thick = .045f;
        Quad(new(-halfWidth, top, z - half), new(-halfWidth, top, z + half),
            new(halfWidth, top, z + half), new(halfWidth, top, z - half), tint);
        foreach (int side in new[] { -1, 1 })
        {
            V left = new(-halfWidth, top, z + half * side);
            V right = new(halfWidth, top, z + half * side);
            Quad(left, right, right - V.up * thick, left - V.up * thick, tint);
        }
    }
}
