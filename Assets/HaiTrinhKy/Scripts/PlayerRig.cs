using UnityEngine;

namespace HTK
{
    /// <summary>Dáng đi, thở, đóng cọc bằng vồ và bổ cuốc của người chơi. Số đo thời gian lấy từ bản web.</summary>
    public class PlayerRig : MonoBehaviour
    {
        public enum Tool { None, Mallet, Hoe }
        public Transform model;
        public GameObject mallet, hoe;
        [HideInInspector] public float speed;
        Rig rig; Tool tool; float swingAt = -9, phase, armR, armL, lean, legR, legL, side; Vector3 modelRest;
        const float VoReady = -1.94f, VoStrike = -1.17f, CuocRest = -.55f, CuocUp = -2.08f, CuocDown = -.35f;

        void Start()
        {
            rig = new Rig(model); rig.MirrorLeftArm(); modelRest = model.localPosition;
            var hand = rig.Bone("HandR");
            foreach (var t in new[] { mallet, hoe })
            {
                if (!t) continue;
                if (hand) { t.transform.SetPositionAndRotation(hand.position, model.rotation); if (t == hoe) t.transform.Rotate(63, 0, 0, Space.Self); t.transform.SetParent(hand, true); }
                t.SetActive(false);
            }
        }
        public void Hold(Tool t) { tool = t; if (mallet) mallet.SetActive(t == Tool.Mallet); if (hoe) hoe.SetActive(t == Tool.Hoe); }
        public void Swing() => swingAt = Time.time;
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
            rig.Set("ShinR", Mathf.Max(0, Mathf.Cos(phase)) * swing * 1.1f); rig.Set("ShinL", Mathf.Max(0, -Mathf.Cos(phase)) * swing * 1.1f);
            model.localPosition = modelRest + Vector3.up * (speed > .1f ? Mathf.Abs(Mathf.Cos(phase)) * .05f : Mathf.Sin(Time.time * 1.6f) * .006f);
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
