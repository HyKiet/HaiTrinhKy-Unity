#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

namespace HTK
{
    public sealed partial class XemTram
    {
        const string Menu="Hải Trình Ký/Thời tiết Chương 2/";
        const string Nang=Menu+"Nắng", Chieu=Menu+"Hoàng hôn", Bao=Menu+"Mưa bão";
        const string Khoa="HTK.Tram48860.ThoiTiet";
        static string Kieu => SessionState.GetString(Khoa,"nang");
        static bool DungCanh => !EditorApplication.isPlayingOrWillChangePlaymode &&
                                SceneManager.GetActiveScene().name=="Ch2_Tram48860";
        [MenuItem(Nang,true)] static bool NangOK()=>Kiem(Nang,"nang");
        [MenuItem(Chieu,true)] static bool ChieuOK()=>Kiem(Chieu,"hoangHon");
        [MenuItem(Bao,true)] static bool BaoOK()=>Kiem(Bao,"bao");
        static bool Kiem(string menu,string ten)
        {
            UnityEditor.Menu.SetChecked(menu,DungCanh && Kieu==ten);
            return DungCanh;
        }
        [MenuItem(Nang,false,120)] static void Ngay()=>Chon("nang");
        [MenuItem(Chieu,false,121)] static void ChonChieu()=>Chon("hoangHon");
        [MenuItem(Bao,false,122)] static void ChonBao()=>Chon("bao");
        static void Chon(string ten)
        {
            if(!DungCanh) return;
            SessionState.SetString(Khoa,ten);
            var view=SceneView.lastActiveSceneView;
            if(view) {
                view.sceneLighting=true;
                view.sceneViewState.showFog=true;
                view.sceneViewState.showSkybox=true;
                view.sceneViewState.showImageEffects=true;
                view.Focus();
            }
            SceneView.RepaintAll();
        }

        SanKhau sk;
        MeshFilter bien;
        Mesh song,mua,phang;
        Material troi,nuoc,hat,skyOld,waterOld;
        MeshRenderer mat;
        double lanCuoi;
        bool dangVe;
        AmbientMode kieuSang;
        Quaternion goc;
        float sang,bong,s0,s1;
        Color nang,suong,tren,giua,duoi;

        void Nhip()
        {
            if(!DungCanh || Kieu=="nang" || EditorApplication.isCompiling) return;
            double t=EditorApplication.timeSinceStartup;
            if(t-lanCuoi < 1.0/24) return;
            lanCuoi=t;
            SceneView.lastActiveSceneView?.Repaint();
        }

        // Chỉ thay vật liệu và ánh sáng trong lượt vẽ. Giữ nguyên cảnh lưu và tài sản chung.
        void BatDau(string ten,float t)
        {
            if(!sk) sk=Object.FindAnyObjectByType<SanKhau>();
            if(!bien) {
                var node=transform.Find("BienVaRanSanHo");
                if(!node || !node.TryGetComponent(out bien)) return;
                mat=bien.GetComponent<MeshRenderer>();
            }
            if(!sk || !sk.nang || !mat || !mat.sharedMaterial || !RenderSettings.skybox) return;
            var sun=sk.nang;
            goc=sun.transform.rotation; sang=sun.intensity; bong=sun.shadowStrength; nang=sun.color;
            s0=RenderSettings.fogStartDistance; s1=RenderSettings.fogEndDistance; suong=RenderSettings.fogColor;
            kieuSang=RenderSettings.ambientMode;
            tren=RenderSettings.ambientSkyColor; giua=RenderSettings.ambientEquatorColor; duoi=RenderSettings.ambientGroundColor;
            skyOld=RenderSettings.skybox; waterOld=mat.sharedMaterial; phang=bien.sharedMesh;
            if(!troi) troi=new Material(skyOld){hideFlags=HideFlags.HideAndDontSave};
            if(!nuoc) nuoc=new Material(waterOld){hideFlags=HideFlags.HideAndDontSave};
            dangVe=true;
            DaoTram.TroiKhiXem(sk,troi,nuoc,ten,t);
            RenderSettings.skybox=troi;
            mat.sharedMaterial=nuoc;
            troi.SetVector("_TamBao",Vector4.zero);
            if(ten!="bao") return;
            if(!song) {
                song=DaoTram.LuoiSong(152,bien.transform.lossyScale);
                song.hideFlags=HideFlags.HideAndDontSave;
                mua=SanKhau.TaoLuoiMua(3200);
                mua.hideFlags=HideFlags.HideAndDontSave;
                hat=new Material(Resources.Load<Shader>("HTKMuaDao")){hideFlags=HideFlags.HideAndDontSave};
            }
            bien.sharedMesh=song;
            float age=Mathf.Repeat(t,8);
            float chop=Mathf.SmoothStep(0,1,age/.065f)*Mathf.Exp(-age*4.4f);
            Shader.SetGlobalFloat("_HTKChop",chop);
            Shader.SetGlobalVector("_HTKSet",new Vector4(-.1f,-.995f,17,.5f));
            troi.SetVector("_TamBao",new Vector4(.53f,-.848f,.94f,t));
            hat.SetVector("_Dich",new Vector4(t*9.1f,t*9.1f,1.14f,0));
        }
        void Mua(Camera cam)
        {
            if(!dangVe || !hat || bien.sharedMesh!=song) return;
            var rp=new RenderParams(hat){camera=cam,worldBounds=new Bounds(cam.transform.position,Vector3.one*128),
                shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false};
            Graphics.RenderMesh(rp,mua,0,Matrix4x4.identity);
        }
        void KetThuc(ScriptableRenderContext context,System.Collections.Generic.List<Camera> cameras)
        {
            if(!dangVe) return;
            dangVe=false;
            if(sk && sk.nang) {
                var sun=sk.nang;
                sun.transform.rotation=goc; sun.color=nang; sun.intensity=sang; sun.shadowStrength=bong;
            }
            RenderSettings.fogStartDistance=s0; RenderSettings.fogEndDistance=s1; RenderSettings.fogColor=suong;
            RenderSettings.ambientSkyColor=tren; RenderSettings.ambientEquatorColor=giua; RenderSettings.ambientGroundColor=duoi;
            RenderSettings.ambientMode=kieuSang;
            RenderSettings.skybox=skyOld;
            if(mat) mat.sharedMaterial=waterOld;
            if(bien) bien.sharedMesh=phang;
            Shader.SetGlobalFloat("_HTKChop",0);
            Shader.SetGlobalVector("_HTKSet",Vector4.zero);
            DaoTram.MauKhiXem("nang",0);
        }
        void Don()
        {
            EditorApplication.update-=Nhip;
            RenderPipelineManager.endContextRendering-=KetThuc;
            KetThuc(default,null);
            foreach(var o in new Object[]{troi,nuoc,hat,mua,song}) if(o) DestroyImmediate(o);
        }
    }
}
#endif
