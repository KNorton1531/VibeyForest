using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Adds the pickaxe, net and shovel to the player's hand, and the wheel to choose one.
static partial class Woodland
{
    const string HandName = "Tool hand";

    // Upgrade the saved scene without rebuilding anything else.
    [MenuItem("Forest/Install Held Tools")]
    public static void InstallHeldTools()
    {
        bool unsaved = Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty);
        if (EditorApplication.isPlaying || unsaved)
        {
            throw new InvalidOperationException("Save changes and leave Play mode before installing the tools.");
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            throw new InvalidOperationException("Open the saved Woodland scene first.");
        }
        root = scene.GetRootGameObjects().Single(g => g.name == Owner).transform;
        ForestTime clock = root.GetComponent<ForestTime>();
        if (clock.walker.GetComponent<HeldTools>())
        {
            Debug.Log("The held tools are already installed.");
            return;
        }
        if (!root.Find(OpeningName))
        {
            throw new InvalidOperationException("Run Forest/Install Opening Days first.");
        }
        material = root.Find("Lake").GetComponent<MeshRenderer>().sharedMaterial;
        AddHeldTools(clock);
        SaveCampUpgrade(scene);
    }

    static void AddHeldTools(ForestTime clock)
    {
        ForestWalker walker = clock.walker;
        Transform opening = root.Find(OpeningName);
        CampSetup camp = root.Find(SetupName).GetComponent<CampSetup>();
        BugCatcher catcher = root.Find(BugsName).GetComponent<BugCatcher>();
        points.Clear();
        colors.Clear();
        random = new System.Random(3012);

        // The models are close to full size. The hand shrinks them, so they stay near the camera
        // and out of the trees.
        Transform hand = Child(HandName, Vector3.zero).transform;
        hand.SetParent(walker.eyes.transform, false);
        hand.localScale = Vector3.one * .42f;

        var tools = walker.gameObject.AddComponent<HeldTools>();
        tools.walker = walker;
        tools.grabber = camp.grabber;
        tools.catcher = catcher;
        tools.objectives = camp.objectives;
        tools.upgrades = camp.upgrades;
        tools.hand = hand;
        hand.localPosition = tools.handPlace;
        hand.localRotation = Quaternion.Euler(tools.handTurn);
        // In the same order as ToolBook.All.
        tools.models = new[] { PickaxeModel(), NetModel(), ShovelModel() };
        foreach (GameObject model in tools.models)
        {
            model.transform.SetParent(hand, false);
            model.SetActive(false);
        }

        var wheel = walker.gameObject.AddComponent<ToolWheel>();
        wheel.walker = walker;
        wheel.grabber = camp.grabber;
        wheel.tools = tools;

        catcher.tools = tools;
        opening.GetComponent<InventoryBar>().tools = tools;
        opening.GetComponentInChildren<SupplyDrop>(true).tools = tools;
    }

    // Every tool points up, with the hand at 0 and the front facing +Z.
    // The handles are long, so their ends stay off the screen during a swing.
    static GameObject PickaxeModel()
    {
        Color wood = C(0xa9754a);
        Color metal = C(0x8b96a0);
        Roll(Vector3.up * -.05f, Vector3.up * .65f, .03f, wood, 6);
        // The curved head, from the front point to the back one.
        Vector3 middle = new(0, .57f, 0);
        Stem(middle, new Vector3(0, .55f, .18f), .05f, .042f, metal, 5);
        Stem(new Vector3(0, .55f, .18f), new Vector3(0, .45f, .36f), .042f, .008f, metal, 5);
        Stem(middle, new Vector3(0, .55f, -.16f), .05f, .042f, metal, 5);
        Stem(new Vector3(0, .55f, -.16f), new Vector3(0, .48f, -.29f), .042f, .014f, metal, 5);
        Cushion(middle, new Vector3(.12f, .13f, .13f), .01f, C(0x5f6b76));
        return Bake("Held pickaxe", shadow: false);
    }

    static GameObject NetModel()
    {
        const int sides = 10;
        const float radius = .19f;
        Color rim = C(0xda8343);
        Color mesh = C(0xf4ead0);
        Roll(Vector3.up * -.125f, Vector3.up * .725f, .022f, C(0xa9754a), 6);
        Roll(Vector3.up * .57f, Vector3.up * .05f, .032f, C(0x613d30), 6);
        Vector3 middle = new(0, .8f, 0);
        Vector3 end = new(0, .72f, -.3f);
        for (int i = 0; i < sides; i++)
        {
            Vector3 a = NetSide(i, sides);
            Vector3 b = NetSide(i + 1, sides);
            Stem(middle + a * radius, middle + b * radius, .018f, .018f, rim, 5);
            // The bag is made of strings, so you can see the bug through it.
            Vector3 innerA = middle + new Vector3(0, -.03f, -.17f) + a * radius * .75f;
            Vector3 innerB = middle + new Vector3(0, -.03f, -.17f) + b * radius * .75f;
            Stem(middle + a * radius, innerA, .006f, .006f, mesh, 3);
            Stem(innerA, end, .006f, .006f, mesh, 3);
            Stem(innerA, innerB, .006f, .006f, mesh, 3);
        }
        return Bake("Held net", shadow: false);
    }

    // A point on a circle that stands upright.
    static Vector3 NetSide(int index, int sides)
    {
        float angle = index * Mathf.PI * 2 / sides;
        return new Vector3(Mathf.Sin(angle), Mathf.Cos(angle), 0);
    }

    static GameObject ShovelModel()
    {
        Color metal = C(0x8b96a0);
        Roll(Vector3.up * -.15f, Vector3.up * .65f, .028f, C(0xa9754a), 6);
        Roll(Vector3.up * .5f, Vector3.up * .07f, .038f, C(0x5f6b76), 6);
        Cushion(new Vector3(0, .67f, 0), new Vector3(.25f, .24f, .035f), .01f, metal);
        Cushion(new Vector3(0, .82f, 0), new Vector3(.18f, .08f, .035f), .01f, metal);
        Cushion(new Vector3(0, .875f, 0), new Vector3(.09f, .05f, .035f), .01f, metal);
        return Bake("Held shovel", shadow: false);
    }
}
