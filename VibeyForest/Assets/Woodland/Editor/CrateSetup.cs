using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Adds the specimen crate beside the tent.
static partial class Woodland
{
    const string CrateName = "Specimen crate";

    // Upgrade the saved scene without rebuilding anything else.
    [MenuItem("Forest/Install Specimen Crate")]
    public static void InstallCrate()
    {
        bool unsaved = Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty);
        if (EditorApplication.isPlaying || unsaved)
        {
            throw new InvalidOperationException("Save changes and leave Play mode before installing the crate.");
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            throw new InvalidOperationException("Open the saved Woodland scene first.");
        }
        root = scene.GetRootGameObjects().Single(g => g.name == Owner).transform;
        if (root.Find(CrateName))
        {
            Debug.Log("The specimen crate is already installed.");
            return;
        }
        if (!root.Find(BugsName) || !root.Find(SetupName))
        {
            throw new InvalidOperationException("Install Camp Setup and Bugs first.");
        }
        material = root.Find("Lake").GetComponent<MeshRenderer>().sharedMaterial;
        AddCrate(root.GetComponent<ForestTime>());
        SaveCampUpgrade(scene);
    }

    static void AddCrate(ForestTime clock)
    {
        // On the bare earth to the left of the tent door, clear of the trail.
        GameObject group = Child(CrateName, P(-3.6f, .35f));
        Vector3 toCamp = new Vector3(0, 0, -1) - group.transform.position;
        toCamp.y = 0;
        group.transform.rotation = Quaternion.LookRotation(toCamp);

        points.Clear();
        colors.Clear();
        random = new System.Random(2812);
        GameObject model = CrateModel();
        model.transform.SetParent(group.transform, false);
        GameObject letter = CrateLetter();
        letter.transform.SetParent(model.transform, false);
        letter.SetActive(false);
        // The clearing starts empty. SpecimenCrate shows it once camp is ready.
        model.SetActive(false);

        BugCatcher catcher = root.Find(BugsName).GetComponent<BugCatcher>();
        var research = group.AddComponent<ResearchLog>();
        research.clock = clock;
        catcher.research = research;

        var page = group.AddComponent<LetterPage>();
        page.walker = clock.walker;

        var crate = group.AddComponent<SpecimenCrate>();
        crate.walker = clock.walker;
        crate.camp = root.Find(SetupName).GetComponent<CampSetup>();
        crate.catcher = catcher;
        crate.research = research;
        crate.page = page;
        crate.model = model;
        crate.letter = letter;
        crate.box = model.GetComponent<BoxCollider>();
    }

    // The front with the label faces +Z.
    static GameObject CrateModel()
    {
        Color trim = C(0x613d30);
        Cushion(new Vector3(0, .24f, 0), new Vector3(.76f, .44f, .5f), 0, C(0x4a2f25));
        // Three planks around the sides, with dark gaps between them.
        for (int i = 0; i < 3; i++)
        {
            Cushion(new Vector3(0, .09f + i * .14f, 0), new Vector3(.8f, .12f, .54f), 0, C(0xa9754a, R(.88f, 1.12f)));
        }
        foreach (int side in new[] { -1, 1 })
        {
            foreach (int end in new[] { -1, 1 })
            {
                Cushion(new Vector3(side * .37f, .235f, end * .24f), new Vector3(.08f, .47f, .08f), 0, trim);
            }
        }
        Cushion(new Vector3(0, .49f, 0), new Vector3(.86f, .06f, .6f), .01f, C(0xc48f5e));
        // A paper label with a small green beetle on it.
        Cushion(new Vector3(0, .24f, .275f), new Vector3(.3f, .18f, .02f), 0, C(0xf4ead0));
        Cushion(new Vector3(0, .23f, .287f), new Vector3(.08f, .09f, .01f), 0, C(0x4f7d45));
        Cushion(new Vector3(0, .29f, .287f), new Vector3(.05f, .03f, .01f), 0, C(0x382638));

        GameObject model = Bake("Crate");
        ColliderBox(model, new Vector3(0, .26f, 0), new Vector3(.86f, .52f, .6f));
        return model;
    }

    // An envelope with a red seal, lying on the lid.
    static GameObject CrateLetter()
    {
        Cushion(new Vector3(.08f, .53f, .03f), new Vector3(.32f, .02f, .21f), 0, C(0xfff6da));
        Cushion(new Vector3(.08f, .545f, .03f), new Vector3(.06f, .015f, .06f), 0, C(0xc4543f));
        return Bake("Crate letter", shadow: false);
    }
}
