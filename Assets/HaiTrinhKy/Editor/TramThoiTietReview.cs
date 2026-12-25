using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HTK.EditorTools
{
    static class TramThoiTietReview
    {
        [MenuItem("Tools/HTK/Review weather and transoms")]
        static void Xem()
        {
            var scene=SceneManager.GetActiveScene();
            if(scene.name!="Ch2_Tram48860" || EditorApplication.isPlayingOrWillChangePlaymode)
                throw new System.InvalidOperationException("Mở cảnh Chương 2 và thoát Play trước khi chụp.");
            var root=Object.FindAnyObjectByType<XemTram>().transform;
            var cam=Camera.main;
            const string dir="ArtSource/Ch2/ThoiTiet/";
            Directory.CreateDirectory(dir);
            var t=cam.transform;
            var old=cam.targetTexture;
            var pos=t.position;
            var rot=t.rotation;
            float f=cam.fieldOfView;
            var rt=RenderTexture.GetTemporary(1600,900,24,RenderTextureFormat.ARGB32);
            var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            var prev=RenderTexture.active;
            string start=SessionState.GetString("HTK.Tram48860.ThoiTiet","nang");
            void Chon(string menu) {
                if(!EditorApplication.ExecuteMenuItem("Hải Trình Ký/Thời tiết Chương 2/"+menu))
                    throw new System.InvalidOperationException(menu);
            }
            void Shot(string n,Vector3 eye,Vector3 at,float fov=48)
            {
                t.SetPositionAndRotation(eye,Quaternion.LookRotation(at-eye));
                cam.fieldOfView=fov;
                cam.Render();
                RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0,false);
                File.WriteAllBytes(dir+n+".png",tex.EncodeToPNG());
            }
            try {
                cam.targetTexture=rt;
                foreach(var (ma,ten) in new[]{("Nắng","Nang"),("Hoàng hôn","Chieu"),("Mưa bão","Bao")}) {
                    Chon(ma);
                    Shot(ten,new(-22,23,38),new(1,4,-13));
                    Shot(ten+"Dao",new(-35,75,103),new(-2,1,8),58);
                    Shot(ten+"Troi",new(-22,10,28),new(5,18,-16),51);
                    Shot(ten+"Ben",new(-20,20,-10),new(-9,1,-51),56);
                    Shot(ten+"Nha",new(7,5.45f,5),new(2,5,-9),55);
                    Shot(ten+"Den",new(13,10,-7),new(26,11,-24),55);
                    Shot(ten+"Vuon",new(20,5,3),new(15,4,-4),55);
                    Shot(ten+"Duong",new(3,6,22),new(1,3,-7),55);
                    Shot(ten+"Bien",new(-32,9,46),new(-40,1,61),55);
                    Shot(ten+"Cau",new(-17,5,-35),new(-10,2,-43),55);
                    Shot(ten+"DaoSau",new(41,60,-119),new(0,1,-5),55);
                    if(ten=="Nang") {
                        Shot("Hien",new(2,4.2f,5.5f),new(2,4.36f,-6.2f),55);
                        Shot("May",new(5.87f,4.16f,-6.93f),new(5.97f,3.71f,-10.57f),55);
                        Shot("Phong",new(.59f,4.22f,-7.74f),new(.44f,3.85f,-13.36f),56);
                        Shot("Dai",new(-.28f,4.28f,-10.35f),new(-1.1f,3.94f,-12.86f),55);
                        Shot("Dien",new(3.1f,4.06f,-9.45f),new(3.1f,3.78f,-12.6f),55);
                        Shot("Co",new(-14,4.1f,24),new(-33,4,12),55);
                        Shot("Hoa",new(13,3.25f,34),new(20,2.7f,26),55);
                        Shot("Tren",new(0,145,0),new(0,0,-.05f),57);
                    }
                }
                Chon("Nắng");
                foreach(var (name,l,h) in new[]{("TauCa",7.35f,1.57f),("TauBuon",10.64f,2.32f),("GheChai",8.113f,1.497f)}) {
                    var tau=root.Find("TauThuyen/"+name);
                    Shot(name+"Toan",tau.TransformPoint(l*1.32f,h*3.9f,l*1.29f),tau.TransformPoint(0,h*1.55f,0),54);
                    var lod=tau.GetComponent<LODGroup>();
                    var at=tau.TransformPoint(0,h*.79f,-l);
                    var eye=tau.TransformPoint(-.27f,h*1.58f,-l-h*2.42f);
                    try {
                        for(int i=0;i<2;i++) {
                            lod.ForceLOD(i);
                            Shot(name+i,eye,at,45);
                        }
                    } finally { lod.ForceLOD(-1); }
                }
            } finally {
                t.SetPositionAndRotation(pos,rot);cam.fieldOfView=f;
                cam.targetTexture=old;RenderTexture.active=prev;
                RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(tex);
                Chon(start=="bao" ? "Mưa bão" : start=="hoangHon" ? "Hoàng hôn" : "Nắng");
            }
        }
    }
}
