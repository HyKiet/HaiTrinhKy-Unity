using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static HTK.EditorTools.IslandBuilder;

namespace HTK.EditorTools
{
    /// <summary>
    /// Xếp Phòng Lưu trữ vào cảnh Game (GameBuilder gọi). Phòng 11 × 8 × 3,6 m, tâm sàn ở gốc tọa độ, tường tủ kính ở +z, cửa sổ ở +x, cửa ra vào ở -x.
    /// Thêm đồ: thêm một dòng Dat(...) với tên FBX trong Art/Models.
    /// </summary>
    static class PhongBuilder
    {
        /// <summary>Vật liệu xuất từ Blender (tên ô bắt đầu bằng X_), số đo ở Data/vat-lieu-phong.json</summary>
        internal static Material VatLieuBlender(string ten)
        {
            var d = J.Doc(Load<TextAsset>("Data/vat-lieu-phong.json").text)[ten]; var c = new Color(d["mau"][0].F, d["mau"][1].F, d["mau"][2].F); if (d["trong"].B) return Kinh();
            return Mat("M_" + ten, "HTK/Stylized", m => { if (d["anh"].S != "") m.SetTexture("_BaseMap", Load<Texture2D>($"Art/Textures/{d["anh"].S}.png")); m.SetColor("_BaseColor", c); m.SetFloat("_Kim", d["kim"].F > .5f ? 1 : 0); m.SetFloat("_Bong", Mathf.Clamp01(1.05f - d["nham"].F) * .8f); m.SetFloat("_Net", d["anh"].S.Contains("48860") || d["anh"].S.Contains("BanDo") ? .12f : .35f); m.SetFloat("_NetTo", .7f); m.SetFloat("_Rim", .08f); });
        }
        internal static Material Kinh() => Mat("M_Kinh", "HTK/Sang", m => { m.SetColor("_BaseColor", new Color(.5f, .8f, .9f, .014f)); m.SetFloat("_Src", (float)BlendMode.SrcAlpha); m.SetFloat("_Dst", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.renderQueue = (int)RenderQueue.Transparent; m.SetOverrideTag("RenderType", "Transparent"); });

        [MenuItem("Tools/HTK/Room materials")]
        static void RefreshRoom()
        {
            void Link(string name, string tex, bool sky = false)
            {
                var m = Load<Material>($"Art/Materials/{name}.mat");
                var image = Load<Texture2D>($"Art/Textures/{tex}.png");
                if (!image || !m) throw new InvalidOperationException(name + " / " + tex);
                m.SetTexture("_BaseMap", image);
                m.SetTextureScale("_BaseMap", Vector2.one);
                m.SetTextureOffset("_BaseMap", Vector2.zero);
                m.SetColor("_BaseColor", sky ? PhongLuuTru.MauDem : Color.white);
                EditorUtility.SetDirty(m);
                AssetDatabase.SaveAssetIfDirty(m);
            }
            Link("M_TroiDem","T_VinhDem",true);
            Link("M_Tranh_binh-minh","T_TruongSaIn");
            Link("M_Tranh_khoang-tau","T_HoangSaIn");
            var screen = Mat("M_SangPhongMay", "HTK/Sang", null);
            Link(screen.name,"T_PhongMay");
            var im = (ModelImporter)AssetImporter.GetAtPath("Assets/HaiTrinhKy/Art/Models/BanQuet.fbx");
            var id = new AssetImporter.SourceAssetIdentifier(typeof(Material),"S_T_PhongMay");
            im.AddRemap(id,screen);
            im.SaveAndReimport();
        }

        internal static PhongLuuTru Dung(Transform cha)
        {
            var goc = new GameObject("PhongLuuTru", typeof(PhongLuuTru)).transform; goc.SetParent(cha, false); var p = goc.GetComponent<PhongLuuTru>(); var do_ = new GameObject("DoDac").transform; do_.SetParent(goc, false);
            GameObject Dat(string ten, float x, float y, float z, float xoay = 0, float to = 1, bool chan = false)
            {
                var g = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(ten), do_); g.transform.SetLocalPositionAndRotation(new Vector3(x, y, z), Quaternion.Euler(0, xoay, 0)); g.transform.localScale = Vector3.one * to; return g;
            }
            void Tuong(float x, float z, float w, float d) { var c = new GameObject("Tuong", typeof(BoxCollider)); c.transform.SetParent(goc, false); c.transform.localPosition = new(x, 1.8f, z); c.GetComponent<BoxCollider>().size = new(w, 3.6f, d); }
            void Hop(GameObject g, Vector3 tam, Vector3 co) { var c = g.GetComponent<BoxCollider>() ? g.GetComponent<BoxCollider>() : g.AddComponent<BoxCollider>(); c.center = tam; c.size = co; }

            Dat("PhongLuuTru", 0, 0, 0); Tuong(0, 4.5f, 12, 1); Tuong(0, -4.5f, 12, 1); Tuong(6, 0, 1, 10); Tuong(-6, 0, 1, 10); var san = new GameObject("San", typeof(BoxCollider)); san.transform.SetParent(goc, false); san.transform.localPosition = Vector3.down * .5f; san.GetComponent<BoxCollider>().size = new(12, 1, 10); var tran = new GameObject("Tran", typeof(BoxCollider)); tran.transform.SetParent(goc, false); tran.transform.localPosition = Vector3.up * 3.85f; tran.GetComponent<BoxCollider>().size = new(12, 1, 10);

            // Ba tủ kính của artist: cọc 1836, biển trạm 48860, Toàn đồ 1838
            string[] vat = { "CocGo1836", "Bien48860", "BanDo1838" }; p.hienVat = new Transform[3];
            for (int i = 0; i < 3; i++) { float x = (i - 1) * 1.54f; Hop(Dat("TuKinh", x, 0, 3.52f, 180), new(0, 1.25f, 0), new(1.44f, 2.5f, .85f)); p.hienVat[i] = Dat(vat[i], x, .92f, 3.52f, 180).transform; }
            // Con số khối nổi trước mỗi hiện vật, ẩn tới khi soi đèn đủ lâu (SoHien)
            p.so = new SoHien[3];
            for (int i = 0; i < 3; i++)
            {
                var o = new GameObject("So" + i, typeof(SoHien)).transform; o.SetParent(goc, false); o.localPosition = new((i - 1) * 1.54f, 1.17f, 3.19f); var c = o.GetComponent<SoHien>(); var h = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("SoNoi" + i), o); h.transform.localRotation = Quaternion.Euler(0, 180, 0); c.so = h.GetComponentInChildren<Renderer>(); c.so.shadowCastingMode = ShadowCastingMode.Off;
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>()); q.name = "HaoQuang"; q.transform.SetParent(o, false); q.transform.localPosition = new(0, 0, .04f); q.transform.localScale = new(1.25f, 1.05f, 1); c.quang = q.GetComponent<MeshRenderer>(); c.quang.sharedMaterial = Mat("M_HaoQuang", "HTK/HaoQuang", null); c.quang.shadowCastingMode = ShadowCastingMode.Off;
                c.den = new GameObject("DenSo", typeof(Light)).GetComponent<Light>(); c.den.transform.SetParent(o, false); c.den.transform.localPosition = new(0, .1f, -.12f); c.den.type = LightType.Point; c.den.color = Hex("#FFC060"); c.den.range = 1.5f; c.den.shadows = LightShadows.None; c.den.enabled = false; c.vatDom = Mat("M_Sang", "HTK/Sang", null); p.so[i] = c; (c.coYen, c.coBung) = i == 0 ? (1.45f, 2.5f) : i == 1 ? (1.1f, 1.2f) : (1.15f, 1.3f); if (i == 1) c.cao = .5f; /* bay ra từ đúng con số trên biển */
            }
            // Bàn nghiên cứu và đồ trên bàn
            const float bz = .95f, mat = .79f; Hop(Dat("BanNghienCuu", 0, 0, bz, 180), new(0, .4f, 0), new(2.12f, .8f, .94f)); Dat("Tham", 0, 0, .55f, 90);
            Dat("SoHaiTrinh", -.62f, mat, bz - .05f, 172); LaBan(Dat("LaBanKy", 0, mat, bz, 180, LaBanTo), p); Dat("TaiLieu", .57f, mat, bz - .02f, 168); Dat("But", .82f, mat, bz - .12f, 200); Dat("LoMuc", .86f, mat, bz + .2f, 180); Dat("CuonGiay", -.26f, mat, bz + .385f, 265); Dat("MayTinhBang", .36f, mat, bz - .34f, 184);
            Dat("GheGo", -1.5f, 0, .35f, 60); Dat("GheGo", 1.55f, 0, 1.6f, 235);
            // Kệ hồ sơ, bàn quét, đồ lặt vặt quanh tường
            foreach (var (x, z, r) in new[] { (-5.18f, .55f, 90f), (-5.18f, 2.4f, 90f), (-3.6f, -3.72f, 0f), (-1.8f, -3.72f, 0f) }) Hop(Dat("KeHoSo", x, 0, z, r), new(0, 1.25f, 0), new(1.78f, 2.5f, .46f));
            Hop(Dat("BanQuet", 1.1f, 0, -3.5f, 0), new(0, .6f, 0), new(1.6f, 1.2f, .74f)); Dat("DenBan", 1.78f, .8f, -3.62f, 30); Dat("GheGo", 1.75f, 0, -2.8f, 160);
            Hop(Dat("HopTaiLieu", 2.7f, 0, -3.5f, 0), new(.25f, .3f, 0), new(1.0f, .6f, .5f)); Dat("CuonBanDo", 5.0f, 0, -2.75f); Dat("CuonBanDo", -4.95f, 0, -.35f, 40, .85f); Hop(Dat("QuaDiaCau", 4.95f, 0, 2.95f, 0, 1.7f), new(0, .32f, 0), new(.4f, .64f, .4f)); Dat("CuonDayThung", -2.75f, 0, 3.55f, 20); Dat("HopTaiLieu", 3.0f, 0, 3.5f, 180, .9f); Dat("HopTaiLieu", -4.6f, 0, -3.4f, 90, .8f);
            // Tranh trong khung: ảnh có sẵn của game
            void Tranh(float x, float y, float z, float r, string anh, string tranh = null) { var k = Dat("KhungTranh", x, y, z, r); var t = GameObject.CreatePrimitive(PrimitiveType.Quad); UnityEngine.Object.DestroyImmediate(t.GetComponent<Collider>()); t.name = "RuotTranh"; t.transform.SetParent(k.transform, false); t.transform.localPosition = new(0, 0, .013f); t.transform.localRotation = Quaternion.Euler(0, 180, 0); t.transform.localScale = new(1.18f, .82f, 1); t.GetComponent<MeshRenderer>().sharedMaterial = Mat("M_Tranh_" + anh.Split('/').Last(), "HTK/Stylized", m => { m.SetTexture("_BaseMap", Load<Texture2D>(tranh == null ? $"UI/Web/{anh}.png" : $"Art/Textures/{tranh}.png")); m.SetFloat("_Net", .15f); m.SetFloat("_Rim", 0); }); }
            Tranh(-3.7f, 2.0f, 3.9f, 180, "boi-canh/khoang-tau", "T_HoangSaIn"); Tranh(3.7f, 2.0f, 3.9f, 180, "boi-canh/binh-minh", "T_TruongSaIn"); Tranh(3.6f, 2.0f, -3.9f, 0, "boi-canh/tram-bao");

