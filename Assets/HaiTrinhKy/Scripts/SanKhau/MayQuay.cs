using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HTK
{
    /// <summary>
    /// Máy quay xoay quanh một điểm. Số đo theo bản web: tâm (x, y, z web), phương (theta), nghiêng (phi, 0 = nhìn thẳng xuống), xa.
    /// Kéo chuột (trái hoặc phải) để xoay, lăn chuột để gần xa, Q / E và + / −; màn cảm ứng: kéo một ngón, chụm hai ngón.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class MayQuay : MonoBehaviour
    {
        [NonSerialized] public Vector3 tam, dTam; [NonSerialized] public float phuong, nghieng = 1, xa = 10, dPhuong, dNghieng = 1, dXa = 10;
        [NonSerialized] public Vector2 gioiXa = new(2.2f, 15), gioiNghieng = new(Mathf.PI / 7, Mathf.PI / 2.5f), gioiPhuong = new(-1e9f, 1e9f);
        /// <summary>Khóa thao tác của người chơi (cảnh phim)</summary>
        [NonSerialized] public bool khoa;
        /// <summary>Q / E xoay máy quay; tắt ở nơi dùng E để làm việc</summary>
        [NonSerialized] public bool phimXoay = true;
        /// <summary>Khác null: cảnh tự đặt máy quay, bỏ qua xoay quanh tâm</summary>
        [NonSerialized] public Action<Camera> tuDat;
        public Func<Vector2, bool> TrenGiaoDien = _ => false;
        /// <summary>Nhấp chuột trái mà không kéo</summary>
        public event Action<Vector2> Nhap;
        /// <summary>Bắt đầu kéo từ một chỗ: trả về true thì chỗ đó nhận cú kéo (kéo bia, kéo con dấu), máy quay đứng yên</summary>
        public Func<Vector2, bool> GiuVat;
        public Action<Vector2> KeoVat; public Action ThaVat;
        public Vector2 Chuot { get; private set; }
        /// <summary>Con trỏ đang ở trên cảnh, không bị bảng nào che</summary>
        public bool TrenCanh { get; private set; }
        public Camera Cam => cam ? cam : cam = GetComponent<Camera>();
        Camera cam; float toc = 3.2f, rungLuc, rungBien, rungDai, keoXa, chum; bool keo, giu; Vector2 truoc;

        public Vector3 ViTri => tam + xa * new Vector3(Mathf.Sin(nghieng) * Mathf.Sin(phuong), Mathf.Cos(nghieng), Mathf.Sin(nghieng) * Mathf.Cos(phuong));
        public void Dat(Vector3 t, float ph, float ng, float x) { tam = dTam = t; phuong = dPhuong = ph; nghieng = dNghieng = ng; xa = dXa = x; }
        /// <summary>Lướt tới một khung nhìn; bỏ trống góc thì giữ góc người chơi đang xoay</summary>
        public void Luot(Vector3 t, float x, float toc = 3.2f, float? ph = null, float? ng = null) { dTam = t; dXa = x; this.toc = toc; if (ph is { } a) dPhuong = a; if (ng is { } b) dNghieng = b; }
        public bool DaToi => Vector3.Distance(tam, dTam) < .02f * xa && Mathf.Abs(xa - dXa) < .02f * xa;
        public void Rung(float bien, float dai) { rungLuc = Time.time; rungBien = bien; rungDai = dai; }

        void LateUpdate()
        {
            NhanTay(Time.unscaledDeltaTime); float dt = Mathf.Min(Time.deltaTime, .1f);
            if (tuDat != null) tuDat(Cam);
            else
            {
                dXa = Mathf.Clamp(dXa, gioiXa.x, gioiXa.y); dNghieng = Mathf.Clamp(dNghieng, gioiNghieng.x, gioiNghieng.y); dPhuong = Mathf.Clamp(dPhuong, gioiPhuong.x, gioiPhuong.y);
                float k = 1 - Mathf.Exp(-toc * dt), kg = 1 - Mathf.Exp(-Mathf.Max(toc, keo ? 14 : 5) * dt);
                tam = Vector3.Lerp(tam, dTam, k); xa = Mathf.Lerp(xa, dXa, k); phuong = Mathf.Lerp(phuong, dPhuong, kg); nghieng = Mathf.Lerp(nghieng, dNghieng, kg);
                transform.position = Web.T3(ViTri); transform.LookAt(Web.T3(tam));
            }
            float r = (Time.time - rungLuc) / Mathf.Max(rungDai, .01f); if (r is >= 0 and < 1) transform.position += UnityEngine.Random.insideUnitSphere * (rungBien * (1 - r));
        }
        void NhanTay(float dt)
        {
            var p = Pointer.current; if (p == null) return; Chuot = p.position.ReadValue(); TrenCanh = !TrenGiaoDien(Chuot) && Chuot.x >= 0 && Chuot.y >= 0 && Chuot.x <= Screen.width && Chuot.y <= Screen.height;
            var m = Mouse.current; var kb = Keyboard.current; bool xuong = p.press.wasPressedThisFrame || m != null && m.rightButton.wasPressedThisFrame, dang = p.press.isPressed || m != null && m.rightButton.isPressed;
            if (xuong && TrenCanh) { giu = p.press.wasPressedThisFrame && GiuVat != null && GiuVat(Chuot); keo = !giu; keoXa = 0; truoc = Chuot; }
            if (giu) { KeoVat?.Invoke(Chuot); if (!dang) { giu = false; ThaVat?.Invoke(); } return; }
            if (keo)
            {
                var d = Chuot - truoc; truoc = Chuot; keoXa += d.magnitude; var ts = Touchscreen.current;
                if (ts != null && ts.touches.Count > 1 && ts.touches[1].isInProgress)
                { float c = Vector2.Distance(ts.touches[0].position.ReadValue(), ts.touches[1].position.ReadValue()); if (chum > 0 && !khoa) { dXa *= chum / Mathf.Max(c, 1); toc = 8; } chum = c; keoXa += 10; }
                else { chum = 0; if (!khoa && keoXa > 6) { dPhuong -= d.x * 2 * Mathf.PI / Screen.height; dNghieng += d.y * 2 * Mathf.PI / Screen.height; } }
                if (!dang) { keo = false; chum = 0; if (keoXa <= 6 && p.press.wasReleasedThisFrame && TrenCanh) Nhap?.Invoke(Chuot); }
            }
            if (khoa) return;
            if (m != null && TrenCanh) { float s = m.scroll.ReadValue().y; if (s != 0) { dXa *= Mathf.Pow(.9f, Mathf.Clamp(s, -3, 3)); toc = 8; } }
            if (kb == null) return;
            if (!phimXoay) return; if (kb.qKey.isPressed) dPhuong -= 1.4f * dt; if (kb.eKey.isPressed) dPhuong += 1.4f * dt;
            float z = (kb.minusKey.isPressed || kb.numpadMinusKey.isPressed ? 1 : 0) - (kb.equalsKey.isPressed || kb.numpadPlusKey.isPressed ? 1 : 0); if (z != 0) { dXa *= Mathf.Exp(z * dt); toc = 8; }
        }
    }
}
