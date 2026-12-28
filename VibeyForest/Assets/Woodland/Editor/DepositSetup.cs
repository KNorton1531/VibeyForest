using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Adds the places at camp where finds are dropped off for the research contact: the bug bin and the bone site.
static partial class Woodland
{
    const string BugBinName = "Bug bin";
    const string BoneSiteName = "Bone site";

    // Upgrade the saved scene without rebuilding anything else.
    [MenuItem("Forest/Install Deposit Sites")]
    public static void InstallDepositSites()
    {
        bool unsaved = Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty);
        if (EditorApplication.isPlaying || unsaved)
        {
            throw new InvalidOperationException("Save changes and leave Play mode before installing the sites.");
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            throw new InvalidOperationException("Open the saved Woodland scene first.");
        }
        root = scene.GetRootGameObjects().Single(g => g.name == Owner).transform;
        if (root.Find(BoneSiteName))
        {
            Debug.Log("The deposit sites are already installed.");
            return;
        }
        if (!root.Find(BugsName) || !root.Find(SetupName))
        {
            throw new InvalidOperationException("Install Camp Setup and Bugs first.");
        }
        material = root.Find("Lake").GetComponent<MeshRenderer>().sharedMaterial;
        Transform oldCrate = root.Find("Specimen crate");
        if (oldCrate)
        {
            UpgradeOldCamp(oldCrate);
        }
        else
        {
            AddDepositSites(root.GetComponent<ForestTime>());
        }
        SaveCampUpgrade(scene);
    }

    // The version before this had one crate for everything, a tool wheel, an inventory bar
    // and three test rocks by the campfire.
    static void UpgradeOldCamp(Transform crate)
    {
        crate.name = BugBinName;
        SetUpBugBin(crate.GetComponent<DepositSite>());
        AddBoneSite(crate.GetComponent<ResearchLog>());

        ForestWalker walker = root.GetComponent<ForestTime>().walker;
        // The tool wheel's script is gone, so this takes its empty component away.
        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(walker.gameObject);
        InventoryPage page = root.GetComponentInChildren<InventoryPage>(true);
        page.log = root.Find(BugsName).GetComponent<BugCatcher>().log;

        Transform props = root.Find(PropsName);
        foreach (string name in new[] { "Small granite (3 kg)", "Medium granite (9 kg)", "Heavy granite (28 kg)" })
        {
            UnityEngine.Object.DestroyImmediate(props.Find(name).gameObject);
        }
        Transform stones = root.Find(StonesName);
        StoneShape();
        List<LooseStone> left = stones.GetComponentsInChildren<LooseStone>(true).ToList();
        stones.GetComponent<StoneField>().stones = left.ToArray();
        // One mesh holds every patch of dirt, so make it again without the three by the fire.
        UnityEngine.Object.DestroyImmediate(stones.Find(PatchName).gameObject);
        AddDirt(stones, left);
    }

    static void AddDepositSites(ForestTime clock)
    {
        // On the bare earth to the left of the tent door, clear of the trail.
        GameObject group = SitePlace(BugBinName, -3.6f, .35f);
        var research = group.AddComponent<ResearchLog>();
        research.clock = clock;

        points.Clear();
        colors.Clear();
        random = new System.Random(2812);
        DepositSite bin = AddSite(group, ItemKind.Bug, CrateModel(), research);
        bin.letter = CrateLetter();
        bin.letter.transform.SetParent(bin.model.transform, false);
        bin.letter.SetActive(false);
        bin.page = group.AddComponent<LetterPage>();
        bin.page.walker = clock.walker;
        SetUpBugBin(bin);
        AddBoneSite(research);
    }

    static void SetUpBugBin(DepositSite bin)
    {
        bin.siteName = "bug bin";
        bin.emptyPrompt = "Catch some bugs to put in here";
    }

    static void AddBoneSite(ResearchLog research)
    {
        // On the bare earth between the laptop and the fire.
        GameObject group = SitePlace(BoneSiteName, 3.6f, -1.2f);
        points.Clear();
        colors.Clear();
        random = new System.Random(2813);
        DepositSite site = AddSite(group, ItemKind.Bone, BoneTray(), research);
        site.siteName = "bone site";
        site.emptyPrompt = "Dig up some bones to put in here";
    }

    // An empty holder that faces the middle of camp.
    static GameObject SitePlace(string name, float x, float z)
    {
        GameObject group = Child(name, P(x, z));
        Vector3 toCamp = new Vector3(0, 0, -1) - group.transform.position;
        toCamp.y = 0;
        group.transform.rotation = Quaternion.LookRotation(toCamp);
        return group;
    }

    // For another collection, add an ItemKind, make a model with a collider and call this.
    static DepositSite AddSite(GameObject group, ItemKind kind, GameObject model, ResearchLog research)
    {
        model.transform.SetParent(group.transform, false);
        // The clearing starts empty. DepositSite shows it once camp is ready.
        model.SetActive(false);
        var site = group.AddComponent<DepositSite>();
        site.kind = kind;
        site.walker = research.clock.walker;
        site.camp = root.Find(SetupName).GetComponent<CampSetup>();
        site.catcher = root.Find(BugsName).GetComponent<BugCatcher>();
        site.research = research;
        site.model = model;
        return site;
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

    // A low sorting tray lined with cloth, and a post with a big bone on it. The front faces +Z.
    static GameObject BoneTray()
    {
        Color wood = C(0x9a8f7f);
        Color dark = C(0x6f6558);
        Color cloth = C(0x4f7487);
        Color bone = C(0xf4ead0);
        Cushion(new Vector3(0, .1f, 0), new Vector3(1.04f, .16f, .64f), 0, dark);
        Cushion(new Vector3(0, .19f, 0), new Vector3(.96f, .03f, .56f), .01f, cloth);
        foreach (int side in new[] { -1, 1 })
        {
            Cushion(new Vector3(0, .15f, side * .32f), new Vector3(1.12f, .2f, .06f), 0, wood);
            Cushion(new Vector3(side * .53f, .15f, 0), new Vector3(.06f, .2f, .6f), 0, wood);
            // The cloth hangs over the front in two corners.
            Cushion(new Vector3(side * .28f, .2f, .355f), new Vector3(.3f, .13f, .015f), 0, cloth);
        }
        // Slats that keep the finds apart, and a small brush.
        Cushion(new Vector3(-.16f, .215f, 0), new Vector3(.03f, .04f, .56f), 0, wood);
        Cushion(new Vector3(.18f, .215f, 0), new Vector3(.03f, .04f, .56f), 0, wood);
        Roll(new Vector3(.36f, .225f, .06f), new Vector3(.02f, 0, .1f), .015f, C(0xc4543f), 5);
        Cushion(new Vector3(.336f, .23f, -.08f), new Vector3(.07f, .035f, .09f), .01f, C(0xefd197));

        // The marker, behind the tray.
        Stem(new Vector3(0, 0, -.42f), new Vector3(0, .82f, -.42f), .045f, .035f, dark, 6);
        Vector3 left = new(-.2f, .86f, -.42f);
        Vector3 right = new(.2f, .94f, -.42f);
        Roll((left + right) * .5f, (right - left) * .5f, .045f, bone, 7);
        foreach (Vector3 end in new[] { left, right })
        {
            // Two knobs on each end.
            float outward = Mathf.Sign(end.x) * .02f;
            Boulder(end + new Vector3(outward, .05f, 0), Vector3.one * .07f, bone);
            Boulder(end + new Vector3(outward, -.05f, 0), Vector3.one * .07f, bone);
        }
        GameObject model = Bake("Bone tray");
        ColliderBox(model, new Vector3(0, .13f, 0), new Vector3(1.12f, .26f, .7f));
        ColliderBox(model, new Vector3(0, .5f, -.42f), new Vector3(.5f, 1, .14f));
        return model;
    }
}
