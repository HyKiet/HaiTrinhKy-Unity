using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HTK
{
    /// <summary>Cảnh 3D để mờ sau tờ giấy, trang sổ. Người chơi không chạm vào cảnh, máy quay chỉ lắc nhẹ cho nền có hồn.</summary>
    public partial class SanKhau
    {
        /// <summary>Lớp hậu kỳ làm mờ, chỉ bật khi có tờ giấy che phía trước</summary>
        public Volume mo; San canh = San.Ban; bool coNen;
        /// <summary>Đang mở sổ hay cài đặt trên cảnh chơi: cũng làm mờ cảnh</summary>
        public void MoSau(bool co) => mo.enabled = co || coNen;
        /// <summary>Cảnh nào, trời nào, máy quay đứng đâu và nhìn đâu (tọa độ Unity)</summary>
        static readonly Dictionary<string, (San san, string khi, Vector3 tu, Vector3 toi, float goc)> CacNen = new()
        {
            ["bien"] = (San.HaiTrinh, "haiTrinh", new(15, 7, -17), new(-6, 5, 12), 42),
            ["binhMinh"] = (San.HaiTrinh, "binhMinh", new(-15, 5, -19), new(5, 6, 12), 42),
            ["phong"] = (San.Phong, "phong", new(.3f, 1.75f, -3.2f), new(-.2f, 1.15f, 3), 50),
            ["tram"] = (San.TramBao, "baoDao", new(26, 9, -22), new(0, 8, 8), 42),
            ["dao"] = (San.DaoXanh, "ngay", new(26, 13, -34), new(0, 4, 4), 42),
        };
        void DatNen(string ten)
        {
            var n = CacNen[ten]; may.khoa = true; if (n.san == San.Phong) phong.LamNen();
            if (n.san == San.HaiTrinh)
            {
                foreach (var x in new[] { "Phao", "Ran", "Con" }) haiTrinh[x].gameObject.SetActive(false); bienHaiTrinh.gameObject.SetActive(true); bienHaiTrinh.transform.position = Vector3.zero; ghe.localScale = Vector3.one; Shader.SetGlobalVector("_HTSo", Vector4.zero);
                if (ten == "bien") MauBien("#0d3a5c", "#137a86", "#5fd0bf", "#ffe3b0"); else MauBien("#2a3f68", "#4a7f92", "#8fc4b8", "#ffb98a");
            }
            float dau = Time.time; may.tuDat = c =>
            {
                float t = Time.time - dau; if (n.san == San.HaiTrinh) ghe.SetPositionAndRotation(Vector3.up * (.12f * Mathf.Sin(t * 1.2f) - .15f), Web.Q(0, Mathf.PI / 2, 0) * Quaternion.Euler(1.8f * Mathf.Sin(t * .9f), 0, 1.3f * Mathf.Sin(t * 1.1f)));
                var ngang = Vector3.Cross(Vector3.up, n.toi - n.tu); c.fieldOfView = n.goc; c.transform.position = n.tu + ngang * (.022f * Mathf.Sin(t * .23f)) + Vector3.up * (ngang.magnitude * .008f * Mathf.Sin(t * .31f)); c.transform.LookAt(n.toi);
            };
        }
        /// <summary>Màu nước của cảnh hải trình: sâu, vừa, cạn, ánh trời</summary>
        public void MauBien(string sau, string vua, string can, string anh) { var m = bienHaiTrinh.material; m.SetColor("_Deep", Web.Mau(sau)); m.SetColor("_Mid", Web.Mau(vua)); m.SetColor("_Shallow", Web.Mau(can)); m.SetColor("_Anh", Web.Mau(anh)); }
    }
}
