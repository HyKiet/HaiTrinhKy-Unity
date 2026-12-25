#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;

namespace HTK
{
    // Chỉ chạy khi được yêu cầu từ menu. Ghi ảnh Game View và đo thời gian thực.
    static class TramReview
    {
        const string Key = "HTK.Review48860";
        [MenuItem("Tools/HTK/Review Ch2")]
        static void Review() => Arm(false);
        [MenuItem("Tools/HTK/Review buildings")]
        static void Buildings() => Arm(true);
        [MenuItem("Tools/HTK/Review interiors")]
        static void Interiors() => Arm(true, true);
        [MenuItem("Tools/HTK/Review storm")]
        static void Storm() => Arm(false, storm:true);
        static void Arm(bool buildings, bool interiors=false, bool storm=false)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Ch2_Tram48860")
                throw new System.InvalidOperationException("Mở cảnh Ch2_Tram48860 và dừng Play trước.");
            SessionState.SetBool(Key,true);
            SessionState.SetBool(Key+".storm",storm);
            SessionState.SetBool(Key+".buildings",buildings);
            SessionState.SetBool(Key+".interiors",interiors);
            EditorApplication.EnterPlaymode();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            if(!SessionState.GetBool(Key,false)) return;
            SessionState.EraseBool(Key);
            var sk=Object.FindAnyObjectByType<SanKhau>();
            if(sk) sk.StartCoroutine(Run(sk));
        }

