using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static HTK.EditorTools.IslandBuilder;

namespace HTK.EditorTools
{
    // Bố cục đã xây xong để artist kiểm tra trực tiếp trước khi bấm Play.
    static class TramDayDu
    {
        const string Menu = "Hải Trình Ký/Góc nhìn Chương 2/";
        static readonly Vector3 Tu = new(-22,23,38), Dich = new(1,4,-13);

        static Transform Nhom(string ten, Transform cha)
        {
            var t=new GameObject(ten).transform;
            t.SetParent(cha,false);
            return t;
        }

        static Transform Dat(Transform cha, GameObject prefab, Vector3 cho, float goc, float co=1)
        {
            if (!prefab) throw new InvalidDataException("Thiếu model trong "+cha.name);
            var t=((GameObject)PrefabUtility.InstantiatePrefab(prefab,cha)).transform;
            t.SetPositionAndRotation(cho,Quaternion.Euler(0,goc,0));
            t.localScale*=co;
            PrefabUtility.RecordPrefabInstancePropertyModifications(t);
            return t;
        }

        static void Den(Transform cha,string ten, Vector3 cho, string mau,float cuongDo,float xa)
        {
            var t=Nhom(ten,cha);
            t.position=cho;
            var den=t.gameObject.AddComponent<Light>();
            den.type=LightType.Point;
            den.shadows=LightShadows.None;
            den.color=Hex(mau);
            den.range=xa;
            den.intensity=cuongDo;
            den.GetUniversalAdditionalLightData();
        }

        // Sàn gỗ bắc qua dốc cát. Gộp ván, đà, cọc và bậc lên thành một lưới.
        static void SanLeu(Transform cha)
        {
            const string path=Root+"Art/Models/SanTiepTe.asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh) {
                mesh=new Mesh{name="SanTiepTe"};
                AssetDatabase.CreateAsset(mesh,path);
            }
            var hop=Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            var ds=new System.Collections.Generic.List<CombineInstance>();
            var mau=new System.Collections.Generic.List<Color32>();
            void Van(float x,float y,float z,float w,float h,float d,string son)
            {
                ds.Add(new CombineInstance{mesh=hop, transform=Matrix4x4.TRS(new(x,y,z),Quaternion.identity,new(w,h,d))});
                var m=(Color32)Hex(son);
                for(int i=0;i<hop.vertexCount;i++) mau.Add(m);
            }
            for(int i=0;i<13;i++)
                Van(0,-.065f,(i-6)*.31f,4.16f,.13f,.30f,i%3==0?"#eeb977":i%3==1?"#cd8f5a":"#df9d68");
            foreach(float x in new[]{-1.86f,0,1.86f}) {
                Van(x,-.23f,0,.18f,.2f,3.95f,"#946547");
                foreach(float z in new[]{-1.79f,-.13f,1.79f})
                    Van(x,-.67f,z,.23f,1.12f,.23f,"#855032");
            }
            for(int i=0;i<3;i++) Van(.18f,-.265f-i*.195f,-2.2f-i*.33f,1.65f,.14f,.36f,"#d19660");
            foreach(float x in new[]{-.5f,.86f}) Van(x,-.72f,-2.35f,.16f,.77f,.72f,"#805033");
            mesh.Clear();
            mesh.CombineMeshes(ds.ToArray());
            mesh.SetColors(mau);
            EditorUtility.SetDirty(mesh);
            AssetDatabase.SaveAssetIfDirty(mesh);
            var t=Nhom("SanTiepTe",cha);
            t.position=new Vector3(-17.5f,1.21f,-27.25f);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Load<Material>("Art/Materials/M_Go.mat");
            t.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;
        }

