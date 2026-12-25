#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace HTK
{
    internal static class IslandFrameReview
    {
        const string Key = "HTK.IslandFrameReview";
        const string Folder = "ArtSource/Ch1_V2/";
        [MenuItem("Tools/HTK/Arm FPS sample")]
        static void Arm() => SessionState.SetBool(Key,true);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if(!SessionState.GetBool(Key,false)) return;
            SessionState.EraseBool(Key);
            var game=Object.FindAnyObjectByType<IslandGame>();
            if(game) game.StartCoroutine(Run(game));
        }
        static IEnumerator Run(IslandGame g)
        {
            Directory.CreateDirectory(Folder);
            string path=Folder+"live.csv";
            var cam=g.cam.GetComponent<Camera>();
            int sync=QualitySettings.vSyncCount, limit=Application.targetFrameRate;
            try {
                QualitySettings.vSyncCount=0; Application.targetFrameRate=-1;
                yield return new WaitForSecondsRealtime(4);
                g.cam.enabled=false;
                g.mieu.SetActive(true);g.binhPhong.SetActive(true);g.bia.SetActive(true);
                var views=new (string name,Vector3 eye,Vector3 at)[]{
                    ("Meadow",new(-4,3.2f,-4),new(-10,2.55f,-8)),
                    ("Shrine",new(-5,5,3),new(4,3.5f,-9)),
                    ("Shore",new(-46,4.8f,18),new(-49,1,5))};
                File.WriteAllText(path,$"# {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceType} {cam.pixelWidth}x{cam.pixelHeight} quality={QualitySettings.names[QualitySettings.GetQualityLevel()]} fov={cam.fieldOfView} vsync=0\nround,view,frames,seconds,fps,p95_ms\n");
                var times=new List<double>(4096);
                for(int round=1;round<=2;round++) foreach(var view in views) {
                    cam.transform.position=view.eye;cam.transform.LookAt(view.at);
                    yield return new WaitForSecondsRealtime(1.25f);
                    times.Clear();
                    double start=Time.realtimeSinceStartupAsDouble,prev=start;
                    do {
                        yield return null;
                        var now=Time.realtimeSinceStartupAsDouble;
                        times.Add((now-prev)*1000);prev=now;
                    } while(prev-start<4);
                    times.Sort();
                    File.AppendAllText(path,string.Format(CultureInfo.InvariantCulture,"{0},{1},{2},{3:F4},{4:F2},{5:F2}\n",round,view.name,times.Count,prev-start,times.Count/(prev-start),times[(int)(times.Count*.95)]));
                }
            } finally {
                QualitySettings.vSyncCount=sync;Application.targetFrameRate=limit;
                g.cam.enabled=true;
            }
            EditorApplication.ExitPlaymode();
        }
    }
}
#endif
