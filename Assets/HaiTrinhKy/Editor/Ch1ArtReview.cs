using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;

internal static class Ch1ArtReview
{

    const string ScenePath = "Assets/HaiTrinhKy/Scenes/Ch1B_DaoHoangSa.unity";
    [MenuItem("Tools/HTK/Fit stele")]
    static void FitStele()
    {
        const string path = "Assets/HaiTrinhKy/Art/Prefabs/BiaDa.prefab";
        var root = PrefabUtility.LoadPrefabContents(path);
        try {
            var b = root.GetComponentInChildren<Renderer>().bounds;
            var box = root.GetComponent<BoxCollider>();
            box.center = b.center;
            box.size = new Vector3(b.size.x * .9f, b.size.y, b.size.z * .9f);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        } finally { PrefabUtility.UnloadPrefabContents(root); }
    }
    [MenuItem("Tools/HTK/Review Island")]
    static void Review() => Capture(false);
    [MenuItem("Tools/HTK/Review Island Only")]
    static void CleanReview() => Capture(true);
    [MenuItem("Tools/HTK/Review Nature")]
    static void Nature() => Capture(true,"ArtSource/Nature/");
    [MenuItem("Tools/HTK/Review island flowers")]
    static void Flowers() => Capture(true,"ArtSource/Nature/FlowersOnly/");
    static void Capture(bool isolated, string target=null)
    {
        string Output = target ?? (isolated ? "ArtSource/Ch1_V2/Dao/" : "ArtSource/Ch1_V2/Sau/");
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetSceneByPath(ScenePath).isLoaded)
            throw new System.InvalidOperationException("Đóng cảnh đảo và dừng Play trước khi chụp.");
        var previous = SceneManager.GetActiveScene();
        var other = Enumerable.Range(0,SceneManager.sceneCount).Select(SceneManager.GetSceneAt)
            .SelectMany(x=>x.GetRootGameObjects()).SelectMany(x=>x.GetComponentsInChildren<Renderer>())
            .Where(r=>!r.forceRenderingOff).ToArray();
        var lights = Enumerable.Range(0,SceneManager.sceneCount).Select(SceneManager.GetSceneAt)
            .SelectMany(x=>x.GetRootGameObjects()).SelectMany(x=>x.GetComponentsInChildren<Light>())
            .Where(l=>isolated && l.enabled).ToArray();
        var island = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        var old = RenderTexture.active;
        var rt = RenderTexture.GetTemporary(1280, 720, 24);
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        try {
            foreach(var l in lights) l.enabled=false;
            foreach(var r in other) r.forceRenderingOff=true;
            SceneManager.SetActiveScene(island);
            Directory.CreateDirectory(Output);
            var roots = island.GetRootGameObjects();
            var all = roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToList();
            roots.SelectMany(r => r.GetComponentsInChildren<HTK.IslandGame>(true)).Single().ApplyIslandDaylight();
            var log = new System.Text.StringBuilder();
            foreach (var n in new[]{"Mieu","BiaDa","BinhPhong","CoCat","BuiThap","MuongBien","SanHo","ChumNuoc","BepDa","DongGo","ThungGo"}) {
                var g = all.First(x => x.name == n);
                g.gameObject.SetActive(true);
                var meshes = g.GetComponentsInChildren<MeshFilter>(true);
                if (!meshes.Any() || meshes.Any(m=> !m.sharedMesh)) throw new System.Exception("Thiếu mesh " + n);
                log.AppendLine(n+" "+meshes.Sum(m=>Enumerable.Range(0,m.sharedMesh.subMeshCount).Sum(i=>(int)m.sharedMesh.GetIndexCount(i)/3))+" "+string.Join(",",g.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Select(m=>m.name)));
            }
            var cam = new GameObject("ArtReviewCamera",typeof(Camera)).GetComponent<Camera>();
            cam.nearClipPlane=.08f; cam.farClipPlane=3000; cam.targetTexture=rt;
            void Shot(string name,Vector3 pos, Vector3 focus, float fov){
                cam.transform.position=pos;cam.transform.LookAt(focus);cam.fieldOfView=fov;
                cam.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
                File.WriteAllBytes(Output+name+".png",tex.EncodeToPNG());
            }
            Shot("Dao",new(-5,5,3),new(4,3.5f,-9),47);
            Shot("Mieu",new(6,5.64f,-1.52f),new(6,4.59f,-10),53);
            Shot("Bia",new(.18f,3.82f,-5.4f),new(.8f,3,-8.5f),42);
            Shot("Co",new(-4,2.95f,-4),new(-10,2.55f,-8),55);
            Shot("Ben",new(-9,4.5f,17),new(-15,3,10),49);
            Shot("BoBien",new(-46,4.8f,18),new(-49,1,5),55);
            Shot("Duong",new(8,13,21),new(4,1,7),57);
            Shot("Tan",new(-6,4.2f,-4),new(-10,5,-8),66);
            Shot("Nuoc",new(-45,6,7),new(-60,0,10),51);
            Shot("San",new(7,19,-4),new(6,2,-5),56);
            Shot("Mai",new(12.5f,6.1f,-1.2f),new(6,4.86f,-10),44);
            var sea = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/HaiTrinhKy/Art/Models/Web/HaiTrinh.fbx"));
            foreach(var mf in sea.GetComponentsInChildren<MeshFilter>()) {
                if(!mf.sharedMesh) throw new System.Exception(mf.name);
                log.AppendLine(mf.name+" "+mf.sharedMesh.GetIndexCount(0)/3);
                mf.gameObject.SetActive(mf.name=="Phao");
            }
            sea.transform.position=new Vector3(29,0,55);
            Shot("Phao",new(32,2.7f,62),new(28.5f,2,55),43);
            cam.targetTexture=null;
            File.WriteAllText(Output+"audit.txt",log.ToString());
        } finally {
            foreach(var l in lights) if(l) l.enabled=true;
            foreach(var r in other) if(r) r.forceRenderingOff=false;
            RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(tex);
            SceneManager.SetActiveScene(previous);EditorSceneManager.CloseScene(island,true);
        }
    }
}
