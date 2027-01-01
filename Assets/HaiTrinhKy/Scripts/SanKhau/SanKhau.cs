using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace HTK
{
    public enum San { Ban, SaBan, TramBao, DungBia, DaoXanh, HaiTrinh, Phong }

    /// <summary>Chỗ có việc trên cảnh 3D: viền sáng ôm quanh mô hình và nhãn giấy</summary>
    public class Diem
    {
        public string id, nhan; public Vector3 cho; public float r = 1.6f, cao = 3;
        /// <summary>Viền quanh mô hình của việc này. SanKhau tự gỡ khi xếp chỗ khác.</summary>
        public VienSang vien;
        /// <summary>xa: ở ngoài khung hình thì nhãn bám mép màn hình kèm số mét. gan: nhãn chỉ hiện khi đứng cạnh</summary>
        public bool chinh, anNhan, xa, gan; public Action lam;
        internal VisualElement tam; internal Label chu, phim; internal Vector2 oMan; internal bool hien;
    }

    /// <summary>
    /// Sân khấu 3D: bật tắt từng cảnh, đổi trời và nắng theo màn, viền sáng quanh vật có việc, nhãn nổi.
    /// Phần sa bàn nằm ở SanKhau.SaBan.cs, la bàn ở SanKhau.LaBan.cs. Mọi vị trí là tọa độ web, đổi bằng Web.T3 lúc đặt vật.
    /// </summary>
    public partial class SanKhau : MonoBehaviour
    {
        public Canh saBan, laBan, tramBao, dungBia, daoXanh, haiTrinh; public GameObject bienDao; public MayQuay may; public Light nang;
        public MeshRenderer bien, bienHaiTrinh; public Transform ghe; public GameObject[] doDao; public Material vatSang, vatLieu, vatMo, vatQuang, vatMatCat, vatDayCat, vatHaiDo, vatTrangGhi, vatToanDo; public Texture2D anhToanDoXong; [NonSerialized] public Transform haiDangTia;
        [NonSerialized] public VisualElement lopNhan;
        [NonSerialized] public GameAudio am;
        public San Dang { get; private set; } = San.Ban;
        /// <summary>Vật dựng tạm của hoạt động đang chơi, tự xóa khi đổi hoạt động</summary>
        public Transform Tam { get; private set; }
        readonly List<Diem> diem = new(); Diem reTren;

        static readonly int DenViTri = Shader.PropertyToID("_HTKDenViTri"), DenMau = Shader.PropertyToID("_HTKDenMau");

        class Khi { public string nen, amb, troi, dat, nang, den, nong, vua, sau, suong, tieng; public float a, h, n, d, chop = 1, N = .42f, M = .78f; /* N, M: đổi độ mạnh của three.js (chia cho pi, nắng xiên) sang shader HTK */ public Vector3 huong, denCho; public bool bao; }
        static readonly Dictionary<string, Khi> CacKhi = new()
        {
            ["intro"] = new() { nen = "#120d09", amb = "#6b4c32", a = .35f, troi = "#e8c48f", dat = "#2a1a10", h = .35f, nang = "#ffd7a0", n = 1.6f, huong = new(3, 9, 4), den = "#ffc77a", d = 30, denCho = new(0, 6, 0), nong = "#80e4cd", vua = "#188eaa", sau = "#103961", chop = .8f },
            // Chưa có điện: la bàn chỉ có trăng qua cửa sổ và ánh ba mảnh đồng; sa bàn mở ra thì biển tự sáng giữa căn phòng tối
            ["introToi"] = new() { nen = "#050a14", amb = "#34507c", a = .22f, troi = "#4a6da0", dat = "#1b2433", h = .22f, nang = "#a9c2ee", n = 1.1f, huong = new(.8f, .6f, .25f), den = "#ffd08c", d = 110, denCho = new(0, 1.7f, .7f), nong = "#80e4cd", vua = "#188eaa", sau = "#103961", chop = .8f, tieng = "nen_archive" },
            ["introBien"] = new() { nen = "#050b14", amb = "#4b8296", a = .30f, troi = "#a7dbe0", dat = "#1c3038", h = .30f, nang = "#e6f2ff", n = 1.5f, huong = new(3, 9, 4), den = "#7fe9e0", d = 27, denCho = new(0, 2.5f, 0), nong = "#80e4cd", vua = "#188eaa", sau = "#103961", chop = .8f, tieng = "nen_sea" },
            ["ch1"] = new() { nen = "#1a120c", amb = "#ffe8c8", a = .35f, troi = "#cde4ee", dat = "#e6d5b8", h = .7f, nang = "#fff1d6", n = 2.6f, N = .29f, huong = new(-6, 5, -3), nong = "#80e4cd", vua = "#188eaa", sau = "#103961" },
            ["ch2"] = new() { nen = "#070b14", amb = "#3a4f7a", a = .35f, troi = "#4d6699", dat = "#0b0f18", h = .4f, nang = "#9fb4e0", n = .7f, huong = new(4, 7, -2), nong = "#519e98", vua = "#1f4c66", sau = "#101f3b", suong = "#0d1626", chop = 2.4f, bao = true },
            // Sa bàn chương 2 đổi trời theo hoạt động sắp vào: nắng lúc dựng trạm, xế chiều lúc bàn giao ("ch2" là đêm bão)
            ["ch2nang"] = new() { nen = "#1a120c", amb = "#ffe8c8", a = .35f, troi = "#cde4ee", dat = "#e6d5b8", h = .7f, nang = "#fff1d6", n = 2.6f, N = .29f, huong = new(-6, 5, -3), nong = "#80e4cd", vua = "#188eaa", sau = "#103961", chop = 1.2f },
            ["ch2chieu"] = new() { nen = "#1a100a", amb = "#ffd2a8", a = .32f, troi = "#d9c0d6", dat = "#d9b48f", h = .6f, nang = "#ffb06c", n = 2.4f, N = .3f, huong = new(-7, 3.2f, -2), nong = "#79c4bd", vua = "#2a7a94", sau = "#1b3a63", chop = 1 },
            ["ch3"] = new() { nen = "#100c08", amb = "#5a4630", a = .3f, troi = "#d9c49a", dat = "#21170e", h = .3f, nang = "#ffe0aa", n = .9f, huong = new(2, 8, 5), den = "#ffd08a", d = 40, denCho = new(1.5f, 5, 1.5f), nong = "#6ad8c8", vua = "#2a9cc8", sau = "#1a4f9a", chop = .7f },
            ["ch4"] = new() { nen = "#0f1418", amb = "#e6f6ff", a = .55f, troi = "#bfe9ff", dat = "#4f6b4a", h = .7f, nang = "#ffffff", n = 3, huong = new(1, 10, 2), nong = "#6ff0d8", vua = "#1fb4e0", sau = "#0f5fc0" },
            ["outro"] = new() { nen = "#120d09", amb = "#6b4c32", a = .35f, troi = "#e8c48f", dat = "#2a1a10", h = .35f, nang = "#ffc58a", n = 2, huong = new(-5, 6, 4), den = "#ffc77a", d = 30, denCho = new(0, 6, 0), nong = "#7fe8d6", vua = "#2aaed8", sau = "#1a62b8" },
            // Ban ngày ngoài đảo (dựng bia 1956, đảo xanh 2026) và đêm bão ở trạm
            ["ngay"] = new() { nen = "#cfe5ec", amb = "#ffffff", a = 0, troi = "#cde4ee", dat = "#e6d5b8", h = 1.1f, nang = "#fff1d6", n = 2.6f, N = .3f, M = .6f, huong = new(.75f, .62f, -.25f) },
            // Nhà trạm quay mặt về nam nên nắng xế từ phía tây nam mới rọi vào hiên
            ["ngayTram"] = new() { nen = "#cfe5ec", amb = "#ffffff", a = 0, troi = "#cde4ee", dat = "#e6d5b8", h = 1.1f, nang = "#ffeccb", n = 2.6f, N = .3f, M = .6f, huong = new(-.62f, .66f, .52f) },
            ["baoDao"] = new() { nen = "#0a1120", amb = "#ffffff", a = 0, troi = "#5470a3", dat = "#10151f", h = .75f, nang = "#9db3de", n = .5f, huong = new(.75f, .62f, -.25f), suong = "#101a2b", bao = true },
            // Phòng Lưu trữ lúc mất điện (chỉ có trăng qua cửa sổ) và lúc đèn sáng
            ["phongToi"] = new() { nen = "#050a14", amb = "#26405f", a = .14f, troi = "#35587c", dat = "#141d29", h = .12f, nang = "#8fb4e8", n = 1.25f, N = .5f, huong = new(-.8f, .5f, .22f) },
            ["phong"] = new() { nen = "#0a1220", amb = "#7a6046", a = .3f, troi = "#cfa878", dat = "#8a5636", h = .42f, nang = "#8fb4e8", n = 2.1f, N = .5f, huong = new(-.8f, .5f, .22f) },
            ["binhMinh"] = new() { nen = "#f3c9a4", amb = "#ffffff", a = .1f, troi = "#ffe0bd", dat = "#c9b3c4", h = 1.1f, nang = "#ffc08a", n = 2.3f, huong = new(60, 34, -45) },
            ["haiTrinh"] = new() { nen = "#cfe6ee", amb = "#ffffff", a = .1f, troi = "#fff5de", dat = "#c6d9ed", h = 1.25f, nang = "#ffe0aa", n = 2.5f, huong = new(60, 70, -45) },
        };
        Khi khi; float chopLuc = -9, chopKe = 3.5f; bool sam; float samLuc; Color ambTroi, ambDat;

        void Awake()
        {
#if UNITY_EDITOR
            // Đạo cụ xem bố cục được thay bằng các vật tương tác theo từng nhiệm vụ.
            var xem = tramBao.GetComponentInChildren<XemTram>(true);
            if (xem) {
                xem.gameObject.SetActive(false);
                RenderSettings.skybox = null;
                may.Cam.clearFlags = CameraClearFlags.SolidColor;
            }
#endif
            Tam = new GameObject("Tam").transform; Tam.SetParent(transform, false); foreach (var c in new[] { saBan, laBan, tramBao, dungBia, daoXanh, haiTrinh }) c.Hien(false); phong.gameObject.SetActive(false); bienDao.SetActive(false);
            may.Nhap += NhapCanh; DungSaBan(); DungLaBan(); DungMua();
        }
        /// <summary>Bật một cảnh. khiSac: tên trời nắng trong bảng CacKhi.</summary>
        /// <param name="nen">Chỉ dùng với San.Ban: cảnh 3D để mờ phía sau tờ giấy (CacNen); null thì nền trơn</param>
        public void Mo(San s, string khiSac, string nen = null)
        {
            if (doiKhi != null) { StopCoroutine(doiKhi); doiKhi = null; } muaMuc = 1; Dang = s; if (s != San.Ban) nen = null; if (nen != null) { s = CacNen[nen].san; khiSac = CacNen[nen].khi; } canh = s; coNen = nen != null; tenNen = nen; netRo = nen is "tieuDe" or "hoSo"; MoSau(false, true); MatCat.Tat(); ThuyenVien.Xuong(this); ghe.localScale = Vector3.one;
            saBan.Hien(s == San.SaBan); laBan.Hien(false); tramBao.Hien(s == San.TramBao); dungBia.Hien(s == San.DungBia); daoXanh.Hien(s == San.DaoXanh); haiTrinh.Hien(s == San.HaiTrinh); HienPhong(s); bienDao.SetActive(s is San.TramBao or San.DungBia or San.DaoXanh);
            may.tuDat = null; may.khoa = Dang == San.Ban; may.GiuVat = null; may.gioiPhuong = new(-1e9f, 1e9f); may.Cam.fieldOfView = s == San.SaBan ? 30 : 35; may.Cam.farClipPlane = s == San.SaBan ? 80 : 3500; may.Cam.nearClipPlane = s == San.SaBan ? .05f : .3f; may.Cam.cullingMask = s == San.Ban ? 0 : ~0;
            if (s == San.SaBan) { may.gioiXa = new(1.1f, 15); may.gioiNghieng = new(Mathf.PI / 7, Mathf.PI / 2.5f); }
            foreach (var n in nhanSaBan) n.e.EnableInClassList("hide", s != San.SaBan); DatKhi(khiSac); if (s == San.SaBan && khiSac is "introToi" or "introBien") { phong.DatDen(false); phong.Bao(true); } DonTam(); if (s == San.Phong) MoPhong(khiSac); if (s == San.TramBao) dao.Mo(this, khiSac); if (coNen) DatNen(nen);
        }
        public void DonTam() { for (int i = Tam.childCount - 1; i >= 0; i--) Destroy(Tam.GetChild(i).gameObject); XepDiem(Array.Empty<Diem>()); }

        void DatKhi(string ten)
        {
            var k = khi = CacKhi[ten]; Color L(string h) => Web.Mau(h).linear;
            may.Cam.backgroundColor = Web.Mau(k.nen); nang.color = Web.Mau(k.nang); nang.intensity = k.n * k.N; nang.transform.rotation = Quaternion.LookRotation(-Web.T3(k.huong));
            ambTroi = (L(k.amb) * k.a + L(k.troi) * k.h) * k.M; ambDat = (L(k.amb) * k.a + L(k.dat) * k.h) * k.M; ApAmb(0);
            bool dao = canh is San.TramBao or San.DungBia or San.DaoXanh; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Web.Mau(k.suong ?? k.nen);
            (RenderSettings.fogStartDistance, RenderSettings.fogEndDistance) = canh == San.SaBan ? k.bao ? (7f, 34f) : (200f, 900f) : canh == San.HaiTrinh ? (78f, 207f) : k.bao ? (30f, 320f) : (80f, 900f);
            Shader.SetGlobalVector(DenViTri, Web.T3(k.denCho)); Shader.SetGlobalColor(DenMau, k.den == null || canh != San.SaBan ? Color.black : L(k.den) * (k.d * .02f));
            if (!Application.isPlaying) return; // xem trong Editor: không đụng vật liệu và file cấu hình
            if (canh == San.Phong) AnhSang.Dat(ten == "phongToi" ? ten : "phong"); else if (canh == San.SaBan) AnhSang.Dat(k.bao || ten is "introToi" or "introBien" ? "saBanToi" : "saBan", doiKhi != null ? 1.5f : 0); else if (canh == San.HaiTrinh) AnhSang.Dat(ten == "binhMinh" ? "rangDong" : "nang");
            // Bóng đổ: sa bàn chỉ rộng 8 đơn vị, đảo rộng cả trăm mét
            TamBong(canh is San.SaBan or San.Phong ? 24 : 170);
            nang.shadowStrength = k.bao ? .6f : 1;
            if (canh == San.SaBan)
            {
                var m = bien.material; m.SetColor("_Shallow", Web.Mau(k.nong)); m.SetColor("_Mid", Web.Mau(k.vua)); m.SetColor("_Deep", Web.Mau(k.sau)); m.SetFloat("_Chop", k.chop); m.SetVector("_Sun", k.huong.normalized); m.SetColor("_SunColor", Web.Mau(k.nang) * Mathf.Clamp(k.n / 2.6f, .35f, 1.1f));
            }
            else if (dao)
            {
                var m = bienDao.GetComponentInChildren<MeshRenderer>().material; m.SetVector("_SunDir", Web.T3(k.huong).normalized); m.SetFloat("_TheoCanh", 1); void Bien(string nong, string sau, string troi, string dinh, string bot) { m.SetColor("_Shallow", Web.Mau(nong)); m.SetColor("_Mid", Color.Lerp(Web.Mau(nong), Web.Mau(sau), .5f)); m.SetColor("_Deep", Web.Mau(sau)); m.SetColor("_Sky", Web.Mau(troi)); m.SetColor("_Dinh", Web.Mau(dinh)); m.SetColor("_Foam", Web.Mau(bot)); }
                if (k.bao) Bien("#2c6468", "#0a2030", "#2a3b5c", "#1c2942", "#7f93ad"); else if (canh == San.DungBia) Bien("#54d4b8", "#135678", "#ffe4bc", "#82cce1", "#fffae9");
                else Bien("#68c7bc", "#1b5675", "#cde4ee", "#6fb0dc", "#f7f3e8");
                if (canh != San.TramBao) TroiCho(m, canh == San.DungBia ? "suong" : "nang", k.huong);
            }
            mua.SetActive(k.bao && (canh is San.SaBan or San.TramBao));
        }
        /// <summary>Tầm bóng đổ nằm trong file cấu hình đồ họa: OnDestroy trả lại tầm ngoài trời khi sang đảo 1B hay dừng Play, để Editor không lưu nhầm số của sa bàn</summary>
        static void TamBong(float m) { if (GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset rp) rp.shadowDistance = m; }
        // ---------- Trời đổi dần trên sa bàn ----------
        /// <summary>Mọi thứ DatKhi đặt lên cảnh sa bàn, chụp lại để pha giữa hai trời</summary>
        struct Sac { public Color nen, nang, troi, dat, suong, nong, vua, sau, anh; public float n, s0, s1, chop, bong; public Quaternion huong; public Vector4 mat; }
        Coroutine doiKhi; float muaMuc = 1; static readonly int IdNong = Shader.PropertyToID("_Shallow"), IdVua = Shader.PropertyToID("_Mid"), IdSau = Shader.PropertyToID("_Deep"), IdChop = Shader.PropertyToID("_Chop"), IdMat = Shader.PropertyToID("_Sun"), IdAnh = Shader.PropertyToID("_SunColor");
        Sac ChupKhi() { var m = bien.material; return new Sac { nen = may.Cam.backgroundColor, nang = nang.color, troi = ambTroi, dat = ambDat, suong = RenderSettings.fogColor, n = nang.intensity, s0 = RenderSettings.fogStartDistance, s1 = RenderSettings.fogEndDistance, bong = nang.shadowStrength, huong = nang.transform.rotation, nong = m.GetColor(IdNong), vua = m.GetColor(IdVua), sau = m.GetColor(IdSau), chop = m.GetFloat(IdChop), mat = m.GetVector(IdMat), anh = m.GetColor(IdAnh) }; }
        void ApKhi(in Sac a, in Sac b, float k)
        {
            may.Cam.backgroundColor = Color.Lerp(a.nen, b.nen, k); nang.color = Color.Lerp(a.nang, b.nang, k); nang.intensity = Mathf.Lerp(a.n, b.n, k); nang.shadowStrength = Mathf.Lerp(a.bong, b.bong, k); nang.transform.rotation = Quaternion.Slerp(a.huong, b.huong, k); ambTroi = Color.Lerp(a.troi, b.troi, k); ambDat = Color.Lerp(a.dat, b.dat, k); if (Chop <= 0) ApAmb(0);
            RenderSettings.fogColor = Color.Lerp(a.suong, b.suong, k); RenderSettings.fogStartDistance = Mathf.Lerp(a.s0, b.s0, k); RenderSettings.fogEndDistance = Mathf.Lerp(a.s1, b.s1, k); var m = bien.material; m.SetColor(IdNong, Color.Lerp(a.nong, b.nong, k)); m.SetColor(IdVua, Color.Lerp(a.vua, b.vua, k)); m.SetColor(IdSau, Color.Lerp(a.sau, b.sau, k)); m.SetFloat(IdChop, Mathf.Lerp(a.chop, b.chop, k)); m.SetVector(IdMat, Vector4.Lerp(a.mat, b.mat, k)); m.SetColor(IdAnh, Color.Lerp(a.anh, b.anh, k));
        }
        /// <summary>Đổi trời trên sa bàn trong mấy giây: mây dông kéo tới hay bão tan, mưa thưa dần theo</summary>
        public void DoiKhi(string ten, float giay)
        {
            if (doiKhi != null) StopCoroutine(doiKhi); doiKhi = StartCoroutine(Co());
            System.Collections.IEnumerator Co()
            {
                float cu = mua.activeSelf ? muaMuc : 0; var a = ChupKhi(); DatKhi(ten); var b = ChupKhi(); bool moi = mua.activeSelf; mua.SetActive(cu > 0 || moi);
                for (float t = 0; t < 1; t += Mathf.Min(Time.deltaTime, .05f) / giay) { float k = Mathf.SmoothStep(0, 1, t); ApKhi(a, b, k); muaMuc = Mathf.Lerp(cu, moi ? 1 : 0, k); yield return null; }
                ApKhi(a, b, 1); muaMuc = 1; mua.SetActive(moi); doiKhi = null;
            }
        }
        /// <summary>Tiếng nền theo trời đang có trên sa bàn</summary>
        public string TiengTroi => khi.tieng != null ? khi.tieng : khi.bao ? "nen_storm" : "nen_sea";
        Material troiVe;
        /// <summary>Vòm trời vẽ cho cảnh ngoài trời không phải đảo trạm</summary>
        void TroiCho(Material nuoc, string ten, Vector3? huong = null) { if (!troiVe) troiVe = new Material(dao.vatTroi); AnhSang.Dat(ten); DaoTram.TroiCho(this, troiVe, nuoc, ten, huong); }
        /// <summary>Vòm trời của cảnh hải trình: tên trời của đảo trạm, chân trời lấy màu sương đang dùng</summary>
        public void VomTroi(string ten, Vector3 huong) { if (!troiVe) troiVe = new Material(dao.vatTroi); AnhSang.Dat(ten, .8f); DaoTram.Vom(troiVe, ten, RenderSettings.fogColor, huong); RenderSettings.skybox = troiVe; may.Cam.clearFlags = CameraClearFlags.Skybox; }
        /// <summary>Đèn trong cảnh (một ngọn): vị trí web, màu, độ mạnh</summary>
        public void DatDen(Vector3 web, Color mau, float manh) { Shader.SetGlobalVector(DenViTri, Web.T3(web)); Shader.SetGlobalColor(DenMau, mau.linear * manh); }
        /// <summary>Ánh sáng môi trường (màu tuyến tính) do cảnh tự đặt</summary>
        public void DatAmb(Color troi, Color dat) { ambTroi = troi; ambDat = dat; if (Chop <= 0) ApAmb(0); }
        public void TatMua(bool tat) { if (mua.activeSelf == tat) mua.SetActive(!tat); }
        void ApAmb(float them)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight; var c = Web.Mau("#b9cbe8").linear * them; RenderSettings.ambientSkyColor = (ambTroi + c).gamma; RenderSettings.ambientEquatorColor = (Color.Lerp(ambDat, ambTroi, .5f) + c).gamma; RenderSettings.ambientGroundColor = (ambDat + c * .6f).gamma;
        }

        // ---------- Mưa và chớp ----------
        GameObject mua; Matrix4x4[] giot; Vector3[] giotCho; Material muaVl;
        void DungMua()
        {
            mua = new GameObject("Mua"); mua.transform.SetParent(transform, false); mua.SetActive(false); muaVl = new Material(vatMo) { enableInstancing = true }; var rng = new System.Random(7); float R() => (float)rng.NextDouble();
            giotCho = Enumerable.Range(0, 700).Select(_ => new Vector3(R() * 9 - 4.5f, R() * 4, R() * 9 - 4.5f)).ToArray(); giot = new Matrix4x4[700];
        }
        /// <summary>Độ sáng của tia chớp lúc này, 0..1</summary>
        public float Chop { get; private set; }
        /// <summary>Bật mưa giông giữa cảnh và làm trời tối đi</summary>
        public void DatMua(bool co, float sang) { mua.SetActive(co); ambTroi *= sang; ambDat *= sang; ApAmb(0); }
        void VeMua()
        {
            if (canh==San.TramBao && mua.activeSelf && this.dao.CuongDoBao>0) { VeMuaDao(); return; }
            if (trongBao) {
                trongBao=false; Chop=0;
                Shader.SetGlobalFloat("_HTKChop",0);
                ApAmb(0);
            }
            if (!mua.activeSelf) { Chop = 0; return; } bool dao = canh == San.HaiTrinh; float s = dao ? 7 : 1; var tam = dao ? may.transform.position + may.transform.forward * 22 - Vector3.up * 14 : Vector3.up * .1f; var q = Web.Q(.25f, 0, .15f); var co = new Vector3(.004f, .16f, .004f) * s; if (dao) co = new(.013f, 1.15f, .013f); int n = CaiDat.DoHoa == 0 ? 250 : 700; if (muaMuc < 1) n = (int)(n * muaMuc); if (n == 0) { Chop = 0; return; }
            var mat = may.transform.position;
            // Biển đang bị cắt đứng: máy đứng xa hơn và nhìn vào lòng nước, nên giọt mưa to hơn và chỉ rơi xuống mặt biển phía sau lát cắt
            if (dao && MatCat.CatNay is { } cat) { co = new(.032f, 2.6f, .032f); for (int i = 0; i < n; i++) { var d = giotCho[i]; giot[i] = Matrix4x4.TRS(new(mat.x + d.x * 15, 1.3f + 32 - (d.y * 8 + Time.time * 46) % 32, cat - 1.2f - (d.z + 4.5f) * 7.5f), q, co); } }
            else for (int i = 0; i < n; i++) { var d = giotCho[i]; var o = tam + new Vector3(-d.x, 4 - (d.y + Time.time * 6) % 4, d.z) * s; giot[i] = Matrix4x4.TRS(o, q, dao && (o - mat).sqrMagnitude < 81 ? Vector3.zero : co); }
            muaVl.SetColor("_BaseColor", Web.Mau("#b9cbe8", dao ? .3f : .45f)); Graphics.RenderMeshInstanced(new RenderParams(muaVl) { worldBounds = new Bounds(Vector3.zero, Vector3.one * 900) }, Hinh.Hop, 0, giot, n);
            if (muaMuc > .5f && (chopKe -= Time.deltaTime) < 0) { chopKe = UnityEngine.Random.Range(4f, 10f); chopLuc = Time.time; sam = true; samLuc = Time.time + UnityEngine.Random.Range(.3f, .9f); }
            if (sam && Time.time > samLuc) { sam = false; am.Sfx("thunder", .7f); }
            Chop = Mathf.Clamp01(1 - (Time.time - chopLuc) / .5f); ApAmb(Chop * 1.1f);
        }

        // ---------- Viền sáng và nhãn giấy ----------
        public void XepDiem(IEnumerable<Diem> ds)
        {
            foreach (var d in diem) { d.vien?.Bo(); d.tam?.RemoveFromHierarchy(); } diem.Clear(); reTren = null;
            foreach (var d in ds)
            {
                if (!d.anNhan) { var c = d; d.tam = U.O(lopNhan, "nhan-giay hang giua" + (d.chinh ? " nhan-chinh" : "")); d.phim = U.L(d.tam, "nhan-phim hide", ND.G["loiChoi"]["phim"].S); d.chu = U.L(d.tam, "b nhan-chu", d.nhan); d.tam.RegisterCallback<ClickEvent>(_ => { if (diem.Contains(c)) c.lam?.Invoke(); }); }
                diem.Add(d);
            }
        }
        public IReadOnlyList<Diem> CacDiem => diem;
        Ray Tia(Vector2 p) => may.Cam.ScreenPointToRay(p);
        public Vector2 LenPanel(Vector3 unity)
        {
            var v = may.Cam.WorldToViewportPoint(unity);
            return new Vector2(v.x * lopNhan.layout.width, (1 - v.y) * lopNhan.layout.height);
        }
        /// <summary>Tia chuột cắt mặt phẳng ngang ở độ cao y; trả về tọa độ web</summary>
        public Vector3? TrenMat(Vector2 p, float y) { var r = Tia(p); if (Mathf.Abs(r.direction.y) < 1e-5f) return null; float t = (y - r.origin.y) / r.direction.y; return t > 0 ? Web.T3(r.GetPoint(t)) : null; }
        /// <summary>Tia chuột có chạm hình trụ đứng (chân ở a, cao h, bán kính r) không</summary>
        public bool Cham(Vector2 p, Vector3 web, float r, float h, out float xa)
        {
            var tia = Tia(p); xa = 1e9f; bool co = false; for (int i = 0; i <= 8; i++) { var c = Web.T3(web) + Vector3.up * (h * i / 8); float t = Vector3.Dot(c - tia.origin, tia.direction); if (t > 0 && Vector3.Distance(tia.GetPoint(t), c) < r) { co = true; xa = Mathf.Min(xa, t); } } return co;
        }
        Diem DiemDuoi(Vector2 p) { Diem hay = null; float gan = 1e9f; foreach (var d in diem) if (Cham(p, d.cho, Mathf.Max(.7f, d.r * .9f), d.cao, out var x) && x < gan) { gan = x; hay = d; } return hay; }
        void NhapCanh(Vector2 p)
        {
            if (NhapPhong(p) || NhapDao(p)) return; if (may.khoa && Dang != San.SaBan) return; if (DiemDuoi(p) is { } d) { d.lam?.Invoke(); return; }
            if (Dang == San.SaBan) { if (NhapLaBan(p)) return; if (BamBien != null && TrenMat(p, .12f) is { } b && Mathf.Abs(b.x) < 4 && Mathf.Abs(b.z) < 4) BamBien(b.x, b.z); }
        }

        static void DatNhan(Diem d, float x, float y) { d.oMan = new(x, y); d.hien = true; }
        /// <summary>Nhãn đè lên nhau thì đẩy nhãn đứng sau trong danh sách lên trên; nhãn ngay cạnh nhân vật giữ nguyên chỗ</summary>
        void GianNhan(Diem canh)
        {
            for (int i = canh != null ? -1 : 0; i < diem.Count; i++)
            {
                var d = i < 0 ? canh : diem[i]; if (!d.hien || i >= 0 && d == canh) continue; var co = d.tam.layout.size;
                for (int lan = 0; lan < 6; lan++) { bool dung = false; for (int j = canh != null ? -1 : 0; j < i; j++) { var k = j < 0 ? canh : diem[j]; if (!k.hien || k == d || j >= 0 && k == canh) continue; var ck = k.tam.layout.size; if (Mathf.Abs(d.oMan.x - k.oMan.x) < (co.x + ck.x) / 2 + 6 && Mathf.Abs(d.oMan.y - k.oMan.y) < (co.y + ck.y) / 2 + 6) { d.oMan.y = k.oMan.y - (co.y + ck.y) / 2 - 7; dung = true; } } if (!dung) break; }
                if (co.y > 0 && lopNhan.layout.height > co.y + 16)
                    d.oMan.y = Mathf.Clamp(d.oMan.y, co.y + 8, lopNhan.layout.height - 8);
                d.tam.style.left = d.oMan.x; d.tam.style.top = d.oMan.y;
            }
        }
        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, .1f); VeMua(); if (Dang == San.SaBan) { KhungSaBan(dt); KhungLaBan(); }
            var re = may.TrenCanh && !may.khoa ? DiemDuoi(may.Chuot) : null; var ganDay = DiemCanh();
            foreach (var d in diem)
            {
                d.hien = false; bool canh_ = d == ganDay; if (d.vien != null) { d.vien.ganLai = d == re || canh_; d.vien.manh = d == re || canh_ ? 1 : d.chinh || d.xa ? .8f : .55f; }
                if (d.tam == null) continue; d.tam.EnableInClassList("nhan-e", canh_); U.Hien(d.phim, canh_); if ((d.xa || d.gan) && NhanXa(d)) continue;
                var top = Web.T3(d.cho) + Vector3.up * d.cao; var v = may.Cam.WorldToViewportPoint(top); bool on = v.z > 0 && v.x is > .01f and < .99f && v.y is > .02f and < .98f; U.Hien(d.tam, on); if (on) { var p = LenPanel(top); float nua = d.tam.resolvedStyle.width / 2, W = d.tam.parent.resolvedStyle.width; DatNhan(d, nua > 0 && W > 0 ? Mathf.Clamp(p.x, nua + 8, W - nua - 8) : p.x, p.y); }
            }
            GianNhan(ganDay);
        }
    }
}
