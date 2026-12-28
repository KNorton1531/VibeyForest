using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Adds the bug spawner, catcher and collection log to the scene.
static partial class Woodland
{
    const string BugsName = "Bugs";

    // Upgrade the saved scene without rebuilding anything else.
    [MenuItem("Forest/Install Bugs")]
    public static void InstallBugs()
    {
        bool unsaved = Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty);
        if (EditorApplication.isPlaying || unsaved)
        {
            throw new InvalidOperationException("Save changes and leave Play mode before installing bugs.");
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            throw new InvalidOperationException("Open the saved Woodland scene first.");
        }
        root = scene.GetRootGameObjects().Single(g => g.name == Owner).transform;
        if (root.Find(BugsName))
        {
            Debug.Log("Bugs are already installed.");
            return;
        }
        material = root.Find("Lake").GetComponent<MeshRenderer>().sharedMaterial;
        AddBugs(root.GetComponent<ForestTime>());
        SaveCampUpgrade(scene);
    }

    static void AddBugs(ForestTime clock)
    {
        GameObject bugs = Child(BugsName, Vector3.zero);

        var log = bugs.AddComponent<CollectionLog>();
        var page = bugs.AddComponent<CollectionPage>();
        page.walker = clock.walker;
        page.log = log;

        var spawner = bugs.AddComponent<BugSpawner>();
        spawner.clock = clock;
        spawner.walker = clock.walker;
        spawner.ground = root.Find("Moss and trail").GetComponent<MeshCollider>();
        spawner.material = material;

        var catcher = bugs.AddComponent<BugCatcher>();
        catcher.walker = clock.walker;
        catcher.grabber = clock.walker.GetComponent<CampGrabber>();
        catcher.spawner = spawner;
        catcher.log = log;
    }
}
