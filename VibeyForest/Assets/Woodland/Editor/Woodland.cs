using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using V = UnityEngine.Vector3;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
static partial class Woodland
{
    const string ScenePath="Assets/Woodland/Scenes/Woodland.unity";
    const string Gen="Assets/Woodland/Generated/";
    const string Owner="Vibey Forest (generated)";
    const string Output="../Artifacts/08/Framerate/";

    [MenuItem("Forest/Assemble")]
    public static void Assemble()
    {
        if(EditorApplication.isPlaying || Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))
            throw new System.InvalidOperationException("Save changes and leave Play mode first.");
        bool existing=File.Exists(ScenePath);
        var scene=existing?EditorSceneManager.OpenScene(ScenePath):
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        if(existing)
        {
            var owned=scene.GetRootGameObjects().Single(g=>g.name==Owner);
            Object.DestroyImmediate(owned);
        }
        root=new GameObject(Owner).transform;
        points.Clear(); colors.Clear();
        random=new System.Random(713);
        material=AssetDatabase.LoadAssetAtPath<Material>(Gen+"Forest.mat");
        if(!material)
        {
            material=new Material(Shader.Find("Vibey/Canopy"));
            AssetDatabase.CreateAsset(material,Gen+"Forest.mat");
        }
        BakeTerrainAppearance();
        Land();
        Forest();
        Camp();
        var sun=Child("Afternoon",V.up*25).AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.Euler(42,123,0);
        sun.shadows=LightShadows.Hard;
        RenderSettings.sun=sun;
        var player=Child("Walker",P(-1,-2)+V.up*.06f);
        player.transform.rotation=Quaternion.Euler(0,20,0);
        var body=player.AddComponent<CharacterController>();
        body.height=1.8f; body.radius=.31f; body.center=V.up*.9f;
        body.skinWidth=.035f; body.stepOffset=.26f; body.minMoveDistance=0;
        var eyes=Child("Eyes",V.zero).AddComponent<Camera>();
        eyes.transform.SetParent(player.transform);
        eyes.transform.localPosition=V.up*1.6f;
        eyes.transform.localRotation=Quaternion.Euler(7,0,0);
        eyes.tag="MainCamera";
        eyes.fieldOfView=68;
        eyes.nearClipPlane=.045f; eyes.farClipPlane=550;
        eyes.clearFlags=CameraClearFlags.SolidColor;
        eyes.backgroundColor=C(0x7fc9ec);
        eyes.gameObject.AddComponent<AudioListener>();
        var walker=player.AddComponent<ForestWalker>();
        walker.eyes=eyes;
        var clock=root.gameObject.AddComponent<ForestTime>();
        clock.walker=walker;
        clock.sun=sun;
        root.gameObject.AddComponent<ForestPreview>().clock=clock;
        AddCampProps(clock);
        AddCampSetup(clock);
        AddBugs(clock);
        AddStones(clock);
        AddTreeBugs(clock);
        AddDepositSites(clock);
        AddOpening(clock);
        AddHeldTools(clock);
        AddDigSpots();
        var test=player.AddComponent<WalkCheck>();
        test.route=route; test.shoreZ=Shore(20);
        PlayerSettings.productName="Vibey Forest";
        AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException(ScenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        if(SceneView.lastActiveSceneView)
            SceneView.lastActiveSceneView.LookAt(eyes.transform.position+eyes.transform.forward*6,eyes.transform.rotation,5,false,true);
        Directory.CreateDirectory(Output);
        File.AppendAllText(Output+"assembly.txt",$"{System.DateTime.Now} children {root.childCount} colliders {root.GetComponentsInChildren<Collider>().Length} meshes {root.GetComponentsInChildren<MeshFilter>().Length}\n");
    }

    [MenuItem("Forest/Build")]
    public static void Build()
    {
        string path=Path.GetFullPath(Output+System.DateTime.Now.ToString("yyyyMMdd-HHmmss")+"/Vibey Forest.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var report=BuildPipeline.BuildPlayer(new[]{ScenePath},path,BuildTarget.StandaloneWindows64,BuildOptions.None);
        File.AppendAllText(Output+"builds.txt",report.summary.result+" "+path+"\n");
        if(report.summary.result!=BuildResult.Succeeded) Debug.LogError("Windows build failed: "+report.summary.result);
    }
}
