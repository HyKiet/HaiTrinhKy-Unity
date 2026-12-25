#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    public partial class DemBao
    {
        const string KeyTau="HTK.DemBao.Tau";

        [MenuItem("Tools/HTK/Film boats")]
        static void PhimTau() => BatDau(true);

        [MenuItem("Tools/HTK/Review boats")]
        static void XemTau() => BatDau(false);

        static void BatDau(bool quay)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode ||
               UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="Ch2_Tram48860")
                throw new System.InvalidOperationException("Mở Ch2_Tram48860 và dừng Play trước.");
            SessionState.SetBool(KeyTau+"Phim",quay);
            SessionState.SetBool(KeyTau,true);
            EditorApplication.EnterPlaymode();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void KhoiDong()
        {
            if(!SessionState.GetBool(KeyTau,false)) return;
            SessionState.EraseBool(KeyTau);
            var game=Object.FindAnyObjectByType<Game>();
            var bao=new DemBao {g=game};
            game.sanKhau.StartCoroutine(bao.ChupTau());
        }


        IEnumerator QuayTau(Camera cam, string path)
        {
            const int w=1280,h=720;
            var attr=new UnityEditor.Media.VideoTrackAttributes {
                frameRate=new UnityEditor.Media.MediaRational(30),width=w,height=h,
                includeAlpha=false,bitRateMode=VideoBitrateMode.High
            };
            var rt=RenderTexture.GetTemporary(cam.pixelWidth,cam.pixelHeight,0,RenderTextureFormat.ARGB32);
            var small=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32);
            var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
            var end=new WaitForEndOfFrame();
            float step=Time.captureDeltaTime;
            try {
                Time.captureFramerate=30;
                using var enc=new UnityEditor.Media.MediaEncoder(Path.GetFullPath(path),attr);
                // Xem từng tàu theo thứ tự nhiệm vụ. Giữ chân trời ổn định để thấy rõ độ lắc.
                foreach(var v in new (int id,int frames,float side,float y,float z,float at,int start)[] {
                    (0,99,20,6,11,3.3f,150),
                    (2,114,22,8,15,4.5f,45),
                    (1,139,17,10,-25,2.7f,17)
                }) {
                    var s=tau[v.id];
                    var f=new Vector3(-Mathf.Sin(s.huong),0,Mathf.Cos(s.huong));
                    for(int n=0;n<v.frames;n++) {
                        for(int k=0;k<tau.Count;k++) ChayTau(tau[k],k==v.id && n>=v.start,k,1f/30);
                        var dir=new Vector3(-Mathf.Sin(s.huong),0,Mathf.Cos(s.huong));
                        f=Vector3.Slerp(f,dir,.086f);
                        var offset=(Vector3.Cross(Vector3.up,f)*v.side+f*v.z)*1.38f+Vector3.up*v.y;
                        cam.fieldOfView=46;
                        cam.transform.SetPositionAndRotation(Web.T3(s.cho.x,0,s.cho.y)+offset,
                            Quaternion.LookRotation(Vector3.up*v.at-offset));
                        yield return end;
                        var prev=RenderTexture.active;
                        try {
                            ScreenCapture.CaptureScreenshotIntoRenderTexture(rt);
                            if(SystemInfo.graphicsUVStartsAtTop)
                                Graphics.Blit(rt,small,new Vector2(1,-1),Vector2.up);
                            else Graphics.Blit(rt,small);
                            RenderTexture.active=small;
                            tex.ReadPixels(new Rect(0,0,w,h),0,0,false);
                        } finally { RenderTexture.active=prev; }
                        if(!enc.AddFrame(tex)) throw new System.IO.IOException("Không ghi được khung hình.");
                    }
                }
            } finally {
                Time.captureDeltaTime=step;
                RenderTexture.ReleaseTemporary(rt);
                RenderTexture.ReleaseTemporary(small);
                Object.Destroy(tex);
            }
        }

        IEnumerator ChupTau()
        {
            const string dir="ArtSource/Ch2/Tau/Review/";
            Directory.CreateDirectory(dir);
            var cam=Camera.main;
            int vs=QualitySettings.vSyncCount,fps=Application.targetFrameRate;
            try {
                yield return new WaitForSecondsRealtime(3);
                g.StopAllCoroutines();
                g.enabled=false;
                g.GetComponent<UIDocument>().rootVisualElement.style.display=DisplayStyle.None;
                sk.Mo(San.TramBao,"baoDao");
                tram=sk.tramBao;
                tram.DatLai();
                tram["TauHoi"].gameObject.SetActive(false);
                sk.dao.AnBan();
                sk.may.enabled=false;
                sk.mo.enabled=false;
                Time.timeScale=1;
                QualitySettings.vSyncCount=0;
                Application.targetFrameRate=-1;
                dao.phuongGio=45;
                DungTau();
                if(SessionState.GetBool(KeyTau+"Phim",false)) {
                    SessionState.EraseBool(KeyTau+"Phim");
                    cam.fieldOfView=45;
                    yield return null;
                    yield return QuayTau(cam,dir+"DemBao.mp4");
                    yield break;
                }
                using(var file=new StreamWriter(dir+"mesh.csv")) {
                    file.WriteLine("boat,mesh,triangles,materials,size");
                    for(int k=0;k<tau.Count;k++) {
                        ChayTau(tau[k],false,k,.016f);
                        foreach(var mf in tau[k].t.GetComponentsInChildren<MeshFilter>()) {
                            var mesh=mf.sharedMesh;
                            long count=0;
                            for(int j=0;j<mesh.subMeshCount;j++)count+=mesh.GetIndexCount(j)/3;
                            file.WriteLine($"{k},{mf.name},{count},{mesh.subMeshCount},\"{mf.GetComponent<Renderer>().bounds.size}\"");
                        }
                    }
                }
                cam.fieldOfView=45;
                File.WriteAllText(dir+"frames.csv",$"# {SystemInfo.graphicsDeviceName} {cam.pixelWidth}x{cam.pixelHeight} {QualitySettings.names[QualitySettings.GetQualityLevel()]}\nview,frames,seconds,fps\n");
                foreach(var v in new (string name,int id,float side,float y,float z,float at,bool sail)[]{
                    ("Ca",0,19,7,11,5.15f,false),
                    ("Buon",1,23,8,13,3.15f,false),
                    ("Chai",2,23,8,14,6.2f,false),
                    ("Lai",1,11,9,-20,1.65f,true),
                    ("Mui",0,-11,4.2f,11,1.65f,true),
                    ("Khai",2,23,14,-26,2f,true)})
                {
                    var s=tau[v.id];
                    // Chạy trước với bước cố định để hai lần chụp có cùng tọa độ trên tuyến.
                    if(v.sail) for(int i=0;i<112;i++) ChayTau(s,true,v.id,1f/60);
                    var f=new Vector3(-Mathf.Sin(s.huong),0,Mathf.Cos(s.huong));
                    var offset=Vector3.Cross(Vector3.up,f)*v.side+f*v.z+Vector3.up*v.y;
                    var target=Vector3.up*v.at;
                    cam.transform.rotation=Quaternion.LookRotation(target-offset);
                    double start=Time.realtimeSinceStartupAsDouble, measure=0;
                    bool shot=false;
                    int frames=0;
                    while(true){
                        for(int k=0;k<tau.Count;k++) ChayTau(tau[k],k==v.id && v.sail,k,
                            !shot && v.sail && k==v.id ? 0 : Mathf.Min(Time.deltaTime,.1f));
                        cam.transform.position=Web.T3(s.cho.x,0,s.cho.y)+offset;
                        yield return null;
                        double now=Time.realtimeSinceStartupAsDouble;
                        if(!shot && now-start>1.5 && sk.Chop<.015f){
                            ScreenCapture.CaptureScreenshot(Path.GetFullPath(dir+v.name+".png"));
                            shot=true; measure=now+.7;
                        }
                        if(!shot || now<measure)continue;
                        frames++;
                        if(now-measure<3)continue;
                        File.AppendAllText(dir+"frames.csv",System.FormattableString.Invariant($"{v.name},{frames},{now-measure:F4},{frames/(now-measure):F2}\n"));
                        break;
                    }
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
