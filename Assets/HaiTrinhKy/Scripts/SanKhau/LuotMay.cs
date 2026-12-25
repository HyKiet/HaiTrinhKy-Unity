using UnityEngine;

namespace HTK
{
    /// <summary>Nối hai góc máy bằng một cú lướt: nhớ góc cũ rồi đưa máy dần sang góc mới. Gọi Noi mỗi khung, sau khi cảnh đã đặt góc mới. Mọi thứ tính theo vật đang quay (goc) và nối cả điểm nhìn, nên vật luôn nằm trong khung.</summary>
    public class LuotMay
    {
        Vector3 cho, nhin; float goc, suongGan, suongXa, luc = -99, dai = 1;
        public bool Dang => Time.time < luc + dai;
        /// <summary>xa: máy đang nhìn vào điểm cách nó bao nhiêu mét</summary>
        public void Tu(Camera c, float giay, float xa, Vector3 vat) { cho = c.transform.position - vat; nhin = cho + c.transform.forward * xa; goc = c.fieldOfView; suongGan = RenderSettings.fogStartDistance; suongXa = RenderSettings.fogEndDistance; luc = Time.time; dai = giay; }
        public void Tat() => luc = -99;
        public void Noi(Camera c, float xa, Vector3 vat)
        {
            float k = (Time.time - luc) / dai; if (k >= 1) return; k = Em(k);
            var toi = c.transform.position + c.transform.forward * xa; c.transform.position = Vector3.Lerp(cho + vat, c.transform.position, k); c.transform.LookAt(Vector3.Lerp(nhin + vat, toi, k)); c.fieldOfView = Mathf.Lerp(goc, c.fieldOfView, k); RenderSettings.fogStartDistance = Mathf.Lerp(suongGan, RenderSettings.fogStartDistance, k); RenderSettings.fogEndDistance = Mathf.Lerp(suongXa, RenderSettings.fogEndDistance, k);
        }
        /// <summary>Đi êm lúc đầu và lúc cuối</summary>
        public static float Em(float k) { k = Mathf.Clamp01(k); return k * k * k * (k * (6 * k - 15) + 10); }
    }
}