        static IEnumerator Run(SanKhau sk)
        {
            bool buildings=SessionState.GetBool(Key+".buildings",false);
            bool interiors=SessionState.GetBool(Key+".interiors",false);
            bool storm=SessionState.GetBool(Key+".storm",false);
            string dir=storm ? "ArtSource/Ch2/Bao/Review/" : interiors ? "ArtSource/Ch2/NoiThat/Review/" : buildings ? "ArtSource/Ch2/Buildings/Review/" : "ArtSource/Ch2/Review/";
            Directory.CreateDirectory(dir);
            var cam=Camera.main;
            var game=Object.FindAnyObjectByType<Game>();
            int vs=QualitySettings.vSyncCount, fps=Application.targetFrameRate;
            try {
                yield return new WaitForSecondsRealtime(3);
                game.StopAllCoroutines();
                game.enabled=false;
                game.GetComponent<UIDocument>().rootVisualElement.style.display=DisplayStyle.None;
                sk.Mo(San.TramBao,"ngayTram");
                sk.tramBao.DatLai();
                sk.dao.AnBan();
                sk.may.enabled=false;
                sk.mo.enabled=false;
                Time.timeScale=1;
                QualitySettings.vSyncCount=0;
                Application.targetFrameRate=-1;
                var co=sk.dao.co;
                string file=dir+"frames.csv";
                File.WriteAllText(file,$"# {SystemInfo.graphicsDeviceName} {cam.pixelWidth}x{cam.pixelHeight} {QualitySettings.names[QualitySettings.GetQualityLevel()]} {co.SoKhom} clumps\nview,frames,seconds,fps,grassTriangles\n");
                using(var log=new StreamWriter(dir+"mesh.txt"))
                    foreach(var l in co.loai) foreach(var m in l.luoi) log.WriteLine(m.name+" "+m.bounds+" "+m.GetIndexCount(0)/3);
                if(buildings){
                    using var audit=new StreamWriter(dir+"models.csv");
                    audit.WriteLine("name,triangles,materials");
                    foreach(var node in sk.tramBao.vat) foreach(var f in node.GetComponentsInChildren<MeshFilter>()){
                        var mesh=f.sharedMesh;
                        long count=0;
                        for(int sub=0;sub<mesh.subMeshCount;sub++)count+=mesh.GetIndexCount(sub)/3;
                        audit.WriteLine($"{node.name},{count},{mesh.subMeshCount}");
                    }
                }
                foreach(var shot in storm ? new (string name,Vector3 eye,Vector3 target)[]{
                    ("Bau",new(4.49f,3.94f,-6.93f),new(4.7f,3.51f,-6.14f)),
                    ("Da",new(4.49f,4.58f,-6.93f),new(4.7f,4.97f,-6.14f)),
                    ("Tram",new(16,6,15),new(3,5,-9)),
                    ("Ben",new(-19,4,-34),new(-9,3,-48)),
                    ("Cay",new(13,4.25f,29),new(-9,4,26)),
                    ("Den",new(9,9,-4),new(27,10,-26)),
                    ("Hien",new(2,4.1f,-7.1f),new(2,4.3f,-13.5f)),
                    ("Chop",new(8,6,19),new(4,7,-6)),
                    ("Tan",new(16,6,15),new(3,5,-9))
                } : interiors ? new (string name,Vector3 eye,Vector3 target)[]{
                    ("Cua",new(2.47f,4.02f,-3.7f),new(3.21f,3.91f,-6.1f)),
                    ("Hien",new(2,4.2f,5.5f),new(2,4.36f,-6.2f)),
                    ("May",new(5.87f,4.16f,-6.93f),new(5.97f,3.71f,-10.57f)),
                    ("Phong",new(.59f,4.22f,-7.74f),new(.44f,3.85f,-13.36f)),
                    ("Dai",new(-.28f,4.28f,-10.35f),new(-1.1f,3.94f,-12.86f)),
                    ("Dien",new(3.1f,4.06f,-9.45f),new(3.1f,3.78f,-12.6f)),
                    ("Goc",new(4.25f,4.65f,-7.44f),new(6.09f,3.61f,-10.45f)),
                    ("Nghieng",new(.66f,4.07f,-3.73f),new(3.48f,4.02f,-6.22f))
                } : buildings ? new (string name,Vector3 eye,Vector3 target)[]{
                    ("Nha",new(7,5.45f,5),new(2,5,-9)),
                    ("Den",new(13,10,-7),new(26,11,-24)),
                    ("Vuon",new(20,5,3),new(15,4,-4)),
                    ("Ben",new(-17,5,-35),new(-10,2,-43)),
                    ("Hien",new(1,4.2f,.7f),new(2,4.7f,-6)),
                    ("May",new(4,4.65f,-7),new(6.6f,3.6f,-10.6f)),
                    ("Dai",new(1,4.55f,-10.2f),new(-1,3.95f,-13)),
                    ("Dao",new(22,16,22),new(8,5,-10)),
                    ("Bao",new(19,10,18),new(0,4,-8))
                } : new (string name,Vector3 eye,Vector3 target)[]{
                    ("Tram",new(28,24,48),new(0,4,0)),
                    ("Co",new(-14,4.1f,24),new(-33,4,12)),
                    ("Hoa",new(13,3.25f,34),new(20,2.7f,26)),
                    ("Bien",new(-32,9,46),new(-40,1,61)),
                    ("Duong",new(3,6,22),new(1,3,-7)),
                    ("Bao",new(19,10,18),new(0,4,-8))})
                {
                    if(shot.name=="Tram" && storm) { sk.dao.phuongGio=232; sk.dao.DoiTroi("bao",0); }
                    if(shot.name=="Tan") sk.dao.DoiTroi("rangDong",1);
                    if(shot.name=="Bao") sk.dao.DoiTroi("bao",0);
                    cam.transform.position=shot.eye;
                    cam.transform.LookAt(shot.target);
                    cam.fieldOfView=55;
                    yield return new WaitForSecondsRealtime(interiors ? .75f : 1.5f);
                    if(storm) {
                        float limit=Time.realtimeSinceStartup+12;
                        while(Time.realtimeSinceStartup<limit && (shot.name=="Chop" ? sk.Chop<.7f : sk.Chop>0)) yield return null;
                    }
                    ScreenCapture.CaptureScreenshot(Path.GetFullPath(dir+shot.name+".png"));
                    yield return new WaitForSecondsRealtime(.7f);
                    int frames=0;
                    double start=Time.realtimeSinceStartupAsDouble;
                    do { yield return null; frames++; } while(Time.realtimeSinceStartupAsDouble-start<3);
                    double dt=Time.realtimeSinceStartupAsDouble-start;
                    File.AppendAllText(file,System.FormattableString.Invariant($"{shot.name},{frames},{dt:F4},{frames/dt:F2},{co.TamGiac}\n"));
                }
            } finally {
                QualitySettings.vSyncCount=vs;
                Application.targetFrameRate=fps;
                EditorApplication.ExitPlaymode();
            }
        }
    }
}
#endif
