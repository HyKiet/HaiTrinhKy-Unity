using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static HTK.EditorTools.IslandBuilder;

namespace HTK.EditorTools
{
    /// <summary>
    /// Ráp ba hòn đảo của hải trình (DaoLon, DaoNho, ConCat) thành prefab: lưới từ Blender cộng cây, bụi, đá rêu dùng chung với các cảnh khác.
    /// Chỗ từng vật: Data/dao-bien-cho.json do Tools/dung-dao-bien.py sinh. Đổi trong tool rồi chạy menu này để ráp lại; prefab giữ nguyên GUID nên cảnh không phải gắn lại.
    /// </summary>
    static class DaoBienBuilder
    {
        internal static readonly string[] Ten = { "DaoLon", "DaoNho", "ConCat" };
        [MenuItem("Hải Trình Ký/Dựng lại cảnh/Prefab đảo của hải trình", false, 64)] internal static void DungLai() { Models(); foreach (var t in Ten) Dung(t, true); AssetDatabase.SaveAssets(); }
        internal static GameObject Dung(string ten, bool lamLai = false)
        {
            var path = Root + $"Art/Prefabs/{ten}.prefab"; var cu = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (cu && !lamLai) return cu;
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
    }
}
