using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using static HTK.EditorTools.IslandBuilder;

namespace HTK.EditorTools
{
    /// <summary>
    /// Dựng cảnh Game (vào game, sa bàn, mọi chương trừ 1B). Cảnh riêng của từng màn (CanhMan.cs) cũng dựng từ đây. Menu: Hải Trình Ký > Dựng lại cảnh.
    /// Mỗi nhóm vật là một FBX trong Art/Models/Web; tâm xoay từng vật lấy từ Data/Web/&lt;tên&gt;.vitri.json.
    /// </summary>
    public static class GameBuilder
    {
        const string Scene = Root + "Scenes/Game.unity";
        public static readonly string[] CacCanh = { "SaBan", "LaBan", "TramBao", "DungBia", "DaoXanh" };

        [MenuItem("Hải Trình Ký/Dựng lại cảnh/Cả game", false, 62)]
        public static void Build()
        {
            foreach (var d in new[] { "Art/Materials", "Scenes", "Settings" }) Directory.CreateDirectory(Root + d);
            Textures(); Models(); Dung(); AssetDatabase.SaveAssets();
        }

        static void DonCon(Transform t) { for (int i = t.childCount - 1; i >= 0; i--) UnityEngine.Object.DestroyImmediate(t.GetChild(i).gameObject); }
        static Transform TrongCay(string ten, Transform cha, float co, float xoay)
        {
            var g = ((GameObject)PrefabUtility.InstantiatePrefab(Prefab(ten), cha)).transform; foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = false; g.localRotation = Quaternion.Euler(0, xoay, 0); g.localScale = Vector3.one * co; return g;
        }
        /// <summary>Sa bàn theo bản đồ thật: đất và đảo lấy từ SaBanDat.fbx, công trình dời theo Data/sa-ban.json (Tools/dung-sa-ban.py)</summary>
        static void DatLaiSaBan(Transform nut, J p)
        {
            var n = nut.name; if (n == "DatDao") { DonCon(nut); PrefabUtility.InstantiatePrefab(Load<GameObject>("Art/Models/SaBanDat.fbx"), nut); return; } if (!n.StartsWith("CT_")) return;
            if (n.StartsWith("CT_cay") || n.StartsWith("CT_bang-vuong")) { DonCon(nut); TrongCay("CayNho", nut, .066f, n[^1] * 77); }
            var goc = J.Doc(Load<TextAsset>("Data/Web/noi-dung.json").text)["structures"]["STRUCTURES"]; var moi = J.Doc(Load<TextAsset>("Data/sa-ban.json").text)["structures"]["STRUCTURES"]; var id = n.Split("__")[0][3..];
            var a = goc.First(x => x["id"].S == id); var b = J.Gop(a, moi.First(x => x["id"].S == id)); Vector3 A(J x) => Web.T3(x["x"].F, x["y"].F, x["z"].F); nut.localPosition = A(b) + (nut.localPosition - A(a)) * b["s"].F; nut.localScale = Vector3.one * b["s"].F;
        }

        /// <summary>Trạm 48860 (Tools/dung-tram.py): thay nhà, hải đăng, cột sóng của bản web và thêm vật mới, mỗi vật một nút ở tâm xoay</summary>
        static void DatTram(Transform goc, List<Transform> ds)
        {
            foreach (var n in new[] { "TayQuay", "DenTram" }) { var t = ds.First(x => x.name == n); ds.Remove(t); UnityEngine.Object.DestroyImmediate(t.gameObject); }
            var h = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>("Art/Models/Tram48860.fbx"), goc); PrefabUtility.UnpackPrefabInstance(h, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (var v in h.GetComponentsInChildren<MeshRenderer>())
            {
                var n = v.name; var nut = ds.FirstOrDefault(x => x.name == n); if (!nut) { nut = new GameObject(n).transform; nut.SetParent(goc, false); ds.Add(nut); }
                DonCon(nut); nut.SetPositionAndRotation(v.transform.position, Quaternion.identity); v.transform.SetParent(nut, true); v.name = "Hinh"; if (n is "DayDien" or "PhongVuBieu" or "BanDien") v.shadowCastingMode = ShadowCastingMode.Off;
            }
            UnityEngine.Object.DestroyImmediate(h);
        }