        static void Ben(SanKhau sk)
        {
            // Đồ tiếp tế theo cầu tàu khi công trình được xây. Chừa lối giữa cầu.
            var kho=Nhom("HangTiepTe",sk.tramBao["CauTau"]);
            var cao=sk.dao.co.Dat.cao;
            void Do(string ten, float x, float z, float goc, float rong, float? y=null)
            {
                var t=Dat(kho,Prefab(ten),Vector3.zero,goc);
                var rs=t.GetComponentsInChildren<Renderer>();
                var b=rs[0].bounds;
                foreach(var r in rs) b.Encapsulate(r.bounds);
                float k=rong/Mathf.Max(b.size.x,b.size.z);
                t.localScale*=k;
                float dat=y ?? cao.Sample(x,z)-.035f;
                t.position=new Vector3(x-b.center.x*k,dat-b.min.y*k,z-b.center.z*k);
                PrefabUtility.RecordPrefabInstancePropertyModifications(t);
                foreach(var c in t.GetComponentsInChildren<Collider>()) {
                    c.enabled=false;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(c);
                }
            }
            Do("ThungGo",-9.26f,-38.5f,2,.69f,1.32f);
            Do("CuonDayThung",-9.29f,-39.32f,54,.65f,1.32f);
            Do("ChumNuoc",-10.76f,-44,28,.52f,1.32f);
            Do("CuonDayThung",-10.75f,-44.84f,3,.68f,1.32f);
            Do("ThuyenThung",-14.8f,-34.5f,44,2.28f,-.155f);
            Do("ThuyenThung",-17.18f,-33.4f,109,1.84f,-.145f);
            SanLeu(kho);
            Do("LeuTiepTe",-17.5f,-27.05f,180,3.92f,1.135f);
            Do("ChumNuoc",-14.93f,-28.7f,40,.73f);
            Do("ChumNuoc",-15.14f,-27.92f,150,.49f);
            Do("DongGo",-20.65f,-28.66f,95,1.89f,.42f);
            Do("ThungGo",-16.02f,-29.88f,12,.79f);
            Do("ThungGo",-15.19f,-29.76f,-3,.72f);
            Do("CuonDayThung",-18.98f,-28.75f,44,.83f,1.22f);
        }

        static void TroiBien(SanKhau sk,Camera cam,Transform xem)
        {
            RenderSettings.sun=sk.nang;
            sk.nang.GetUniversalAdditionalLightData();
            sk.nang.shadows=LightShadows.Soft;
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Linear;
            var troi=Mat("M_TroiTramXem","HTK/Troi",null);
            troi.CopyPropertiesFromMaterial(sk.dao.vatTroi);
            // Biển hiển thị riêng để không thay kích thước hay màu biển các màn khác.
            var goc=sk.bienDao.GetComponentInChildren<MeshRenderer>();
            var nuoc=Mat("M_BienTramXem","HTK/Water",null);
            var sach=new Material(Shader.Find("HTK/Water"));
            sach.SetTexture("_Lagoon",goc.sharedMaterial.GetTexture("_Lagoon"));
            sach.SetTexture("_HeightMap",goc.sharedMaterial.GetTexture("_HeightMap"));
            EditorUtility.CopySerialized(sach,nuoc);
            nuoc.name="M_BienTramXem";
            UnityEngine.Object.DestroyImmediate(sach);
            var h=sk.dao.co.Dat.cao;
            const string path=Root+"Art/Textures/DayBienTramXem.asset";
            var day=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(!day) {
                day=new Texture2D(h.cols,h.rows,TextureFormat.RFloat,false,true);
                AssetDatabase.CreateAsset(day,path);
            }
            if(day.width!=h.cols || day.height!=h.rows) day.Reinitialize(h.cols,h.rows);
            day.wrapMode=TextureWrapMode.Clamp;
            day.filterMode=FilterMode.Bilinear;
            var data=day.GetPixelData<float>(0);
            for(int i=0;i<data.Length;i++) data[i]=h.cm[i]*.01f;
            day.Apply(false);
            nuoc.SetTexture("_DayTram",day);
            nuoc.SetVector("_VungTram",new Vector4(h.x0-h.step*.5f,h.y0-h.step*.5f,h.cols*h.step,h.rows*h.step));
            nuoc.SetFloat("_TheoCanh",1);
            var bien=Nhom("BienVaRanSanHo",xem);
            bien.localScale=new Vector3(4080,1,4080);
            bien.gameObject.AddComponent<MeshFilter>().sharedMesh=goc.GetComponent<MeshFilter>().sharedMesh;
            var mat=bien.gameObject.AddComponent<MeshRenderer>();
            mat.sharedMaterial=nuoc;
            mat.shadowCastingMode=ShadowCastingMode.Off;
            sk.bienDao.SetActive(false);
            DaoTram.NangKhiDung(sk,troi,nuoc);
            RenderSettings.fogStartDistance=76;
            RenderSettings.fogEndDistance=990;
            RenderSettings.skybox=troi;
            cam.clearFlags=CameraClearFlags.Skybox;
            cam.GetUniversalAdditionalCameraData().requiresDepthTexture=true;
            cam.backgroundColor=Hex("#bfe5f3");
            cam.fieldOfView=48;
            cam.transform.SetPositionAndRotation(Tu,Quaternion.LookRotation(Dich-Tu));
            foreach(var a in new UnityEngine.Object[]{day,nuoc,troi}) {
                EditorUtility.SetDirty(a);
                AssetDatabase.SaveAssetIfDirty(a);
            }
        }
        static void DoiTau(Transform xem)
        {
            var tau=Nhom("TauThuyen",xem);
            void Neo(string ten, float x, float z, float huong)
            {
                var t=Nhom(ten,tau);
                t.SetPositionAndRotation(new Vector3(x,0,z),Quaternion.Euler(0,huong,0));
                var model=Dat(t,Load<GameObject>("Art/Resources/TauBao/"+ten+".fbx"),t.position,huong);
                var gan=model.Find(ten+"_Gan").GetComponent<MeshRenderer>();
                var xa=model.Find(ten+"_Xa").GetComponent<MeshRenderer>();
                var lod=t.gameObject.AddComponent<LODGroup>();
                lod.SetLODs(new[]{new LOD(.105f,new Renderer[]{gan}),new LOD(.004f,new Renderer[]{xa})});
                lod.RecalculateBounds();
            }
            Neo("TauCa",-5.9f,-49.2f,176);
            Neo("TauBuon",18,-62,103);
            Neo("GheChai",-31,-48,68);
        }

