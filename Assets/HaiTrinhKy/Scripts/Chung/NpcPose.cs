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
        Rig rig; float talk, restYaw;

        void Start() { rig = new Rig(model); restYaw = transform.eulerAngles.y; }
        /// <summary>Vừa được dời chỗ: lấy hướng đang đứng làm hướng nghỉ</summary>
        public void DatGoc() => restYaw = transform.eulerAngles.y;
        void LateUpdate()
        {
            float t = Time.time, p = t * 1.65f + phaseOffset;
            talk = Mathf.Lerp(talk, speaking ? 1 : 0, 1 - Mathf.Exp(-5 * Time.deltaTime));
            float g = talk * (.78f + .22f * Mathf.Sin(3 * t));
            rig.Set("Spine", .025f * Mathf.Sin(p + .4f) + .045f * talk);
            rig.Set("Neck", 0, .18f * Mathf.Sin(.74f * t + phaseOffset) * (1 - talk));
            rig.Set("Head", .038f * Mathf.Sin(p) + talk * .087f * Mathf.Sin(t * 4.3f));
            if (gestures) { rig.Set("UpperL", -.03f * Mathf.Sin(p) - .41f * g); rig.Set("ForeL", -.95f * g); }
            if (!player) return;
            var d = player.position - transform.position; d.y = 0;
            float want = d.magnitude < 9 && d.magnitude > .3f ? Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg : restYaw;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, want, 0), 1 - Mathf.Exp(-3 * Time.deltaTime));
        }
    }
}