        /// <summary>
        /// La bàn lúc gắn ba mảnh đồng: đúng cái la bàn trên bàn trong phòng (prefab LaBanKy), phóng cùng tỉ lệ với cả phòng quanh sa bàn. Thêm ba khe và ba mảnh rời.
        /// Chỗ khe lấy theo mẫu của artist (Tools/dung-la-ban.py in ra), cỡ khe .185 khớp với bản gắn sẵn LaBanKhe, LaBanManh.
        /// </summary>
        static Canh LapLaBan(Transform cha)
        {
            const float to = PhongLuuTru.ToSaBan * PhongBuilder.LaBanTo, khe = .185f; var goc = new GameObject("LaBan", typeof(Canh)); goc.transform.SetParent(cha, false); var c = goc.GetComponent<Canh>(); var ds = new List<Transform>();
            Transform Nut(string ten, Vector3 cho) { var t = new GameObject(ten).transform; t.SetParent(goc.transform, false); t.localPosition = cho; ds.Add(t); return t; }
            var h = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("LaBanKy"), Nut("LaBan", Vector3.zero)); h.transform.localScale = Vector3.one * to; foreach (var t in h.GetComponentsInChildren<Transform>()) if (t.name.StartsWith("LaBan_")) ds.Add(t);
            var cho = new[] { new Vector3(0, .0752f, -.103f), new Vector3(.0892f, .0752f, .0515f), new Vector3(-.0892f, .0752f, .0515f) };
            void Khoi(string ten, Transform nut) { var g = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(ten), nut); g.transform.localScale = Vector3.one * (to * khe); }
            for (int i = 0; i < 3; i++) { Khoi("KheDong" + i, Nut("LaBan_Khe" + i, cho[i] * to)); Khoi("ManhDong" + i, Nut("LaBan_Manh" + i, new((1 - i) * .56f, .03f, 1.44f))); }
            c.vat = ds.ToArray(); return c;
        }
        /// <summary>Đặt FBX rồi gắn mỗi vật vào một nút rỗng ở đúng tâm xoay, để script xoay và dời được</summary>
        static Canh Canh(string ten, Transform cha)
        {
            var goc = new GameObject(ten, typeof(Canh)); goc.transform.SetParent(cha, false); var c = goc.GetComponent<Canh>();
            var fbx = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>($"Art/Models/Web/{ten}.fbx")); PrefabUtility.UnpackPrefabInstance(fbx, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            var con = fbx.GetComponentsInChildren<Transform>().Skip(1).ToDictionary(t => t.name, t => t); var ds = new List<Transform>();
            foreach (var p in J.Doc(Load<TextAsset>($"Data/Web/{ten}.vitri.json").text)["parts"])
            {
                var n = p["ten"].S; if (ten == "SaBan" && n == "Phong") continue; // căn phòng của bản web: sa bàn nằm trong Phòng Lưu trữ (PhongBuilder)
                var nut = new GameObject(n).transform; nut.SetParent(goc.transform, false); var q = p["quat"];
                nut.SetLocalPositionAndRotation(Web.T3(p["pos"][0].F, p["pos"][1].F, p["pos"][2].F), new Quaternion(q[0].F, -q[1].F, -q[2].F, q[3].F));
                if (con.TryGetValue(n, out var v)) { v.SetParent(nut, true); v.name = "Hinh"; }
                if (ten == "SaBan") DatLaiSaBan(nut, p);
                if (n == "Cay" && ten != "TramBao")
                {
                    // Bụi, hoa, cỏ, đá: bỏ khối của bản web, dùng khối của Tools/dung-co-da.py
                    DonCon(nut); var cc = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>($"Art/Models/CoCay{ten}.fbx"), goc.transform); cc.transform.SetParent(nut, true); foreach (var r in cc.GetComponentsInChildren<Renderer>()) if (r.name != "BuiDa") r.shadowCastingMode = ShadowCastingMode.Off;
                    int k = 0; foreach (var c1 in J.Doc(Load<TextAsset>($"Data/Web/{ten}.cay.json").text)["cay"]) { var g = TrongCay(c1["m"].S == "CayPhongBa" && k % 2 == 1 ? "CayPhongBa2" : c1["m"].S, nut, c1["s"].F, k++ * 77); g.localPosition = Web.T3(c1["x"].F, c1["y"].F, c1["z"].F); }
                }
                if (ten == "DaoXanh" && n is "DX_-2_8" or "DX_4_12" or "DX_-8_12") { DonCon(nut); TrongCay("CayBangVuong", nut, .68f, n.Length * 50); }
                ds.Add(nut);
            }
            if (ten == "TramBao") DatTram(goc.transform, ds);
            UnityEngine.Object.DestroyImmediate(fbx); c.vat = ds.ToArray(); return c;
        }
        static Mesh Luoi(string ten, int n, int m, float w, float d)
        {
            var path = Root + $"Art/Models/{ten}.asset"; var old = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (old) return old;
            var v = new List<Vector3>(); var t = new List<int>();
            for (int j = 0; j <= m; j++) for (int i = 0; i <= n; i++) v.Add(new((i / (float)n - .5f) * w, 0, (j / (float)m - .5f) * d));
            for (int j = 0; j < m; j++) for (int i = 0; i < n; i++) { int a = j * (n + 1) + i; t.AddRange(new[] { a, a + n + 1, a + 1, a + 1, a + n + 1, a + n + 2 }); }
            var g = new Mesh { name = ten, indexFormat = IndexFormat.UInt32 }; g.SetVertices(v); g.SetTriangles(t, 0); g.RecalculateNormals(); g.RecalculateBounds(); AssetDatabase.CreateAsset(g, path); return g;
        }
        /// <summary>Mặt biển hải trình: ghi đè vào file lưới cũ để cảnh đã dựng khỏi phải gắn lại</summary>
        internal static Mesh LuoiSong()
        {
            var path = Root + "Art/Models/LuoiBienHaiTrinh.asset"; var moi = SongBien.Luoi(); moi.name = "LuoiBienHaiTrinh"; var g = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (!g) { AssetDatabase.CreateAsset(moi, path); return moi; } if (g.vertexCount == moi.vertexCount) return g;
            g.Clear(); g.indexFormat = IndexFormat.UInt16; g.vertices = moi.vertices; g.triangles = moi.triangles; g.bounds = moi.bounds; EditorUtility.SetDirty(g); AssetDatabase.SaveAssetIfDirty(g); return g;
        }
        static MeshRenderer Tam(string ten, Transform cha, Mesh m, Material vl) { var g = new GameObject(ten, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(cha, false); g.GetComponent<MeshFilter>().sharedMesh = m; var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = vl; r.shadowCastingMode = ShadowCastingMode.Off; return r; }

        [MenuItem("Hải Trình Ký/Dựng lại cảnh/Cả game (nhanh, không nhập lại FBX và ảnh)", false, 63)]
        public static void Dung() => DungCanh(null);

        /// <summary>man: dựng cảnh riêng của một màn; null: cảnh Game của cả trò chơi. Hai loại giống nhau lúc chơi, chỉ khác nhóm vật bày ra khi chưa bấm Play.</summary>
        internal static void DungCanh(CanhMan.Man man)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var canh = new GameObject("Canh").transform; var ds = CacCanh.ToDictionary(x => x, x => x == "LaBan" ? LapLaBan(canh) : Canh(x, canh));

            // Giữ chỉnh sửa của artist ở cấp tâm xoay, trước khi dựng collider.
            foreach (string ten in new[] { "MayPhat", "BanhDa" })
                ds["TramBao"][ten].localPosition += new Vector3(.66f,0,-1.126f);

            // Biển sa bàn
            var bien = Tam("Bien", ds["SaBan"].transform, Luoi("LuoiSaBan", 128, 128, 8, 8), Mat("M_SaBanBien", "HTK/SaBanBien", m => { m.SetTexture("_Field", Load<Texture2D>("Art/Textures/T_SaBanBien.png")); m.SetTexture("_Day", Load<Texture2D>("Art/Textures/T_SaBanDay.png")); m.SetTexture("_Paper", Load<Texture2D>("Art/Textures/T_GiayDo.png")); }));
            bien.transform.localPosition = Vector3.up * .1f;

            // Hải trình: phao cờ, rạn đá, cồn cát là khuôn để nhân ra
            var ht = Canh("HaiTrinh", canh);
            var bht = Tam("BienHaiTrinh", ht.transform, LuoiSong(), Mat("M_BienHaiTrinh", "HTK/BienHaiTrinh", null));
            var ghe = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("GheBau"), ht.transform); ghe.name = "Ghe";

            // Biển quanh các đảo cận cảnh dùng chung vật liệu biển của 1B
            var dao = new GameObject("BienDao"); dao.transform.SetParent(canh, false); var bd = Tam("MatBien", dao.transform, Resources.GetBuiltinResource<Mesh>("Plane.fbx"), Mat("M_Bien", "HTK/Water", null)); bd.transform.localScale = new Vector3(340, 1, 340);

            // Nắng, máy quay
            var sun = new GameObject("MatTroi", typeof(Light)).GetComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.transform.SetParent(canh, false); RenderSettings.sun = sun; RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 200; RenderSettings.fogEndDistance = 900;
            var cam = new GameObject("MayQuay", typeof(Camera), typeof(AudioListener), typeof(MayQuay)) { tag = "MainCamera" }; var c = cam.GetComponent<Camera>(); c.nearClipPlane = .1f; c.farClipPlane = 3500; c.clearFlags = CameraClearFlags.SolidColor;
            var cd = c.GetUniversalAdditionalCameraData(); cd.renderPostProcessing = true;
            var prof = Load<VolumeProfile>("Settings/HauKy_Game.asset");
            if (!prof)
            {
                prof = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(prof, Root + "Settings/HauKy_Game.asset");
                T Add<T>() where T : VolumeComponent { var x = prof.Add<T>(true); x.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(x, prof); return x; }
                Add<Tonemapping>().mode.value = TonemappingMode.Neutral; var bl = Add<Bloom>(); bl.threshold.value = .95f; bl.intensity.value = .3f; bl.scatter.value = .6f; var vg = Add<Vignette>(); vg.intensity.value = .24f; vg.smoothness.value = .5f; EditorUtility.SetDirty(prof);
            }
            var vol = new GameObject("HauKy", typeof(Volume)).GetComponent<Volume>(); vol.isGlobal = true; vol.sharedProfile = prof;
            // Làm mờ cảnh 3D sau các tờ giấy phải đọc; SanKhau bật tắt
            var pm = Load<VolumeProfile>("Settings/MoNen_Game.asset");
            if (!pm)
            {
                pm = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(pm, Root + "Settings/MoNen_Game.asset"); var df = pm.Add<DepthOfField>(true); df.name = "DepthOfField"; AssetDatabase.AddObjectToAsset(df, pm);
                df.mode.value = DepthOfFieldMode.Bokeh; df.focusDistance.value = .1f; df.focalLength.value = 300; df.aperture.value = 1; df.bladeCount.value = 8; EditorUtility.SetDirty(pm);
            }
            var moNen = new GameObject("MoNen", typeof(Volume)).GetComponent<Volume>(); moNen.isGlobal = true; moNen.priority = 10; moNen.sharedProfile = pm; moNen.enabled = false;
            if (man == null) QualitySettings.renderPipeline = Load<UniversalRenderPipelineAsset>("Settings/HTK_RP.asset");

            // Sân khấu
            var sk = new GameObject("SanKhau", typeof(SanKhau)).GetComponent<SanKhau>(); sk.saBan = ds["SaBan"]; sk.laBan = ds["LaBan"]; sk.tramBao = ds["TramBao"]; sk.dungBia = ds["DungBia"]; sk.daoXanh = ds["DaoXanh"]; sk.haiTrinh = ht; sk.bienDao = dao;
            sk.may = cam.GetComponent<MayQuay>(); sk.nang = sun; sk.bien = bien; sk.bienHaiTrinh = bht; sk.mo = moNen; sk.doDao = new[] { "CayPhongBa", "CayPhongBa2", "CayBangVuong", "LeuTiepTe", "ThuyenThung", "ChumNuoc", "CaiThuyen", "ThucTapSinh", "ThuyThuHocViec", "GiayBay", "HopChongNuoc", "NapHop", "KhoaHop", "MonChauBan", "MonNghiDinh", "MonSoTruc", "MonToanDo", "MonDenBao", "MonAoMua", "MonAmTra", "CocMoc", "BangGo", "DaoLon", "DaoNho", "ConCat", "DaoHoangSa", "RuongGo", "NapRuong", "ConChan", "SoHaiTrinh", "SoNoi0", "SoNoi2" }.Select(Prefab).ToArray(); sk.ghe = ghe.transform;
            sk.haiDangTia = null;
            sk.vatSang = Mat("M_Sang", "HTK/Sang", null); sk.vatLieu = Mat("M_MauDinh", "HTK/Stylized", null);
            sk.vatMo = Mat("M_SangMo", "HTK/Sang", m => { m.SetFloat("_Src", (float)BlendMode.SrcAlpha); m.SetFloat("_Dst", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.renderQueue = (int)RenderQueue.Transparent; m.SetOverrideTag("RenderType", "Transparent"); });

            sk.vatQuang = Mat("M_HaoQuang", "HTK/HaoQuang", null); sk.vatMatCat = Mat("M_MatCat", "HTK/MatCat", m => m.SetTexture("_Strokes", Load<Texture2D>("Art/Textures/T_NetSong.png"))); Material GiayVe(string ten, string anh) => Mat(ten, "HTK/Stylized", m => { m.SetTexture("_BaseMap", Load<Texture2D>($"Art/Textures/{anh}.png")); m.SetFloat("_Cull", 2); m.SetFloat("_Net", .15f); }); sk.vatHaiDo = GiayVe("M_HaiDo", "T_HaiDo"); sk.vatTrangGhi = GiayVe("M_TrangGhi", "T_TrangGhi"); sk.vatToanDo = GiayVe("M_ToanDo", "T_ToanDo"); sk.anhToanDoXong = Load<Texture2D>("Art/Textures/T_ToanDoXong.png");
            sk.vatDayCat = Mat("M_DayCat", "HTK/DayCat", m => m.SetTexture("_Strokes", Load<Texture2D>("Art/Textures/T_NetSong.png")));

            sk.phong = PhongBuilder.Dung(canh); sk.dao = DaoBuilder.Dung(ds["TramBao"], c); TramDayDu.BoSung(sk, c);

            // Âm thanh
            AudioClip[] Clips(string f) => AssetDatabase.FindAssets("t:AudioClip", new[] { Root + f }).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<AudioClip>).ToArray();
            var au = new GameObject("AmThanh", typeof(GameAudio)).GetComponent<GameAudio>(); au.voices = Clips("Audio/Voice/Web"); au.sfx = Clips("Audio/Sfx"); au.seaVolume = 0;

            // Điều phối và giao diện
            var g = new GameObject("DieuPhoi", typeof(UIDocument), typeof(Game)); g.GetComponent<UIDocument>().panelSettings = ChuDuPhong.Gan(Load<PanelSettings>("Settings/GiaoDien.asset")); var game = g.GetComponent<Game>();
            game.noiDung = Load<TextAsset>("Data/Web/noi-dung.json"); game.chuChuong = Load<TextAsset>("Data/chu-chuong.json"); game.loiChoi = Load<TextAsset>("Data/loi-choi-moi.json"); game.banDo = Load<TextAsset>("Data/sa-ban.json"); game.kieu = Load<StyleSheet>("UI/Game.uss"); game.sanKhau = sk; game.am = au;
            game.anh = AssetDatabase.FindAssets("t:Texture2D", new[] { Root + "UI/Web" }).Select(AssetDatabase.GUIDToAssetPath).Where(p => !p.Contains("/boi-canh/") && !p.Contains("/vao-game/")) /* tranh nền của bản web, ở đây đã có cảnh 3D */.Select(AssetDatabase.LoadAssetAtPath<Texture2D>).ToArray();
            game.anhTen = game.anh.Select(t => AssetDatabase.GetAssetPath(t)[(Root + "UI/Web/").Length..^4]).ToArray();

            if (man != null) { CanhMan.Bay(man, sk, c); if (!EditorSceneManager.SaveScene(scene, man.Duong)) throw new IOException("Không lưu được " + man.Duong); Debug.Log($"[HTK] Đã dựng {man.Duong}. Bấm Play để chơi thử."); return; }
            EditorSceneManager.SaveScene(scene, Scene);
            var list = EditorBuildSettings.scenes.Where(s => s.path != Scene).ToList(); list.Insert(0, new EditorBuildSettingsScene(Scene, true)); EditorBuildSettings.scenes = list.ToArray();
            Debug.Log($"[HTK] Đã dựng {Scene}.");
        }
    }
}