        static void NhiemVu(SanKhau sk,Transform xem)
        {
            var tram=J.Doc(Load<TextAsset>("Data/loi-choi-moi.json").text)["tram"];
            var dung=tram["dung"];
            var dat=sk.dao.co.Dat.cao;
            var giay=Nhom("GiayBay",xem);
            foreach(var ma in dung["choGiay"].Khoa) {
                var a=dung["choGiay"][ma][0];
                var v=Web.T3(a[0].F,0,a[1].F);
                v.y=dat.Sample(v.x,v.z)+1.15f;
                TramKhiTuong.InGiay(Dat(giay,Prefab("GiayBay"),v,giay.childCount*54,1.7f),ma);
            }
            // Cọc nằm trong móng đã xây. Tách lớp này để bật kiểm tra khi cần.
            var moc=Nhom("MocThiCong",xem);
            foreach(var buoc in dung["buoc"]) {
                var nhom=Nhom(buoc["id"].S,moc);
                var c=buoc["coc"];
                for(int i=0;i<4;i++){
                    var v=Web.T3(c[0].F+(i%2-.5f)*c[2].F,0,c[1].F+(i/2-.5f)*c[3].F);
                    v.y=Mathf.Max(-.2f,dat.Sample(v.x,v.z));
                    Dat(nhom,Prefab("CocMoc"),v,i*40);
                }
                var a=buoc["dung_"];
                var q=Web.T3(a[0].F+1.7f,0,a[1].F-.5f);
                q.y=dat.Sample(q.x,q.z);
                Dat(nhom,Prefab("BangGo"),q,a[2].F);
            }
            moc.gameObject.SetActive(false);
            var hop=Nhom("HopChongNuoc",xem);
            void Mon(string ten,J a,float co,float dx=0,float dz=0)
            {
                var v=Web.T3(a[0].F+dx,0,a[1].F+dz);
                v.y=sk.dao.DoCao(v);
                Dat(hop,Prefab(ten),v,a[2].F,co);
            }
            var h=tram["hop"];
            foreach(var (ma,ten) in new[]{("chau-ban","MonChauBan"),("nghi-dinh","MonNghiDinh"),
                ("so-truc","MonSoTruc"),("toan-do","MonToanDo"),("den-bao","MonDenBao"),
                ("ao-mua","MonAoMua"),("am-tra","MonAmTra")})
                Mon(ten,h["cho"][ma],1.35f);
            Mon("HopChongNuoc",h["hop"],HopKin.To);
            var than=hop.GetChild(hop.childCount-1);
            Dat(than,Prefab("NapHop"),than.TransformPoint(HopKin.BanLe),0,1);
            than.GetChild(than.childCount-1).localRotation=Quaternion.Euler(-HopKin.GocMo,0,0);
        }

