using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace HTK
{
    /// <summary>
    /// Hòn đảo của chương 2 nhìn từ sau lưng nhân vật: thời tiết đổi dần, gió thổi cỏ và đẩy người, máy quay bám theo, vào nhà thì mái mở ra.
    /// Hoạt động (Chuong2.cs) chỉ ra lệnh; đồ đạc do DaoBuilder đặt.
    /// </summary>
    public class DaoTram : MonoBehaviour
    {
        /// <summary>Một kiểu trời. gio: mạnh 0..2; bong: bóng mây trên đồng cỏ; phu: mây dông che kín</summary>
        class Troi { public string dinh, giua, chan, mayS, mayT, quang, nang, ambTroi, ambDat, nong, sau, bot, ngon = "#b9d556", goc = "#4f9440", kho = "#e6d873"; public float n = 1, amb = .66f, phu, gio = .3f, bong, mayTroi = .004f, s0 = 90, s1 = 900, xoay; public Vector3 huong; }
        static readonly Dictionary<string, Troi> Cac = new()
        {
            ["nang"] = new() { dinh = "#1f5fc9", giua = "#4c9ce8", chan = "#bfe5f3", mayS = "#fffdf6", mayT = "#a3bfe6", quang = "#ffedc0", nang = "#fff0cb", n = 1.02f, ambTroi = "#bfdcf2", ambDat = "#cfd9a8", amb = .7f, gio = .34f, bong = .5f, nong = "#5fd8cc", sau = "#176a9c", bot = "#fffdf4", huong = new(-.62f, .62f, .5f) },
            ["bao"] = new() { dinh = "#0b1322", giua = "#16243a", chan = "#2b3f57", mayS = "#58709a", mayT = "#131d30", quang = "#8fa8d8", nang = "#a8bdea", n = .4f, ambTroi = "#5d7bb2", ambDat = "#1f2d3a", amb = .62f, phu = 1, gio = 1.15f, bong = .25f, mayTroi = .03f, s0 = 24, s1 = 330, nong = "#2c6468", sau = "#0a2030", bot = "#8fa3bd", ngon = "#7fa86a", goc = "#2f5c48", kho = "#93a86c", huong = new(.5f, .72f, .35f) },
            ["rangDong"] = new() { dinh = "#4a74c4", giua = "#e0a3a0", chan = "#ffd9a0", mayS = "#ffe9c8", mayT = "#a98bb4", quang = "#ffc98a", nang = "#ffcf96", n = .95f, ambTroi = "#cbbfe0", ambDat = "#c2ad96", amb = .62f, gio = .22f, bong = .2f, s0 = 60, s1 = 700, nong = "#6fcfc4", sau = "#2f6a94", bot = "#fff0dc", huong = new(.78f, .3f, .35f), xoay = .2f },
            ["suong"] = new() { dinh = "#5f8fc0", giua = "#9dbfd4", chan = "#eee6d0", mayS = "#fff8e8", mayT = "#b3bccb", quang = "#ffe9c0", nang = "#ffe6bd", n = .82f, ambTroi = "#c6d2dc", ambDat = "#bdb798", amb = .68f, gio = .25f, bong = .35f, s0 = 34, s1 = 420, nong = "#74c9bf", sau = "#2b6d8c", bot = "#fbf5e6", ngon = "#c3cf6a", goc = "#6e8f4a", kho = "#e6d083", huong = new(-.6f, .5f, .55f), xoay = .35f },
            ["hoangHon"] = new() { dinh = "#3a57a6", giua = "#e58f72", chan = "#ffd896", mayS = "#ffdcae", mayT = "#a8708f", quang = "#ffb765", nang = "#ffb878", n = 1.05f, ambTroi = "#b9a4cc", ambDat = "#b0917a", amb = .6f, gio = .3f, bong = .25f, s0 = 70, s1 = 800, nong = "#79c4bd", sau = "#34608f", bot = "#ffe9cf", huong = new(-.82f, .24f, -.2f), xoay = .6f },
        };
        public static IEnumerable<string> CacTroi => Cac.Keys;

        public PlayerController nguoi; public PlayerRig dang; public NpcPose ban; public Transform[] vaCham; public DongCo co; public Material vatTroi; public Volume mauSac; public Transform nhaTrong;
        [NonSerialized] public SanKhau sk; [NonSerialized] public Canh canh; MayQuay may;
        /// <summary>Hướng gió theo la bàn (0 = Bắc, thổi TỪ hướng đó tới)</summary>
        [NonSerialized] public float phuongGio = 60; public float Manh { get; private set; }
        Transform matBien; Vector3 coBien; Troi tu, toi; float doi = 1, doiDai = 1, gioDi, mayDi, manhThem; Material nuoc, troi; string dangTroi;
        /// <summary>Tăng mỗi lần có lệnh quay phim mới, để biết cảnh đang xem còn là của mình không</summary>
        public int LanPhim { get; private set; } public enum Nhin { DiBo, Phim, Tinh } public Nhin Kieu { get; private set; } = Nhin.Tinh;
        const int Nguoi = 1 << 2; Vector3 viTri, phimTu, phimToi; Quaternion quay; float goc = 50, phimGoc = 45, phimToc = 2.4f, xaThat = 5; bool nhayMay = true; Func<float, (Vector3, Vector3, float)> bay; float bayLuc;

        void Awake() { co.Dat.ToString(); nguoi.ground = co.Dat.cao; nguoi.speed = 5.4f; nguoi.cam = Camera.main.transform; nguoi.minGround = .12f; }
        void OnDisable() { Shader.SetGlobalVector("_HTKGio", Vector4.zero); Shader.SetGlobalVector("_HTKMay", Vector4.zero); Shader.SetGlobalVector("_HTKNguoi", Vector4.zero); if (nguoi) nguoi.day = Vector3.zero; RenderSettings.skybox = null; if (matBien) matBien.localScale = coBien; if (Camera.main) Camera.main.clearFlags = CameraClearFlags.SolidColor; }

        // ---------- Thời tiết ----------
        /// <summary>Gọi khi mở cảnh; khiSac là tên trong bảng CacKhi của SanKhau</summary>
        public void Mo(SanKhau s, string khiSac)
        {
            sk = s; may = s.may; canh = s.tramBao; if (!troi) troi = new Material(vatTroi); var mb = s.bienDao.GetComponentInChildren<MeshRenderer>(); nuoc = mb.material; matBien = mb.transform; if (coBien == default) coBien = matBien.localScale; matBien.localScale = new(coBien.x * 12, coBien.y, coBien.z * 12); // máy quay bay cao, biển phải tới tận chân trời
            RenderSettings.skybox = troi; may.Cam.clearFlags = CameraClearFlags.Skybox; manhThem = 0; DoiTroi(khiSac switch { "baoDao" => "bao", _ => "nang" }, 0); AnNguoi(true); Kieu = Nhin.Tinh; phuongGio = 200; ApTroi();
        }
        /// <summary>Đổi trời trong một số giây</summary>
        public void DoiTroi(string ten, float giay) { if (toi != null && giay > 0) tu = Tron(tu, toi, Web.Em(doi)); else tu = Cac[ten]; toi = Cac[ten]; dangTroi = ten; doi = giay > 0 ? 0 : 1; doiDai = Mathf.Max(giay, .01f); }
        public string DangTroi => dangTroi;
        /// <summary>Gió giật thêm (0..1) do lối chơi gây ra</summary>
        public void Giat(float k) => manhThem = k;
        static string Tron(string a, string b, float k) => "#" + ColorUtility.ToHtmlStringRGB(Color.Lerp(Web.Mau(a), Web.Mau(b), k));
        static Troi Tron(Troi a, Troi b, float k)
        {
            if (k <= 0 || a == b) return a; if (k >= 1) return b; float F(float x, float y) => Mathf.Lerp(x, y, k); return new Troi { dinh = Tron(a.dinh, b.dinh, k), giua = Tron(a.giua, b.giua, k), chan = Tron(a.chan, b.chan, k), mayS = Tron(a.mayS, b.mayS, k), mayT = Tron(a.mayT, b.mayT, k), quang = Tron(a.quang, b.quang, k), nang = Tron(a.nang, b.nang, k), ambTroi = Tron(a.ambTroi, b.ambTroi, k), ambDat = Tron(a.ambDat, b.ambDat, k), nong = Tron(a.nong, b.nong, k), sau = Tron(a.sau, b.sau, k), bot = Tron(a.bot, b.bot, k), ngon = Tron(a.ngon, b.ngon, k), goc = Tron(a.goc, b.goc, k), kho = Tron(a.kho, b.kho, k), n = F(a.n, b.n), amb = F(a.amb, b.amb), phu = F(a.phu, b.phu), gio = F(a.gio, b.gio), bong = F(a.bong, b.bong), mayTroi = F(a.mayTroi, b.mayTroi), s0 = F(a.s0, b.s0), s1 = F(a.s1, b.s1), xoay = b.xoay, huong = Vector3.Slerp(a.huong, b.huong, k) };
        }
        void ApTroi()
        {
            var t = Tron(tu, toi, Web.Em(doi)); var h = Web.T3(t.huong).normalized; troi.SetColor("_Dinh", Web.Mau(t.dinh)); troi.SetColor("_Giua", Web.Mau(t.giua)); troi.SetColor("_Chan", Web.Mau(t.chan)); troi.SetColor("_MayS", Web.Mau(t.mayS)); troi.SetColor("_MayT", Web.Mau(t.mayT)); troi.SetColor("_NangMau", Web.Mau(t.quang)); troi.SetVector("_NangHuong", h); troi.SetFloat("_Phu", t.phu); troi.SetFloat("_Troi", mayDi); troi.SetFloat("_Xoay", t.xoay);
            sk.nang.color = Web.Mau(t.nang); sk.nang.intensity = t.n; sk.nang.transform.rotation = Quaternion.LookRotation(-h); sk.nang.shadowStrength = Mathf.Lerp(1, .55f, t.phu); RenderSettings.fogColor = Web.Mau(t.chan); RenderSettings.fogStartDistance = t.s0; RenderSettings.fogEndDistance = t.s1; sk.DatAmb(Web.Mau(t.ambTroi).linear * t.amb, Web.Mau(t.ambDat).linear * t.amb);
            nuoc.SetVector("_SunDir", h); nuoc.SetColor("_Shallow", Web.Mau(t.nong)); nuoc.SetColor("_Mid", Color.Lerp(Web.Mau(t.nong), Web.Mau(t.sau), .5f)); nuoc.SetColor("_Deep", Web.Mau(t.sau)); nuoc.SetColor("_Sky", Web.Mau(t.chan)); nuoc.SetColor("_Foam", Web.Mau(t.bot));
            Shader.SetGlobalColor("_HTKCoNgon", Web.Mau(t.ngon).linear); Shader.SetGlobalColor("_HTKCoGoc", Web.Mau(t.goc).linear); Shader.SetGlobalColor("_HTKCoKho", Web.Mau(t.kho).linear);
            Manh = t.gio + manhThem; mayDi += t.mayTroi * Time.deltaTime; gioDi += (3 + 9 * Manh) * Time.deltaTime; var g = HuongThoi; Shader.SetGlobalVector("_HTKGio", new(g.x, g.z, Manh, gioDi)); Shader.SetGlobalVector("_HTKMay", new(t.bong, -g.x * mayDi * 900, -g.z * mayDi * 900)); sk.TatMua(t.phu < .5f);
        }
        /// <summary>Vectơ gió thổi tới trong Unity (ngược với phương gió)</summary>
        public Vector3 HuongThoi => -HuongLa(phuongGio);
        /// <summary>Phương la bàn thành vectơ Unity: Bắc của cảnh là -z, Đông là -x</summary>
        public static Vector3 HuongLa(float d) => new(-Mathf.Sin(d * Mathf.Deg2Rad), 0, -Mathf.Cos(d * Mathf.Deg2Rad));
        public static float PhuongLa(Vector3 v) => Mathf.Repeat(Mathf.Atan2(-v.x, -v.z) * Mathf.Rad2Deg, 360);

        void Update()
        {
            if (!sk) return; if (doi < 1) doi = Mathf.Min(1, doi + Time.deltaTime / doiDai); ApTroi(); Shader.SetGlobalVector("_HTKNguoi", new(nguoi.transform.position.x, nguoi.transform.position.y, nguoi.transform.position.z, nguoi.gameObject.activeSelf && coNguoi ? 1.05f : .01f)); Shader.SetGlobalFloat("_HTKChop", sk.Chop);
            if (tuongTruoc == null) tuongTruoc = Array.Find(vaCham, v => v.name == "TuongTruoc"); if (tuongTruoc) tuongTruoc.gameObject.SetActive(coNha && !TrongNha); // tường trước mở ra khi đang ở trong nhà, muốn ra hiên chỗ nào cũng được
            nguoi.day = Kieu == Nhin.DiBo && !TrongNha && Manh > .9f ? HuongThoi * ((Manh - .9f) * 2.2f) : Vector3.zero;
        }

        // ---------- Nhân vật ----------
        Transform tuongTruoc; bool coNguoi; public Vector3 ChoNguoi => nguoi.transform.position;
        public void AnNguoi(bool an) { coNguoi = !an; foreach (var r in nguoi.GetComponentsInChildren<Renderer>(true)) r.enabled = !an; nguoi.locked = an; if (an) nguoi.Cancel(); }
        /// <summary>Đặt người chơi (toạ độ web, phương la bàn quay mặt)</summary>
        public void DatNguoi(float x, float z, float phuong) { AnNguoi(false); var p = Web.T3(x, 0, z); p.y = DoCao(p) + .06f; nguoi.Cancel(); nguoi.Teleport(p); nguoi.Quay(Quaternion.LookRotation(HuongLa(phuong))); }
        public void DatBan(float x, float z, float phuong) { ban.gameObject.SetActive(true); var p = Web.T3(x, 0, z); p.y = DoCao(p); ban.transform.SetPositionAndRotation(p, Quaternion.LookRotation(HuongLa(phuong))); ban.DatGoc(); }
        public void AnBan() => ban.gameObject.SetActive(false);
        /// <summary>Mặt đứng được cao nhất tại một chỗ (sàn nhà, cầu tàu hay đất)</summary>
        public float DoCao(Vector3 p) { float y = co.Dat.cao.Sample(p.x, p.z); var o = new Vector3(p.x, TrongNhaTai(p) ? 4.2f : 30, p.z); foreach (var h in Physics.RaycastAll(o, Vector3.down, 40, ~Nguoi, QueryTriggerInteraction.Ignore)) if (h.transform.IsChildOf(transform) && h.normal.y > .7f && h.point.y < 3.5f) y = Mathf.Max(y, h.point.y); return y; }
        /// <summary>Nền nhà trạm, toạ độ Unity: x từ -4.9 tới 8.9, z từ -13.9 tới -6.1</summary>
        public static bool TrongNhaTai(Vector3 p) => p.x is > -4.95f and < 8.95f && p.z is > -13.95f and < -5.85f;
        public bool TrongNha => coNha && TrongNhaTai(nguoi.transform.position); [NonSerialized] public bool coNha;
        /// <summary>Bật va chạm của một công trình (tên nút trong cảnh trạm)</summary>
        public void VaCham(string ten, bool co_) { foreach (var v in vaCham) if (v.name == ten || ten == "Tram" && v.name == "TuongTruoc") v.gameObject.SetActive(co_); if (ten == "Tram") coNha = co_; }
        public void VaChamHet(bool co_) { foreach (var v in vaCham) v.gameObject.SetActive(co_); coNha = co_; }

        // ---------- Máy quay ----------
        public void DiBo(bool cat = false) { Kieu = Nhin.DiBo; bay = null; nguoi.locked = false; may.tuDat = DatMay; may.khoa = false; may.phimXoay = false; may.gioiXa = new(2.6f, 9); may.gioiNghieng = new(.8f, 1.66f); if (cat) { nhayMay = true; NhinSau(); } }
        /// <summary>Xoay máy quay về sau lưng nhân vật</summary>
        public void NhinSau(float xa = 5.4f, float nghieng = 1.36f) { var f = nguoi.transform.forward; float p = Mathf.Atan2(f.x, -f.z); may.phuong = may.dPhuong = p; may.nghieng = may.dNghieng = nghieng; may.xa = may.dXa = xa; xaThat = xa; }
        /// <summary>Nhân vật đứng yên, máy quay lướt tới nhìn một chỗ (toạ độ web)</summary>
        public void Phim(Vector3 tuWeb, Vector3 toiWeb, float g = 45, float toc = 2.4f, bool cat = false) { Kieu = Nhin.Phim; LanPhim++; bay = null; phimTu = Web.T3(tuWeb); phimToi = Web.T3(toiWeb); phimGoc = g; phimToc = toc; nguoi.Cancel(); nguoi.locked = true; may.tuDat = DatMay; may.khoa = true; if (cat) nhayMay = true; }
        /// <summary>Máy quay bay theo hàm thời gian (giây) → (chỗ đứng, chỗ nhìn, góc mở), toạ độ web</summary>
        public void Bay(Func<float, (Vector3, Vector3, float)> f, bool cat = true) { Phim(Vector3.zero, Vector3.forward, 45, 3, cat); bay = f; bayLuc = Time.time; }
        /// <summary>Lia theo nhân vật nhưng khoá phím (đang làm việc tại chỗ)</summary>
        public void Khoa(bool co_) { nguoi.locked = co_; if (co_) nguoi.Cancel(); }
        public void DatMay(Camera cam)
        {
            float dt = Mathf.Min(Time.deltaTime, .1f), k = nhayMay ? 1 : 1 - Mathf.Exp(-(Kieu == Nhin.Phim ? phimToc : 7) * dt); Vector3 p; Quaternion q; float g;
            if (Kieu == Nhin.Phim) { if (bay != null) { var (a, b, c) = bay(Time.time - bayLuc); phimTu = Web.T3(a); phimToi = Web.T3(b); phimGoc = c; if (!nhayMay) k = 1 - Mathf.Exp(-4 * dt); } p = phimTu; q = Quaternion.LookRotation(phimToi - phimTu); g = phimGoc; }
            else
            {
                may.dXa = Mathf.Clamp(may.dXa, may.gioiXa.x, may.gioiXa.y); may.dNghieng = Mathf.Clamp(may.dNghieng, may.gioiNghieng.x, may.gioiNghieng.y); may.phuong = Mathf.Lerp(may.phuong, may.dPhuong, 1 - Mathf.Exp(-14 * dt)); may.nghieng = Mathf.Lerp(may.nghieng, may.dNghieng, 1 - Mathf.Exp(-14 * dt)); may.xa = Mathf.Lerp(may.xa, may.dXa, 1 - Mathf.Exp(-6 * dt));
                var dau = nguoi.transform.position + Vector3.up * 1.85f;
                if (TrongNha) { var tam = Vector3.Lerp(dau, new(2, 3.4f, -9.6f), .35f); p = tam + new Vector3(Mathf.Sin(may.phuong) * -1.6f, 6.6f, 7.4f); q = Quaternion.LookRotation(tam - p); g = 48; k = nhayMay ? 1 : 1 - Mathf.Exp(-3.2f * dt); xaThat = 3; }
                else
                {
                    var ra = Web.T3(new Vector3(Mathf.Sin(may.nghieng) * Mathf.Sin(may.phuong), Mathf.Cos(may.nghieng), Mathf.Sin(may.nghieng) * Mathf.Cos(may.phuong))); var vai = dau + Vector3.Cross(ra, Vector3.up).normalized * .35f; float xa = Physics.SphereCast(vai, .22f, ra, out var h, may.xa, ~Nguoi, QueryTriggerInteraction.Ignore) ? Mathf.Max(.9f, h.distance) : may.xa; xaThat = xa < xaThat ? Mathf.Lerp(xaThat, xa, 1 - Mathf.Exp(-14 * dt)) : Mathf.Lerp(xaThat, xa, 1 - Mathf.Exp(-3 * dt));
                    p = vai + ra * xaThat; float san = co.Dat.cao.Sample(p.x, p.z) + .45f; if (p.y < san) p.y = san; q = Quaternion.LookRotation(vai - p); g = 52; if (goc > 51 && !nhayMay) k = 1 - Mathf.Exp(-22 * dt);
                }
            }
            viTri = Vector3.Lerp(viTri, p, k); quay = Quaternion.Slerp(quay, q, k); goc = Mathf.Lerp(goc, g, k); nhayMay = false; cam.transform.SetPositionAndRotation(viTri, quay); cam.fieldOfView = goc;
        }

        // ---------- Tới gần thì bấm E ----------
        public Diem GanNhat(IReadOnlyList<Diem> ds) { Diem hay = null; float gan = 1e9f; foreach (var d in ds) { var v = Web.T3(d.cho) - nguoi.transform.position; v.y = 0; float m = v.magnitude - Mathf.Max(d.r, 1); if (m < 1.1f && m < gan) { gan = m; hay = d; } } return hay; }
        public void DiToi(Diem d) { var p = Web.T3(d.cho); nguoi.GoTo(p, Mathf.Max(d.r, 1) + .5f, () => d.lam?.Invoke()); }
        public bool DangDi => Kieu == Nhin.DiBo && !nguoi.locked;
    }
}
