using System;
using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Chánh đội trưởng Phạm Hữu Nhật cùng làm với người chơi: nhận lệnh xong thì đi theo, tới việc thì vào đúng chỗ của mình.
    /// IslandGame gọi Toi() để đưa ông tới chỗ làm, Thoi() để ông lại đi theo; TuDo = cảnh phim tự dời ông (lên giàn giáo, lên ghe).
    /// </summary>
    public class DoiTruong : MonoBehaviour
    {
        public PlayerRig rig; public NpcPose npc; public Transform nguoi;
        /// <summary>Lưới không có cuộn chỉ dụ trên tay, dùng từ lúc bắt tay vào làm</summary>
        public SkinnedMeshRenderer da; public Mesh tayKhong;
        [NonSerialized] public Heightmap dat;
        public bool Theo { get; private set; }
        public bool Lam { get; private set; }
        public bool TuDo { get; set; }
        /// <summary>Đi nhanh nhất lúc vào việc (m/s)</summary>
        [NonSerialized] public float nhanh = 5.6f;
        const float Gan = 2.1f, Xa = 3.6f;
        readonly List<Vector3> duong = new(); Vector3 dich, dichCu; Vector3? nhin; float dung, v, tinhLuc; bool di, den;

        void Awake() { if (rig) rig.enabled = false; }
        /// <summary>Cất cuộn chỉ dụ, đi cùng người chơi</summary>
        public void DiCung()
        {
            if (Theo) return; Theo = true; npc.Nghi(); if (tayKhong) da.sharedMesh = tayKhong; rig.enabled = true;
            foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
        }
        /// <summary>Tới một chỗ rồi quay mặt về nhinVe</summary>
        public void Toi(Vector3 cho, Vector3 nhinVe, float sat = .12f) { Lam = true; dich = cho; nhin = nhinVe; dung = sat; di = true; den = false; tinhLuc = 0; }
        public bool DaToi => Lam && den;
        public void Nhin(Vector3 p) => nhin = p;
        public void Dat(Vector3 p, Vector3 nhinVe) { transform.position = p; nhin = nhinVe; di = false; den = true; v = 0; rig.speed = 0; var d = nhinVe - p; d.y = 0; if (d.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(d); }
        public void Thoi() { Lam = false; di = false; nhin = null; TuDo = false; rig.Hold(PlayerRig.Tool.None); rig.dang.Lam(DangLam.Kieu.Khong); }

        bool Trong(float x, float z)
        {
            float y = dat.Sample(x, z); if (y < -.3f) return false; var p = new Vector3(x, y, z);
            return !Physics.CheckCapsule(p + Vector3.up * .75f, p + Vector3.up * 1.4f, .34f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }
        static Vector3 Bang(Vector3 a) { a.y = 0; return a; }
        void Update()
        {
            if (!Theo || TuDo || dat == null) return; float dt = Mathf.Min(Time.deltaTime, .1f); var o = transform.position; var toi = Bang(nguoi.position - o);
            if (!Lam)
            {
                // Đi chếch phía sau bên phải người chơi để không che máy quay
                if (di ? toi.magnitude < Gan : toi.magnitude > Xa) di = !di;
                if (di) { dich = nguoi.position + nguoi.right * 1.5f - nguoi.forward * .7f; if (!Trong(dich.x, dich.z)) dich = nguoi.position; dung = .5f; }
                nhin = di ? null : nguoi.position;
            }
            var huong = Vector3.zero; float con = 0;
            if (di)
            {
                if (Time.time > tinhLuc && (tinhLuc == 0 || Bang(dich - dichCu).magnitude > .8f || duong.Count == 0)) { tinhLuc = Time.time + .7f; dichCu = dich; duong.Clear(); var p = GridPath.Find(o, dich, Mathf.Max(.05f, dung - .3f), Trong) ?? GridPath.Find(o, dich, dung + 1.3f, Trong); if (p != null) duong.AddRange(p); }
                while (duong.Count > 0 && Bang(duong[0] - o).magnitude < .3f) duong.RemoveAt(0);
                var d = Bang(dich - o); con = d.magnitude; if (con <= dung) { if (Lam) { di = false; den = true; } } else huong = (duong.Count > 0 ? Bang(duong[0] - o) : d).normalized;
            }
            float muon = huong == Vector3.zero ? 0 : Lam ? Mathf.Clamp(con * 3, 1.2f, nhanh) : Mathf.Clamp(con * 1.7f, 2, con > 12 ? 9 : 6.6f); v = Mathf.Lerp(v, muon, 1 - Mathf.Exp(-9 * dt));
            var buoc = huong * Mathf.Min(v * dt, con); if (!Lam && toi.magnitude < .95f) buoc -= toi.normalized * (1.6f * dt);   // đừng đứng chồng lên người chơi
            var q = o + buoc; if (dat.Sample(q.x, q.z) < -.35f) q = o; q.y = Mathf.Lerp(o.y, dat.Sample(q.x, q.z), 1 - Mathf.Exp(-16 * dt)); transform.position = q;
            rig.speed = Mathf.Lerp(rig.speed, huong == Vector3.zero ? 0 : v, 1 - Mathf.Exp(-14 * dt));
            var look = huong != Vector3.zero ? huong : nhin.HasValue ? Bang(nhin.Value - q) : Vector3.zero; if (look.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 1 - Mathf.Exp(-10 * dt));
        }
    }
}
