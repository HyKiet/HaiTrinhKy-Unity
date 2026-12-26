using UnityEngine;

namespace HTK
{
    /// <summary>Nhân vật đứng tại chỗ: thở, nhìn quanh, quay về phía người chơi khi lại gần, đưa tay khi đang nói.</summary>
    public class NpcPose : MonoBehaviour
    {
        public Transform model, player;
        public float phaseOffset;
        public bool gestures = true;
        [HideInInspector] public bool speaking;
        /// <summary>Tư thế do cảnh phim đặt, 0..1: khom người, vươn hai tay ra trước, tay phải gõ xuống</summary>
        [HideInInspector] public float cui, vuon, go;
        /// <summary>Góc vai và khuỷu khi vươn tay (radian); nhân vật đang co tay cầm đồ thì khuỷu phải duỗi ra</summary>
        [HideInInspector] public Vector2 tayVuon = new(-1.05f, -.3f);
        /// <summary>Dáng làm việc phủ lên dáng đứng (vẫy tay, chỉ tay…)</summary>
        public readonly DangLam dang = new(); bool coDang; static readonly string[] KhopDang = { "UpperR", "ForeR", "ThighR", "ShinR", "ThighL", "ShinL" };
        Rig rig; float talk, restYaw;

        /// <summary>Điểm giữa hai bàn tay (thế giới)</summary>
        public Vector3 GiuaTay { get { var a = rig?.Bone("HandR"); var b = rig?.Bone("HandL"); return a && b ? (a.position + b.position) / 2 : transform.position + Vector3.up; } }
        void Start() { rig = new Rig(model); restYaw = transform.eulerAngles.y; }
        /// <summary>Vừa được dời chỗ: lấy hướng đang đứng làm hướng nghỉ</summary>
        public void DatGoc() => restYaw = transform.eulerAngles.y;
        /// <summary>Thôi điều khiển và trả người về tư thế gốc, để script khác nhận lấy</summary>
        public void Nghi() { rig?.VeGoc(); enabled = false; }
        void LateUpdate()
        {
            float t = Time.time, p = t * 1.65f + phaseOffset;
            talk = Mathf.Lerp(talk, speaking ? 1 : 0, 1 - Mathf.Exp(-5 * Time.deltaTime));
            float g = talk * (.78f + .22f * Mathf.Sin(3 * t));
            rig.Set("Spine", .025f * Mathf.Sin(p + .4f) + .045f * talk + .42f * cui);
            rig.Set("Neck", .16f * cui, .18f * Mathf.Sin(.74f * t + phaseOffset) * (1 - talk) * (1 - cui));
            rig.Set("Head", .038f * Mathf.Sin(p) + talk * .087f * Mathf.Sin(t * 4.3f));
            if (gestures) { rig.Set("UpperL", -.03f * Mathf.Sin(p) - .41f * g); rig.Set("ForeL", -.95f * g); }
            if (vuon > .001f || go > .001f) Tay(t, g); else if (coTay) { coTay = false; rig.Set("UpperR", 0); rig.Set("ForeR", 0); }
            if (dang.Dang || coDang) { coDang = dang.Dang; foreach (var k in KhopDang) if (!coTay || k[0] is not ('U' or 'F')) rig.Set(k, 0); if (!gestures && !coTay) { rig.Set("UpperL", 0); rig.Set("ForeL", 0); } dang.Chay(rig, Time.deltaTime); }
            if (!player) return;
            var d = player.position - transform.position; d.y = 0;
            float want = d.magnitude < 9 && d.magnitude > .3f ? Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg : restYaw;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, want, 0), 1 - Mathf.Exp(-3 * Time.deltaTime));
        }
        void Tay(float t, float g)
        {
            coTay = true; float nhip = Mathf.Max(0, Mathf.Sin(t * 9)) * go; rig.Set("UpperL", -.41f * g * (1 - vuon) + tayVuon.x * vuon); rig.Set("ForeL", -.95f * g * (1 - vuon) + tayVuon.y * vuon); float v = Mathf.Max(vuon, go); rig.Set("UpperR", tayVuon.x * v); rig.Set("ForeR", tayVuon.y * v - .3f * nhip);
        }
        bool coTay;
    }
}
