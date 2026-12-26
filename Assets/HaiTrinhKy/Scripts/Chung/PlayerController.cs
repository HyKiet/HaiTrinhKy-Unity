using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HTK
{
    /// <summary>Đi bộ bằng W A S D / phím mũi tên, hoặc tự đi tới chỗ được nhấp. Không lội ra chỗ nước sâu.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public PlayerRig rig;
        public Transform cam;
        public float speed = 6;
        /// <summary>Độ cao mặt cát thấp nhất còn đi được (m so với mực nước)</summary>
        public float minGround = -.3f;
        [NonSerialized] public Heightmap ground;
        /// <summary>Mặt sàn bắc trên nước (cầu tàu): trả về độ cao sàn, hay số rất nhỏ khi chỗ đó không có sàn</summary>
        [NonSerialized] public Func<float, float, float> san;
        [NonSerialized] public bool locked;
        /// <summary>Gió đẩy người (m/s, trục Unity)</summary>
        [NonSerialized] public Vector3 day;
        CharacterController cc; Vector3 vel; Vector3? goal; float stop, stuck, goalUntil; Action arrive; readonly System.Collections.Generic.List<Vector3> path = new(); int replans; Vector3? face;

        /// <summary>Độ cao mặt đất; trong nhà không có bản đồ độ cao thì sàn ở 0</summary>
        float Cao(float x, float z) => ground == null ? 0 : Mathf.Max(ground.Sample(x, z), san?.Invoke(x, z) ?? float.MinValue);
        void Awake() => cc = GetComponent<CharacterController>();
        public bool Walking => goal.HasValue;
        public void GoTo(Vector3 p, float stopAt, Action then = null) { goal = p; stop = stopAt; arrive = then; stuck = 0; replans = 0; goalUntil = Time.time + 40; Plan(); }
        public void Cancel() { goal = null; arrive = null; path.Clear(); }
        void Plan()
        {
            path.Clear(); var way = GridPath.Find(transform.position, goal.Value, Mathf.Max(.05f, stop - .3f), Free);
            if (way == null) way = GridPath.Find(transform.position, goal.Value, stop + 1.2f, Free);
            if (way != null) path.AddRange(way);
        }
        /// <summary>Chỗ đứng được: không ngập và không vướng vật cản</summary>
        bool Free(float x, float z)
        {
            float y = Cao(x, z); if (y < minGround) return false; var p = new Vector3(x, y, z);
            return !Physics.CheckCapsule(p + Vector3.up * .75f, p + Vector3.up * 1.4f, .36f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }
        public void Face(Vector3 p) => face = p;
        /// <summary>Quay hẳn về một hướng và thôi nhìn theo vật vừa bấm</summary>
        public void Quay(Quaternion q) { face = null; transform.rotation = q; }
        public void Teleport(Vector3 p) { cc.enabled = false; transform.position = p; cc.enabled = true; vel = Vector3.zero; }
        /// <summary>Tắt điều khiển để cảnh phim tự dời nhân vật (lên ghe)</summary>
        public void Release() { Cancel(); locked = true; cc.enabled = false; enabled = false; }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .1f);
            var dir = Vector3.zero;
            if (!locked)
            {
                var k = Keyboard.current; var input = Vector2.zero;
                if (k != null)
                {
                    if (k.wKey.isPressed || k.upArrowKey.isPressed) input.y++;
                    if (k.sKey.isPressed || k.downArrowKey.isPressed) input.y--;
                    if (k.dKey.isPressed || k.rightArrowKey.isPressed) input.x++;
                    if (k.aKey.isPressed || k.leftArrowKey.isPressed) input.x--;
                }
                if (input != Vector2.zero) { Cancel(); dir = Quaternion.Euler(0, cam.eulerAngles.y, 0) * new Vector3(input.x, 0, input.y).normalized; face = null; }
            }
            if (goal is Vector3 g)
            {
                var d = g - transform.position; d.y = 0;
                if (d.magnitude <= stop) { var f = arrive; bool nhin = stop > .5f; Cancel(); if (nhin) face = g; f?.Invoke(); if (!cc.enabled) return; }
                else if (Time.time > goalUntil) Cancel();
                else
                {
                    while (path.Count > 0) { var n = path[0] - transform.position; n.y = 0; if (n.magnitude > .3f) break; path.RemoveAt(0); }
                    var next = path.Count > 0 ? path[0] - transform.position : d; next.y = 0; dir = next.normalized; face = null;
                }
            }
            var want = dir * speed;
            vel = Vector3.Lerp(vel, want, 1 - Mathf.Exp(-12 * dt));
            var step = (vel + day) * dt; var p = transform.position;
            // chặn ở mép nước: trượt dọc bờ thay vì đứng khựng
            if (Cao(p.x + step.x, p.z + step.z) < minGround)
            {
                if (Cao(p.x + step.x, p.z) >= minGround) step.z = 0;
                else if (Cao(p.x, p.z + step.z) >= minGround) step.x = 0;
                else step = Vector3.zero;
            }
            float asked = step.magnitude;
            step.y = -6 * dt;
            cc.Move(step);
            var o = transform.position; if (o.y < Cao(o.x, o.z) - .5f) Teleport(new Vector3(o.x, Cao(o.x, o.z) + .1f, o.z));
            var moved = transform.position - p; moved.y = 0;
            if (goal.HasValue && asked > .001f)
            {
                stuck = moved.magnitude < asked * .3f ? stuck + dt : 0;
                // vướng giữa đường: tính lại đường, quá ba lần thì đứng lại
                if (stuck > .35f) { stuck = 0; if (++replans > 3) Cancel(); else Plan(); }
            }
            float v = (moved - day * dt).magnitude / Mathf.Max(dt, 1e-4f); if (dir == Vector3.zero) v = Mathf.Min(v, vel.magnitude);
            rig.speed = Mathf.Lerp(rig.speed, v < .3f ? 0 : v, 1 - Mathf.Exp(-14 * dt));
            var look = dir.sqrMagnitude > .01f ? dir : face.HasValue ? face.Value - transform.position : Vector3.zero; look.y = 0;
            if (look.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 1 - Mathf.Exp(-12 * dt));
        }
    }
}
