using UnityEngine;

namespace HTK
{
    /// <summary>Dáng đi, thở, đóng cọc bằng vồ và bổ cuốc của người chơi. Số đo thời gian lấy từ bản web.</summary>
    public class PlayerRig : MonoBehaviour
    {
        public enum Tool { None, Mallet, Hoe }
        public Transform model;
        public GameObject mallet, hoe;
        [HideInInspector] public float speed; /// <summary>Dáng riêng của hoạt động (dang tay, quay máy, giữ dây): chạy sau dáng đi nên đè lên được</summary>
        public System.Action<Rig> them; /// <summary>Dáng làm việc phủ lên dáng đi (khiêng, kéo dây, giữ cọc…)</summary>
        public readonly DangLam dang = new();
        Rig rig; Tool tool; Transform chanR, chanL; CharacterController cc; float deR, deL; float swingAt = -9, phase, armR, armL, lean, legR, legL, side; Vector3 modelRest;
        float dat = -999; const float Lun = .012f;   // lún nhẹ cho đế giày ăn vào cỏ, cát
        const float VoReady = -1.94f, VoStrike = -1.17f, CuocRest = -.55f, CuocUp = -2.08f, CuocDown = -.35f;

        void Start()
        {
            rig = new Rig(model); rig.MirrorLeftArm(); modelRest = model.localPosition; cc = GetComponent<CharacterController>(); chanR = rig.Bone("FootR"); chanL = rig.Bone("FootL"); if (chanR && chanL) { deR = Cao(chanR); deL = Cao(chanL); }
            var hand = rig.Bone("HandR");
            foreach (var t in new[] { mallet, hoe })
            {
                if (!t) continue;
                if (hand) { t.transform.SetPositionAndRotation(hand.position, model.rotation); if (t == hoe) t.transform.Rotate(63, 0, 0, Space.Self); t.transform.SetParent(hand, true); }
                t.SetActive(false);
            }
        }
        public void Hold(Tool t) { tool = t; if (mallet) mallet.SetActive(t == Tool.Mallet); if (hoe) hoe.SetActive(t == Tool.Hoe); }
        /// <summary>Điểm giữa hai bàn tay, để buộc dây hay đặt đồ đang cầm</summary>
        public Vector3 GiuaTay { get { var a = rig?.Bone("HandR"); var b = rig?.Bone("HandL"); return a && b ? (a.position + b.position) / 2 : transform.position + Vector3.up; } }
        /// <summary>Chỗ gác đòn trên vai phải</summary>
        public Vector3 Vai { get { var a = rig?.Bone("UpperR"); return (a ? a.position : transform.position + Vector3.up * 1.4f) + Vector3.up * .09f; } }
        public Vector3 TayTrai { get { var a = rig?.Bone("HandL"); return a ? a.position : transform.position + Vector3.up * 1.3f; } }
        public void Swing() => swingAt = Time.time;
        float Cao(Transform t) => Vector3.Dot(t.position - model.position, Vector3.up);
        /// <summary>Độ cao mặt đất ngay dưới chân</summary>
        float MatDat() => cc && cc.enabled && Physics.Raycast(transform.position + Vector3.up * .7f, Vector3.down, out var h, 1.6f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ? h.point.y : transform.position.y;
        static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
        static float Damp(float a, float b, float k) => Mathf.Lerp(a, b, 1 - Mathf.Exp(-k * Time.deltaTime));

        void LateUpdate()
        {
            if (rig == null) return;
            phase += Time.deltaTime * Mathf.Min(13, speed * 2.15f);
            float swing = Mathf.Min(1, speed / 4) * .6f, s = Mathf.Sin(phase);
            legR = Damp(legR, s * swing, 14); legL = Damp(legL, -s * swing, 14);
            float wantLean = Mathf.Min(speed * .013f, .13f);
            if (tool == Tool.None)
            {
                armR = Damp(armR, -s * swing * .8f, 14); armL = Damp(armL, s * swing * .8f, 14); side = Damp(side, 0, 12);
            }
            else
            {
                var (a, l) = ToolPose(Time.time - swingAt);
                armR = Damp(armR, a, 40); armL = Damp(armL, a, 40); side = Damp(side, .3f, 18); wantLean = l;
            }
            lean = Damp(lean, wantLean, 16);
            rig.Set("Spine", lean); rig.Set("Head", -lean * .6f);
            // hai tay khép vào giữa để cùng nắm cán (tay phải ở +x nên quay quanh z âm là khép vào)
            rig.Set("UpperR", armR, 0, -side); rig.Set("UpperL", armL, 0, side);
            float elbow = tool == Tool.None ? -.12f - swing * .5f : -.18f;
            rig.Set("ForeR", elbow); rig.Set("ForeL", elbow);
            rig.Set("ThighR", legR); rig.Set("ThighL", legL);
            rig.Set("ShinR", Mathf.Max(0, Mathf.Cos(phase)) * swing * 1.1f); rig.Set("ShinL", Mathf.Max(0, -Mathf.Cos(phase)) * swing * 1.1f); dang.Chay(rig, Time.deltaTime); them?.Invoke(rig);
            if (!chanR || !chanL) { model.localPosition = modelRest; return; }
            // Bàn chân thấp hơn luôn chạm đất: hạ cả người theo đúng phần chân bị nhấc lên khi bước
            float nhac = Mathf.Min(Cao(chanR) - deR, Cao(chanL) - deL); var p = transform.TransformPoint(modelRest); dat = Mathf.Abs(dat - MatDat()) > .6f ? MatDat() : Damp(dat, MatDat(), 22); p.y = dat - nhac - Lun; model.position = p;
        }
        (float, float) ToolPose(float t)
        {
            if (tool == Tool.Mallet)
            {
                float k = t < .14f ? Ease(t / .14f) : t < .21f ? 1 : t < .43f ? 1 - Ease((t - .21f) / .22f) : 0;
                return k > 0 ? (Mathf.Lerp(VoReady, VoStrike, k), .26f * k) : (VoReady, -.05f);
            }
            if (t < .28f) return (Mathf.Lerp(CuocRest, CuocUp, Ease(t / .28f)), -.08f);
            if (t < .38f) return (Mathf.Lerp(CuocUp, CuocDown, Ease((t - .28f) / .1f)), .35f);
            if (t < .53f) return (CuocDown, .35f);
            if (t < .62f) { float k = Ease((t - .53f) / .09f); return (Mathf.Lerp(CuocDown, CuocRest, k), .35f * (1 - k)); }
            return (CuocRest, 0);
        }
    }
}