        /// <summary>Phần có thật trong game: đồ ở bến, đèn trong nhà. Mọi cảnh có đảo này đều gọi, để chơi từ cảnh nào cũng như nhau.</summary>
        internal static void BoSung(SanKhau sk,Camera cam)
        {
            var tram=sk.tramBao;
            // Giữ nút tên cũ cho các lệnh điều khiển chương 2.
            var cu=tram["TauHoi"];
            for(int i=cu.childCount-1;i>=0;i--) UnityEngine.Object.DestroyImmediate(cu.GetChild(i).gameObject);
            cu.gameObject.SetActive(false);
            cam.GetUniversalAdditionalCameraData().requiresDepthTexture=true;
            Ben(sk);
            Den(tram["Tram"],"DenPhongMay",new(6.2f,5.27f,-9.48f),"#FFE3B3",3.25f,5.2f);
            Den(tram["Tram"],"DenPhongTruc",new(-1.15f,5.28f,-10.1f),"#FFEBC9",3.8f,6.1f);
            Den(tram["Tram"],"DenHien",new(2,4.97f,-5.4f),"#FFD799",1.5f,3.45f);
            Den(tram["HaiDang"],"DenThap",new(26,18.28f,-24),"#FFDE90",4,4.5f);
            Den(tram["CauTau"],"DenBen",new(-9.2f,3.94f,-52.4f),"#FFCB79",2.25f,4.5f);
            sk.dao.denTram=tram["Tram"].GetComponentsInChildren<Light>();
        }

        /// <summary>Đồ xem bố cục, chỉ có trong cảnh riêng của chương 2; bấm Play là ẩn</summary>
        internal static void Dung(SanKhau sk,Camera cam)
        {
            var tram=sk.tramBao;
            var xem=Nhom("XemTram",tram.transform);
            xem.gameObject.tag="EditorOnly";
            xem.gameObject.AddComponent<XemTram>().dong=sk.dao.co;
            TroiBien(sk,cam,xem);
            DoiTau(xem);
            Physics.SyncTransforms();
            var dat=sk.dao.co.Dat.cao;
            sk.dao.nguoi.transform.SetPositionAndRotation(new(-2,dat.Sample(-2,4),4),Quaternion.Euler(0,150,0));
            sk.dao.ban.transform.SetPositionAndRotation(new(-1,dat.Sample(-1,2.4f),2.4f),Quaternion.Euler(0,-29,0));
            PrefabUtility.RecordPrefabInstancePropertyModifications(sk.dao.ban.transform);
            NhiemVu(sk,xem);
        }

        static void Nhin(Vector3 tu, Vector3 dich)
        {
            if (SceneManager.GetActiveScene().name!="Ch2_Tram48860") return;
            var view=SceneView.lastActiveSceneView;
            if(!view) return;
            Selection.activeObject=null;
            view.in2DMode=false;
            view.sceneLighting=true;
            view.showGrid=false;
            view.sceneViewState.showSkybox=true;
            view.sceneViewState.showFog=true;
            view.sceneViewState.showImageEffects=true;
            view.drawGizmos=false;
            float banKinh=Vector3.Distance(tu,dich)*Mathf.Sin(view.cameraSettings.fieldOfView*Mathf.Deg2Rad*.5f);
            view.LookAt(dich,Quaternion.LookRotation(dich-tu),banKinh,false,true);
            view.Focus();
            view.Repaint();
        }

        [MenuItem(Menu+"Khu trạm")]
        internal static void ToanCanh() => Nhin(Tu,Dich);
        [MenuItem(Menu+"Toàn đảo")]
        static void Dao() => Nhin(new(-35,75,103),new(-2,1,8));
        [MenuItem(Menu+"Bến và ba tàu")]
        static void BenTau() => Nhin(new(-20,20,-10),new(-9,1,-51));
        [MenuItem(Menu+"Mắt bão ngoài khơi")]
        static void MatBao() => Nhin(new(-22,10,28),new(5,18,-16));
        [MenuItem(Menu+"Trong nhà trạm")]
        static void Phong() => Nhin(new(2,4.3f,-6.8f),new(2,3.8f,-12));
    }
}
