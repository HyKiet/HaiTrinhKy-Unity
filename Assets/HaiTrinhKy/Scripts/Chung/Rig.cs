using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Xoay khớp bằng code theo trục của NHÂN VẬT (x = sang phải, y = lên, z = ra trước), không cần hoạt ảnh.
    /// Model mới chỉ cần đặt tên xương giống nhau: Hips, Spine, Neck, Head, UpperR/L, ForeR/L, HandR/L, ThighR/L, ShinR/L.
    /// </summary>
    public class Rig
    {
        class Joint { public Transform t; public Quaternion rest, toRoot; }
        readonly Dictionary<string, Joint> joints = new();
        readonly Transform root;

        public Rig(Transform root)
        {
            this.root = root;
            foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (!joints.ContainsKey(t.name)) joints[t.name] = new Joint { t = t };
            Capture();
        }
        public Transform Bone(string n) => joints.TryGetValue(n, out var j) ? j.t : null;
        void Capture()
        {
            foreach (var j in joints.Values)
            {
                j.rest = j.t.localRotation;
                j.toRoot = Quaternion.Inverse(root.rotation) * (j.t.parent ? j.t.parent.rotation : Quaternion.identity);
            }
        }
        /// <summary>Quay khớp quanh trục của nhân vật, tính từ tư thế gốc (radian, x âm = đưa tay ra trước)</summary>
        public void Set(string bone, float x, float y = 0, float z = 0)
        {
            if (!joints.TryGetValue(bone, out var j)) return;
            var q = Quaternion.Euler(x * Mathf.Rad2Deg, y * Mathf.Rad2Deg, z * Mathf.Rad2Deg);
            j.t.localRotation = Quaternion.Inverse(j.toRoot) * q * j.toRoot * j.rest;
        }
        /// <summary>Như Set nhưng chỉ phủ một phần w (0..1) lên tư thế khung hình này đang có</summary>
        public void Pha(string bone, float w, float x, float y = 0, float z = 0)
        {
            if (!joints.TryGetValue(bone, out var j)) return;
            var q = Quaternion.Euler(x * Mathf.Rad2Deg, y * Mathf.Rad2Deg, z * Mathf.Rad2Deg); j.t.localRotation = Quaternion.Slerp(j.t.localRotation, Quaternion.Inverse(j.toRoot) * q * j.toRoot * j.rest, w);
        }
        /// <summary>
        /// Đưa cổ tay ("R" hay "L") tới đúng một điểm: gập vai và khuỷu theo tam giác hai đoạn tay. khuyu: hướng chỏ tay chìa ra; w: phủ một phần lên tư thế đang có.
        /// </summary>
        public void Voi(string tay, Vector3 dich, Vector3 khuyu, float w = 1)
        {
            Transform u = Bone("Upper" + tay), f = Bone("Fore" + tay), h = Bone("Hand" + tay); if (!u || !f || !h || w <= 0) return;
            float a = Vector3.Distance(u.position, f.position), b = Vector3.Distance(f.position, h.position); var v = dich - u.position; float d = Mathf.Clamp(v.magnitude, Mathf.Abs(a - b) + .01f, a + b - .004f); var h0 = v.normalized; dich = u.position + h0 * d;
            float c = Mathf.Clamp((a * a + d * d - b * b) / (2 * a * d), -1, 1); var cho = u.position + h0 * (a * c) + Vector3.ProjectOnPlane(khuyu, h0).normalized * (a * Mathf.Sqrt(1 - c * c));
            var qu = u.rotation; var qf = f.rotation; u.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(f.position - u.position, cho - u.position), w) * qu; f.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(h.position - f.position, dich - f.position), w) * f.rotation;
        }
        /// <summary>Trả mọi khớp về tư thế gốc</summary>
        public void VeGoc() { foreach (var j in joints.Values) if (j.t != root) j.t.localRotation = j.rest; }
        /// <summary>Lấy tay phải soi gương sang tay trái (model Phạm Hữu Nhật có tay trái co lại để cầm cuộn chỉ dụ)</summary>
        public void MirrorLeftArm()
        {
            Align("UpperL", "ForeL", "UpperR", "ForeR"); Align("ForeL", "HandL", "ForeR", "HandR"); Capture();
        }
        void Align(string a, string b, string ra, string rb)
        {
            Transform A = Bone(a), B = Bone(b), RA = Bone(ra), RB = Bone(rb);
            if (!A || !B || !RA || !RB) return;
            var d = root.InverseTransformDirection(RB.position - RA.position); d.x = -d.x;
            A.rotation = Quaternion.FromToRotation(B.position - A.position, root.TransformDirection(d)) * A.rotation;
        }
    }
}
