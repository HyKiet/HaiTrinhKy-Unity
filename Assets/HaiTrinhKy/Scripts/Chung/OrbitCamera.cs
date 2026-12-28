using UnityEngine;
using UnityEngine.InputSystem;

namespace HTK
{
    /// <summary>Máy quay sau lưng nhân vật: giữ chuột phải hoặc Q / E để xoay, lăn chuột hoặc + / − để gần xa. Cảnh phim thì giao cho Shot().</summary>
    [RequireComponent(typeof(Camera))]
    public class OrbitCamera : MonoBehaviour
    {
        public Transform target;
        public float distance = 9, pitch = 24, yaw, lookHeight = 1.6f, fov = 50;
        public Vector2 distanceRange = new(4, 18), pitchRange = new(6, 48);
        public bool InputEnabled = true;
        /// <summary>0 = máy đang ở cảnh mở đầu nhìn cả đảo, 1 = đã về sau lưng nhân vật</summary>
        public float Intro { get; private set; } = 1;
        float? turnTo; float zoom = 1, zoomTarget = 1, clear = 99;
        Vector3 introPos; Quaternion introRot;
        bool shot; System.Func<(Vector3 pos, Vector3 look, float fov)> shotPose; float shotBlend; Vector3 shotFrom; Quaternion shotRot; float shotFov, shotGiay = 1.6f;
        Camera cam;

        void Awake() => cam = GetComponent<Camera>();
        public void PlayIntro(Vector3 from, Vector3 look)
        {
            introPos = from; introRot = Quaternion.LookRotation(look - from); Intro = 0;
            transform.SetPositionAndRotation(introPos, introRot);
        }
        /// <summary>Lại gần nhân vật (vd. lúc đóng cọc); 1 = bình thường</summary>
        public void Zoom(float k) => zoomTarget = k;
        /// <summary>Xoay máy để nhìn về một chỗ; người chơi giữ chuột phải thì thôi</summary>
        public void LookToward(Vector3 p) { var d = p - target.position; turnTo = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
        public void StopLook() => turnTo = null;
        public void Shot(System.Func<(Vector3, Vector3, float)> pose, float giay = 1.6f)
        {
            shotGiay = giay; shot = pose != null; shotPose = pose; shotBlend = 0; shotFrom = transform.position; shotRot = transform.rotation; shotFov = cam.fieldOfView;
        }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            var mouse = Mouse.current;
            if (InputEnabled && !shot) { yaw += PhimMay.Xoay * 80 * dt; if (PhimMay.Xoay != 0) turnTo = null; distance = Mathf.Clamp(distance * Mathf.Exp(PhimMay.Xa * dt), distanceRange.x, distanceRange.y); }
            if (InputEnabled && !shot && mouse != null)
            {
                if (mouse.rightButton.isPressed)
                {
                    var d = mouse.delta.ReadValue() * 0.18f;
                    yaw += d.x; pitch = Mathf.Clamp(pitch - d.y, pitchRange.x, pitchRange.y);
                }
                float w = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(w) > 0.01f) distance = Mathf.Clamp(distance * Mathf.Exp(-Mathf.Sign(w) * 0.11f), distanceRange.x, distanceRange.y);
            }
            if (shot)
            {
                shotBlend = Mathf.Min(1, shotBlend + dt / shotGiay);
                float s = Mathf.SmoothStep(0, 1, shotBlend);
                var (p, look, f) = shotPose();
                transform.SetPositionAndRotation(Vector3.Lerp(shotFrom, p, s), Quaternion.Slerp(shotRot, Quaternion.LookRotation(look - p), s));
                cam.fieldOfView = Mathf.Lerp(shotFov, f, s);
                return;
            }
            if (!target) return;
            zoom = Mathf.Lerp(zoom, zoomTarget, 1 - Mathf.Exp(-4 * dt));
            if (turnTo.HasValue) { yaw = Mathf.LerpAngle(yaw, turnTo.Value, 1 - Mathf.Exp(-3 * dt)); if (mouse != null && mouse.rightButton.isPressed) turnTo = null; }
            // lại gần thì hạ điểm nhìn, để nhân vật không bị bảng ở mép dưới che
            var head = target.position + Vector3.up * lookHeight; var aim = Vector3.down * Mathf.Max(0, 1 - zoom) * 3.2f;
            var rot = Quaternion.Euler(pitch, yaw, 0); float want = distance * zoom;
            float free = want;
            if (Physics.SphereCast(head, 0.25f, rot * Vector3.back, out var hit, want, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) free = Mathf.Max(1.6f, hit.distance);
            clear = free < clear ? Mathf.Lerp(clear, free, 1 - Mathf.Exp(-18 * dt)) : Mathf.Lerp(clear, free, 1 - Mathf.Exp(-3 * dt));
            var pos = head + rot * Vector3.back * Mathf.Min(clear, want) + aim;
            if (Intro < 1)
            {
                Intro = Mathf.Min(1, Intro + dt / 3f);
                float s = Mathf.SmoothStep(0, 1, Intro);
                pos = Vector3.Lerp(introPos, pos, s); rot = Quaternion.Slerp(introRot, rot, s);
            }
            transform.SetPositionAndRotation(pos, rot);
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fov, 1 - Mathf.Exp(-5 * dt));
        }
    }
}
