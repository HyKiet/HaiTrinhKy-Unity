using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace HTK
{
    /// <summary>
    /// Không khí của từng trời: chỉnh màu, độ lóa, tia nắng, nắng hắt từ đất, bóng mây. Mỗi cảnh chỉ gọi AnhSang.Dat("tên"), phần còn lại tự chuyển dần.
    /// Nắng hắt và màu sương tính thẳng từ mặt trời đang có trong cảnh, nên cảnh mới không phải khai gì thêm.
    /// Đo bằng Tools/anh_sang (OpenCV) trước khi đổi số trong bảng Cac.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public class AnhSang : MonoBehaviour
    {
        /// <summary>Một kiểu không khí. Màu cao, toi: sắc ngả của vùng sáng và vùng tối (xám #808080 là không ngả)</summary>
        public struct Ve
        {
            public float phoi, tuongPhan, tuoi, am, can; public Color toi, cao;
            public float loa, nguong, tan; public Color loaMau; public float vien;
            /// <summary>tia: độ đặc không khí; tiaNang, tiaDen: phần của nắng và của đèn; tiaXa: tầm (m); tiaCao: lên cao bấy nhiêu mét thì loãng một nửa</summary>
            public float tia, tiaNang, tiaDen, tiaXa, tiaCao, tiaNen;
            /// <summary>hat: nắng hắt từ đất; mep: độ ấm của mép bóng; suong: sương sáng về phía mặt trời; may: độ đậm bóng mây (âm: cảnh tự lo)</summary>
            public float hat, mep, suong, may, khe, kheRong;
            public static Ve Tron(in Ve a, in Ve b, float k)
            {
                float F(float x, float y) => Mathf.Lerp(x, y, k); return new Ve
                {
                    phoi = F(a.phoi, b.phoi), tuongPhan = F(a.tuongPhan, b.tuongPhan), tuoi = F(a.tuoi, b.tuoi), am = F(a.am, b.am), can = F(a.can, b.can), toi = Color.Lerp(a.toi, b.toi, k), cao = Color.Lerp(a.cao, b.cao, k), loa = F(a.loa, b.loa), nguong = F(a.nguong, b.nguong), tan = F(a.tan, b.tan), loaMau = Color.Lerp(a.loaMau, b.loaMau, k), vien = F(a.vien, b.vien),
                    tia = F(a.tia, b.tia), tiaNang = F(a.tiaNang, b.tiaNang), tiaDen = F(a.tiaDen, b.tiaDen), tiaXa = F(a.tiaXa, b.tiaXa), tiaCao = F(a.tiaCao, b.tiaCao), tiaNen = F(a.tiaNen, b.tiaNen), hat = F(a.hat, b.hat), mep = F(a.mep, b.mep), suong = F(a.suong, b.suong), may = F(a.may, b.may), khe = F(a.khe, b.khe), kheRong = F(a.kheRong, b.kheRong),
                };
            }
        }
        static Color M(string h) => Web.Mau(h);
        static Ve Ngay() => new() { phoi = .04f, tuongPhan = 15, tuoi = 9, am = 4, toi = M("#6c7a9c"), cao = M("#8f8670"), loa = .28f, nguong = .95f, tan = .66f, loaMau = M("#fff0d8"), vien = .2f, tia = .0016f, tiaNang = 1, tiaXa = 45, tiaCao = 10, hat = .55f, mep = .9f, suong = .2f, may = .6f, khe = 1.3f, kheRong = .8f };
        static Ve Sua(Ve v, System.Func<Ve, Ve> f) => f(v);
        /// <summary>Tên trời trùng với DaoTram.Cac; phòng, sa bàn và đảo 1B có tên riêng</summary>
        static readonly Dictionary<string, Ve> Cac = new()
        {
            ["nang"] = Ngay(),
            ["suong"] = Sua(Ngay(), v => { v.tia = .0024f; v.suong = .25f; v.tuongPhan = 13; v.am = 7; return v; }),
            ["rangDong"] = Sua(Ngay(), v => { v.tia = .0016f; v.suong = .2f; v.am = 9; v.toi = M("#6f729f"); v.cao = M("#96826c"); v.loa = .45f; v.nguong = .9f; v.tan = .7f; v.loaMau = M("#ffdcb4"); v.mep = 1; v.may = .35f; return v; }),
            ["hoangHon"] = Sua(Ngay(), v => { v.tia = .0022f; v.suong = .3f; v.am = 10; v.toi = M("#6a6c9e"); v.cao = M("#998068"); v.loa = .48f; v.nguong = .88f; v.tan = .7f; v.loaMau = M("#ffd0a0"); v.mep = 1; v.may = .35f; return v; }),
            ["bao"] = new() { phoi = .2f, tuongPhan = 12, tuoi = -4, am = -6, toi = M("#6b7a94"), cao = M("#857f78"), loa = .5f, nguong = .8f, tan = .72f, loaMau = M("#dfe8ff"), vien = .28f, tia = .004f, tiaNang = .25f, tiaDen = 2.2f, tiaXa = 50, tiaCao = 30, hat = .2f, mep = .2f, may = .2f, khe = .9f, kheRong = .8f },
            ["phong"] = new() { phoi = .42f, tuongPhan = 8, tuoi = 4, am = 4, toi = M("#6f7794"), cao = M("#8e8572"), loa = .42f, nguong = .9f, tan = .68f, loaMau = M("#ffdcae"), vien = .22f, tia = .014f, tiaNang = .5f, tiaDen = .35f, tiaXa = 12, tiaCao = 50, mep = .4f, khe = 1.1f, kheRong = .45f },
            ["phongToi"] = new() { phoi = .75f, tuongPhan = -8, tuoi = -4, am = -4, toi = M("#6a7898"), cao = M("#808080"), loa = .5f, nguong = .75f, tan = .72f, loaMau = M("#e6eeff"), vien = .28f, tia = .035f, tiaNang = 1.1f, tiaDen = .5f, tiaXa = 12, tiaCao = 50, khe = 1, kheRong = .45f },
            ["saBan"] = new() { phoi = .05f, tuongPhan = 12, tuoi = 6, am = 3, toi = M("#727a94"), cao = M("#8b8474"), loa = .36f, nguong = .92f, tan = .66f, loaMau = M("#ffeed6"), vien = .26f, mep = .7f, hat = .25f, khe = 1, kheRong = .25f },
            ["saBanToi"] = new() { phoi = .2f, tuongPhan = 6, tuoi = 2, am = -3, toi = M("#6d7896"), cao = M("#84827c"), loa = .5f, nguong = .8f, tan = .7f, loaMau = M("#e8f0ff"), vien = .3f, mep = .3f, khe = 1, kheRong = .25f },
            ["dao1B"] = Sua(Ngay(), v => { v.phoi = -.16f; v.tuongPhan = 11; v.tuoi = 6; v.am = 4; v.hat = .75f; v.may = .58f; return v; }),
        };
        public static IEnumerable<string> CacVe => Cac.Keys;

        public static Ve Dang { get; private set; }
        /// <summary>Số bước dò tia nắng theo mức đồ họa; 0 là tắt</summary>
        public static int SoBuoc { get; private set; } = 24;
        public static bool CoTia => mot && SoBuoc > 0 && Dang.tia > 0;
        static AnhSang mot; Ve tu, toi; float k = 1, dai = 1; string ten; Vector2 mayDi = new(182, 81); bool mayDang; // mây xuất phát ở chỗ che chừng bốn phần mười đảo
        VolumeProfile hoSo; ColorAdjustments mau; WhiteBalance canBang; SplitToning nga; Bloom loa; Vignette vien; ScreenSpaceAmbientOcclusionVolumeOverride khe;
        static readonly int Doi = Shader.PropertyToID("_HTKDoi"), SuongNang = Shader.PropertyToID("_HTKSuongNang"), NangHuong = Shader.PropertyToID("_HTKNangHuong"), May = Shader.PropertyToID("_HTKMay"), NangMau = Shader.PropertyToID("_NangMau"), Phu = Shader.PropertyToID("_Phu");

        /// <summary>Chuyển sang không khí khác trong mấy giây; tên lạ thì giữ nguyên</summary>
        public static void Dat(string ten, float giay = 0)
        {
            if (!Application.isPlaying || !Cac.TryGetValue(ten, out var v)) return; if (!mot) { mot = new GameObject("AnhSang").AddComponent<AnhSang>(); DontDestroyOnLoad(mot.gameObject); giay = 0; }
            if (mot.ten == ten && giay > 0) return; mot.ten = ten; mot.tu = Dang; mot.toi = v; mot.dai = Mathf.Max(giay, .01f); mot.k = giay > 0 ? 0 : 1; if (giay <= 0) { Dang = v; mot.Ap(); }
        }
        /// <summary>Đặt thẳng vào giữa hai không khí (đoạn phim tự lo nhịp)</summary>
        public static void Pha(string a, string b, float u) { if (!mot) Dat(a); if (!mot) return; mot.ten = u < .5f ? a : b; mot.k = 1; Dang = mot.toi = Ve.Tron(Cac[a], Cac[b], u); mot.Ap(); }
        /// <summary>Phần ánh sáng theo mức đồ họa: 0 tắt hết, 1 nhẹ, 2 đủ</summary>
        public static void ApMuc(int q) { SoBuoc = q == 0 ? 0 : q == 1 ? 12 : 24; if (mot) mot.MucKhe(q); mucCuoi = q; }
        static int mucCuoi = 2;

        void Awake()
        {
            var v = gameObject.AddComponent<Volume>(); v.isGlobal = true; v.priority = 6; hoSo = ScriptableObject.CreateInstance<VolumeProfile>(); hoSo.hideFlags = HideFlags.HideAndDontSave; v.sharedProfile = hoSo; T Them<T>() where T : VolumeComponent => hoSo.Add<T>();
            mau = Them<ColorAdjustments>(); canBang = Them<WhiteBalance>(); nga = Them<SplitToning>(); loa = Them<Bloom>(); vien = Them<Vignette>(); khe = Them<ScreenSpaceAmbientOcclusionVolumeOverride>(); loa.highQualityFiltering.Override(true); MucKhe(mucCuoi);
        }
        void MucKhe(int q)
        {
            khe.active = q > 0; khe.SetAllOverridesTo(false); khe.mode = ScreenSpaceAmbientOcclusionMode.GTAO; khe.quality = q == 2 ? ScreenSpaceAmbientOcclusionQuality.High : ScreenSpaceAmbientOcclusionQuality.Low; khe.directLightingStrength = 0;
        }
        void OnDestroy()
        {
            if (hoSo) { foreach (var c in hoSo.components) DestroyImmediate(c); DestroyImmediate(hoSo); } foreach (var id in new[] { Doi, SuongNang }) Shader.SetGlobalVector(id, Vector4.zero); if (mayDang) Shader.SetGlobalVector(May, Vector4.zero);
        }
        void LateUpdate()
        {
            if (k < 1) { k = Mathf.Min(1, k + Time.deltaTime / dai); Dang = Ve.Tron(tu, toi, Web.Em(k)); Ap(); } ApNang();
        }
        void Ap()
        {
            var v = Dang; mau.postExposure.Override(v.phoi); mau.contrast.Override(v.tuongPhan); mau.saturation.Override(v.tuoi); canBang.temperature.Override(v.am); canBang.tint.Override(v.can); nga.shadows.Override(v.toi); nga.highlights.Override(v.cao); nga.balance.Override(0);
            loa.intensity.Override(v.loa); loa.threshold.Override(v.nguong); loa.scatter.Override(v.tan); loa.tint.Override(v.loaMau); vien.intensity.Override(v.vien); vien.smoothness.Override(.5f); khe.intensity = v.khe; khe.radius = v.kheRong;
        }
        void ApNang()
        {
            var v = Dang; var nang = RenderSettings.sun; if (!nang || !nang.isActiveAndEnabled) { Shader.SetGlobalVector(Doi, new(0, 0, 0, v.mep)); Shader.SetGlobalVector(SuongNang, Vector4.zero); return; }
            var h = -nang.transform.forward; var m = nang.color.linear * nang.intensity; var dat = RenderSettings.ambientGroundColor.linear; float sang = Mathf.Max(dat.maxColorComponent, .001f);
            var hat = m * (Mathf.Max(0, h.y) * v.hat); Shader.SetGlobalVector(Doi, new(hat.r * dat.r / sang, hat.g * dat.g / sang, hat.b * dat.b / sang, v.mep)); Shader.SetGlobalVector(NangHuong, h);
            // Cùng màu quầng nắng với vòm trời (HTKTroi) để vật ở xa tan đúng vào chân trời
            var troi = RenderSettings.skybox; var q = troi && troi.HasProperty(NangMau) ? troi.GetColor(NangMau).linear * (1 - troi.GetFloat(Phu)) : m * .6f; Shader.SetGlobalVector(SuongNang, q * v.suong);
            // Bóng mây trôi cho những cảnh không phải đảo trạm (đảo trạm tự lo trong DaoTram)
            bool tuLo = !DaoTram.DangMo && v.may > 0; if (tuLo) { mayDi += new Vector2(.9f, .5f) * (Time.deltaTime * 1.6f); Shader.SetGlobalVector(May, new(v.may, mayDi.x, mayDi.y)); } else if (mayDang && !DaoTram.DangMo) Shader.SetGlobalVector(May, Vector4.zero); mayDang = tuLo;
        }
    }
}
