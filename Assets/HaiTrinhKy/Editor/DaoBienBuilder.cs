using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static HTK.EditorTools.IslandBuilder;

namespace HTK.EditorTools
{
    /// <summary>
    /// Ráp ba hòn đảo của hải trình (DaoLon, DaoNho, ConCat) thành prefab: lưới từ Blender cộng cây, bụi, đá rêu dùng chung với các cảnh khác.
    /// DaoHoangSa là đảo của Chương 1B (cùng đất, cây, trại, cầu gỗ, cỏ; chưa có miếu, bia, cọc) để ghe cập bến ở cuối hải trình rồi vào 1B vẫn là hòn đảo ấy.
    /// Chỗ từng vật: Data/dao-bien-cho.json do Tools/dung-dao-bien.py sinh. Đổi trong tool rồi chạy menu này để ráp lại; prefab giữ nguyên GUID nên cảnh không phải gắn lại.
    /// </summary>
    static class DaoBienBuilder
    {
        internal static readonly string[] Ten = { "DaoLon", "DaoNho", "ConCat", "DaoHoangSa" };
        [MenuItem("Hải Trình Ký/Dựng lại cảnh/Prefab đảo của hải trình", false, 64)] internal static void DungLai() { Models(); foreach (var t in Ten) Dung(t, true); AssetDatabase.SaveAssets(); }
        internal static GameObject Dung(string ten, bool lamLai = false)
        {
            var path = Root + $"Art/Prefabs/{ten}.prefab"; var cu = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (cu && !lamLai) return cu; if (ten == "DaoHoangSa") return DungHoangSa(path);
            var g = new GameObject(ten); var m = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>($"Art/Models/{ten}.fbx"), g.transform); m.name = "Model";
            foreach (var r in m.GetComponentsInChildren<MeshRenderer>()) if (r.name is "Dat" or "Co" or "Hoa") r.shadowCastingMode = ShadowCastingMode.Off;
            var cay = new GameObject("Cay").transform; cay.SetParent(g.transform, false);
            foreach (var v in J.Doc(Load<TextAsset>("Data/dao-bien-cho.json").text)[ten])
            {
                var o = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(v["m"].S), cay); o.transform.SetLocalPositionAndRotation(Web.T3(v["p"][0].F, v["p"][1].F, v["p"][2].F), Quaternion.Euler(0, v["q"].F, 0)); o.transform.localScale = new(v["s"][0].F, v["s"][1].F, v["s"][2].F);
                foreach (var c in o.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c); if (v["m"].S.StartsWith("Bui")) foreach (var r in o.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            }
            var p = PrefabUtility.SaveAsPrefabAsset(g, path); Object.DestroyImmediate(g); return p;
        }
        // Người, ghe, vòm trời, và những thứ người chơi sẽ tự tay dựng ở 1B thì không có trong prefab
        static readonly string[] KhongCo = { "Mieu", "BinhPhong", "BiaDa", "PhamHuuNhat", "CaiThuyen", "GheBau", "VomTroi", "CoCat", "MuongBien" };
        static GameObject DungHoangSa(string path)
        {
            var g = new GameObject("DaoHoangSa"); var items = Vat1B(); var noiDung = IslandContent.Load(Load<TextAsset>("Data/Ch1B/ch1b.json")); var (ghe, dock, _) = Ben(items); int phongBa = 0;
            void Dat(string m, Vector3 p, Quaternion q, Vector3 s)
            {
                var o = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(m), g.transform); o.transform.SetPositionAndRotation(p, q); o.transform.localScale = s; foreach (var c in o.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                if (m.StartsWith("Bui")) foreach (var r in o.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            }
            foreach (var x in items) { if (KhongCo.Contains(x.m) || BoCay(x, noiDung, dock)) continue; var m = x.m == "CayPhongBa" && phongBa++ % 2 == 1 ? "CayPhongBa2" : x.m; Dat(m, V(x.p), Quaternion.LookRotation(V(x.f), V(x.u)), V(x.s)); }
            Dat("CauGo", dock, Quaternion.identity, Vector3.one); DongCo1B(g.transform);
            var cho = new GameObject("ChoGhe").transform; cho.SetParent(g.transform, false); cho.SetPositionAndRotation(ghe.GetPosition(), ghe.rotation); // HaiTrinh đặt đảo sao cho chỗ này trùng chỗ ghe đậu
            var p = PrefabUtility.SaveAsPrefabAsset(g, path); Object.DestroyImmediate(g); return p;
        }
    }
}
