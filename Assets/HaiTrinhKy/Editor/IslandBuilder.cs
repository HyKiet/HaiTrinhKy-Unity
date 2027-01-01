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

namespace HTK.EditorTools
{
    /// <summary>
    /// Dựng cảnh 1B từ các file trong Art, Data, Audio, UI. Menu: Hải Trình Ký > Dựng lại cảnh > Chương 1B.
    /// Prefab và vật liệu đã có thì GIỮ NGUYÊN, nên artist sửa prefab xong dựng lại cảnh vẫn không mất.
    /// </summary>
    public static class IslandBuilder
    {
        internal const string Root = "Assets/HaiTrinhKy/", Scene = Root + "Scenes/Ch1B_DaoHoangSa.unity";
        [Serializable] internal class Item { public string m; public float[] p, f, u, s; }
        [Serializable] class Items { public Item[] items; }
        internal static Vector3 V(float[] a) => new(a[0], a[1], a[2]);
        internal static T Load<T>(string p) where T : UnityEngine.Object => AssetDatabase.LoadAssetAtPath<T>(Root + p);
        internal static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
        static readonly HashSet<string> Rigged = new() { "CaiThuyen", "PhamHuuNhat", "ThuyThu", "ThucTapSinh", "DaiDienPhanBien", "KyThuatVien", "ThuyThuHocViec", "KyThuatVienKhiTuong" }, Plants = new() { "CayPhongBa", "CayPhongBa2", "CayBangVuong", "CoCat", "MuongBien", "CayCon", "BuiRam" };

        [MenuItem("Hải Trình Ký/Dựng lại cảnh/Chương 1B - Đảo Hoàng Sa", false, 42)]
        public static void Build()
        {
            foreach (var d in new[] { "Art/Materials", "Art/Prefabs", "Scenes", "Settings" }) Directory.CreateDirectory(Root + d);
            Textures(); Models(); Scene1B(); AssetDatabase.SaveAssets();
        }

