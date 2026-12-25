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
