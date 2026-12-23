using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace HTK.EditorTools
{
    /// <summary>Đối chiếu Data/hang-muc.json với Art/Models: hạng mục nào còn dùng hình tạm, đã thay, thiếu xương hay còn ô vật liệu trống</summary>
    static class KiemTraModel
    {
        static readonly string[] Xuong = { "Hips", "Spine", "Neck", "Head", "UpperR", "UpperL", "ForeR", "ForeL", "HandR", "HandL", "ThighR", "ThighL", "ShinR", "ShinL", "FootR", "FootL" };

        [MenuItem("Hải Trình Ký/Kiểm tra model của artist")]
        static void Chay() => Debug.Log(BaoCao());

        public static string BaoCao()
        {
            const string goc = "Assets/HaiTrinhKy/"; var b = new StringBuilder(); int linh = 0, tam = 0, chua = 0; var ds = J.Doc(File.ReadAllText(goc + "Data/hang-muc.json"))["hangMuc"];
            foreach (var m in ds)
            {
                string f = m["file"].S, tt, them = ""; string duong = $"{goc}Art/Models/{f}.fbx";
                if (f == "") { chua++; tt = "chưa có"; }
                else if (!File.Exists(duong)) { chua++; tt = "THIẾU FILE"; }
                else
                {
                    bool cua = m["tinhTrang"].S == "linh" || Md5(duong) != m["tamMd5"].S; if (cua) linh++; else tam++; tt = cua ? "ĐÃ THAY" : "hình tạm"; var g = AssetDatabase.LoadAssetAtPath<GameObject>(duong);
                    if (g)
                    {
                        var r = g.GetComponentsInChildren<Renderer>(true); if (r.Length > 0) { var k = r[0].bounds; foreach (var x in r) k.Encapsulate(x.bounds); them = $"{k.size.x:F2} × {k.size.y:F2} × {k.size.z:F2} m"; }
                        if (r.Any(x => x.sharedMaterials.Any(v => !v))) them += ", CÓ Ô VẬT LIỆU TRỐNG";
                        if (r.Any(x => x is SkinnedMeshRenderer) || string.CompareOrdinal(m["ma"].S, "A08") < 0) { var co = g.GetComponentsInChildren<Transform>(true).Select(x => x.name).ToHashSet(); var thieu = Xuong.Where(x => !co.Contains(x)).ToList(); if (thieu.Count > 0) them += ", THIẾU XƯƠNG " + string.Join(" ", thieu); }
                    }
                }
                b.AppendLine($"{m["ma"].S}  {tt,-10}  {m["ten"].S}  {(f == "" ? "" : f + ".fbx")}  {them}");
            }
            return $"Model của artist: {linh} đã thay, {tam} hình tạm, {chua} chưa có (tổng {ds.Count})\n{b}";
        }
        static string Md5(string f) { using var m = MD5.Create(); return BitConverter.ToString(m.ComputeHash(File.ReadAllBytes(f))).Replace("-", "").ToLowerInvariant(); }
    }
}