        internal static void Textures()
        {
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { Root + "Art/Textures", Root + "UI" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(g); if (AssetImporter.GetAtPath(path) is not TextureImporter t || t.userData == "htk") continue;
                // Ảnh chứa số liệu cho shader (độ sâu, vân giấy, nét sóng), không phải màu
                bool so = path.Contains("T_SaBan") || path.Contains("T_GiayDo") || path.Contains("T_NetSong") || path.Contains("T_SongNuoc") || path.Contains("T_NetCo") || path.Contains("T_MayVe") || path.Contains("T_MayTroi") || path.Contains("T_DaoTram"); if (so) t.sRGBTexture = false;
                if (path.Contains("T_La.png")) { t.alphaIsTransparency = t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .4f; t.wrapMode = TextureWrapMode.Clamp; }
                if (path.Contains("T_SaBan")) { t.alphaIsTransparency = false; t.wrapMode = TextureWrapMode.Clamp; t.textureCompression = TextureImporterCompression.Uncompressed; }
                if (path.Contains("T_SongNuoc")) { t.alphaIsTransparency = false; t.textureCompression = TextureImporterCompression.CompressedHQ; }
                if (path.Contains("T_TroiBien")) t.textureCompression = TextureImporterCompression.CompressedHQ;
                if (path.Contains("T_LaTan") || path.Contains("T_LaTron") || path.Contains("T_CoHoa")) { t.alphaIsTransparency = t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .4f; t.wrapMode = TextureWrapMode.Clamp; }
                if (path.Contains("T_MayTroi") || path.Contains("T_DaoTram")) { t.alphaIsTransparency = false; t.textureCompression = TextureImporterCompression.CompressedHQ; }
                if (path.Contains("T_TrangSo")) { t.alphaIsTransparency = false; t.npotScale = TextureImporterNPOTScale.None; t.wrapMode = TextureWrapMode.Clamp; t.textureCompression = TextureImporterCompression.CompressedHQ; } // kênh A là phần biển trong tranh
                bool ui = path.Contains("/UI/"); t.userData = "htk"; t.maxTextureSize = CoToiDa(path); t.mipmapEnabled = !ui; t.anisoLevel = ui ? 1 : 8;
                if (ui) { t.npotScale = TextureImporterNPOTScale.None; t.alphaIsTransparency = true; t.wrapMode = TextureWrapMode.Clamp; t.textureCompression = TextureImporterCompression.CompressedHQ; }
                if (path.Contains("T_DaoTram")) t.wrapMode = TextureWrapMode.Clamp; if (path.Contains("T_MayTroi")) { t.wrapModeU = TextureWrapMode.Repeat; t.wrapModeV = TextureWrapMode.Clamp; }
                else if (path.Contains("T_Lagoon") || path.Contains("T_May")) { t.wrapMode = TextureWrapMode.Clamp; t.textureCompression = TextureImporterCompression.CompressedHQ; }
                t.SaveAndReimport();
            }
            // Ảnh nét cọ, ảnh sóng gắn thẳng vào shader, mọi vật liệu dùng chung
            void Gan(string shader, string o, string anh) { var sh = (ShaderImporter)AssetImporter.GetAtPath(Root + $"Shaders/{shader}.shader"); var a = Load<Texture2D>($"Art/Textures/{anh}.png"); if (sh.GetNonModifiableTexture(o) == a) return; sh.SetNonModifiableTextures(new[] { o }, new Texture[] { a }); sh.SaveAndReimport(); }
            Gan("HTKStylized", "_NetCo", "T_NetCo"); Gan("HTKBienHaiTrinh", "_Song", "T_SongNuoc"); Gan("HTKWater", "_Song", "T_SongNuoc"); Gan("HTKTrangSo", "_Song", "T_SongNuoc"); Gan("HTKDayCat", "_Song", "T_SongNuoc"); Gan("HTKMatCat", "_Song", "T_SongNuoc"); Gan("Resources/HTKSongPhu", "_Song", "T_SongNuoc");
        }
        /// <summary>Cạnh dài nhất của ảnh (góp ý E8). Ảnh có chữ phải đọc sát, bầu trời trải cả vòng và mặt đất cả đảo thì được lớn hơn 1024.</summary>
        internal static int CoToiDa(string path) => path.Contains("/UI/") ? 2048 : System.Text.RegularExpressions.Regex.IsMatch(path, "T_(HaiDo|ToanDo|BanDo1838|CocGo|May|Cat|Lagoon|WebSaBan)") ? 2048 : 1024;
        internal static Material Mat(string name, string shader, Action<Material> set)
        {
            var path = Root + $"Art/Materials/{name}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m) return m;
            m = new Material(Shader.Find(shader)); if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0); set?.Invoke(m); m.enableInstancing = true; AssetDatabase.CreateAsset(m, path); return m;
        }
        /// <summary>Vật liệu cho từng ô trong FBX: tên ô trùng tên ảnh trong Art/Textures, "VC" = chỉ dùng màu đỉnh</summary>
        static Material Slot(string model, string slot)
        {
            if (model == "VomTroi") return Mat("M_Troi", "HTK/Unlit", m => m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/T_May.png")));
            // LA = tán lá (Tools/dung-cay.py). Vật xuất từ bản web: SANG = tự sáng, S_/L_ + tên ảnh = tự sáng / nhận nắng có ảnh
            if (slot == "LA") return Mat("M_La", "HTK/La", m => m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/T_La.png")));
            if (slot == "LA_NHO") return Mat("M_LaSaBan", "HTK/La", m => { m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/T_La.png")); m.SetFloat("_Gio", 0); m.SetFloat("_TanGan", 0); m.SetFloat("_LoangCay", 0); m.SetFloat("_LoangCum", 1); });
            if (slot == "LA_BUI") return Mat("M_LaBui", "HTK/La", m => { m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/T_La.png")); m.SetFloat("_LoangCay", 0); m.SetFloat("_LoangCum", 1); });
            if (slot == "CO") return Mat("M_Co", "HTK/La", m => { m.SetFloat("_LoangCay", 0); m.SetFloat("_LoangCum", 1); m.SetFloat("_Gio", .16f); m.SetFloat("_Xuyen", .3f); m.SetColor("_Sang1", Hex("#D9E26E")); m.SetColor("_Toi1", Hex("#8FA544")); m.SetColor("_Sang2", Hex("#B4D65E")); m.SetColor("_Toi2", Hex("#7C9C44")); });
            // Đảo chương 2 (Tools/nhap-cay-co.py, dung-dao-tram.py): cây tán xanh lam đậm, cây tròn, bụi hoa, đá rêu, mặt đất
            if (slot is "LA_TAN" or "LA_TRON" or "LA_HOA") return Mat("M_" + slot, "HTK/La", m =>
            {
                m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/" + (slot == "LA_TAN" ? "T_LaTan" : slot == "LA_TRON" ? "T_LaTron" : "T_CoHoa") + ".png")); m.SetFloat("_Gio", .05f); if (slot == "LA_HOA") m.SetColor("_Hoa", Hex("#FF8FB0"));
                bool tan = slot == "LA_TAN"; m.SetColor("_Sang1", Hex(tan ? "#6DB262" : "#8CC65A")); m.SetColor("_Toi1", Hex(tan ? "#1C5E38" : "#236B3C")); m.SetColor("_Sang2", Hex(tan ? "#4A9C58" : "#62B25C")); m.SetColor("_Toi2", Hex(tan ? "#16503A" : "#1A5E40"));
            });
            if (slot == "DAT_DAO") return Mat("M_DatDao", "HTK/DatDao", m => { m.SetTexture("_MatNa", Load<Texture2D>("Art/Textures/T_DaoTram.png")); m.SetTexture("_NetCo", Load<Texture2D>("Art/Textures/T_NetCo.png")); });
            if (slot is "CO_DAY" or "CO_HOA") return Mat("M_MauDinh", "HTK/Stylized", null); // chỉ mượn lưới, DongCo.cs vẽ bằng vật liệu riêng
            if (slot == "KINH") return PhongBuilder.Kinh(); if (slot.StartsWith("X_")) return PhongBuilder.VatLieuBlender(slot[2..]);
            if (slot == "SO") return Mat("M_SoSang", "HTK/SoSang", null);
            if (slot == "SANG") return Mat("M_Sang", "HTK/Sang", null);
            if (slot.StartsWith("S_T_")) return Mat("M_Sang" + slot[4..], "HTK/Sang", m => m.SetTexture("_BaseMap", Load<Texture2D>($"Art/Textures/{slot[2..]}.png")));
            if (slot.StartsWith("L_T_")) slot = slot[2..];
            if (slot == "VC") return Plants.Contains(model)
                ? Mat("M_CayLa", "HTK/Stylized", m => { m.SetFloat("_Wind", .07f); m.SetFloat("_WindFrom", .4f); m.SetFloat("_Rim", .1f); })
                : Mat("M_MauDinh", "HTK/Stylized", null);
            var tex = Load<Texture2D>($"Art/Textures/{slot}.png");
            return Mat("M_" + slot.Replace("T_", ""), "HTK/Stylized", m =>
            {
                m.SetTexture("_BaseMap", tex); if (slot == "T_Cat") { m.SetFloat("_FlatUp", 1); m.EnableKeyword("_FLATUP"); m.SetFloat("_Rim", 0); }
            });
        }
        internal static void Models()
        {
            foreach (var g in AssetDatabase.FindAssets("t:Model", new[] { Root + "Art/Models" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(g); var name = Path.GetFileNameWithoutExtension(path); var im = (ModelImporter)AssetImporter.GetAtPath(path);
                if (im.userData != "htk3")
                {
                    im.userData = "htk3"; im.bakeAxisConversion = false; im.importCameras = im.importLights = im.importBlendShapes = im.importAnimation = false;
                    im.animationType = Rigged.Contains(name) ? ModelImporterAnimationType.Generic : ModelImporterAnimationType.None; im.avatarSetup = ModelImporterAvatarSetup.NoAvatar; im.optimizeGameObjects = false; im.importNormals = ModelImporterNormals.Import; im.importTangents = ModelImporterTangents.None;
                    im.isReadable = name is "DiaHinh" or "DaoLon" or "DaoNho" or "ConCat"; im.indexFormat = ModelImporterIndexFormat.Auto; im.SaveAndReimport();
                }
                var slots = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>().Select(m => m.name).ToList(); bool dirty = false; var map = im.GetExternalObjectMap();
                foreach (var s in slots) { var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), s); if (map.ContainsKey(id)) continue; im.AddRemap(id, Slot(name, s)); dirty = true; }
                if (dirty) im.SaveAndReimport();
            }
        }
        static Bounds BoundsOf(GameObject g) { var r = g.GetComponentsInChildren<Renderer>(); var b = r[0].bounds; foreach (var x in r) b.Encapsulate(x.bounds); return b; }
        /// <summary>Mỗi model một prefab: gốc rỗng (giữ vị trí, va chạm) + model con. Thay hình = thay model con.</summary>
        public static GameObject Prefab(string name)
        {
            var path = Root + $"Art/Prefabs/{name}.prefab"; var p = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (p) return p; if (DaoBienBuilder.Ten.Contains(name)) return DaoBienBuilder.Dung(name);
            var g = new GameObject(name); var m = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>($"Art/Models/{name}.fbx") ?? Load<GameObject>($"Art/Models/ThienNhien/{name}.fbx"), g.transform); m.name = "Model";
            m.transform.localPosition = Vector3.zero;
            var b = BoundsOf(g); void Box(float k) { var c = g.AddComponent<BoxCollider>(); c.center = b.center; c.size = new Vector3(b.size.x * k, b.size.y, b.size.z * k); }
            void Pole(float r) { var c = g.AddComponent<CapsuleCollider>(); c.radius = r; c.height = Mathf.Max(2, b.size.y); c.center = Vector3.up * c.height / 2; }
            switch (name)
            {
                case "DiaHinh": foreach (var f in g.GetComponentsInChildren<MeshFilter>()) f.gameObject.AddComponent<MeshCollider>(); break;
                case "Mieu": Box(.86f); break;
                case "BinhPhong": case "BiaDa": case "LeuTiepTe": case "LeuChiDu": case "DongGo": case "BepDa": case "ThungGo": Box(.9f); break;
                case "GiengDa": Pole(.95f); break;
                case "MieuCo": Box(.8f); break;
                case "ThuyenThung": Box(.8f); break;
                case "ChumNuoc": Pole(b.extents.x * .9f); break;
                case "CayTan1": case "CayTan2": case "CayTan3": case "CayTron1": case "CayTron2": case "CayTron3": Pole(.42f); break;
                case "DaReu1": case "DaReu2": case "DaReu3": foreach (var f in g.GetComponentsInChildren<MeshFilter>()) f.gameObject.AddComponent<MeshCollider>(); break;
                case "CayPhongBa": case "CayPhongBa2": case "CayBangVuong": Pole(.35f); break;
                case "CocGo": Pole(.11f); break;
                case "HaiAu": g.AddComponent<HaiAu>(); break;
                case "CaiThuyen": case "PhamHuuNhat": Pole(.32f); break;
            }
            if (name is "Tham" or "VomTroi" or "DiaHinh" or "SanHo" or "CoCat" or "MuongBien") foreach (var r in g.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            p = PrefabUtility.SaveAsPrefabAsset(g, path); UnityEngine.Object.DestroyImmediate(g); return p;
        }

        // ---------- Phần đảo dùng chung: cảnh 1B và bến cuối hải trình phải là cùng một hòn đảo ----------
        internal static Item[] Vat1B() => JsonUtility.FromJson<Items>(Load<TextAsset>("Data/Ch1B/ch1b_vitri.json").text).items;
        /// <summary>Chỗ ghe đậu, chân cầu gỗ trên cát, chỗ bước lên mạn ghe</summary>
        internal static (Matrix4x4 ghe, Vector3 dock, Vector3 deck) Ben(Item[] items) { var g = items.First(i => i.m == "GheBau"); var ghe = Matrix4x4.TRS(V(g.p), Quaternion.LookRotation(V(g.f)), Vector3.one); var deck = ghe.MultiplyPoint3x4(new(0, 1.3f, -2.02f)); return (ghe, new(deck.x, .24f, 34), deck); }
        /// <summary>Bỏ những cây chắn chỗ vung vồ ở các cọc và lối ra cầu gỗ</summary>
        internal static bool BoCay(Item x, IslandContent c, Vector3 dock) { var p = V(x.p); return x.m.StartsWith("Cay") && (p.z > 28 && p.z < 39 && p.x < dock.x + 3 && p.x > dock.x - 12 || c.StakeSlots().Any(s => Vector2.Distance(new(p.x, p.z), new(s.Pos.x, s.Pos.z)) < 3.1f)); }
        internal static DongCo DongCo1B(Transform cha)
        {
            var co = new GameObject("DongCo", typeof(DongCo)).GetComponent<DongCo>(); co.transform.SetParent(cha, false); co.so = Load<TextAsset>("Data/Ch1B/dong-co-1b.bytes"); co.loai = new[] { DaoBuilder.CoDay(.36f, 80, .26f, .46f) }; // cồn cát 1836: cỏ thấp, thưa, không hoa
            co.rieng = new() { bat = true, ngon = Hex("#B4C564"), kho = Hex("#D6CB74"), goc = Hex("#6F9650"), phuongGio = 60, manhGio = .42f }; return co;
        }

        static void Scene1B()
        {
            var content = IslandContent.Load(Load<TextAsset>("Data/Ch1B/ch1b.json")); var items = JsonUtility.FromJson<Items>(Load<TextAsset>("Data/Ch1B/ch1b_vitri.json").text).items;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Transform Group(string n) { var t = new GameObject(n).transform; return t; }
            Transform env = Group("MoiTruong"), props = Group("VatThe"), plants = Group("CayCoi"), people = Group("NhanVat"), game = Group("TroChoi");
            GameObject Put(Item x, Transform parent)
            {
                var g = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(x.m), parent); g.transform.SetPositionAndRotation(V(x.p), Quaternion.LookRotation(V(x.f), V(x.u))); g.transform.localScale = V(x.s); return g;
            }
            var (ghe0, dock, deck) = Ben(items);
            var made = new Dictionary<string, List<GameObject>>();
            foreach (var x in items)
            {
                if (x.m is "CoCat" or "MuongBien") continue; // cỏ và hoa do DongCo rải, xem dưới
                bool tree = x.m.StartsWith("Cay"); if (BoCay(x, content, dock)) continue;
                var parent = tree || Plants.Contains(x.m) ? plants : Rigged.Contains(x.m) ? people : x.m is "DiaHinh" or "SanHo" or "VomTroi" ? env : props;
                if (!made.TryGetValue(x.m, out var l)) made[x.m] = l = new(); if (x.m == "CayPhongBa" && l.Count % 2 == 1) x.m = "CayPhongBa2"; l.Add(Put(x, parent));
            }
            foreach (var g in made["VomTroi"]) g.transform.localScale = Vector3.one;

            // Vài mảng cỏ thấp: cùng hệ với đảo chương 2, mặt nạ do Tools/dung-dong-co.py đọc từ T_Cat (Tools/ve-cat-1b.py vẽ)
            var co = DongCo1B(plants);
            var xem = new GameObject("XemDongCo", typeof(XemDongCo)) { tag = "EditorOnly" }; xem.transform.SetParent(co.transform); xem.GetComponent<XemDongCo>().dong = co;

            // Nắng, trời, sương
            var sunDir = new Vector3(.7788f, 0, .6054f).normalized * Mathf.Cos(34 * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(34 * Mathf.Deg2Rad);
            var sun = new GameObject("MatTroi", typeof(Light)).GetComponent<Light>(); sun.transform.SetParent(env); sun.type = LightType.Directional; sun.transform.rotation = Quaternion.LookRotation(-sunDir);
            sun.color = Hex("#FFEBCB"); sun.intensity = 1.12f; sun.shadows = LightShadows.Soft; sun.shadowStrength = 1; RenderSettings.sun = sun; RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Hex("#B9DCF2"); RenderSettings.ambientEquatorColor = Hex("#C6D3DC"); RenderSettings.ambientGroundColor = Hex("#CDB795");
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Hex("#BFE6EE"); RenderSettings.fogStartDistance = 220; RenderSettings.fogEndDistance = 1500;

            // Biển
            var h = content.height; int w = 280, d = 220; var tex = Load<Texture2D>("Art/Textures/DoCao.asset");
            if (!tex)
            {
                tex = new Texture2D(w, d, TextureFormat.RHalf, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; var px = new Color[w * d];
                for (int j = 0; j < d; j++) for (int i = 0; i < w; i++) px[j * w + i] = new Color(h.Sample((i + .5f) / w * 280 - 140, (j + .5f) / d * 220 - 110), 0, 0);
                tex.SetPixels(px); tex.Apply(); AssetDatabase.CreateAsset(tex, Root + "Art/Textures/DoCao.asset");
            }
            var sea = GameObject.CreatePrimitive(PrimitiveType.Plane); sea.name = "MatBien"; UnityEngine.Object.DestroyImmediate(sea.GetComponent<Collider>()); sea.transform.SetParent(env); sea.transform.localScale = new Vector3(340, 1, 340);
            var seaR = sea.GetComponent<MeshRenderer>(); seaR.shadowCastingMode = ShadowCastingMode.Off;
            seaR.sharedMaterial = Mat("M_Bien", "HTK/Water", m => { m.SetTexture("_Lagoon", Load<Texture2D>("Art/Textures/T_Lagoon.png")); m.SetTexture("_HeightMap", tex); m.SetVector("_SunDir", sunDir); });

            ((GameObject)PrefabUtility.InstantiatePrefab(Prefab("CauGo"), props)).transform.position = dock;

            // Hậu kỳ
            var prof = Load<VolumeProfile>("Settings/HauKy_1B.asset");
            if (!prof)
            {
                prof = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(prof, Root + "Settings/HauKy_1B.asset");
                T Add<T>() where T : VolumeComponent { var c = prof.Add<T>(true); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, prof); return c; }
                var tm = Add<Tonemapping>(); tm.mode.value = TonemappingMode.Neutral; var bl = Add<Bloom>(); bl.threshold.value = 1.0f; bl.intensity.value = .25f; bl.scatter.value = .6f;
                var ca = Add<ColorAdjustments>(); ca.postExposure.value = .12f; ca.contrast.value = 8; ca.saturation.value = 8; var vg = Add<Vignette>(); vg.intensity.value = .16f; vg.smoothness.value = .5f; EditorUtility.SetDirty(prof);
            }
            var vol = new GameObject("HauKy", typeof(Volume)).GetComponent<Volume>(); vol.transform.SetParent(env); vol.isGlobal = true; vol.sharedProfile = prof;
            var rp = Load<UniversalRenderPipelineAsset>("Settings/HTK_RP.asset");
            if (!rp)
            {
                AssetDatabase.CopyAsset("Assets/Settings/PC_RPAsset.asset", Root + "Settings/HTK_RP.asset"); rp = Load<UniversalRenderPipelineAsset>("Settings/HTK_RP.asset");
                rp.shadowDistance = 110; rp.msaaSampleCount = 4; rp.supportsHDR = true; EditorUtility.SetDirty(rp);
            }
            QualitySettings.renderPipeline = rp;

            // Người chơi
            var pl = new GameObject("NguoiChoi", typeof(CharacterController), typeof(PlayerController), typeof(PlayerRig)); pl.layer = 2; pl.transform.SetParent(people);
            var cc = pl.GetComponent<CharacterController>(); cc.height = 1.7f; cc.radius = .3f; cc.skinWidth = .03f; cc.center = Vector3.up * .88f; cc.stepOffset = .35f; cc.slopeLimit = 60;
            var body = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("ThuyThuHocViec"), pl.transform); var sp = content.MarkOf("Mark_Spawn").Pos; pl.transform.position = h.OnGround(sp.x, sp.z);
            var rig = pl.GetComponent<PlayerRig>(); rig.model = body.transform; rig.mallet = Tool("VoGo", pl.transform, true); rig.hoe = Tool("Cuoc", pl.transform, false);
            var pc = pl.GetComponent<PlayerController>(); pc.rig = rig;

            var cam = new GameObject("MayQuay", typeof(Camera), typeof(AudioListener), typeof(OrbitCamera)) { tag = "MainCamera" }; cam.transform.SetPositionAndRotation(new Vector3(-62, 34, 66), Quaternion.LookRotation(new Vector3(54, -34, -64)));
            var c = cam.GetComponent<Camera>(); c.fieldOfView = 50; c.nearClipPlane = .2f; c.farClipPlane = 3500; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Hex("#BFE6EE");
            var cd = c.GetUniversalAdditionalCameraData(); cd.renderPostProcessing = true; cd.antialiasing = AntialiasingMode.None; var orbit = cam.GetComponent<OrbitCamera>(); orbit.target = pl.transform; pc.cam = cam.transform;

            // Gốc rỗng cầm hướng và vị trí, model nằm dưới: PlayerRig cần dời được model để chân chạm đất
            Transform Boc(string n) { var o = made[n][0].transform; var b = new GameObject(n).transform; b.SetParent(people); b.SetPositionAndRotation(o.position, o.rotation); o.SetParent(b, true); return b; }
            NpcPose Npc(string n, float ph, bool g) { var o = Boc(n); var x = o.gameObject.AddComponent<NpcPose>(); x.model = made[n][0].transform; x.player = pl.transform; x.phaseOffset = ph; x.gestures = g; return x; }
            var cai = Npc("CaiThuyen", 1.9f, true); var nhat = Npc("PhamHuuNhat", 0, false);
            var dt = nhat.gameObject.AddComponent<DoiTruong>(); var rn = nhat.gameObject.AddComponent<PlayerRig>(); rn.model = nhat.model; rn.mallet = Tool("VoGo", nhat.transform, true); rn.hoe = Tool("Cuoc", nhat.transform, false); dt.rig = rn; dt.npc = nhat; dt.nguoi = pl.transform; dt.da = nhat.GetComponentInChildren<SkinnedMeshRenderer>(); dt.da.sharedMesh = KhuatMat(dt.da.sharedMesh, dt.da); dt.tayKhong = BoCuon(dt.da.sharedMesh, dt.da);
            var boats = made["GheBau"].Select((b, i) => { var x = b.AddComponent<BoatBob>(); x.phase = i * 2.1f; return x; }).ToArray();

            // Cát bắn: mảnh low-poly
            var ps = new GameObject("CatBan", typeof(ParticleSystem)).GetComponent<ParticleSystem>(); ps.transform.SetParent(game); var mn = ps.main; mn.playOnAwake = false; mn.loop = false; mn.startLifetime = .8f; mn.gravityModifier = .9f; mn.simulationSpace = ParticleSystemSimulationSpace.World; mn.maxParticles = 400; mn.startRotation3D = true;
            var em = ps.emission; em.enabled = false; var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
            var pr = ps.GetComponent<ParticleSystemRenderer>(); pr.renderMode = ParticleSystemRenderMode.Mesh; pr.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); pr.sharedMaterial = Mat("M_CatBan", "HTK/Stylized", m => m.SetColor("_BaseColor", Hex("#EBD3A0")));

            // Bụi mềm: cụm khói vẽ tay, nở ra rồi tan
            var bu = new GameObject("Bui", typeof(ParticleSystem)).GetComponent<ParticleSystem>(); bu.transform.SetParent(game); var bm = bu.main; bm.playOnAwake = false; bm.loop = false; bm.startLifetime = 1.3f; bm.gravityModifier = -.02f; bm.simulationSpace = ParticleSystemSimulationSpace.World; bm.maxParticles = 260;
            var be = bu.emission; be.enabled = false; var bz = bu.sizeOverLifetime; bz.enabled = true; bz.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, .35f), new Keyframe(.3f, .9f), new Keyframe(1, 1.35f))); var bc = bu.colorOverLifetime; bc.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .12f), new GradientAlphaKey(.7f, .5f), new GradientAlphaKey(0, 1) }); bc.color = gr;
            var bl2 = bu.limitVelocityOverLifetime; bl2.enabled = true; bl2.dampen = .08f; bl2.limit = .3f; var bro = bu.rotationOverLifetime; bro.enabled = true; bro.z = new ParticleSystem.MinMaxCurve(-.4f, .4f); var bpr = bu.GetComponent<ParticleSystemRenderer>(); bpr.sharedMaterial = Mat("M_Bui", "HTK/Bui", null); bpr.shadowCastingMode = ShadowCastingMode.Off; bpr.receiveShadows = false; bpr.sortMode = ParticleSystemSortMode.Distance;

            // Giao diện
            var panel = Load<PanelSettings>("Settings/GiaoDien.asset");
            if (!panel) { panel = ScriptableObject.CreateInstance<PanelSettings>(); panel.themeStyleSheet = Load<ThemeStyleSheet>("UI/HTK.tss"); panel.scaleMode = PanelScaleMode.ScaleWithScreenSize; panel.referenceResolution = new Vector2Int(1920, 1080); panel.match = .5f; AssetDatabase.CreateAsset(panel, Root + "Settings/GiaoDien.asset"); }
            var uiGo = new GameObject("GiaoDien", typeof(UIDocument), typeof(IslandUI)); uiGo.transform.SetParent(game); uiGo.GetComponent<UIDocument>().panelSettings = ChuDuPhong.Gan(panel); var ui = uiGo.GetComponent<IslandUI>();
            ui.style = Load<StyleSheet>("UI/Island.uss"); ui.faceCalm = Load<Texture2D>("UI/Web/chan-dung/cai-thuyen-calm.png"); ui.faceProud = Load<Texture2D>("UI/Web/chan-dung/cai-thuyen-proud.png"); ui.faceWorried = Load<Texture2D>("UI/Web/chan-dung/cai-thuyen-worried.png"); ui.faceOng = Load<Texture2D>("UI/PhamHuuNhat.png"); ui.faceOngVui = Load<Texture2D>("UI/PhamHuuNhat_proud.png"); ui.gull = Load<Texture2D>("UI/HaiAu.png");
            AudioClip[] Clips(string f) => AssetDatabase.FindAssets("t:AudioClip", new[] { Root + f }).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<AudioClip>).ToArray();
            var au = new GameObject("AmThanh", typeof(GameAudio)).GetComponent<GameAudio>(); au.transform.SetParent(game); au.sfx = Clips("Audio/Sfx"); au.sea = Load<AudioClip>("Audio/Sfx/sea_loop.wav");

            var ig = new GameObject("DieuPhoi", typeof(IslandGame)).GetComponent<IslandGame>(); ig.transform.SetParent(game);
            ig.data = Load<TextAsset>("Data/Ch1B/ch1b.json"); ig.player = pc; ig.cam = orbit; ig.ui = ui; ig.sound = au; ig.caiThuyen = cai; ig.captain = nhat.transform; ig.doiTruong = dt; ig.cayConPrefab = Prefab("CayCon"); ig.doXayPrefab = Prefab("DoXay"); ig.bui = bu; ig.vatDay = Mat("M_MauDinh", "HTK/Stylized", null); ig.dongCoc = made["DongGo"].OrderBy(g => Vector3.Distance(g.transform.position, nhat.transform.position)).First().transform; ig.water = sea.transform;
            ig.mieu = made["Mieu"][0]; ig.binhPhong = made["BinhPhong"][0]; ig.bia = made["BiaDa"][0]; ig.stakePrefab = Prefab("CocGo"); ig.treePrefab = Prefab("CayPhongBa"); ig.shipPrefab = Prefab("TauNuocNgoai"); ig.haiAuPrefab = Prefab("HaiAu"); ig.gocCocTrong = Load<Texture2D>("Art/Textures/T_CocGoTrong.png"); ig.boats = boats; ig.sand = ps; ig.dock = dock; ig.deck = deck; ig.sun = sun; ig.sky = made["VomTroi"][0].GetComponentInChildren<Renderer>();

            EditorSceneManager.SaveScene(scene, Scene);
            var list = EditorBuildSettings.scenes.Where(s => s.path != Scene).ToList(); list.Add(new EditorBuildSettingsScene(Scene, true)); EditorBuildSettings.scenes = list.ToArray();
            Debug.Log($"[HTK] Đã dựng {Scene}: {items.Length} vật.");
        }

        static Mesh Combine(string file, List<(Vector3 p, Quaternion r, Vector3 s, Color c)> parts, bool lamLai = false)
        {
            var path = Root + $"Art/Models/{file}.asset"; var old = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (old && !lamLai) return old;
            var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); var ci = new List<CombineInstance>(); var col = new List<Color>();
            foreach (var x in parts) { ci.Add(new CombineInstance { mesh = cube, transform = Matrix4x4.TRS(x.p, x.r, x.s) }); col.AddRange(Enumerable.Repeat(x.c, cube.vertexCount)); }
            var m = old ? old : new Mesh { name = file }; if (old) m.Clear(); m.CombineMeshes(ci.ToArray(), true, true); m.SetColors(col); if (old) EditorUtility.SetDirty(m); else AssetDatabase.CreateAsset(m, path); return m;
        }
        /// <summary>Phạm Hữu Nhật là người có thật mà không có ảnh để đối chiếu (bản thẩm định sử): bỏ mắt, mày, mũi, ria, miệng, chỉ để khuôn mặt sẫm dưới vành khăn. Nét mặt = các mảnh rời nhỏ gắn xương Head nằm ở phía trước.</summary>
        static Mesh KhuatMat(Mesh goc, SkinnedMeshRenderer da)
        {
            var path = Root + "Art/Models/PhamHuuNhat_KhuatMat.asset"; var old = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (old) return old;
            var m = UnityEngine.Object.Instantiate(goc); m.name = "PhamHuuNhat_KhuatMat"; var v = m.vertices; var w = m.boneWeights; int dau = Array.FindIndex(da.bones, b => b.name == "Head"); var cha = Enumerable.Range(0, v.Length).ToArray(); int Tim(int i) { while (cha[i] != i) i = cha[i] = cha[cha[i]]; return i; }
            var cho = new Dictionary<Vector3Int, int>(); for (int i = 0; i < v.Length; i++) { var k = Vector3Int.RoundToInt(v[i] * (.5f / goc.bounds.size.magnitude * 40000)); if (cho.TryGetValue(k, out var j)) cha[Tim(i)] = Tim(j); else cho[k] = i; }
            var tg = m.triangles; for (int i = 0; i < tg.Length; i += 3) { cha[Tim(tg[i])] = Tim(tg[i + 1]); cha[Tim(tg[i + 1])] = Tim(tg[i + 2]); }
            // Trục của lưới: lên = trục dài nhất của cả người; trước = từ giữa đầu tới tâm các mảnh nhỏ (chúng đều nằm trên mặt)
            var manh = Enumerable.Range(0, v.Length).Where(i => w[i].boneIndex0 == dau).GroupBy(Tim).Select(g => { var b = new Bounds(v[g.First()], Vector3.zero); foreach (int i in g) b.Encapsulate(v[i]); return (id: g.Key, b, n: g.Select(i => Vector3Int.RoundToInt(v[i] / goc.bounds.size.magnitude * 20000)).Distinct().Count(), pts: g.ToArray()); }).ToList();
            var s = goc.bounds.size; var len = s.x > s.y && s.x > s.z ? Vector3.right : s.y > s.z ? Vector3.up : Vector3.forward; float cao = Vector3.Dot(s, len); var so = manh.OrderByDescending(x => x.b.size.sqrMagnitude).First(x => x.n > 150); if (Vector3.Dot(so.b.center - goc.bounds.center, len) < 0) len = -len;
            var nho = manh.Where(x => x.b.size.magnitude < cao * .055f).ToList(); var tr = Vector3.ProjectOnPlane(nho.Aggregate(Vector3.zero, (a, x) => a + x.b.center) / nho.Count - so.b.center, len).normalized; float Truoc(Vector3 p) => Vector3.Dot(p - so.b.center, tr) / cao;
            float mat = so.pts.Max(i => Truoc(v[i])); var bo = manh.Where(x => x.id != so.id && x.b.size.magnitude < cao * .075f && Truoc(x.b.center) > mat * .66f).Select(x => x.id).ToHashSet(); Debug.Log($"[HTK] khuất mặt: bỏ {bo.Count} mảnh trên {manh.Count}, trước {tr}, mặt {mat:F3}");
            var mau = m.colors.Length == v.Length ? m.colors : Enumerable.Repeat(Color.white, v.Length).ToArray(); foreach (var x in manh) if (x.id == so.id) foreach (int i in x.pts) { float k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.1f, .8f, Truoc(v[i]) / mat)); var c = Color.Lerp(Color.white, new Color(.68f, .6f, .6f), k); mau[i] = new(mau[i].r * c.r, mau[i].g * c.g, mau[i].b * c.b, mau[i].a); } m.colors = mau;
            for (int k = 0; k < m.subMeshCount; k++) { var t = m.GetTriangles(k); var con = new List<int>(); for (int i = 0; i < t.Length; i += 3) if (!bo.Contains(Tim(t[i]))) { con.Add(t[i]); con.Add(t[i + 1]); con.Add(t[i + 2]); } m.SetTriangles(con, k); }
            AssetDatabase.CreateAsset(m, path); return m;
        }
        /// <summary>Lưới Chánh đội trưởng bỏ cuộn chỉ dụ ở tay trái, để hai tay rảnh mà làm việc. Cuộn = các mảnh rời gắn xương HandL nằm quanh trục của mảnh dài nhất.</summary>
        static Mesh BoCuon(Mesh goc, SkinnedMeshRenderer da)
        {
            var path = Root + "Art/Models/PhamHuuNhat_TayKhong.asset"; var old = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (old) return old;
            var m = UnityEngine.Object.Instantiate(goc); m.name = "PhamHuuNhat_TayKhong"; var v = m.vertices; var w = m.boneWeights; int tay = Array.FindIndex(da.bones, b => b.name == "HandL"); var cha = Enumerable.Range(0, v.Length).ToArray(); int Tim(int i) { while (cha[i] != i) i = cha[i] = cha[cha[i]]; return i; }
            var cho = new Dictionary<Vector3Int, int>(); for (int i = 0; i < v.Length; i++) { var k = Vector3Int.RoundToInt(v[i] * (.5f / goc.bounds.size.magnitude * 40000)); if (cho.TryGetValue(k, out var j)) cha[Tim(i)] = Tim(j); else cho[k] = i; }
            var tg = m.triangles; for (int i = 0; i < tg.Length; i += 3) { cha[Tim(tg[i])] = Tim(tg[i + 1]); cha[Tim(tg[i + 1])] = Tim(tg[i + 2]); }
            var manh = Enumerable.Range(0, v.Length).Where(i => w[i].boneIndex0 == tay).GroupBy(Tim).Select(g => { var b = new Bounds(v[g.First()], Vector3.zero); foreach (int i in g) b.Encapsulate(v[i]); return (id: g.Key, b, pts: g.Select(i => v[i]).ToArray()); }).ToList();
            var dai = manh.OrderByDescending(x => x.b.size.magnitude).First(); Vector3 a = dai.pts[0], z = a; float xa = 0; foreach (var p in dai.pts) foreach (var q in dai.pts) if ((p - q).sqrMagnitude > xa) { xa = (p - q).sqrMagnitude; a = p; z = q; }
            var dau = dai.pts.Where(p => (p - a).sqrMagnitude < xa * .1f).Aggregate(Vector3.zero, (s, p) => s + p) / dai.pts.Count(p => (p - a).sqrMagnitude < xa * .1f); var cuoi = dai.pts.Where(p => (p - z).sqrMagnitude < xa * .1f).Aggregate(Vector3.zero, (s, p) => s + p) / dai.pts.Count(p => (p - z).sqrMagnitude < xa * .1f); var truc = (cuoi - dau).normalized; float L = Mathf.Sqrt(xa);
            float Lech(Vector3 p) => Vector3.Cross(p - dau, truc).magnitude / L; var bo = manh.Where(x => Lech(x.pts.Aggregate(Vector3.zero, (s, p) => s + p) / x.pts.Length) < .035f).Select(x => x.id).ToHashSet(); Debug.Log("[HTK] cuộn chỉ dụ: " + string.Join(" ", manh.Select(x => $"{x.pts.Length}:{Lech(x.pts.Aggregate(Vector3.zero, (s, p) => s + p) / x.pts.Length):F3}")));
            for (int k = 0; k < m.subMeshCount; k++) { var t = m.GetTriangles(k); var con = new List<int>(); for (int i = 0; i < t.Length; i += 3) if (!bo.Contains(Tim(t[i]))) { con.Add(t[i]); con.Add(t[i + 1]); con.Add(t[i + 2]); } m.SetTriangles(con, k); }
            AssetDatabase.CreateAsset(m, path); return m;
        }
        static GameObject Solid(string name, Transform parent, Mesh m)
        {
            var g = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(parent, false); g.GetComponent<MeshFilter>().sharedMesh = m; g.GetComponent<MeshRenderer>().sharedMaterial = Mat("M_MauDinh", "HTK/Stylized", null); return g;
        }
        /// <summary>Dụng cụ: cán chĩa ra trước (+z) từ bàn tay</summary>
        static GameObject Tool(string name, Transform parent, bool mallet)
        {
            var q = Quaternion.identity; var parts = mallet
                ? new List<(Vector3, Quaternion, Vector3, Color)> { (new(0, 0, .32f), q, new(.055f, .055f, .74f), Hex("#8A5A32")), (new(0, 0, .7f), q, new(.36f, .2f, .2f), Hex("#6B4226")), (new(0, 0, .7f), Quaternion.Euler(45, 0, 0), new(.34f, .2f, .2f), Hex("#7A4E2E")) }
                : new List<(Vector3, Quaternion, Vector3, Color)> { (new(0, 0, .42f), q, new(.05f, .05f, 1f), Hex("#C9A35A")), (new(0, -.12f, .9f), q, new(.2f, .26f, .03f), Hex("#59606A")) };
            var g = Solid(name, parent, Combine(name, parts)); g.layer = 2; g.SetActive(false); return g;
        }
    }
}
