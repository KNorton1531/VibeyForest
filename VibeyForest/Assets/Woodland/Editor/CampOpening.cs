using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;
using V = UnityEngine.Vector3;

// Builds the opening: a boat and backpack on the shore, and the supplies that unpack at camp.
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
        if (!root.Find(PropsName))
        {
            throw new InvalidOperationException("Run Forest/Install Camp Physics first.");
        }
        material = root.Find("Lake").GetComponent<MeshRenderer>().sharedMaterial;
        Transform existing = root.Find(SetupName);
        if (!existing)
        {
            AddCampSetup(root.GetComponent<ForestTime>());
        }
        else if (!existing.GetComponent<CampSetup>().backpack)
        {
            // The first version had three loose supplies beside the boat.
            AddBackpack(existing.GetComponent<CampSetup>());
        }
        else if (!existing.GetComponent<CampSetup>().objectives)
        {
            // The second version unpacked and built everything instantly.
            AddCampWork(existing.GetComponent<CampSetup>());
        }
        else
        {
            Debug.Log("Camp setup is already installed.");
            return;
        }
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
            CampSupply rolledTent = Supply(RolledTent(), "Tent", 8, 2.2f);
            Connect(rolledTent, tentGhost, tent);
            CampSupply lantern = Supply(CarriedLantern(), "Lantern", 2.4f, 1.1f);
            Connect(lantern, lanternGhost, hangingLantern);
            CampSupply firewood = Supply(Firewood(), "Firewood", 5, 1.3f);
            Connect(firewood, fireGhost, fire);
            setup.supplies = new[] { rolledTent, lantern, firewood };
            setup.lantern = lantern;
        }
        finally
        {
            root = owner;
        }
        root.GetComponent<ForestPreview>().camp = setup;
        AddBackpack(setup);
    }

    // Pack the three supplies into one bag beside the boat.
    static void AddBackpack(CampSetup setup)
    {
        Transform owner = root;
        points.Clear();
        colors.Clear();
        random = new System.Random(2004);
        const float restHeight = .18f;
        try
        {
            root = setup.transform;
            V middle = P(.8f, .4f);
            // Five places for three items, so one can be skipped if the player is standing there.
            setup.unpackSpots = new[]
            {
                UnpackSpot(-.45f, .45f, 0), UnpackSpot(.95f, 1.55f, 70), UnpackSpot(1.85f, .15f, 15),
                UnpackSpot(-.35f, -.75f, 30), UnpackSpot(.65f, -.85f, 90)
            };
            Transform start = Child("Backpack start", P(22.95f, 54.6f)).transform;
            V up = GroundUp(22.95f, 54.6f);
            start.rotation = Quaternion.FromToRotation(V.up, up) * Quaternion.Euler(0, 215, 0);

            root = setup.transform.parent.Find(PropsName);
            GameObject bag = Backpack();
            CampBody(bag, 18).maxDepenetrationVelocity = 2;
            var backpack = bag.AddComponent<CampSupply>();
            backpack.label = "Backpack";
            backpack.snapDistance = 1.2f;
            backpack.restHeight = restHeight;
            backpack.catchUp = 1;
            backpack.home = start;
            backpack.GoHome();

            root = setup.transform;
            GameObject ghost = Ghost("Backpack outline", middle + V.up * restHeight,
                bag.GetComponent<MeshFilter>().sharedMesh, GhostMaterial());
            ghost.transform.rotation = Quaternion.Euler(0, 200, 0);
            GameObject empty = EmptyBackpack(restHeight);
            empty.transform.SetPositionAndRotation(ghost.transform.position, ghost.transform.rotation);
            Connect(backpack, ghost, empty);
            setup.backpack = backpack;

            for (int i = 0; i < setup.supplies.Length; i++)
            {
                CampSupply supply = setup.supplies[i];
                var box = supply.GetComponent<BoxCollider>();
                supply.restHeight = box.size.y * .5f - box.center.y;
                supply.home = setup.unpackSpots[i];
                supply.GoHome();
                supply.PutAway();
            }
        }
        finally
        {
            root = owner;
        }
        AddCampWork(setup);
    }

    // Objectives, the compass and holding left click to do each job.
    static void AddCampWork(CampSetup setup)
    {
        var objectives = setup.gameObject.AddComponent<CampObjectives>();
        objectives.preview = setup.clock.GetComponent<ForestPreview>();
        setup.objectives = objectives;

        var compass = setup.gameObject.AddComponent<CampCompass>();
        compass.objectives = objectives;
        compass.walker = setup.walker;
        compass.clock = setup.clock;
        compass.camp = setup.backpack.ghost.transform;
        setup.compass = compass;

        var work = setup.walker.gameObject.AddComponent<CampWork>();
        work.walker = setup.walker;
        work.grabber = setup.grabber;
        work.setup = setup;
        setup.work = work;

        SetWork(setup.backpack, CampTask.Unpack, 2, "Hold to unpack");
        foreach (CampSupply supply in setup.supplies)
        {
            if (supply.label == "Tent")
            {
                SetWork(supply, CampTask.PitchTent, 3, "Hold to pitch the tent");
                supply.risesUp = true;
                supply.finishedCollider = setup.tent;
            }
            else if (supply.label == "Firewood")
            {
                SetWork(supply, CampTask.BuildFire, 2.5f, "Hold to build the fire");
            }
            else
            {
                SetWork(supply, CampTask.HangLantern, 0, "");
            }
        }
    }

    static void SetWork(CampSupply supply, CampTask task, float seconds, string prompt)
    {
        supply.task = task;
        supply.workSeconds = seconds;
        supply.prompt = prompt;
    }

    static Transform UnpackSpot(float x, float z, float yaw)
    {
        Transform spot = Child("Unpack spot", P(x, z)).transform;
        spot.rotation = Quaternion.Euler(0, yaw, 0);
        return spot;
    }

    static V GroundUp(float x, float z)
    {
        return V.Cross(P(x, z + .3f) - P(x, z - .3f), P(x + .3f, z) - P(x - .3f, z)).normalized;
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

    static CampSupply Supply(GameObject go, string label, float kg, float snap)
    {
        CampBody(go, kg).maxDepenetrationVelocity = 2;
        var supply = go.AddComponent<CampSupply>();
        supply.label = label;
        supply.snapDistance = snap;
        return supply;
    }

    // The bag lies on its back with the top towards +Z, so it slides like a sledge.
    static GameObject Backpack()
    {
        Color canvas = C(0x6d8052);
        Color pale = C(0x8a9a63);
        Color leather = C(0x613d30);
        Color brass = C(0xefd197);
        Cushion(new V(0, 0, -.04f), new V(.56f, .35f, .78f), .07f, canvas);
        // Top flap, front pocket and side pockets.
        Cushion(new V(0, .1f, .23f), new V(.59f, .24f, .32f), .05f, pale);
        Cushion(new V(0, .19f, -.19f), new V(.38f, .13f, .32f), .04f, pale);
        foreach (int side in new[] { -1, 1 })
        {
            Cushion(new V(side * .28f, .01f, -.16f), new V(.12f, .2f, .3f), .03f, pale);
            // Straps over the flap, with a buckle on each.
            Stem(new V(side * .15f, .235f, .36f), new V(side * .15f, .235f, .06f), .022f, .022f, leather, 4);
            Stem(new V(side * .15f, .235f, .06f), new V(side * .15f, .16f, -.03f), .022f, .022f, leather, 4);
            Cushion(new V(side * .15f, .245f, .09f), new V(.075f, .04f, .06f), .008f, brass);
        }
        // A bedroll across the top.
        V roll = new(0, .06f, .47f);
        Roll(roll, V.right * .36f, .125f, C(0xc4543f), 9);
        Roll(roll, V.right * .37f, .06f, C(0xefc79a), 7);
        foreach (float x in new[] { -.2f, .2f })
        {
            Roll(roll + V.right * x, V.right * .025f, .138f, leather, 9);
        }
        GameObject go = Bake("Backpack");

        // Two rounded runners slide over bumps where a box would catch its corners.
        PhysicsMaterial fabric = BackpackFabric();
        foreach (int side in new[] { -1, 1 })
        {
            var runner = go.AddComponent<CapsuleCollider>();
            runner.direction = 2;
            runner.radius = .18f;
            runner.height = 1;
            runner.center = new V(side * .12f, 0, .05f);
            runner.sharedMaterial = fabric;
        }
        return go;
    }

    static PhysicsMaterial BackpackFabric()
    {
        string path = Gen + "Backpack fabric.asset";
        var fabric = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
        if (!fabric)
        {
            // Low enough to drag uphill, high enough to stay put when released on the slope.
            fabric = new PhysicsMaterial("Backpack fabric");
            fabric.dynamicFriction = .4f;
            fabric.staticFriction = .5f;
            fabric.frictionCombine = PhysicsMaterialCombine.Minimum;
            AssetDatabase.CreateAsset(fabric, path);
        }
        return fabric;
    }

    // Flat on the ground with no collider, so it can't get in the way.
    static GameObject EmptyBackpack(float restHeight)
    {
        V ground = V.down * restHeight;
        Cushion(ground + new V(0, .03f, -.04f), new V(.64f, .09f, .8f), .06f, C(0x6d8052));
        Cushion(ground + new V(0, .05f, .5f), new V(.56f, .07f, .3f), .04f, C(0x8a9a63));
        Cushion(ground + new V(0, .07f, -.19f), new V(.38f, .05f, .32f), .03f, C(0x8a9a63));
        foreach (int side in new[] { -1, 1 })
        {
            Stem(ground + new V(side * .15f, .085f, .62f), ground + new V(side * .15f, .085f, .1f),
                .018f, .018f, C(0x613d30), 4);
        }
        return Bake("Empty backpack");
    }

    // A box with narrower top and bottom faces, for soft shapes.
    static void Cushion(V middle, V size, float inset, Color tint)
    {
        V wide = size * .5f;
        V narrow = new(wide.x - inset, wide.y, wide.z - inset);
        foreach (int end in new[] { -1, 1 })
        {
            V up = V.up * narrow.y * end;
            for (int i = 0; i < 4; i++)
            {
                V a = CushionCorner(i, wide);
                V b = CushionCorner(i + 1, wide);
                V c = CushionCorner(i + 1, narrow) + up;
                V d = CushionCorner(i, narrow) + up;
                if (end > 0)
                {
                    Quad(middle + d, middle + c, middle + b, middle + a, tint);
                }
                else
                {
                    Quad(middle + a, middle + b, middle + c, middle + d, tint);
                }
            }
            V p = CushionCorner(0, narrow) + up;
            V q = CushionCorner(1, narrow) + up;
            V r = CushionCorner(2, narrow) + up;
            V s = CushionCorner(3, narrow) + up;
            if (end > 0)
            {
                Quad(middle + s, middle + r, middle + q, middle + p, tint);
            }
            else
            {
                Quad(middle + p, middle + q, middle + r, middle + s, tint);
            }
        }
    }

    static V CushionCorner(int index, V half)
    {
        // Corners in order around the box, seen from above.
        float[] x = { -1, 1, 1, -1 };
        float[] z = { -1, -1, 1, 1 };
        return new V(x[index % 4] * half.x, 0, z[index % 4] * half.z);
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
