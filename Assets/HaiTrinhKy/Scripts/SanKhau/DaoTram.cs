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
    public partial class DaoTram : MonoBehaviour
    {
        /// <summary>Một kiểu trời. gio: mạnh 0..2; bong: bóng mây trên đồng cỏ; phu: mây dông che kín</summary>
        class Troi { public string dinh, giua, chan, mayS, mayT, quang, nang, ambTroi, ambDat, nong, sau, bot, ngon = "#81d566", goc = "#397f56", kho = "#d3e868"; public float n = 1, amb = .66f, phu, gio = .3f, bong, mayTroi = .004f, s0 = 90, s1 = 900, xoay; public Vector3 huong; }
        static readonly Dictionary<string, Troi> Cac = new()
        {
            ["nang"] = new() { dinh = "#1f5fc9", giua = "#4c9ce8", chan = "#bfe5f3", mayS = "#fffdf6", mayT = "#a3bfe6", quang = "#ffedc0", nang = "#fff0d5", n = 1.035f, ambTroi = "#a1cfff", ambDat = "#deb88c", amb = .94f, gio = .34f, bong = .45f, s0 = 40, s1 = 650, nong = "#5cebd3", sau = "#174991", bot = "#fffdf4", huong = new(-.78f, .56f, .44f) },
            ["bao"] = new() { dinh = "#0b162b", giua = "#273f60", chan = "#576e88", mayS = "#829cbe", mayT = "#121d32", quang = "#8fa8d8", nang = "#a8bdea", n = .48f, ambTroi = "#7090ba", ambDat = "#1f2d3a", amb = .62f, phu = 1, gio = 1.15f, bong = .25f, mayTroi = .03f, s0 = 19, s1 = 182, nong = "#267880", sau = "#0b2941", bot = "#a2d9e7", ngon = "#7fa86a", goc = "#2f5c48", kho = "#93a86c", huong = new(.5f, .72f, .35f) },
            ["rangDong"] = new() { dinh = "#4a74c4", giua = "#e0a3a0", chan = "#ffd9a0", mayS = "#ffe9c8", mayT = "#a98bb4", quang = "#ffc98a", nang = "#ffcf96", n = .95f, ambTroi = "#cbbfe0", ambDat = "#c2ad96", amb = .62f, gio = .22f, bong = .4f, s0 = 60, s1 = 700, nong = "#6fcfc4", sau = "#2f6a94", bot = "#fff0dc", huong = new(.78f, .3f, .35f), xoay = .2f },
            ["suong"] = new() { dinh = "#5f8fc0", giua = "#9dbfd4", chan = "#eee6d0", mayS = "#fff8e8", mayT = "#b3bccb", quang = "#ffe9c0", nang = "#ffe6bd", n = .97f, ambTroi = "#b7d6f5", ambDat = "#d7bc96", amb = .84f, gio = .25f, bong = .45f, s0 = 34, s1 = 420, nong = "#74c9bf", sau = "#2b6d8c", bot = "#fbf5e6", ngon = "#77ca6d", goc = "#428456", kho = "#c3db68", huong = new(-.6f, .5f, .55f), xoay = .35f },
            ["hoangHon"] = new() { dinh = "#3a57a6", giua = "#e58f72", chan = "#ffd896", mayS = "#ffdcae", mayT = "#a8708f", quang = "#ffb765", nang = "#ffb878", n = 1.05f, ambTroi = "#b9a4cc", ambDat = "#b0917a", amb = .6f, gio = .3f, bong = .4f, s0 = 70, s1 = 800, nong = "#79c4bd", sau = "#34608f", bot = "#ffe9cf", huong = new(-.82f, .24f, -.2f), xoay = .6f },
        };
        public static IEnumerable<string> CacTroi => Cac.Keys;

        public Light[] denTram = Array.Empty<Light>();
        public void BatDenTram(bool bat)
        {
            foreach (var den in denTram)
                if (den && den.enabled != bat) den.enabled=bat;
        }

        public PlayerController nguoi; public PlayerRig dang; public NpcPose ban; public Transform[] vaCham; public DongCo co; public Material vatTroi; public Volume mauSac; public Transform nhaTrong;
        [NonSerialized] public SanKhau sk; [NonSerialized] public Canh canh; MayQuay may;
        /// <summary>Hướng gió theo la bàn (0 = Bắc, thổi TỪ hướng đó tới)</summary>
        [NonSerialized] public float phuongGio = 60; public float Manh { get; private set; }
        Vector2 mayBao;
        Transform matBien; Vector3 coBien; Troi tu, toi; float doi = 1, doiDai = 1, gioDi, mayDi, manhThem; Material nuoc, troi; string dangTroi;
        /// <summary>Tăng mỗi lần có lệnh quay phim mới, để biết cảnh đang xem còn là của mình không</summary>
        public int LanPhim { get; private set; } public enum Nhin { DiBo, Phim, Tinh } public Nhin Kieu { get; private set; } = Nhin.Tinh;
        const int Nguoi = 1 << 2; Vector3 viTri, phimTu, phimToi; Quaternion quay; float goc = 50, phimGoc = 45, phimToc = 2.4f, xaThat = 5; bool nhayMay = true; Func<float, (Vector3, Vector3, float)> bay; float bayLuc;

        Texture2D dayBien;

        // Giữ đường bờ cố định khi máy quay dịch chuyển. Lưới cao độ còn kéo dài
        // ra ngoài mesh cát, tránh bước nhảy độ sâu ở mép cuối của mesh.
        void GanDayBien()
        {
            var h = co.Dat.cao;
            if (!dayBien)
            {
                dayBien = new Texture2D(h.cols, h.rows, TextureFormat.RFloat, false, true)
                {
                    name = "DayBien48860", wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear
                };
                var pixels = dayBien.GetPixelData<float>(0);
                for (int i = 0; i < pixels.Length; i++) pixels[i] = h.cm[i] * .01f;
                dayBien.Apply(false, true);
            }
            nuoc.SetTexture("_DayTram", dayBien);
            nuoc.SetVector("_VungTram", new Vector4(h.x0 - .5f * h.step, h.y0 - .5f * h.step,
                h.step * h.cols, h.step * h.rows));
        }

        void OnDestroy()
        {
            if (luoiBien) Destroy(luoiBien);
            if (dayBien) Destroy(dayBien);
            if (troi) Destroy(troi);
        }

        void Awake() { co.Dat.ToString(); nguoi.ground = co.Dat.cao; nguoi.speed = 5.4f; nguoi.cam = Camera.main.transform; nguoi.minGround = .12f; nguoi.san = SanCau; }
        /// <summary>Đảo trạm đang mở: bóng mây do ApTroi tự trôi</summary>
        public static bool DangMo { get; private set; }
        void OnEnable() => DangMo = true;
        void OnDisable() {
            DangMo = false;
            if (locBien && locBien.sharedMesh==luoiBien) locBien.sharedMesh=bienGoc;
            Shader.SetGlobalFloat("_HTKBao",0);
            Shader.SetGlobalFloat("_HTKChop",0);
            CuongDoBao=0;
            DatTamBao(Vector3.zero,0,0);
            XoaVetTau();
            Shader.SetGlobalVector("_HTKGio", Vector4.zero); Shader.SetGlobalVector("_HTKMay", Vector4.zero); if (nguoi) nguoi.day = Vector3.zero; RenderSettings.skybox = null; if (matBien) matBien.localScale = coBien; if (nuoc) nuoc.SetFloat("_DaoTram", -1); if (Camera.main) Camera.main.clearFlags = CameraClearFlags.SolidColor; }

        // ---------- Thời tiết ----------
        /// <summary>Gọi khi mở cảnh; khiSac là tên trong bảng CacKhi của SanKhau</summary>
        public void Mo(SanKhau s, string khiSac)
        {
            sk = s; may = s.may; canh = s.tramBao; if (!troi) troi = new Material(vatTroi); var mb = s.bienDao.GetComponentInChildren<MeshRenderer>(); nuoc = mb.material; matBien = mb.transform; if (coBien == default) coBien = matBien.localScale; matBien.localScale = new(coBien.x * 12, coBien.y, coBien.z * 12); // máy quay bay cao, biển phải tới tận chân trời
            XoaVetTau();
            BatDenTram(true);
            GanDayBien();
            RenderSettings.skybox = troi; may.Cam.clearFlags = CameraClearFlags.Skybox; manhThem = 0; DoiKhi(khiSac, 0); AnNguoi(true); Kieu = Nhin.Tinh; phuongGio = 200; ApTroi();
        }
        /// <summary>Đổi trời theo tên cảnh trong SanKhau.CacKhi</summary>
        public void DoiKhi(string khiSac, float giay) => DoiTroi(khiSac == "baoDao" ? "bao" : "nang", giay);
        /// <summary>Đổi trời trong một số giây</summary>
        public void DoiTroi(string ten, float giay) { if (toi != null && giay > 0) tu = Tron(tu, toi, Web.Em(doi)); else tu = Cac[ten]; toi = Cac[ten]; dangTroi = ten; AnhSang.Dat(ten, giay); if (sk) sk.am.Nen(ten == "bao" ? "nen_storm" : "nen_sea"); doi = giay > 0 ? 0 : 1; doiDai = Mathf.Max(giay, .01f); }
        public string DangTroi => dangTroi;
        /// <summary>Gió giật thêm (0..1) do lối chơi gây ra</summary>
        public void Giat(float k) => manhThem = k;
        static string Tron(string a, string b, float k) => "#" + ColorUtility.ToHtmlStringRGB(Color.Lerp(Web.Mau(a), Web.Mau(b), k));
        static Troi Tron(Troi a, Troi b, float k)
        {
            if (k <= 0 || a == b) return a; if (k >= 1) return b; float F(float x, float y) => Mathf.Lerp(x, y, k); return new Troi { dinh = Tron(a.dinh, b.dinh, k), giua = Tron(a.giua, b.giua, k), chan = Tron(a.chan, b.chan, k), mayS = Tron(a.mayS, b.mayS, k), mayT = Tron(a.mayT, b.mayT, k), quang = Tron(a.quang, b.quang, k), nang = Tron(a.nang, b.nang, k), ambTroi = Tron(a.ambTroi, b.ambTroi, k), ambDat = Tron(a.ambDat, b.ambDat, k), nong = Tron(a.nong, b.nong, k), sau = Tron(a.sau, b.sau, k), bot = Tron(a.bot, b.bot, k), ngon = Tron(a.ngon, b.ngon, k), goc = Tron(a.goc, b.goc, k), kho = Tron(a.kho, b.kho, k), n = F(a.n, b.n), amb = F(a.amb, b.amb), phu = F(a.phu, b.phu), gio = F(a.gio, b.gio), bong = F(a.bong, b.bong), mayTroi = F(a.mayTroi, b.mayTroi), s0 = F(a.s0, b.s0), s1 = F(a.s1, b.s1), xoay = b.xoay, huong = Vector3.Slerp(a.huong, b.huong, k) };
        }
        static void DatAnhSang(SanKhau sk, Material troi, Material nuoc, Troi t, float mayDi)
        {
            var h = Web.T3(t.huong).normalized; troi.SetColor("_Dinh", Web.Mau(t.dinh)); troi.SetColor("_Giua", Web.Mau(t.giua)); troi.SetColor("_Chan", Web.Mau(t.chan)); troi.SetColor("_MayS", Web.Mau(t.mayS)); troi.SetColor("_MayT", Web.Mau(t.mayT)); troi.SetColor("_NangMau", Web.Mau(t.quang)); troi.SetVector("_NangHuong", h); troi.SetFloat("_Phu", t.phu); troi.SetFloat("_Troi", mayDi); troi.SetFloat("_Xoay", t.xoay);
            sk.nang.color = Web.Mau(t.nang); sk.nang.intensity = t.n; sk.nang.transform.rotation = Quaternion.LookRotation(-h); sk.nang.shadowStrength = Mathf.Lerp(.91f, .55f, t.phu); RenderSettings.fogColor = Web.Mau(t.chan); RenderSettings.fogStartDistance = t.s0; RenderSettings.fogEndDistance = t.s1; sk.DatAmb(Web.Mau(t.ambTroi).linear * t.amb, Web.Mau(t.ambDat).linear * t.amb);
            nuoc.SetFloat("_DaoTram", 1-t.phu); nuoc.SetVector("_SunDir", h); nuoc.SetColor("_Shallow", Web.Mau(t.nong)); nuoc.SetColor("_Mid", Color.Lerp(Web.Mau(t.nong), Web.Mau(t.sau), .5f)); nuoc.SetColor("_Deep", Web.Mau(t.sau)); nuoc.SetColor("_Sky", Web.Mau(t.chan)); nuoc.SetColor("_Dinh", Color.Lerp(Web.Mau(t.giua), Web.Mau(t.dinh), .5f)); nuoc.SetColor("_Foam", Web.Mau(t.bot));
        }
        /// <summary>Mượn vòm trời, nắng và màu nước của đảo trạm cho cảnh khác (nền trang chữ, dựng bia, đảo xanh). huong: hướng nắng riêng, tọa độ web</summary>
        public static void TroiCho(SanKhau sk, Material troi, Material nuoc, string ten, Vector3? huong = null)
        {
            var t = Cac[ten]; if (huong is { } h) { t = Tron(t, t, 0); t = new Troi { dinh = t.dinh, giua = t.giua, chan = t.chan, mayS = t.mayS, mayT = t.mayT, quang = t.quang, nang = t.nang, n = t.n, ambTroi = t.ambTroi, ambDat = t.ambDat, amb = t.amb, phu = t.phu, bong = t.bong, s0 = t.s0, s1 = t.s1, nong = t.nong, sau = t.sau, bot = t.bot, xoay = t.xoay, huong = h }; }
            DatAnhSang(sk, troi, nuoc, t, 0); nuoc.SetFloat("_DaoTram", -1); RenderSettings.skybox = troi; sk.may.Cam.clearFlags = CameraClearFlags.Skybox;
        }
        /// <summary>Chỉ vẽ vòm trời, không đụng tới nắng hay nước. chan: màu chân trời, thường lấy đúng màu sương để biển xa tan vào trời</summary>
        public static void Vom(Material troi, string ten, Color chan, Vector3 huong)
        {
            var t = Cac[ten]; troi.SetColor("_Dinh", Web.Mau(t.dinh)); troi.SetColor("_Giua", Web.Mau(t.giua)); troi.SetColor("_Chan", chan); troi.SetColor("_MayS", Web.Mau(t.mayS)); troi.SetColor("_MayT", Web.Mau(t.mayT)); troi.SetColor("_NangMau", Web.Mau(t.quang)); troi.SetVector("_NangHuong", Web.T3(huong).normalized); troi.SetFloat("_Phu", t.phu); troi.SetFloat("_Troi", 0); troi.SetFloat("_Xoay", t.xoay);
        }
        static void MauDongCo(Troi t)
        {
            Shader.SetGlobalColor("_HTKCoNgon", Web.Mau(t.ngon).linear); Shader.SetGlobalColor("_HTKCoGoc", Web.Mau(t.goc).linear); Shader.SetGlobalColor("_HTKCoKho", Web.Mau(t.kho).linear);
        }
#if UNITY_EDITOR
        public static void NangKhiDung(SanKhau sk, Material troi, Material nuoc)
        {
            DatAnhSang(sk,troi,nuoc,Cac["nang"],0);
            MauKhiXem("nang",0);
        }
        internal static void MauKhiXem(string ten,float sec)
        {
            var t=Cac[ten];
            MauDongCo(t);
            var g=-HuongLa(ten=="bao" ? 45 : 200);
            float gio=t.gio+t.phu*(.2f+.2f*Mathf.Sin(sec*1.31f));
            Shader.SetGlobalFloat("_HTKBao",t.phu);
            Shader.SetGlobalVector("_HTKGio",new Vector4(g.x,g.z,gio,sec*Mathf.Lerp(DongCo.TocLang,3+9*t.gio,t.phu)));
            Shader.SetGlobalVector("_HTKMay",new Vector4(t.bong,-g.x*t.mayTroi*900*sec,-g.z*t.mayTroi*900*sec));
        }
        internal static void TroiKhiXem(SanKhau sk,Material troi,Material nuoc,string ten,float sec)
        {
            var t=Cac[ten];
            DatAnhSang(sk,troi,nuoc,t,t.mayTroi*sec);
            // Nới sương cho góc toàn đảo nhìn từ trên cao.
            RenderSettings.fogStartDistance=ten=="bao" ? 42 : 76;
            RenderSettings.fogEndDistance=ten=="bao" ? 350 : 990;
        }
#endif
        public void DatTamBao(Vector3 huong,float hien,float giay)
        {
            if(troi) troi.SetVector("_TamBao",new Vector4(huong.x,huong.z,hien,giay));
        }

        void ApTroi()
        {
            var t = Tron(tu, toi, Web.Em(doi));
            DatAnhSang(sk,troi,nuoc,t,mayDi);
            MauDongCo(t);
            Manh = t.gio + manhThem;
            CuongDoBao=t.phu;
            float sec=Time.time;
            float dot=Mathf.SmoothStep(0,1,.45f+.35f*Mathf.Sin(sec*1.19f)+.24f*Mathf.Sin(sec*2.73f));
            GioHinh=Mathf.Min(2.1f,Manh+t.phu*(dot*.62f-.13f));
            mayDi+=t.mayTroi*Time.deltaTime;
            gioDi+=Mathf.Lerp(DongCo.TocLang,3+9*GioHinh,t.phu)*Time.deltaTime;
            var g=HuongThoi;
            Shader.SetGlobalFloat("_HTKBao",t.phu);
            Shader.SetGlobalVector("_HTKGio",new(g.x,g.z,GioHinh,gioDi));
            if (t.phu<=0) mayBao = new Vector2(g.x,g.z)*mayDi;
            else mayBao += new Vector2(g.x,g.z)*(t.mayTroi*Time.deltaTime);
            Shader.SetGlobalVector("_HTKMay",new(t.bong,-mayBao.x*900,-mayBao.y*900));
            SongDao(t.phu);
            sk.TatMua(t.phu<=.01f);
        }
        /// <summary>Vectơ gió thổi tới trong Unity (ngược với phương gió)</summary>
        public Vector3 HuongThoi => -HuongLa(phuongGio);
        /// <summary>Phương la bàn thành vectơ Unity: Bắc của cảnh là -z, Đông là -x</summary>
        public static Vector3 HuongLa(float d) => new(-Mathf.Sin(d * Mathf.Deg2Rad), 0, -Mathf.Cos(d * Mathf.Deg2Rad));
        public static float PhuongLa(Vector3 v) => Mathf.Repeat(Mathf.Atan2(-v.x, -v.z) * Mathf.Rad2Deg, 360);

        void Update()
        {
            if (!sk) return; if (doi < 1) doi = Mathf.Min(1, doi + Time.deltaTime / doiDai); ApTroi(); Shader.SetGlobalFloat("_HTKChop", sk.Chop);
            if (tuongTruoc == null) tuongTruoc = Array.Find(vaCham, v => v.name == "TuongTruoc"); if (tuongTruoc) tuongTruoc.gameObject.SetActive(coNha && !TrongNha); // tường trước mở ra khi đang ở trong nhà, muốn ra hiên chỗ nào cũng được
            nguoi.day = Kieu == Nhin.DiBo && !TrongNha && Manh > .9f ? HuongThoi * ((Manh - .9f) * 2.2f) : Vector3.zero;
        }

        // ---------- Nhân vật ----------
        Transform tuongTruoc; public Vector3 ChoNguoi => nguoi.transform.position;
        public void AnNguoi(bool an) { foreach (var r in nguoi.GetComponentsInChildren<Renderer>(true)) r.enabled = !an; nguoi.locked = an; if (an) nguoi.Cancel(); }
        /// <summary>Đặt người chơi (toạ độ web, phương la bàn quay mặt)</summary>
        public void DatNguoi(float x, float z, float phuong) { AnNguoi(false); var p = Web.T3(x, 0, z); p.y = DoCao(p) + .06f; nguoi.Cancel(); nguoi.Teleport(p); nguoi.Quay(Quaternion.LookRotation(HuongLa(phuong))); }
        public void DatBan(float x, float z, float phuong) { ban.gameObject.SetActive(true); var p = Web.T3(x, 0, z); p.y = DoCao(p); ban.transform.SetPositionAndRotation(p, Quaternion.LookRotation(HuongLa(phuong))); ban.DatGoc(); }
        public void AnBan() => ban.gameObject.SetActive(false);
        /// <summary>Mặt đứng được cao nhất tại một chỗ (sàn nhà, cầu tàu hay đất)</summary>
        // Mặt cầu tàu đi được: số đo như Tools/tram_cau.py (gốc ở mép nước, y ra biển), chừa dây lan can và hàng xếp trên cầu
        static readonly Vector3 GocCau = new(-10, .15f, -34); static readonly Vector3[] HangTrenCau = { new(-9.26f, -38.5f, .62f), new(-9.29f, -39.32f, .6f), new(-10.76f, -44, .55f), new(-10.75f, -44.84f, .62f), new(-9.2f, -52.4f, .5f) }; Transform vcCau;
        float SanCau(float x, float z)
        {
            if (!vcCau) vcCau = Array.Find(vaCham, v => v.name == "CauTau"); if (!vcCau || !vcCau.gameObject.activeInHierarchy) return float.MinValue;
            return TrenCau(x, z) ? GocCau.y + 1.22f : float.MinValue;
        }
        public static bool TrenCau(float x, float z)
        {
            float a = GocCau.x - x, b = GocCau.z - z; if (!(b is > -5.5f and < 18.5f && Mathf.Abs(a) < .86f || b is > 15.75f and < 18.5f && a is > 0 and < 2.7f)) return false;
            foreach (var h in HangTrenCau) if ((x - h.x) * (x - h.x) + (z - h.y) * (z - h.y) < h.z * h.z) return false; return true;
        }
        public float DoCao(Vector3 p) { float y = co.Dat.cao.Sample(p.x, p.z); var o = new Vector3(p.x, TrongNhaTai(p) ? 4.2f : 30, p.z); foreach (var h in Physics.RaycastAll(o, Vector3.down, 40, ~Nguoi, QueryTriggerInteraction.Ignore)) if (h.transform.IsChildOf(transform) && h.normal.y > .7f && h.point.y < 3.5f) y = Mathf.Max(y, h.point.y); return y; }
        /// <summary>Nền nhà trạm, toạ độ Unity: x từ -4.9 tới 8.9, z từ -13.9 tới -6.1</summary>
        public static bool TrongNhaTai(Vector3 p) => p.x is > -4.95f and < 8.95f && p.z is > -13.95f and < -5.85f;
        public bool TrongNha => coNha && TrongNhaTai(nguoi.transform.position); [NonSerialized] public bool coNha;
        /// <summary>Bật va chạm của một công trình (tên nút trong cảnh trạm)</summary>
        public void VaCham(string ten, bool co_) { foreach (var v in vaCham) if (v.name == ten || ten == "Tram" && v.name == "TuongTruoc") v.gameObject.SetActive(co_); if (ten == "Tram") coNha = co_; }
        public void VaChamHet(bool co_) { foreach (var v in vaCham) v.gameObject.SetActive(co_); coNha = co_; }

        // ---------- Máy quay ----------
        public void DiBo(bool cat = false) { Kieu = Nhin.DiBo; bay = null; nguoi.locked = false; may.tuDat = DatMay; may.khoa = false; may.gioiXa = new(2.6f, 9); may.gioiNghieng = new(.8f, 1.66f); if (cat) { nhayMay = true; NhinSau(); } }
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

        // ---------- Tới gần thì bấm Space ----------
        public Diem GanNhat(IReadOnlyList<Diem> ds) { Diem hay = null; float gan = 1e9f; foreach (var d in ds) { var v = Web.T3(d.cho) - nguoi.transform.position; v.y = 0; float m = v.magnitude - Mathf.Max(d.r, 1); if (m < 1.1f && m < gan) { gan = m; hay = d; } } return hay; }
        public void DiToi(Diem d) { var p = Web.T3(d.cho); nguoi.GoTo(p, Mathf.Max(d.r, 1) + .5f, () => d.lam?.Invoke()); }
        public bool DangDi => Kieu == Nhin.DiBo && !nguoi.locked;
    }
}
