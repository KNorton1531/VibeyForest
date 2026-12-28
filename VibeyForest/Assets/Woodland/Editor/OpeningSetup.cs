using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Adds the supply crate that falls from the sky with the tools.
static partial class Woodland
{
    const string OpeningName = "Opening days";

    // Upgrade the saved scene without rebuilding anything else.
    [MenuItem("Forest/Install Opening Days")]
    public static void InstallOpening()
    {
        bool unsaved = Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty);
        if (EditorApplication.isPlaying || unsaved)
        {
            throw new InvalidOperationException("Save changes and leave Play mode before installing the opening.");
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            throw new InvalidOperationException("Open the saved Woodland scene first.");
        }
        root = scene.GetRootGameObjects().Single(g => g.name == Owner).transform;
        Transform opening = root.Find(OpeningName);
        if (opening)
        {
            if (!opening.Find("Camp laptop"))
            {
                Debug.Log("The opening is already installed.");
                return;
            }
            RemoveOldParts(opening);
            SaveCampUpgrade(scene);
            return;
        }
        if (!root.Find(SetupName) || !root.Find(StonesName))
        {
            throw new InvalidOperationException("Install Camp Setup and Stones first.");
        }
        material = root.Find("Lake").GetComponent<MeshRenderer>().sharedMaterial;
        AddOpening(root.GetComponent<ForestTime>());
        SaveCampUpgrade(scene);
    }

    // The version before this had a laptop, an inventory and two places to drop off finds.
    static void RemoveOldParts(Transform opening)
    {
        UnityEngine.Object.DestroyImmediate(opening.Find("Camp laptop").gameObject);
        foreach (string name in new[] { "Bug bin", "Bone site" })
        {
            Transform site = root.Find(name);
            if (site)
            {
                UnityEngine.Object.DestroyImmediate(site.gameObject);
            }
        }
        // Their scripts are gone, so this takes the empty components away.
        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(opening.gameObject);
    }

    static void AddOpening(ForestTime clock)
    {
        CampSetup camp = root.Find(SetupName).GetComponent<CampSetup>();
        BugCatcher catcher = root.Find(BugsName).GetComponent<BugCatcher>();
        GameObject group = Child(OpeningName, Vector3.zero);

        // Connect everything that was already in the scene.
        catcher.objectives = camp.objectives;
        root.Find(StonesName).GetComponent<StoneField>().objectives = camp.objectives;

        points.Clear();
        colors.Clear();
        random = new System.Random(2912);
        SupplyDrop drop = AddSupplyDrop(group.transform, camp, catcher);
        camp.compass.supplyDrop = drop.transform;
    }

    static SupplyDrop AddSupplyDrop(Transform group, CampSetup camp, BugCatcher catcher)
    {
        GameObject holder = Child("Supply drop", Vector3.zero);
        holder.transform.SetParent(group);
        GameObject model = DropCrate();
        model.transform.SetParent(holder.transform, false);
        GameObject parachute = Parachute();
        parachute.transform.SetParent(model.transform, false);
        model.SetActive(false);

        // The middle of the trail is always clear and easy to reach.
        Trace();
        List<Transform> spots = new();
        foreach (Vector2 place in route)
        {
            if (place.magnitude > 13 && place.magnitude < 25)
            {
                Transform spot = Child("Landing spot", P(place.x, place.y)).transform;
                spot.SetParent(group);
                spots.Add(spot);
            }
        }

        var drop = holder.AddComponent<SupplyDrop>();
        drop.camp = camp;
        drop.catcher = catcher;
        drop.model = model;
        drop.parachute = parachute;
        drop.box = model.GetComponent<BoxCollider>();
        drop.spots = spots.ToArray();
        return drop;
    }

    // A teal box with straps.
    static GameObject DropCrate()
    {
        Color strap = C(0xefd197);
        Cushion(new Vector3(0, .32f, 0), new Vector3(.8f, .64f, .8f), .04f, C(0x3f7f86));
        Cushion(new Vector3(0, .32f, 0), new Vector3(.14f, .67f, .83f), 0, strap);
        Cushion(new Vector3(0, .32f, 0), new Vector3(.83f, .67f, .14f), 0, strap);
        GameObject model = Bake("Supply crate");
        ColliderBox(model, new Vector3(0, .33f, 0), new Vector3(.82f, .66f, .82f));
        return model;
    }

    static GameObject Parachute()
    {
        const int sides = 12;
        Vector3 top = Vector3.up * 3.5f;
        for (int i = 0; i < sides; i++)
        {
            Vector3 left = Rad(i * Mathf.PI * 2 / sides);
            Vector3 right = Rad((i + 1) * Mathf.PI * 2 / sides);
            Color tint = C(0xda8343);
            if (i % 2 == 0)
            {
                tint = C(0xf4ead0);
            }
            Vector3 a = left * 1.7f + Vector3.up * 2.5f;
            Vector3 b = right * 1.7f + Vector3.up * 2.5f;
            Vector3 c = right * 1.05f + Vector3.up * 3.2f;
            Vector3 d = left * 1.05f + Vector3.up * 3.2f;
            // Both ways round, so it shows from above and below.
            Quad(a, b, c, d, tint);
            Quad(d, c, b, a, tint);
            Tri(d, c, top, tint);
            Tri(top, c, d, tint);
            if (i % 3 == 0)
            {
                Stem(left * .4f + Vector3.up * .64f, a, .015f, .015f, C(0xefd197), 4);
            }
        }
        return Bake("Parachute");
    }
}
