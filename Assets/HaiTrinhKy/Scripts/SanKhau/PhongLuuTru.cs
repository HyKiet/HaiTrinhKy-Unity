using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HTK
{
    /// <summary>
    /// Phòng Lưu trữ 2026: nơi mở đầu và trở về sau mỗi chương. Ba kiểu nhìn: đi bộ góc sau lưng, soi đèn góc nhìn thứ nhất, nhìn cận một vật.
    /// Đồ đạc do PhongBuilder đặt. Script này chỉ lo đèn, máy quay và bước chân.
    /// </summary>
    public class PhongLuuTru : MonoBehaviour
    {
        public PlayerController nguoi; public Transform tay, choSoi, bongDoiThu; public Light denPin; public Light[] den; public Renderer[] bongDen, kinh; public Transform[] hienVat; public SoHien[] so; public Renderer[] doiThu; public Material vatBongMuc;
        public Vector3 choVao = new(.1f, 0, -1.3f);
        public enum Nhin { DiBo, SoiDen, CanVat }
        public Nhin Kieu { get; private set; }
        [NonSerialized] public MayQuay may;
        /// <summary>Hiện vật đang nằm trong chùm đèn (-1: không có)</summary>
        public int DangSoi { get; private set; } = -1;
        float ha, hienDoiThu, muonHien, xaThat = 3, chopDen = 1, chopKe = 5; Vector3 canCho, canNhin, tayGoc; float canGoc = 40; Quaternion tayQuay; Vector2 nhinSoi; bool vuaDoi = true, sang; MaterialPropertyBlock mpb; Material muc; Vector3 viTri; Quaternion quay; float goc = 45; const int Nguoi = 1 << 2;

        void Awake()
        {
            mpb = new(); tayGoc = tay.localPosition; tayQuay = tay.localRotation; nguoi.speed = 2.7f; nguoi.cam = Camera.main.transform; muc = new Material(vatBongMuc); foreach (var r in doiThu) { var m = r.sharedMaterials; Array.Fill(m, muc); r.sharedMaterials = m; } bongDoiThu.gameObject.SetActive(false);
        }
        void OnDisable() { if (tay) tay.gameObject.SetActive(false); }
        void OnDestroy() { if (muc) Destroy(muc); }

        /// <summary>Bật phòng. sang = điện đã có lại</summary>
        public void Vao(MayQuay m, bool sang)
        {
            may = m; if (tay.parent != m.transform) tay.SetParent(m.transform, false); DatDen(sang); foreach (var s in so) s.Dat(false); nguoi.Cancel(); nguoi.Teleport(choVao); nguoi.transform.rotation = Quaternion.identity; nguoi.locked = false; HienDoiThu(false, true); may.gioiXa = new(1.5f, 3.4f); may.gioiNghieng = new(.95f, 1.62f); may.Dat(Vector3.zero, Mathf.PI, 1.3f, 2.9f); xaThat = 2.9f; vuaDoi = true; DiBo();
        }
        public void DatDen(bool co)
        {
            sang = co; foreach (var d in den) d.enabled = co;
            // Kính không nhận ánh sáng nên mất điện thì phải tự tối theo
            mpb.SetColor("_BaseColor", co ? new Color(.5f, .8f, .9f, .014f) : new Color(.02f, .035f, .05f, .01f)); foreach (var r in kinh) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) if (ms[i].name == "M_Kinh") r.SetPropertyBlock(mpb, i); }
            mpb.SetColor("_BaseColor", co ? new Color(1.5f, 1.35f, 1.1f) : new Color(.05f, .06f, .08f)); foreach (var r in bongDen) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) if (ms[i].name == "M_Sang") r.SetPropertyBlock(mpb, i); }
        }
        /// <summary>Thắp đèn trong một tủ kính (đã tìm ra con số)</summary>
        public void ThapTu(int i) => den[den.Length - 3 + i].enabled = true;
        public void DiBo() { Kieu = Nhin.DiBo; BatTay(false); nguoi.locked = false; }
        /// <summary>Đứng yên soi đèn theo con trỏ</summary>
        public void SoiDen() { Kieu = Nhin.SoiDen; BatTay(true); nguoi.Cancel(); nguoi.locked = true; vuaDoi = true; }
        /// <summary>Lướt máy quay tới nhìn cận một chỗ; nhân vật đứng yên</summary>
        public void CanVat(Vector3 tu, Vector3 nhin, float goc = 38) { Kieu = Nhin.CanVat; canCho = tu; canNhin = nhin; canGoc = goc; BatTay(false); nguoi.Cancel(); nguoi.locked = true; }
        /// <summary>Phòng chỉ làm nền sau tờ giấy: giấu nhân vật, không nhận phím</summary>
        public void LamNen() { DiBo(); nguoi.locked = true; foreach (var r in nguoi.GetComponentsInChildren<Renderer>(true)) r.enabled = false; }
        /// <summary>Hồ sơ thực tập sinh: nhân vật đứng giữa phòng, quay mặt về máy quay</summary>
        public void LamAnh() { DiBo(); nguoi.locked = true; nguoi.Teleport(new Vector3(-.82f, 0, -.35f)); nguoi.transform.rotation = Quaternion.Euler(0, 158, 0); }
        void BatTay(bool co) { tay.gameObject.SetActive(co); denPin.enabled = co; foreach (var r in nguoi.GetComponentsInChildren<Renderer>(true)) r.enabled = !co; }
        public void HienDoiThu(bool co, bool ngay = false) { muonHien = co ? 1 : 0; if (ngay) hienDoiThu = muonHien; bongDoiThu.gameObject.SetActive(co || !ngay && hienDoiThu > 0); }

        /// <summary>Gắn vào MayQuay.tuDat</summary>
        public void DatMay(Camera cam)
        {
            float dt = Mathf.Min(Time.deltaTime, .1f), k = vuaDoi ? 1 : 1 - Mathf.Exp(-5 * dt); Vector3 p; Quaternion q; float g; may.khoa = Kieu != Nhin.DiBo;
            if (Kieu == Nhin.SoiDen)
            {
                var c = new Vector2(Mathf.Clamp01(may.Chuot.x / Mathf.Max(1, Screen.width)) - .5f, Mathf.Clamp01(may.Chuot.y / Mathf.Max(1, Screen.height)) - .5f); nhinSoi = Vector2.Lerp(nhinSoi, c, 1 - Mathf.Exp(-7 * dt));
                float tho = Mathf.Sin(Time.time * 1.3f) * .006f; p = choSoi.position + Vector3.up * tho; q = choSoi.rotation * Quaternion.Euler(-nhinSoi.y * 9, nhinSoi.x * 20, 0); g = 41;
            }
            else if (Kieu == Nhin.CanVat) { p = canCho; q = Quaternion.LookRotation(canNhin - canCho); g = canGoc; }
            else
            {
                may.dXa = Mathf.Clamp(may.dXa, may.gioiXa.x, may.gioiXa.y); may.dNghieng = Mathf.Clamp(may.dNghieng, may.gioiNghieng.x, may.gioiNghieng.y); may.phuong = Mathf.Lerp(may.phuong, may.dPhuong, 1 - Mathf.Exp(-14 * dt)); may.nghieng = Mathf.Lerp(may.nghieng, may.dNghieng, 1 - Mathf.Exp(-14 * dt)); may.xa = Mathf.Lerp(may.xa, may.dXa, 1 - Mathf.Exp(-6 * dt));
                var ra = Web.T3(new Vector3(Mathf.Sin(may.nghieng) * Mathf.Sin(may.phuong), Mathf.Cos(may.nghieng), Mathf.Sin(may.nghieng) * Mathf.Cos(may.phuong))); var dau = nguoi.transform.position + Vector3.up * 1.42f;
                // Vai phải: nhân vật lệch trái để thấy phía trước. Có tường hay kệ chắn thì kéo máy quay lại gần
                var vai = dau + Vector3.Cross(ra, Vector3.up).normalized * .5f; if (Physics.Linecast(dau, vai, ~Nguoi)) vai = dau; float xa = Physics.SphereCast(vai, .16f, ra, out var h, may.xa, ~Nguoi, QueryTriggerInteraction.Ignore) ? Mathf.Max(.5f, h.distance) : may.xa;
                xaThat = xa < xaThat ? xa : Mathf.Lerp(xaThat, xa, 1 - Mathf.Exp(-4 * dt)); p = vai + ra * xaThat; q = Quaternion.LookRotation(-ra); g = 50; if (goc > 49.5f) k = 1;
            }
            viTri = Vector3.Lerp(viTri, p, k); quay = Quaternion.Slerp(quay, q, k); goc = Mathf.Lerp(goc, g, k); vuaDoi = false; cam.transform.SetPositionAndRotation(viTri, quay); cam.fieldOfView = goc;
            if (Kieu == Nhin.SoiDen) KhungDen(cam, dt);
        }
        void KhungDen(Camera cam, float dt)
        {
            // Lúc con số bừng lên: hạ tay, dìu đèn, nhường chỗ cho nó
            float bung = 0; foreach (var s in so) bung = Mathf.Max(bung, s.Bung); ha = Mathf.MoveTowards(ha, bung, dt * 2.6f); var tia = cam.ScreenPointToRay(may.Chuot); var dich = Physics.Raycast(tia, out var h, 20, ~Nguoi) ? h.point : tia.GetPoint(5); var lac = new Vector3(Mathf.Sin(Time.time * 1.7f), Mathf.Sin(Time.time * 2.3f + 1), 0) * .0025f;
            tay.localPosition = tayGoc + lac + new Vector3(nhinSoi.x * .03f, nhinSoi.y * .03f - .17f * ha, 0); tay.localRotation = Quaternion.Euler(-nhinSoi.y * 10, nhinSoi.x * 14, 0) * tayQuay;
            denPin.transform.rotation = Quaternion.Slerp(denPin.transform.rotation, Quaternion.LookRotation(dich - denPin.transform.position), 1 - Mathf.Exp(-16 * dt));
            // Pin yếu: thỉnh thoảng chập chờn
            if ((chopKe -= dt) < 0) { chopKe = UnityEngine.Random.Range(4f, 9f); chopDen = 0; } chopDen = Mathf.Min(1, chopDen + dt * 2.6f); denPin.intensity = 26 * (1 - .82f * ha) * (chopDen < 1 ? .35f + .65f * Mathf.Abs(Mathf.Sin(chopDen * 17)) * chopDen : 1);
            DangSoi = -1; float gan = .42f; var huong = denPin.transform.forward; for (int i = 0; i < hienVat.Length; i++) { var d = hienVat[i].position + Vector3.up * .55f - denPin.transform.position; float t = Vector3.Dot(d, huong); if (t < 0) continue; float x = Vector3.Distance(d, huong * t); if (x < gan) { gan = x; DangSoi = i; } }
        }

        void Update()
        {
            if (hienDoiThu != muonHien || muonHien > 0) { hienDoiThu = Mathf.MoveTowards(hienDoiThu, muonHien, Time.deltaTime / .9f); muc.SetFloat("_Hien", hienDoiThu); if (hienDoiThu <= 0 && muonHien <= 0) bongDoiThu.gameObject.SetActive(false); }
        }
        /// <summary>Điểm gần nhân vật nhất trong tầm với, để bấm phím E</summary>
        public Diem GanNhat(IReadOnlyList<Diem> ds) { Diem hay = null; float gan = 1.7f; foreach (var d in ds) { var v = Web.T3(d.cho) - nguoi.transform.position; v.y = 0; if (v.magnitude < gan) { gan = v.magnitude; hay = d; } } return hay; }
        public void DiToi(Diem d) { var p = Web.T3(d.cho); nguoi.GoTo(p, .35f, () => d.lam?.Invoke()); }
        public static bool PhimE => Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
    }
}
