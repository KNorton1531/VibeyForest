using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Adds the inventory, the supply crate that falls from the sky, the laptop and the upgrades.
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
        if (root.Find(OpeningName))
        {
            Debug.Log("The opening is already installed.");
            return;
        }
        if (!root.Find(CrateName) || !root.Find(StonesName))
        {
            throw new InvalidOperationException("Install Stones and the Specimen Crate first.");
        }
        material = root.Find("Lake").GetComponent<MeshRenderer>().sharedMaterial;
        AddOpening(root.GetComponent<ForestTime>());
        SaveCampUpgrade(scene);
    }

    static void AddOpening(ForestTime clock)
    {
        CampSetup camp = root.Find(SetupName).GetComponent<CampSetup>();
        ResearchLog research = root.Find(CrateName).GetComponent<ResearchLog>();
        BugCatcher catcher = root.Find(BugsName).GetComponent<BugCatcher>();
        GameObject group = Child(OpeningName, Vector3.zero);

        var upgrades = group.AddComponent<CampUpgrades>();
        upgrades.research = research;
        var inventory = group.AddComponent<Inventory>();
        inventory.upgrades = upgrades;
        var bar = group.AddComponent<InventoryBar>();
        bar.inventory = inventory;
        bar.camp = camp;

        // Connect everything that was already in the scene.
        camp.upgrades = upgrades;
        research.inventory = inventory;
        catcher.inventory = inventory;
        catcher.upgrades = upgrades;
        catcher.objectives = camp.objectives;
        catcher.spawner.upgrades = upgrades;
        root.Find(StonesName).GetComponent<StoneField>().objectives = camp.objectives;
        root.GetComponentInChildren<CampFire>(true).upgrades = upgrades;

        points.Clear();
        colors.Clear();
        random = new System.Random(2912);
        SupplyDrop drop = AddSupplyDrop(group.transform, camp, catcher);
        CampLaptop laptop = AddLaptop(group.transform, camp, catcher, upgrades);
        camp.compass.supplyDrop = drop.transform;
        camp.compass.laptop = laptop.transform;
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

    static CampLaptop AddLaptop(Transform group, CampSetup camp, BugCatcher catcher, CampUpgrades upgrades)
    {
        // On the bare earth across the clearing from the tent, facing the middle of camp.
        Vector3 place = P(.9f, -3.2f);
        GameObject holder = Child("Camp laptop", place);
        holder.transform.SetParent(group);
        Vector3 toCamp = -place;
        toCamp.y = 0;
        holder.transform.rotation = Quaternion.LookRotation(toCamp);

        GameObject model = LaptopModel();
        GameObject ghost = Ghost("Laptop outline", Vector3.zero, model.GetComponent<MeshFilter>().sharedMesh,
            GhostMaterial());
        model.transform.SetParent(holder.transform, false);
        ghost.transform.SetParent(holder.transform, false);
        model.SetActive(false);
        ghost.SetActive(false);

        var page = holder.AddComponent<LaptopPage>();
        page.walker = camp.walker;
        page.upgrades = upgrades;
        var laptop = holder.AddComponent<CampLaptop>();
        laptop.camp = camp;
        laptop.catcher = catcher;
        laptop.page = page;
        laptop.model = model;
        laptop.ghost = ghost;
        return laptop;
    }

    // A teal box with straps, so it doesn't look like the wooden specimen crate.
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

    // A laptop on an upturned box. The screen faces +Z.
    static GameObject LaptopModel()
    {
        Color grey = C(0x8b96a0);
        Color dark = C(0x2f3a44);
        Cushion(new Vector3(0, .2f, 0), new Vector3(.72f, .4f, .5f), .02f, C(0xa9754a));
        Cushion(new Vector3(0, .42f, .04f), new Vector3(.44f, .035f, .3f), 0, grey);
        Cushion(new Vector3(0, .44f, .05f), new Vector3(.36f, .01f, .18f), 0, dark);
        Cushion(new Vector3(0, .58f, -.12f), new Vector3(.44f, .31f, .03f), 0, grey);
        Cushion(new Vector3(0, .585f, -.102f), new Vector3(.38f, .25f, .01f), 0, C(0x9fe0d4));
        // A little aerial, because there's no internet cable out here.
        Stem(new Vector3(.27f, .4f, -.12f), new Vector3(.3f, .85f, -.14f), .012f, .008f, dark, 4);
        GameObject model = Bake("Camp laptop");
        ColliderBox(model, new Vector3(0, .37f, 0), new Vector3(.72f, .74f, .5f));
        return model;
    }
}
