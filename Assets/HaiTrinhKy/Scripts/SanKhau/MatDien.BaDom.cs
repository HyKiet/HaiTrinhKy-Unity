using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    public partial class MatDien
    {
        /// <summary>Mất điện rồi ba đốm sáng dẫn đường: một đoạn phim liền từ phòng sáng đèn tới lúc cầm đèn pin soi tủ kính</summary>
        public IEnumerator TatRoiBaDom(KhungPhim k, IReadOnlyList<Cau> loi)
        {
            for (var a = Tat(k, loi); a.MoveNext();) yield return a.Current; k.CauMoi(); for (var b = BaDom(k); b.MoveNext();) yield return b.Current;
        }

        /// <summary>
        /// Lý do phải soi ba tủ kính. Trong bóng tối, cuốn Sổ tự sáng; ba đốm sáng rời trang giấy, lượn một vòng rồi lao qua ống kính.
        /// Đổi sang mắt thực tập sinh: ba đốm bay ra xa, lần lượt chui vào ba tủ. Khung cuối trùng góc soi đèn nên vào việc không giật.
        /// </summary>
        IEnumerator BaDom(KhungPhim k)
        {
            const float Bay = 1.45f, Cach = .42f; var c = sk.may.Cam; var loi = ND.CacCau(ND.G["phim"]["baDom"]);
            // Câu đầu, rồi lời dẫn về cuốn sổ trong lúc sổ sáng dần; đọc xong mới đổi sang mắt thực tập sinh. Đốm sáng rời trang giấy ở giữa lời dẫn
            float noi1 = 1.2f + KhungPhim.DocXong(loi[0].chu), Doi = noi1 + KhungPhim.DocXong(loi[1].chu) + .3f, Len = 2 + (Doi - 5.3f) * .45f, noi2 = Doi + 2.35f, dai = noi2 + KhungPhim.DocXong(loi[2].chu) + .15f;
            var chu = new List<(float, float, Cau)> { (1.0f, 1.0f + KhungPhim.DocXong(loi[0].chu), loi[0]), (noi1, Doi - .1f, loi[1]), (noi2, dai - .1f, loi[2]) };
            var truoc = new List<MocMay> { new(0, new(.66f, 1.60f, 2.30f), new(-.52f, 1.22f, .50f), 41), new(Len + .6f, new(.34f, 1.52f, 2.30f), new(-.52f, 1.20f, .52f), 40), new(Doi, new(.12f, 1.48f, 2.24f), new(-.50f, 1.30f, .55f), 43) }; var mat = P.choSoi; 
            t = 0; tieng = 0; rung = 0; P.Phim(cam => { if (t < Doi) MocMay.Dat(cam, t, truoc, .004f); else { float r = Mathf.Exp(-(t - Doi) * 2.2f); cam.transform.SetPositionAndRotation(mat.position + Vector3.up * (Mathf.Sin(Time.time * 1.3f) * .006f), mat.rotation * Quaternion.Euler(-2.5f * r, 0, 0)); cam.fieldOfView = 41 + 9 * r; } });
            P.DatDen(false); P.Bao(true); DungDoc(); var ng = P.nguoi; ng.rig.dang.Lam(DangLam.Kieu.Khong); var goc = new GameObject("BaDom").transform; goc.SetParent(P.transform, false); var bui = BuiVang.Tao(sk, goc, new Color(1.6f, 1.05f, .42f));
            // Đèn pin trong tay: luồng sáng rọi xuống cuốn sổ rồi hất theo ba đốm
            var than = P.denPinTay; than.gameObject.SetActive(true); var pin = new GameObject("Den", typeof(Light)).GetComponent<Light>(); pin.transform.SetParent(goc, false); pin.type = LightType.Spot; pin.color = Web.Mau("#FFE9C2"); pin.intensity = 1.5f; pin.range = 6; pin.spotAngle = 44; pin.innerSpotAngle = 16; pin.shadows = LightShadows.None;
            var so = SoSang.Tao(sk, P); so.muc = 0; var trang = P.Do("SoHaiTrinh").position + Vector3.up * .06f; float ngang = 0, len = .3f; Vector3 ngam = trang; Vector3 TayCam() => ng.transform.position + new Vector3(.27f, 1.08f, .30f);
            ng.rig.them = r => { r.Pha("Head", 1, len, ngang); r.Voi("R", TayCam(), new Vector3(.5f, -.8f, -.4f)); CamDen(r, ngam); pin.transform.SetPositionAndRotation(than.TransformPoint(0, 0, .13f), than.rotation); };
            var dom = new MeshRenderer[3]; var den = new Light[3]; var vao = new bool[3]; var lucVao = new float[3]; for (int i = 0; i < 3; i++) { dom[i] = Hinh.Tao("DomSo", Hinh.Tam, sk.vatQuang, Color.white, goc); dom[i].material.SetColor("_Mau", new Color(1.7f, 1.15f, .5f)); dom[i].material.SetFloat("_Tia", .5f); dom[i].material.SetFloat("_Manh", 1.7f); den[i] = new GameObject("Den", typeof(Light)).GetComponent<Light>(); den[i].transform.SetParent(dom[i].transform, false); den[i].type = LightType.Point; den[i].color = Web.Mau("#FFC060"); den[i].range = 2.6f; den[i].shadows = LightShadows.None; dom[i].gameObject.SetActive(false); }
            float dem = 0; bool sangMat = false;
            while (t < dai && !k.Nhanh)
            {
                float dt = Buoc(); t += dt; dem += dt * 60; int phun = (int)dem; dem -= phun; k.Theo(t, chu); chop = Loe(t, Doi + 1.3f) * .35f; sk.PhaPhong("phong", "phongToi", .95f, chop);
                Tieng((.55f, "rise", .5f, .9f), (1.75f, "paper", .5f, 1.1f), (Len, "pop", .6f, .8f), (Len + .3f, "pop", .6f, .9f), (Len + .6f, "pop", .6f, 1), (Doi - .55f, "wave", .4f, 1.3f), (Doi + 2.1f, "thunder", .22f, .8f));
                k.Loa(t < Doi ? Mathf.Max(1 - M(.05f, .8f, t), M(Doi - .22f, Doi - .02f, t)) : 1 - M(Doi + .02f, Doi + .55f, t), Web.Mau(t < 2 ? "#fff1d2" : "#ffd790"));
                if (t < Doi)
                {
                    so.muc = .95f * M(.6f, 1.9f, t); float n = 1 - Mathf.Exp(-6 * dt); var giua = trang + Vector3.up * .42f; len = Mathf.Lerp(len, t < Len + .2f ? .30f : t < Doi - .7f ? .02f : -.05f, n); ngang = Mathf.Lerp(ngang, t > Doi - .7f ? .35f : 0, n); ngam = Vector3.Lerp(ngam, t < Len + .4f ? trang : t < Doi - .8f ? giua + Vector3.up * .2f : giua + new Vector3(.5f, .2f, 1.2f), n * .6f);
                    if (t > .9f && t < 1.05f) ng.rig.dang.Lam(DangLam.Kieu.Khong);
                }
                else if (!sangMat) { sangMat = true; ng.rig.them = null; than.gameObject.SetActive(false); pin.enabled = false; so.muc = .35f; P.DatNguoi(false, ChoDoc, 0); }
                for (int i = 0; i < 3; i++)
                {
                    float s = t - Len - i * .3f; if (s < 0 || vao[i]) continue; if (!dom[i].gameObject.activeSelf) { dom[i].gameObject.SetActive(true); bui.Phun(trang, 34, .08f, Vector3.up * .7f, .5f, .012f, 1.2f); } Vector3 p; float co;
                    if (t < Doi)
                    {
                        // Rời trang giấy, lượn quanh nhau phía trên sổ rồi lao thẳng qua ống kính
                        float u = Mathf.SmoothStep(0, 1, s / 1.1f), g = i * 2.094f + s * 3.4f, r = .24f * u, lao = Mathf.Clamp01((t - (Doi - .75f) - i * .05f) / .7f); lao *= lao * lao; p = trang + new Vector3(Mathf.Cos(g) * r, .50f * u + .05f * Mathf.Sin(s * 3 + i), Mathf.Sin(g) * r); p = Vector3.Lerp(p, c.transform.position + c.transform.forward * .22f + c.transform.right * ((i - 1) * -.07f), lao); co = .26f * Mathf.SmoothStep(0, 1, s / .35f) * (1 + .5f * lao);
                    }
                    else
                    {
                        float x = t - Doi - .12f - i * Cach; if (x < 0) { dom[i].transform.localScale = Vector3.zero; den[i].intensity = 0; continue; } float u = Mathf.Clamp01(x / Bay), e = 1 - (1 - u) * (1 - u), w = 1 - e; var a = mat.position + mat.forward * .55f + mat.right * ((i - 1) * .10f) - Vector3.up * .16f; var b = DomTu.Cho(P, i); var g1 = a + new Vector3((i - 1) * .9f, .55f, 1.3f); var g2 = b + new Vector3((1 - i) * .35f, .75f, -1.0f);
                        p = w * w * w * a + 3 * w * w * e * g1 + 3 * w * e * e * g2 + e * e * e * b + mat.right * (.05f * Mathf.Sin(u * 14 + i) * w); co = Mathf.Lerp(.20f, .34f, e) * Mathf.Clamp01(x / .12f);
                        if (u >= 1) { vao[i] = true; lucVao[i] = t; dom[i].gameObject.SetActive(false); bui.Phun(b, 60, .05f, Vector3.zero, 1.1f, .015f, 1.2f); sk.am.Sfx("pop", .7f, .9f + .12f * i); sk.am.Sfx("card", .5f, 1.2f + .1f * i); DomTu.Tao(sk, P, i); continue; }
                    }
                    dom[i].transform.SetPositionAndRotation(p, c.transform.rotation); dom[i].transform.localScale = Vector3.one * (co * (1 + .10f * Mathf.Sin(t * 14 + i * 2))); den[i].intensity = (t < Doi ? .38f : 1.1f) * Mathf.Clamp01(co * 4); if (phun > 0) bui.Phun(p, phun * 2, .016f, Vector3.zero, .10f, .010f, .85f, -.12f);
                }
                // Mỗi tủ bừng sáng lúc đốm chui vào rồi tối dần: kịp thấy trong tủ có đồ, chưa kịp đọc
                for (int i = 0; i < 3; i++) if (vao[i]) { float x = t - lucVao[i]; P.Sang(P.den.Length - 3 + i, x > 2 ? 0 : 2.6f * Mathf.Min(1, x * 12) * Mathf.Exp(-x * 2.1f)); } yield return null;
            }
            ng.rig.them = null; ng.rig.dang.Lam(DangLam.Kieu.Khong); SoSang.Don(P); Object.Destroy(goc.gameObject); than.gameObject.SetActive(false); P.DatDen(false); sk.PhaPhong("phong", "phongToi", 1); for (int i = 0; i < 3; i++) DomTu.Tao(sk, P, i); k.Loa(k.Nhanh ? 1 : 0, Web.Mau("#0b1420")); P.SoiDen(!k.Nhanh);
        }
    }
}