            // Đêm ngoài cửa sổ
            var troi = GameObject.CreatePrimitive(PrimitiveType.Quad); UnityEngine.Object.DestroyImmediate(troi.GetComponent<Collider>()); troi.name = "TroiDem"; troi.transform.SetParent(goc, false); troi.transform.localPosition = new(9, 2.2f, 0); troi.transform.localRotation = Quaternion.Euler(0, 90, 0); troi.transform.localScale = new(16, 8, 1); troi.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            troi.GetComponent<MeshRenderer>().sharedMaterial = Mat("M_TroiDem", "HTK/Unlit", m => { m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/T_VinhDem.png")); m.SetTextureScale("_BaseMap", Vector2.one); m.SetTextureOffset("_BaseMap", Vector2.zero); m.SetColor("_BaseColor", PhongLuuTru.MauDem); });

            // Đèn: hai chao treo, một đèn bàn. Chỉ đèn treo giữa đổ bóng
            var den = new List<Light>(); var bong = new List<Renderer>();
            Light Den(string ten, Vector3 cho, Color mau, float manh, float xa, bool bongDo) { var l = new GameObject(ten, typeof(Light)).GetComponent<Light>(); l.transform.SetParent(goc, false); l.transform.localPosition = cho; l.type = LightType.Point; l.color = mau; l.intensity = manh; l.range = xa; l.shadows = bongDo ? LightShadows.Soft : LightShadows.None; l.shadowStrength = .8f; den.Add(l); return l; }
            foreach (var (x, z) in new[] { (0f, .8f), (-3.4f, -.9f), (3.4f, -.9f) }) { var g = Dat("DenTreo", x, 2.38f, z); bong.AddRange(g.GetComponentsInChildren<Renderer>()); foreach (var r in g.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off; Den("DenTreo", new(x, 2.36f, z), Hex("#FFC98A"), x == 0 ? 3.6f : 2.6f, 8, x == 0); }
            bong.AddRange(do_.GetComponentsInChildren<Renderer>().Where(r => r.transform.root && r.sharedMaterials.Any(m => m && m.name == "M_Sang") && !bong.Contains(r))); Den("DenBan", new(1.78f, 1.1f, -3.5f), Hex("#FFB866"), .8f, 3.5f, false);
            foreach (var x in new[] { -1.54f, 0, 1.54f }) Den("DenTu", new(x, 2.1f, 3.3f), Hex("#FFE0AE"), .55f, 2.2f, false);
            p.den = den.ToArray(); p.bongDen = bong.ToArray(); p.kinh = do_.GetComponentsInChildren<Renderer>().Where(r => r.sharedMaterials.Any(m => m && m.name == "M_Kinh")).ToArray();

            // Thực tập sinh
            var pl = new GameObject("NguoiChoi", typeof(CharacterController), typeof(PlayerController), typeof(PlayerRig)) { layer = 2 }; pl.transform.SetParent(goc, false); pl.transform.localPosition = p.choVao; var cc = pl.GetComponent<CharacterController>(); cc.height = 1.7f; cc.radius = .26f; cc.skinWidth = .03f; cc.center = Vector3.up * .88f; cc.stepOffset = .15f;
            var than = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("ThucTapSinh"), pl.transform); foreach (var t in than.GetComponentsInChildren<Transform>(true)) if (t.name == "DayThung") t.gameObject.SetActive(false); var rig = pl.GetComponent<PlayerRig>(); rig.model = than.transform; p.nguoi = pl.GetComponent<PlayerController>(); p.nguoi.rig = rig;

            // Góc nhìn thứ nhất: chỗ đứng soi, tay và đèn của artist gắn vào máy quay lúc chạy
            p.choSoi = new GameObject("ChoSoi").transform; p.choSoi.SetParent(goc, false); p.choSoi.localPosition = new(0, 1.62f, -.75f); p.choSoi.localRotation = Quaternion.Euler(-2, 0, 0);
            p.tay = ((GameObject)PrefabUtility.InstantiatePrefab(Prefab("TayCamDen"), goc)).transform; p.tay.name = "TayCamDen"; foreach (var r in p.tay.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            var dp = new GameObject("DenPin", typeof(Light)).GetComponent<Light>(); dp.transform.SetParent(p.tay, false); dp.transform.localPosition = new(.117f, -.07f, .66f); dp.type = LightType.Spot; dp.color = Hex("#FFE9C2"); dp.intensity = 26; dp.range = 14; dp.spotAngle = 30; dp.innerSpotAngle = 13; dp.shadows = LightShadows.Soft; dp.shadowNearPlane = .2f; p.denPin = dp;

            p.denPinTay = ((GameObject)PrefabUtility.InstantiatePrefab(Prefab("DenPin"), goc)).transform; p.denPinTay.name = "DenPinTay"; foreach (var r in p.denPinTay.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off; p.denPinTay.gameObject.SetActive(false);

            // Đại diện phản biện hiện qua màn chiếu, đứng giữa bàn và tủ kính
            var bdt = new GameObject("DoiThu").transform; bdt.SetParent(goc, false); bdt.localPosition = new(.77f, .12f, 2.35f); bdt.localRotation = Quaternion.Euler(0, 180, 0); var dt = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("DaiDienPhanBien"), bdt); var pose = dt.AddComponent<NpcPose>(); pose.model = dt.transform; pose.gestures = true; p.bongDoiThu = bdt; p.doiThu = dt.GetComponentsInChildren<Renderer>(); foreach (var r in p.doiThu) r.shadowCastingMode = ShadowCastingMode.Off;
            p.vatBongMuc = Mat("M_BongMuc", "HTK/BongMuc", null); ChoSaBan(p); ChoKyUc(p); ChoMua(p); return p;
        }

        /// <summary>La bàn trên bàn: cùng model, cùng cỡ so với cái bàn như lúc gắn mảnh đồng (GameBuilder.LapLaBan). Ba khe luôn có, ba mảnh chỉ hiện khi đã gắn xong.</summary>
        internal const float LaBanTo = 1.2f;
        static void LaBan(GameObject g, PhongLuuTru p)
        {
            Transform Gan(string ten) { var o = ((GameObject)PrefabUtility.InstantiatePrefab(Prefab(ten), g.transform)).transform; foreach (var r in o.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off; return o; }
            Gan("LaBanKhe"); p.manhLaBan = Gan("LaBanManh").gameObject; p.manhLaBan.SetActive(false);
        }

        /// <summary>Tấm mưa ngay ngoài kính cửa sổ, tắt sẵn; đêm mở đầu mới bật (PhongLuuTru.Bao)</summary>
        internal static void ChoMua(PhongLuuTru p)
        {
            p.troiDem = p.transform.Find("TroiDem").GetComponent<Renderer>(); var t = p.transform.Find("MuaKinh"); if (!t) { t = GameObject.CreatePrimitive(PrimitiveType.Quad).transform; UnityEngine.Object.DestroyImmediate(t.GetComponent<Collider>()); t.name = "MuaKinh"; t.SetParent(p.transform, false); }
            t.SetLocalPositionAndRotation(new(5.53f, 1.95f, 0), Quaternion.Euler(0, 90, 0)); t.localScale = new(3.1f, 2, 1); p.muaKinh = t.GetComponent<Renderer>(); p.muaKinh.shadowCastingMode = ShadowCastingMode.Off; p.muaKinh.receiveShadows = false; p.muaKinh.sharedMaterial = Mat("M_MuaKinh", "HTK/MuaKinh", null); t.gameObject.SetActive(false);
        }

        /// <summary>Cuốn sổ mở được nằm trùng chỗ cuốn sổ đóng, với hai ngọn đèn ánh biển. Chạy lại trên cảnh đã dựng thì chỉ gắn lại, không sinh thêm.</summary>
        internal static void ChoKyUc(PhongLuuTru p)
        {
            var so = p.transform.Find("DoDac/SoHaiTrinh"); var k = p.kyUc; if (!k) { k = p.kyUc = new GameObject("SoMo", typeof(MoKyUc)).GetComponent<MoKyUc>(); k.transform.SetParent(p.transform, false); }
            k.transform.SetLocalPositionAndRotation(so.localPosition, so.localRotation); k.phong = p; k.soDong = so.gameObject;
            Transform Mieng(string ten, Vector3 cho) { var t = k.transform.Find(ten); if (!t) { t = ((GameObject)PrefabUtility.InstantiatePrefab(Prefab(ten), k.transform)).transform; } t.localPosition = cho; t.gameObject.SetActive(false); return t; }
            k.than = Mieng("SoMoThan", Vector3.zero); k.bia = Mieng("SoMoBia", new(.143f, .054f, 0));
            Light Den(string ten, LightType kieu, Vector3 cho, float xa) { var t = k.transform.Find(ten); var l = t ? t.GetComponent<Light>() : new GameObject(ten, typeof(Light)).GetComponent<Light>(); l.transform.SetParent(k.transform, false); l.transform.localPosition = cho; l.type = kieu; l.range = xa; l.shadows = LightShadows.None; l.enabled = false; return l; }
            k.denSo = Den("DenSo", LightType.Point, new(0, .52f, .05f), 3.6f); var b = k.denBien = Den("DenBien", LightType.Spot, new(0, .10f, 0), 9); b.transform.rotation = p.transform.rotation * Quaternion.LookRotation(new Vector3(.12f, 1, .55f)); b.spotAngle = 142; b.innerSpotAngle = 100; b.color = Hex("#7FF0E6");
            k.giay = Mat("M_TrangSo", "HTK/TrangSo", m => m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/T_TrangSo.png")));
            k.tranhBao = Load<Texture2D>("Art/Textures/T_TrangSo2.png");
            k.hat = Mat("M_HatKyUc", "HTK/HaoQuang", m => { m.SetFloat("_Tia", 0); m.SetFloat("_Manh", 1.6f); m.SetColor("_Mau", new Color(.55f, 1.5f, 1.45f)); });
            k.nuoc = Mat("M_NuocKyUc", "HTK/Water", m => { m.SetFloat("_TheoCanh", 1); m.SetFloat("_Trong", 1.5f); m.SetColor("_Shallow", Hex("#4FD6C8")); m.SetColor("_Mid", Hex("#1E93A0")); m.SetColor("_Deep", Hex("#0E4A66")); m.SetColor("_Sky", Hex("#7FB9B4")); m.SetColor("_Dinh", Hex("#2E6E80")); m.SetColor("_Foam", Hex("#A9E2DA")); m.SetVector("_SunDir", new(-.62f, .62f, .5f)); });
        }

        /// <summary>Cái bàn rỗng lòng để sa bàn dâng lên, và danh sách đồ phải cất khi sa bàn mở. Chạy lại trên cảnh đã dựng không sinh thêm bàn.</summary>
        internal static void ChoSaBan(PhongLuuTru p)
        {
            var do_ = p.transform.Find("DoDac"); if (!p.banSaBan) DungBanMo(p, do_);
            var ten = new HashSet<string> { "BanNghienCuu", "SoHaiTrinh", "LaBanKy", "TaiLieu", "But", "LoMuc", "CuonGiay", "MayTinhBang" }; var con = do_.Cast<Transform>().ToArray();
            p.doCat = con.Where(t => ten.Contains(t.name) || t.name == "DenTreo" && t.localPosition.x == 0).Select(t => t.gameObject).ToArray(); p.vo = con.First(t => t.name == "PhongLuuTru").GetComponentsInChildren<Renderer>();
        }
        /// <summary>Bàn tách đôi, đứng quay cùng chiều cái bàn trong phòng. Đồ trên bàn là bản sao nằm gọn trên từng nửa, trượt theo nó.</summary>
        static void DungBanMo(PhongLuuTru p, Transform do_)
        {
            var g = p.banSaBan = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("BanSaBan"), do_); g.transform.SetLocalPositionAndRotation(new(0, 0, .1f), Quaternion.Euler(0, 180, 0)); var b = g.AddComponent<BanMo>(); var m = g.transform.Find("Model");
            b.nuaTruoc = m.Find("NuaTruoc"); b.nuaSau = m.Find("NuaSau"); b.longBan = m.Find("LongBan"); Transform Nut(string ten) { var t = new GameObject(ten).transform; t.SetParent(g.transform, false); return t; } b.doTruoc = Nut("DoTruoc"); b.doSau = Nut("DoSau");
            foreach (var (ten, truoc, x, z, xoay) in new[] { ("MayTinhBang", true, .36f, -.34f, 184f), ("SoHaiTrinh", false, -.62f, .15f, 172f), ("TaiLieu", false, .57f, .16f, 168f), ("But", false, .82f, .03f, 200f), ("LoMuc", false, .86f, .2f, 180f), ("CuonGiay", false, -.26f, .385f, 265f) })
            { var o = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(ten), truoc ? b.doTruoc : b.doSau); o.transform.SetLocalPositionAndRotation(new(-x, .79f, -z), Quaternion.Euler(0, xoay - 180, 0)); foreach (var c in o.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c); }
            g.SetActive(false);
        }
    }
}
