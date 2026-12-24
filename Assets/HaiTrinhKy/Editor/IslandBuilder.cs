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
    /// Dựng cảnh 1B từ các file trong Art, Data, Audio, UI. Menu: Hải Trình Ký > Dựng lại cảnh 1B.
    /// Prefab và vật liệu đã có thì GIỮ NGUYÊN, nên artist sửa prefab xong dựng lại cảnh vẫn không mất.
    /// </summary>
    public static class IslandBuilder
    {
        internal const string Root = "Assets/HaiTrinhKy/", Scene = Root + "Scenes/Ch1B_DaoHoangSa.unity";
        [Serializable] class Item { public string m; public float[] p, f, u, s; }
        [Serializable] class Items { public Item[] items; }
        static Vector3 V(float[] a) => new(a[0], a[1], a[2]);
        internal static T Load<T>(string p) where T : UnityEngine.Object => AssetDatabase.LoadAssetAtPath<T>(Root + p);
        internal static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
        static readonly HashSet<string> Rigged = new() { "CaiThuyen", "PhamHuuNhat", "ThuyThu", "ThucTapSinh", "DaiDienPhanBien", "KyThuatVien" }, Plants = new() { "CayPhongBa", "CayPhongBa2", "CayBangVuong", "CoCat", "MuongBien" };

        [MenuItem("Hải Trình Ký/Dựng lại cảnh 1B")]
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
                bool so = path.Contains("T_SaBan") || path.Contains("T_GiayDo") || path.Contains("T_NetSong") || path.Contains("T_NetCo") || path.Contains("T_MayVe") || path.Contains("T_MayTroi") || path.Contains("T_DaoTram"); if (so) t.sRGBTexture = false;
                if (path.Contains("T_La.png")) { t.alphaIsTransparency = t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .4f; t.wrapMode = TextureWrapMode.Clamp; }
                if (path.Contains("T_SaBan")) { t.alphaIsTransparency = false; t.wrapMode = TextureWrapMode.Clamp; t.textureCompression = TextureImporterCompression.Uncompressed; }
                if (path.Contains("T_TroiBien")) t.textureCompression = TextureImporterCompression.CompressedHQ;
                if (path.Contains("T_LaTan") || path.Contains("T_LaTron") || path.Contains("T_CoHoa")) { t.alphaIsTransparency = t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .4f; t.wrapMode = TextureWrapMode.Clamp; }
                if (path.Contains("T_MayTroi") || path.Contains("T_DaoTram")) { t.alphaIsTransparency = false; t.textureCompression = TextureImporterCompression.CompressedHQ; }
                bool ui = path.Contains("/UI/"); t.userData = "htk"; t.maxTextureSize = 4096; t.mipmapEnabled = !ui; t.anisoLevel = ui ? 1 : 8;
                if (ui) { t.npotScale = TextureImporterNPOTScale.None; t.alphaIsTransparency = true; t.wrapMode = TextureWrapMode.Clamp; t.textureCompression = TextureImporterCompression.CompressedHQ; }
                if (path.Contains("T_DaoTram")) t.wrapMode = TextureWrapMode.Clamp; if (path.Contains("T_MayTroi")) { t.wrapModeU = TextureWrapMode.Repeat; t.wrapModeV = TextureWrapMode.Clamp; }
                else if (path.Contains("T_Lagoon") || path.Contains("T_May")) { t.wrapMode = TextureWrapMode.Clamp; t.textureCompression = TextureImporterCompression.CompressedHQ; }
                t.SaveAndReimport();
            }
            // Ảnh nét cọ gắn thẳng vào shader, mọi vật liệu dùng chung
            var sh = (ShaderImporter)AssetImporter.GetAtPath(Root + "Shaders/HTKStylized.shader"); var net = Load<Texture2D>("Art/Textures/T_NetCo.png"); if (sh.GetNonModifiableTexture("_NetCo") != net) { sh.SetNonModifiableTextures(new[] { "_NetCo" }, new Texture[] { net }); sh.SaveAndReimport(); }
        }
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
            if (slot == "LA_NHO") return Mat("M_LaSaBan", "HTK/La", m => { m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/T_La.png")); m.SetFloat("_Gio", 0); m.SetFloat("_LoangCay", 0); m.SetFloat("_LoangCum", 1); });
            if (slot == "LA_BUI") return Mat("M_LaBui", "HTK/La", m => { m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/T_La.png")); m.SetFloat("_LoangCay", 0); m.SetFloat("_LoangCum", 1); });
            if (slot == "CO") return Mat("M_Co", "HTK/La", m => { m.SetFloat("_LoangCay", 0); m.SetFloat("_LoangCum", 1); m.SetFloat("_Gio", .16f); m.SetFloat("_Xuyen", .3f); m.SetColor("_Sang1", Hex("#D9E26E")); m.SetColor("_Toi1", Hex("#8FA544")); m.SetColor("_Sang2", Hex("#B4D65E")); m.SetColor("_Toi2", Hex("#7C9C44")); });
            // Đảo chương 2 (Tools/nhap-cay-co.py, dung-dao-tram.py): cây tán xanh lam đậm, cây tròn, bụi hoa, đá rêu, mặt đất
            if (slot is "LA_TAN" or "LA_TRON" or "LA_HOA") return Mat("M_" + slot, "HTK/La", m =>
            {
                m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/" + (slot == "LA_TAN" ? "T_LaTan" : slot == "LA_TRON" ? "T_LaTron" : "T_CoHoa") + ".png")); m.SetFloat("_Gio", .05f); if (slot == "LA_HOA") m.SetColor("_Hoa", Hex("#FF8FB0"));
                bool tan = slot == "LA_TAN"; m.SetColor("_Sang1", Hex(tan ? "#5DB089" : "#8CC65A")); m.SetColor("_Toi1", Hex(tan ? "#0F4C50" : "#1D6A4C")); m.SetColor("_Sang2", Hex(tan ? "#3F9C86" : "#62B26A")); m.SetColor("_Toi2", Hex(tan ? "#0B3F4C" : "#155A52"));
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
                    im.isReadable = name == "DiaHinh"; im.indexFormat = ModelImporterIndexFormat.Auto; im.SaveAndReimport();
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
            var path = Root + $"Art/Prefabs/{name}.prefab"; var p = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (p) return p;
            var g = new GameObject(name); var m = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>($"Art/Models/{name}.fbx") ?? Load<GameObject>($"Art/Models/ThienNhien/{name}.fbx"), g.transform); m.name = "Model";
            m.transform.localPosition = Vector3.zero;
            var b = BoundsOf(g); void Box(float k) { var c = g.AddComponent<BoxCollider>(); c.center = b.center; c.size = new Vector3(b.size.x * k, b.size.y, b.size.z * k); }
            void Pole(float r) { var c = g.AddComponent<CapsuleCollider>(); c.radius = r; c.height = Mathf.Max(2, b.size.y); c.center = Vector3.up * c.height / 2; }
            switch (name)
            {
                case "DiaHinh": foreach (var f in g.GetComponentsInChildren<MeshFilter>()) f.gameObject.AddComponent<MeshCollider>(); break;
                case "Mieu": Box(.86f); break;
                case "BinhPhong": case "BiaDa": case "LeuTiepTe": case "LeuChiDu": case "DongGo": case "BepDa": case "ThungGo": Box(.9f); break;
                case "ThuyenThung": Box(.8f); break;
                case "ChumNuoc": Pole(b.extents.x * .9f); break;
                case "CayTan1": case "CayTan2": case "CayTan3": case "CayTron1": case "CayTron2": case "CayTron3": Pole(.42f); break;
                case "DaReu1": case "DaReu2": case "DaReu3": foreach (var f in g.GetComponentsInChildren<MeshFilter>()) f.gameObject.AddComponent<MeshCollider>(); break;
                case "CayPhongBa": case "CayPhongBa2": case "CayBangVuong": Pole(.35f); break;
                case "CocGo": Pole(.16f); break;
                case "CaiThuyen": case "PhamHuuNhat": Pole(.32f); break;
            }
            if (name is "Tham" or "VomTroi" or "DiaHinh" or "SanHo" or "CoCat" or "MuongBien") foreach (var r in g.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            p = PrefabUtility.SaveAsPrefabAsset(g, path); UnityEngine.Object.DestroyImmediate(g); return p;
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
            var stakes = content.StakeSlots(); var boat0 = V(items.First(i => i.m == "GheBau").p); Vector3 dock = new(boat0.x, .24f, 34), deck = new(boat0.x, 1.66f, boat0.z - .3f);
            var made = new Dictionary<string, List<GameObject>>();
            foreach (var x in items)
            {
                var p = V(x.p); bool tree = x.m.StartsWith("Cay");
                // chừa chỗ vung vồ ở các cọc và lối ra cầu ván
                if (tree && (p.z > 28 && p.z < 39 && p.x < dock.x + 3 && p.x > dock.x - 12 || stakes.Any(s => Vector2.Distance(new(p.x, p.z), new(s.Pos.x, s.Pos.z)) < 3.1f))) continue;
                var parent = tree || Plants.Contains(x.m) ? plants : Rigged.Contains(x.m) ? people : x.m is "DiaHinh" or "SanHo" or "VomTroi" ? env : props;
                if (!made.TryGetValue(x.m, out var l)) made[x.m] = l = new(); if (x.m == "CayPhongBa" && l.Count % 2 == 1) x.m = "CayPhongBa2"; l.Add(Put(x, parent));
            }
            foreach (var g in made["VomTroi"]) g.transform.localScale = Vector3.one;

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

            Gangway(dock, deck, props);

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
            var body = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("ThucTapSinh"), pl.transform); var sp = content.MarkOf("Mark_Spawn").Pos; pl.transform.position = h.OnGround(sp.x, sp.z);
            var rig = pl.GetComponent<PlayerRig>(); rig.model = body.transform; rig.mallet = Tool("VoGo", pl.transform, true); rig.hoe = Tool("Cuoc", pl.transform, false);
            var pc = pl.GetComponent<PlayerController>(); pc.rig = rig;

            var cam = new GameObject("MayQuay", typeof(Camera), typeof(AudioListener), typeof(OrbitCamera)) { tag = "MainCamera" }; cam.transform.SetPositionAndRotation(new Vector3(-62, 34, 66), Quaternion.LookRotation(new Vector3(54, -34, -64)));
            var c = cam.GetComponent<Camera>(); c.fieldOfView = 50; c.nearClipPlane = .2f; c.farClipPlane = 3500; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Hex("#BFE6EE");
            var cd = c.GetUniversalAdditionalCameraData(); cd.renderPostProcessing = true; cd.antialiasing = AntialiasingMode.None; var orbit = cam.GetComponent<OrbitCamera>(); orbit.target = pl.transform; pc.cam = cam.transform;

            NpcPose Npc(string n, float ph, bool g) { var o = made[n][0]; var x = o.AddComponent<NpcPose>(); x.model = o.transform; x.player = pl.transform; x.phaseOffset = ph; x.gestures = g; return x; }
            var cai = Npc("CaiThuyen", 1.9f, true); Npc("PhamHuuNhat", 0, false);
            var boats = made["GheBau"].Select((b, i) => { var x = b.AddComponent<BoatBob>(); x.phase = i * 2.1f; return x; }).ToArray();

            // Cát bắn: mảnh low-poly
            var ps = new GameObject("CatBan", typeof(ParticleSystem)).GetComponent<ParticleSystem>(); ps.transform.SetParent(game); var mn = ps.main; mn.playOnAwake = false; mn.loop = false; mn.startLifetime = .8f; mn.gravityModifier = .9f; mn.simulationSpace = ParticleSystemSimulationSpace.World; mn.maxParticles = 400; mn.startRotation3D = true;
            var em = ps.emission; em.enabled = false; var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
            var pr = ps.GetComponent<ParticleSystemRenderer>(); pr.renderMode = ParticleSystemRenderMode.Mesh; pr.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); pr.sharedMaterial = Mat("M_CatBan", "HTK/Stylized", m => m.SetColor("_BaseColor", Hex("#EBD3A0")));

            // Giao diện
            var panel = Load<PanelSettings>("Settings/GiaoDien.asset");
            if (!panel) { panel = ScriptableObject.CreateInstance<PanelSettings>(); panel.themeStyleSheet = Load<ThemeStyleSheet>("UI/HTK.tss"); panel.scaleMode = PanelScaleMode.ScaleWithScreenSize; panel.referenceResolution = new Vector2Int(1920, 1080); panel.match = .5f; AssetDatabase.CreateAsset(panel, Root + "Settings/GiaoDien.asset"); }
            var uiGo = new GameObject("GiaoDien", typeof(UIDocument), typeof(IslandUI)); uiGo.transform.SetParent(game); uiGo.GetComponent<UIDocument>().panelSettings = panel; var ui = uiGo.GetComponent<IslandUI>();
            ui.style = Load<StyleSheet>("UI/Island.uss"); ui.faceCalm = Load<Texture2D>("UI/CaiThuyen_calm.png"); ui.faceProud = Load<Texture2D>("UI/CaiThuyen_proud.png"); ui.faceWorried = Load<Texture2D>("UI/CaiThuyen_worried.png"); ui.gull = Load<Texture2D>("UI/HaiAu.png");
            AudioClip[] Clips(string f) => AssetDatabase.FindAssets("t:AudioClip", new[] { Root + f }).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<AudioClip>).ToArray();
            var au = new GameObject("AmThanh", typeof(GameAudio)).GetComponent<GameAudio>(); au.transform.SetParent(game); au.voices = Clips("Audio/Voice/Ch1B"); au.sfx = Clips("Audio/Sfx"); au.sea = Load<AudioClip>("Audio/Sfx/sea_loop.wav");

            var ig = new GameObject("DieuPhoi", typeof(IslandGame)).GetComponent<IslandGame>(); ig.transform.SetParent(game);
            ig.data = Load<TextAsset>("Data/Ch1B/ch1b.json"); ig.player = pc; ig.cam = orbit; ig.ui = ui; ig.sound = au; ig.caiThuyen = cai; ig.captain = made["PhamHuuNhat"][0].transform; ig.water = sea.transform;
            ig.mieu = made["Mieu"][0]; ig.binhPhong = made["BinhPhong"][0]; ig.bia = made["BiaDa"][0]; ig.stakePrefab = Prefab("CocGo"); ig.treePrefab = Prefab("CayPhongBa"); ig.shipPrefab = Prefab("GheBau"); ig.boats = boats; ig.sand = ps; ig.dock = dock; ig.deck = deck; ig.sun = sun; ig.sky = made["VomTroi"][0].GetComponentInChildren<Renderer>();
            ig.markerMaterial = Mat("M_MuiTen", "HTK/Stylized", m => { m.SetColor("_BaseColor", Hex("#FFC23A")); m.SetColor("_ShadeTint", Hex("#F0B060")); });
            ig.markerSideMaterial = Mat("M_MuiTenPhu", "HTK/Stylized", m => { m.SetColor("_BaseColor", Hex("#FFF1CC")); m.SetColor("_ShadeTint", Hex("#C9BFA8")); });

            EditorSceneManager.SaveScene(scene, Scene);
            var list = EditorBuildSettings.scenes.Where(s => s.path != Scene).ToList(); list.Add(new EditorBuildSettingsScene(Scene, true)); EditorBuildSettings.scenes = list.ToArray();
            Debug.Log($"[HTK] Đã dựng {Scene}: {items.Length} vật.");
        }

        static Mesh Combine(string file, List<(Vector3 p, Quaternion r, Vector3 s, Color c)> parts, PrimitiveType type = PrimitiveType.Cube)
        {
            var path = Root + $"Art/Models/{file}.asset"; var old = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (old) return old;
            var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); var ci = new List<CombineInstance>(); var col = new List<Color>();
            foreach (var x in parts) { ci.Add(new CombineInstance { mesh = cube, transform = Matrix4x4.TRS(x.p, x.r, x.s) }); col.AddRange(Enumerable.Repeat(x.c, cube.vertexCount)); }
            var m = new Mesh { name = file }; m.CombineMeshes(ci.ToArray(), true, true); m.SetColors(col); AssetDatabase.CreateAsset(m, path); return m;
        }
        static GameObject Solid(string name, Transform parent, Mesh m)
        {
            var g = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(parent, false); g.GetComponent<MeshFilter>().sharedMesh = m; g.GetComponent<MeshRenderer>().sharedMaterial = Mat("M_MauDinh", "HTK/Stylized", null); return g;
        }
        static void Gangway(Vector3 dock, Vector3 deck, Transform parent)
        {
            float run = deck.z - dock.z, rise = deck.y - dock.y; var parts = new List<(Vector3, Quaternion, Vector3, Color)>(); var wood = Hex("#B88753");
            for (int i = 0; i < 34; i++) { float t = (i + .5f) / 34; parts.Add((new(0, rise * t - .08f, run * t), Quaternion.Euler(-Mathf.Atan2(rise, run) * Mathf.Rad2Deg, 0, 0), new(1.68f + .05f * Mathf.Sin(i * 4), .15f, run / 34 - .018f), wood * (.8f + .16f * Mathf.Cos(i * 1.7f)))); }
            for (int i = 0; i < 8; i++) { float t = (i / 2 + .5f) / 4; parts.Add((new(i % 2 == 0 ? -.77f : .77f, rise * t - 1.3f, run * t), Quaternion.identity, new(.16f, 3.4f, .16f), wood * .5f)); }
            Solid("CauVan", parent, Combine("CauVan", parts)).transform.position = dock;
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
