using UnityEngine;

namespace HTK
{
    /// <summary>Ghe nhấp nhô theo sóng và nổi theo mực nước; Sail() thì nhổ neo chạy ra khơi.</summary>
    public class BoatBob : MonoBehaviour
    {
        public float phase, bob = .09f, roll = 1.6f;
        [System.NonSerialized] public float tide;
        Vector3 home; Quaternion rest; float sailAt = -1;

        void Awake() { home = transform.position; rest = transform.rotation; }
        public void Sail() => sailAt = Time.time;
        void Update()
        {
            float t = Time.time + phase;
            var p = home + Vector3.up * (tide + bob * Mathf.Sin(t * 1.1f)); float yaw = 0;
            if (sailAt >= 0)
            {
                float s = Time.time - sailAt, run = s * s / (1 + s);
                p += new Vector3(-3.6f * run, 0, 2.55f * run); yaw = 27.5f * (1 - Mathf.Exp(-.9f * s));
            }
            transform.SetPositionAndRotation(p, Quaternion.Euler(roll * Mathf.Sin(t * .9f), yaw, roll * .4f * Mathf.Sin(t * .7f)) * rest);
        }
    }
}
