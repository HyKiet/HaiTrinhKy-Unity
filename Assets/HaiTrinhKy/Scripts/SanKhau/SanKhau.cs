using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace HTK
{
    public enum San { Ban, SaBan, TramBao, DungBia, DaoXanh, HaiTrinh, Phong }

    /// <summary>Chỗ bấm được trên cảnh cận cảnh: vòng sáng trên đất và nhãn giấy</summary>
    public class Diem
    {
        public string id, nhan; public Vector3 cho; public float r = 1.6f, cao = 3; public Color mau = Web.Mau("#ffd36b"); /// <summary>xa: ở ngoài khung hình thì nhãn bám mép màn hình kèm số mét, và có cột sáng dựng tại chỗ.
        /// gan: nhãn chỉ hiện khi đứng cạnh</summary>
        public bool chinh, anNhan, xa, gan; public Action lam;
        internal MeshRenderer vong, cot; internal Label tam;
    }

    /// <summary>
    /// Sân khấu 3D: bật tắt từng cảnh, đổi trời và nắng theo màn, vòng sáng bấm được, nhãn nổi.
    /// Phần sa bàn nằm ở SanKhau.SaBan.cs, la bàn ở SanKhau.LaBan.cs. Mọi vị trí là tọa độ web, đổi bằng Web.T3 lúc đặt vật.
    /// </summary>
    public partial class SanKhau : MonoBehaviour
    {
        public Canh saBan, laBan, tramBao, dungBia, daoXanh, haiTrinh; public GameObject bienDao; public MayQuay may; public Light nang;
        public MeshRenderer bien, bienHaiTrinh; public Transform ghe; public GameObject[] doDao; public Material vatSang, vatLieu, vatMo, vatQuang, vatMatCat; [NonSerialized] public Transform haiDangTia;
        [NonSerialized] public VisualElement lopNhan;
        [NonSerialized] public GameAudio am;
        public San Dang { get; private set; } = San.Ban;
        /// <summary>Vật dựng tạm của hoạt động đang chơi, tự xóa khi đổi hoạt động</summary>
        public Transform Tam { get; private set; }
        readonly List<Diem> diem = new(); Diem reTren;

        static readonly int DenViTri = Shader.PropertyToID("_HTKDenViTri"), DenMau = Shader.PropertyToID("_HTKDenMau");

        class Khi { public string nen, amb, troi, dat, nang, den, nong, vua, sau, suong; public float a, h, n, d, chop = 1, N = .42f, M = .78f; /* N, M: đổi độ mạnh của three.js (chia cho pi, nắng xiên) sang shader HTK */ public Vector3 huong, denCho; public bool bao; }
        static readonly Dictionary<string, Khi> CacKhi = new()
        {
            ["intro"] = new() { nen = "#120d09", amb = "#6b4c32", a = .35f, troi = "#e8c48f", dat = "#2a1a10", h = .35f, nang = "#ffd7a0", n = 1.6f, huong = new(3, 9, 4), den = "#ffc77a", d = 30, denCho = new(0, 6, 0), nong = "#80e4cd", vua = "#188eaa", sau = "#103961", chop = .8f },
            ["ch1"] = new() { nen = "#1a120c", amb = "#ffe8c8", a = .35f, troi = "#cde4ee", dat = "#e6d5b8", h = .7f, nang = "#fff1d6", n = 2.6f, N = .29f, huong = new(-6, 5, -3), nong = "#80e4cd", vua = "#188eaa", sau = "#103961" },
            ["ch2"] = new() { nen = "#070b14", amb = "#3a4f7a", a = .35f, troi = "#4d6699", dat = "#0b0f18", h = .4f, nang = "#9fb4e0", n = .7f, huong = new(4, 7, -2), nong = "#519e98", vua = "#1f4c66", sau = "#101f3b", suong = "#0d1626", chop = 2.4f, bao = true },
            ["ch3"] = new() { nen = "#100c08", amb = "#5a4630", a = .3f, troi = "#d9c49a", dat = "#21170e", h = .3f, nang = "#ffe0aa", n = .9f, huong = new(2, 8, 5), den = "#ffd08a", d = 40, denCho = new(1.5f, 5, 1.5f), nong = "#6ad8c8", vua = "#2a9cc8", sau = "#1a4f9a", chop = .7f },
            ["ch4"] = new() { nen = "#0f1418", amb = "#e6f6ff", a = .55f, troi = "#bfe9ff", dat = "#4f6b4a", h = .7f, nang = "#ffffff", n = 3, huong = new(1, 10, 2), nong = "#6ff0d8", vua = "#1fb4e0", sau = "#0f5fc0" },
            ["outro"] = new() { nen = "#120d09", amb = "#6b4c32", a = .35f, troi = "#e8c48f", dat = "#2a1a10", h = .35f, nang = "#ffc58a", n = 2, huong = new(-5, 6, 4), den = "#ffc77a", d = 30, denCho = new(0, 6, 0), nong = "#7fe8d6", vua = "#2aaed8", sau = "#1a62b8" },
            // Ban ngày ngoài đảo (dựng bia 1956, đảo xanh 2026) và đêm bão ở trạm
            ["ngay"] = new() { nen = "#cfe5ec", amb = "#ffffff", a = 0, troi = "#cde4ee", dat = "#e6d5b8", h = 1.1f, nang = "#fff1d6", n = 2.6f, N = .3f, M = .6f, huong = new(.75f, .62f, -.25f) },
            // Nhà trạm quay mặt về nam nên nắng xế từ phía tây nam mới rọi vào hiên
            ["ngayTram"] = new() { nen = "#cfe5ec", amb = "#ffffff", a = 0, troi = "#cde4ee", dat = "#e6d5b8", h = 1.1f, nang = "#ffeccb", n = 2.6f, N = .3f, M = .6f, huong = new(-.62f, .66f, .52f) },
            ["baoDao"] = new() { nen = "#0a1120", amb = "#ffffff", a = 0, troi = "#5470a3", dat = "#10151f", h = .75f, nang = "#9db3de", n = .5f, huong = new(.75f, .62f, -.25f), suong = "#101a2b", bao = true },
            // Phòng Lưu trữ lúc mất điện (chỉ có trăng qua cửa sổ) và lúc đèn sáng
            ["phongToi"] = new() { nen = "#050a14", amb = "#1c3352", a = .1f, troi = "#24405f", dat = "#0a1018", h = .08f, nang = "#8fb4e8", n = .7f, N = .5f, huong = new(-.8f, .5f, .22f) },
            ["phong"] = new() { nen = "#0a1220", amb = "#7a6046", a = .3f, troi = "#cfa878", dat = "#33221a", h = .3f, nang = "#8fb4e8", n = 1.2f, N = .5f, huong = new(-.8f, .5f, .22f) },
            ["binhMinh"] = new() { nen = "#f3c9a4", amb = "#ffffff", a = .1f, troi = "#ffe0bd", dat = "#c9b3c4", h = 1.1f, nang = "#ffc08a", n = 2.3f, huong = new(60, 34, -45) },
            ["haiTrinh"] = new() { nen = "#cfe6ee", amb = "#ffffff", a = .1f, troi = "#fff5de", dat = "#c6d9ed", h = 1.25f, nang = "#ffe0aa", n = 2.5f, huong = new(60, 70, -45) },
        };
        Khi khi; float chopLuc = -9, chopKe = 3.5f; bool sam; float samLuc; Color ambTroi, ambDat;

        void Awake()
        {
            Tam = new GameObject("Tam").transform; Tam.SetParent(transform, false); foreach (var c in new[] { saBan, laBan, tramBao, dungBia, daoXanh, haiTrinh }) c.Hien(false); phong.gameObject.SetActive(false); bienDao.SetActive(false);
            may.Nhap += NhapCanh; DungSaBan(); DungLaBan(); DungMua();
        }
        /// <summary>Bật một cảnh. khiSac: tên trời nắng trong bảng CacKhi.</summary>
        /// <param name="nen">Chỉ dùng với San.Ban: cảnh 3D để mờ phía sau tờ giấy (CacNen); null thì nền trơn</param>
        public void Mo(San s, string khiSac, string nen = null)
        {
            Dang = s; if (s != San.Ban) nen = null; if (nen != null) { s = CacNen[nen].san; khiSac = CacNen[nen].khi; } canh = s; coNen = nen != null; netRo = nen is "tieuDe" or "hoSo"; MoSau(false);
            saBan.Hien(s == San.SaBan); laBan.Hien(false); tramBao.Hien(s == San.TramBao); dungBia.Hien(s == San.DungBia); daoXanh.Hien(s == San.DaoXanh); haiTrinh.Hien(s == San.HaiTrinh); phong.gameObject.SetActive(s == San.Phong); bienDao.SetActive(s is San.TramBao or San.DungBia or San.DaoXanh);
            may.tuDat = null; may.phimXoay = true; may.khoa = Dang == San.Ban; may.GiuVat = null; may.gioiPhuong = new(-1e9f, 1e9f); may.Cam.fieldOfView = s == San.SaBan ? 30 : 35; may.Cam.farClipPlane = s == San.SaBan ? 80 : 3500; may.Cam.nearClipPlane = s == San.SaBan ? .05f : .3f; may.Cam.cullingMask = s == San.Ban ? 0 : ~0;
            if (s == San.SaBan) { may.gioiXa = new(1.1f, 15); may.gioiNghieng = new(Mathf.PI / 7, Mathf.PI / 2.5f); }
            foreach (var n in nhanSaBan) n.e.EnableInClassList("hide", s != San.SaBan); DatKhi(khiSac); DonTam(); if (s == San.Phong) MoPhong(khiSac); if (s == San.TramBao) dao.Mo(this, khiSac); if (coNen) DatNen(nen);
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
            // Bóng đổ: sa bàn chỉ rộng 8 đơn vị, đảo rộng cả trăm mét
            if (GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset rp) rp.shadowDistance = canh is San.SaBan or San.Phong ? 24 : 170;
            nang.shadowStrength = k.bao ? .6f : 1;
            if (canh == San.SaBan)
            {
                var m = bien.material; m.SetColor("_Shallow", Web.Mau(k.nong)); m.SetColor("_Mid", Web.Mau(k.vua)); m.SetColor("_Deep", Web.Mau(k.sau)); m.SetFloat("_Chop", k.chop); m.SetVector("_Sun", k.huong.normalized); m.SetColor("_SunColor", Web.Mau(k.nang) * Mathf.Clamp(k.n / 2.6f, .35f, 1.1f));
            }
            else if (dao)
            {
                var m = bienDao.GetComponentInChildren<MeshRenderer>().material; m.SetVector("_SunDir", Web.T3(k.huong).normalized); m.SetFloat("_TheoCanh", 1); void Bien(string nong, string sau, string troi, string bot) { m.SetColor("_Shallow", Web.Mau(nong)); m.SetColor("_Mid", Color.Lerp(Web.Mau(nong), Web.Mau(sau), .5f)); m.SetColor("_Deep", Web.Mau(sau)); m.SetColor("_Sky", Web.Mau(troi)); m.SetColor("_Foam", Web.Mau(bot)); }
                if (k.bao) Bien("#2c6468", "#0a2030", "#2a3b5c", "#7f93ad"); else Bien("#68c7bc", "#1b5675", "#cde4ee", "#f7f3e8");
            }
            mua.SetActive(k.bao && (canh is San.SaBan or San.TramBao));
        }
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
            if (!mua.activeSelf) { Chop = 0; return; } bool dao = canh is San.TramBao or San.HaiTrinh; float s = dao ? 7 : 1; var tam = dao ? may.transform.position + may.transform.forward * 22 - Vector3.up * 14 : Vector3.up * .1f; var q = Web.Q(.25f, 0, .15f); var co = new Vector3(.004f, .16f, .004f) * s; if (dao) co = new(.013f, 1.15f, .013f); int n = CaiDat.DoHoa == 0 ? 250 : 700;
            var mat = may.transform.position; for (int i = 0; i < n; i++) { var d = giotCho[i]; var o = tam + new Vector3(-d.x, 4 - (d.y + Time.time * 6) % 4, d.z) * s; giot[i] = Matrix4x4.TRS(o, q, dao && ((o - mat).sqrMagnitude < 81 || Dang == San.TramBao && o.y < 7 && DaoTram.TrongNhaTai(o)) ? Vector3.zero : co); }
            muaVl.SetColor("_BaseColor", Web.Mau("#b9cbe8", dao ? .3f : .45f)); Graphics.RenderMeshInstanced(new RenderParams(muaVl) { worldBounds = new Bounds(Vector3.zero, Vector3.one * 900) }, Hinh.Hop, 0, giot, n);
            if ((chopKe -= Time.deltaTime) < 0) { chopKe = UnityEngine.Random.Range(4f, 10f); chopLuc = Time.time; sam = true; samLuc = Time.time + UnityEngine.Random.Range(.3f, .9f); }
            if (sam && Time.time > samLuc) { sam = false; am.Sfx("thunder", .7f); }
            Chop = Mathf.Clamp01(1 - (Time.time - chopLuc) / .5f); ApAmb(Chop * 1.1f);
        }

        // ---------- Vòng sáng và nhãn giấy ----------
        public void XepDiem(IEnumerable<Diem> ds)
        {
            foreach (var d in diem) { if (d.vong) Destroy(d.vong.gameObject); if (d.cot) Destroy(d.cot.gameObject); d.tam?.RemoveFromHierarchy(); } diem.Clear(); reTren = null;
            foreach (var d in ds)
            {
                d.vong = Hinh.Tao("Vong_" + d.id, Hinh.Vong(.89f), vatMo, d.mau, transform); d.vong.transform.position = Web.T3(d.cho) + Vector3.up * .09f; d.vong.transform.localScale = Vector3.one * d.r;
                if (!d.anNhan) { var c = d; d.tam = U.L(lopNhan, "nhan-giay b" + (d.chinh ? " nhan-chinh" : ""), d.nhan); d.tam.RegisterCallback<ClickEvent>(_ => { if (diem.Contains(c)) c.lam?.Invoke(); }); }
                if (d.xa) { d.cot = Hinh.Tao("Cot_" + d.id, Hinh.Non(.82f, 20), vatMo, new Color(1, .9f, .55f, .0f), transform); d.cot.transform.position = Web.T3(d.cho); d.cot.transform.localScale = new(.42f, 26, .42f); }
                diem.Add(d);
            }
        }
        public IReadOnlyList<Diem> CacDiem => diem;
        Ray Tia(Vector2 p) => may.Cam.ScreenPointToRay(p);
        public Vector2 LenPanel(Vector3 unity) => RuntimePanelUtils.CameraTransformWorldToPanel(lopNhan.panel, unity, may.Cam);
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

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, .1f); VeMua(); if (Dang == San.SaBan) { KhungSaBan(dt); KhungLaBan(); } KhungPhong(); KhungDao();
            var re = may.TrenCanh && !may.khoa ? DiemDuoi(may.Chuot) : null;
            foreach (var d in diem)
            {
                float a = d == re ? 1 : d.chinh ? .82f + .18f * Mathf.Sin(Time.time * 3) : .5f; var c = d == re ? Web.Mau("#fffbdc") : d.mau; c.a = a; d.vong.material.SetColor("_BaseColor", c); if (d.cot) KhungCot(d); if (d.tam == null || (d.xa || d.gan) && NhanXa(d)) continue;
                var top = Web.T3(d.cho) + Vector3.up * d.cao; var v = may.Cam.WorldToViewportPoint(top); bool on = v.z > 0 && v.x is > .01f and < .99f && v.y is > .02f and < .98f; U.Hien(d.tam, on); if (on) { var p = LenPanel(top); float nua = d.tam.resolvedStyle.width / 2, W = d.tam.parent.resolvedStyle.width; d.tam.style.left = nua > 0 && W > 0 ? Mathf.Clamp(p.x, nua + 8, W - nua - 8) : p.x; d.tam.style.top = p.y; }
            }
        }
    }
}
