using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

static partial class Woodland
{
    const string PropsName = "Camp movable props";

    // Upgrade the existing saved scene without rebuilding the trail, trees or terrain.
    [MenuItem("Forest/Install Camp Physics")]
    public static void InstallCampPhysics()
    {
        if (EditorApplication.isPlaying || Enumerable.Range(0,SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
            throw new InvalidOperationException("Save changes and leave Play mode before installing camp physics.");
        var scene=SceneManager.GetActiveScene();
        if (scene.path!=ScenePath)
            throw new InvalidOperationException("Open the saved Woodland scene first.");
        root=scene.GetRootGameObjects().Single(g => g.name==Owner).transform;
        // Camp setup already includes these props.
        if (root.Find(SetupName)) return;
        var clock=root.GetComponent<ForestTime>();
        var campMesh=root.Find("Canvas and lantern").GetComponent<MeshFilter>();
        var props=root.Find(PropsName);
        material=campMesh.GetComponent<MeshRenderer>().sharedMaterial;
        random=new System.Random(1976);
        points.Clear();
        colors.Clear();
        if (props)
        {
            if (props.Find("Swinging lantern") && props.Find("Anchored lamppost") &&
                clock.movingLantern && clock.walker.GetComponent<CampGrabber>()) return;
            var movablePost=props.Find("Movable lamppost");
            if (!movablePost) throw new InvalidOperationException("The previous movable camp post was not found.");
            var owner=root;
            root=props;
            Transform anchor;
            try { anchor=CampLantern(); }
            finally { root=owner; }
            clock.movingLantern=anchor;
            clock.lantern=anchor.position;
            Object.DestroyImmediate(movablePost.gameObject);
            SaveCampUpgrade(scene);
            return;
        }
        var oldPost=root.Find("Post");
        if (!oldPost || !oldPost.GetComponent<BoxCollider>())
            throw new InvalidOperationException("The expected original camp is missing or has already been edited.");

        CampCanvas();
        campMesh.sharedMesh=BakeMesh("Canvas and lantern");
        Object.DestroyImmediate(oldPost.gameObject);
        AddCampProps(clock);
        SaveCampUpgrade(scene);
    }

    static void SaveCampUpgrade(Scene scene)
    {
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Unity did not save the camp physics scene.");
    }

    static void AddCampProps(ForestTime clock)
    {
        var previousRoot=root;
        Transform group=Child(PropsName,Vector3.zero).transform;
        root=group;
        try
        {
            clock.movingLantern=CampLantern();
            clock.lantern=clock.movingLantern.position;
            CampRock("Small granite (3 kg)",1.28f,-1.35f,.23f,3);
            CampRock("Medium granite (9 kg)",2.63f,-.67f,.37f,9);
            CampRock("Heavy granite (28 kg)",4.45f,2.35f,.59f,28);
            var grabber=clock.walker.gameObject.AddComponent<CampGrabber>();
            grabber.walker=clock.walker;
            grabber.props=group;
        }
        finally
        {
            root=previousRoot;
        }
    }
}
