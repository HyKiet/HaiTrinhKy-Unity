using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static HTK.EditorTools.IslandBuilder;

namespace HTK.EditorTools
{
    /// <summary>
    /// Xếp hòn đảo của Trạm 48860 (chương 2) vào cảnh Game (GameBuilder gọi sau khi đã đặt nhà trạm): mặt đất, cây, đá, đồng cỏ, va chạm, nhân vật, trời.
    /// Chỗ cây và đá: Data/dao-tram-cho.json do Tools/dung-dao-tram.py sinh, muốn đổi thì sửa trong tool rồi chạy lại.
    /// </summary>
    static class DaoBuilder
    {
        /// <summary>Loài cỏ dày ba mức chi tiết (Tools/dung-dong-co.py), đảo 1B và đảo chương 2 dùng chung</summary>
        internal static DongCo.Loai CoDay(float cach, float xa, float cao0, float cao1)
        {
            var l = Load<GameObject>("Art/Models/ThienNhien/CoDay.fbx").GetComponentsInChildren<MeshFilter>(true).ToDictionary(f => f.name, f => f.sharedMesh);
            return new() { ten = "Co", luoi = new[] { l["Co0"], l["Co1"], l["Co2"] }, vat = Mat("M_CoDay", "HTK/CoDay", null), cach = cach, xa = xa, cao0 = cao0, cao1 = cao1 };
        }
        internal static DongCo.Loai HoaDo(float cach, float xa, float nguong) => new()
        {
            ten = "HoaDo", luoi = new[] { AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Flowers/PT_Poppy_02.prefab") is { } hoa ? hoa.GetComponentsInChildren<MeshFilter>(true).Single(f => f.name.EndsWith("_LOD1")).sharedMesh : null }, // máy chưa có gói thì chỉ thiếu hoa đỏ
            vat = Load<Material>("Art/Materials/M_HoaDoTram.mat"), cach = cach, xa = xa, cao0 = .58f, cao1 = .94f, hoa = true, nguong = nguong
        };
        internal static DaoTram Dung(Canh canh, Camera cam)
        {
            var goc = canh.transform; var d = goc.gameObject.AddComponent<DaoTram>(); Transform Nhom(string n) { var t = new GameObject(n).transform; t.SetParent(goc, false); return t; }
            foreach (var n in new[] { "Dat", "Cay" }) { var t = canh.vat.First(v => v.name == n); for (int i = t.childCount - 1; i >= 0; i--) UnityEngine.Object.DestroyImmediate(t.GetChild(i).gameObject); }

            // Mặt đất
            var dat = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>("Art/Models/DaoTram.fbx"), goc); dat.name = "DatDao"; foreach (var r in dat.GetComponentsInChildren<MeshRenderer>()) { r.shadowCastingMode = ShadowCastingMode.Off; r.gameObject.AddComponent<MeshCollider>(); }

            // Cây, bụi, đá
            Mat("M_DaReu", "HTK/Stylized", null).SetColor("_BaseColor", Hex("#DCDCE6")); var cay = Nhom("CayDao"); foreach (var v in J.Doc(Load<TextAsset>("Data/dao-tram-cho.json").text)["vat"])
            {
                var m = v["m"].S; var g = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(m), cay); g.transform.SetLocalPositionAndRotation(Web.T3(v["p"][0].F, v["p"][1].F, v["p"][2].F), Quaternion.Euler(0, v["q"].F, 0)); g.transform.localScale = new(v["s"][0].F, v["s"][1].F, v["s"][2].F);
                if (m.StartsWith("Bui")) foreach (var r in g.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            }

            // Va chạm của công trình đi theo lưới hình của chính nó; hoạt động bật tắt theo lúc dựng
            var vc = Nhom("VaCham"); d.vaCham = new[] { "Nen", "Tram", "TuongTruoc", "CauTau", "KhiTuong", "HaiDang", "MayPhat", "BanDien" }.Select(n =>
            {
                var t = new GameObject(n).transform; t.SetParent(vc, false); if (n == "TuongTruoc") { foreach (var (a, b) in new[] { (-9.3f, -2.85f), (-1.15f, 5.3f) }) { var h = new GameObject("Hop", typeof(BoxCollider)); h.transform.SetParent(t, false); h.transform.position = Web.T3((a + b) / 2, 4, -6.05f); h.GetComponent<BoxCollider>().size = new(b - a, 3.2f, .3f); } return t; } // chừa ô cửa để đi qua
                foreach (var f in canh.vat.First(x => x.name == n).GetComponentsInChildren<MeshFilter>()) { var c = new GameObject("Luoi", typeof(MeshCollider)); c.transform.SetParent(t, false); c.transform.SetPositionAndRotation(f.transform.position, f.transform.rotation); c.transform.localScale = f.transform.lossyScale; c.GetComponent<MeshCollider>().sharedMesh = f.sharedMesh; }
                return t;
            }).ToArray();
            foreach (var (n, r) in new[] { ("ChenGio", .3f), ("CotSong", .45f) }) { var c = new GameObject("Cot" + n, typeof(CapsuleCollider)); c.transform.SetParent(vc, false); var p = canh.vat.First(x => x.name == n).position; c.transform.position = new(p.x, 4, p.z); var k = c.GetComponent<CapsuleCollider>(); k.radius = r; k.height = 6; }

            // Đồng cỏ
            var co = new GameObject("DongCo", typeof(DongCo)).GetComponent<DongCo>(); co.transform.SetParent(goc, false); co.so = Load<TextAsset>("Data/dao-tram.bytes"); var luoi = Load<GameObject>("Art/Models/ThienNhien/CoHoa.fbx").GetComponentsInChildren<MeshFilter>(true).ToDictionary(f => f.name, f => f.sharedMesh); Mesh[] L(params string[] n) => n.Select(x => luoi[x]).ToArray();
            var vHoa = Mat("M_CoHoa", "HTK/CoDay", m => { m.SetTexture("_BaseMap", Load<Texture2D>("Art/Textures/T_CoHoa.png")); m.SetFloat("_Anh", 1); m.EnableKeyword("_ANH"); });
            co.loai = new[]
            {
                CoDay(.37f, 94, .44f, .72f),
                HoaDo(.87f, 48, .08f),
                new DongCo.Loai { ten = "HoaChuong", luoi = L("HoaChuong"), vat = vHoa, cach = 2.6f, xa = 34, cao0 = .23f, cao1 = .38f, hoa = true, nguong = .35f },
                new DongCo.Loai { ten = "HoaDat", luoi = L("HoaDat"), vat = vHoa, cach = 1.65f, xa = 42, cao0 = .28f, cao1 = .44f, hoa = true, nguong = .04f },
                new DongCo.Loai { ten = "LaTron", luoi = L("LaTron"), vat = vHoa, cach = 2.2f, xa = 40, cao0 = .5f, cao1 = .8f, hoa = true, nguong = .12f },
                new DongCo.Loai { ten = "DuongXi", luoi = L("DuongXi"), vat = vHoa, cach = 2.8f, xa = 40, cao0 = .5f, cao1 = .8f, hoa = true, nguong = .2f },
                new DongCo.Loai { ten = "LaNhon", luoi = L("LaNhon"), vat = vHoa, cach = 2.4f, xa = 48, cao0 = .55f, cao1 = .9f, hoa = true, nguong = .1f },
            };
            d.co = co;

            // Thực tập sinh và kỹ thuật viên
            var pl = new GameObject("NguoiChoi", typeof(CharacterController), typeof(PlayerController), typeof(PlayerRig)) { layer = 2 }; pl.transform.SetParent(goc, false); pl.transform.localPosition = new(-2, 3, 40); var cc = pl.GetComponent<CharacterController>(); cc.height = 1.7f; cc.radius = .3f; cc.skinWidth = .03f; cc.center = Vector3.up * .88f; cc.stepOffset = .38f; cc.slopeLimit = 58;
            var than = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("ThucTapSinh"), pl.transform); foreach (var t in than.GetComponentsInChildren<Transform>(true)) if (t.name == "DayThung") t.gameObject.SetActive(false); var rig = pl.GetComponent<PlayerRig>(); rig.model = than.transform; d.nguoi = pl.GetComponent<PlayerController>(); d.nguoi.rig = rig; pl.transform.localScale = Vector3.one * 1.12f;
            var kt = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("KyThuatVien"), goc); kt.name = "KyThuatVien"; kt.transform.localScale = Vector3.one * 1.14f; var kc = kt.AddComponent<CapsuleCollider>(); kc.radius = .32f; kc.height = 1.75f; kc.center = Vector3.up * .88f; d.ban = kt.AddComponent<NpcPose>(); d.ban.model = kt.transform.GetChild(0); d.ban.player = pl.transform; d.ban.phaseOffset = 1.3f;

            // Trời và chỉnh màu riêng của đảo
            d.vatTroi = Mat("M_TroiDao", "HTK/Troi", m => m.SetTexture("_May", Load<Texture2D>("Art/Textures/T_MayTroi.png")));
            var pr = Load<VolumeProfile>("Settings/HauKy_Dao.asset"); if (!pr) { pr = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(pr, Root + "Settings/HauKy_Dao.asset"); T Add<T>() where T : VolumeComponent { var x = pr.Add<T>(true); x.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(x, pr); return x; } var ca = Add<ColorAdjustments>(); ca.postExposure.value = .08f; ca.contrast.value = 10; ca.saturation.value = 6; var bl = Add<Bloom>(); bl.threshold.value = .9f; bl.intensity.value = .45f; bl.scatter.value = .68f; EditorUtility.SetDirty(pr); }
            d.mauSac = new GameObject("MauSac", typeof(Volume)).GetComponent<Volume>(); d.mauSac.transform.SetParent(goc, false); d.mauSac.isGlobal = true; d.mauSac.priority = 5; d.mauSac.sharedProfile = pr; return d;
        }
    }
}
