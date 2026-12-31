using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    public abstract partial class BanThamDinh
    {
        VisualElement khuon, bongDau, dich, lucIn, netBut;
        Transform dau;
        bool pheDuyet, ep;
        float luc;
        string dongBut;
        Vector2 diemBut;

        void DatBut(Vector2 p)
        {
            dongBut = null;
            if (!DaDoc) return;
            if (tinh.worldBound.Contains(p)) dongBut = "province";
            if (soHieu.worldBound.Contains(p)) dongBut = "decree";
            if (dongBut == null) return;
            CatKinh();
            diemBut = p;
        }

        void KeBut(Vector2 p)
        {
            if (dongBut == null || Mathf.Abs(p.x - diemBut.x) < 54) return;
            var dong = dongBut == "province" ? tinh : soHieu;
            if (Mathf.Abs(dong.worldBound.center.y - p.y) > 65) return;
            if (danhDau == dongBut && netBut != null) return;
            danhDau = dongBut;
            netBut?.RemoveFromHierarchy();
            netBut = U.O(toHien, "vk-net-but");
            netBut.pickingMode = PickingMode.Ignore;
            netBut.style.top = dong.layout.y - 3;
            netBut.style.left = dong.layout.x - 12;
            netBut.style.width = Mathf.Min(570, dong.MeasureTextSize(dong.text, 0, VisualElement.MeasureMode.Undefined,
                0, VisualElement.MeasureMode.Undefined).x + 30);
            netBut.style.height = dong.layout.height + 6;
            cho.text = ChuSo["daKhoanh"].S;
        }

        void LayDau(bool duyet)
        {
            if (khuon != null || dangDong || het || giua || g.Dung || g.Thoai.Dang) return;
            if (!DaDoc) { cho.text = ChuSo["chuaSoi"].S; U.Rung(cho); return; }
            if (!duyet && (danhDau == null || danhDau != To["fake"].S))
            {
                if (danhDau != null) { Sai("inspect:" + To["id"].S); Sfx("bad"); }
                cho.text = ChuSo[danhDau == null ? "chuaKhoanh" : "saiKhoanh"].S;
                U.Rung(cho);
                return;
            }
            BoKeo();
            CatKinh();
            pheDuyet = duyet;
            vanh.gameObject.SetActive(false);
            if (!dau)
            {
                dau = Object.Instantiate(Resources.Load<GameObject>("VanKho/DauVanKho"), sk.Tam).transform;
                dau.position = vanh.position;
                foreach (var r in dau.GetComponentsInChildren<MeshRenderer>())
                {
                    r.gameObject.layer = 31;
                    r.sharedMaterial = sk.vatLieu;
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }
            dau.gameObject.SetActive(true);
            var tam = dau.position + Vector3.up * .66f;
            maySoi.transform.position = tam + new Vector3(2.1f,2.2f,4);
            maySoi.transform.LookAt(tam);
            maySoi.orthographicSize = .95f;
            maySoi.enabled = true;
            dich = U.L(toHien, "vk-in b giua-chu", ChuSo[duyet ? "duyet" : "loai"].S);
            khuon = U.O(o, "vk-ep");
            var doLuc = U.O(khuon, "vk-luc");
            var xanh = U.O(doLuc, "vk-luc-xanh");
            xanh.style.left = Length.Percent(Nhe * 100);
            xanh.style.width = Length.Percent((Manh - Nhe) * 100);
            lucIn = U.O(doLuc, "vk-kim");
            lucIn.style.left = 0;
            bongDau = U.O(khuon, "vk-dau");
            bongDau.pickingMode = PickingMode.Ignore;
            bongDau.style.backgroundImage = new StyleBackground(Background.FromRenderTexture(anhSoi));
            DiDau((duyet ? duyetTo : loaiTo).worldBound.center);
            cho.text = ChuSo[muc > 0 ? "giuDau" : "chamMuc"].S;
            khuon.RegisterCallback<PointerMoveEvent>(e => DiDau(e.position));
            khuon.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.button == 1) { CatDau(); return; }
                if (e.button != 0 || g.Dung || g.Thoai.Dang) return;
                DiDau(e.position);
                if (!dich.worldBound.Contains(e.position) || muc == 0) { U.Rung(muc == 0 ? loMuc : dich); return; }
                khuon.CapturePointer(e.pointerId);
                dich.RemoveFromClassList("vk-mo");
                dich.RemoveFromClassList("vk-nhoe");
                ep = true;
                luc = 0;
            });
            khuon.RegisterCallback<PointerUpEvent>(e =>
            {
                if (!ep || e.button != 0) return;
                ep = false;
                khuon.ReleasePointer(e.pointerId);
                if (g.Dung || g.Thoai.Dang || !dich.worldBound.Contains(e.position)) return;
                InDau();
            });
            khuon.RegisterCallback<PointerCaptureOutEvent>(_ => ep = false);
            Sfx("click");
        }

        void DiDau(Vector2 diem)
        {
            var p = khuon.WorldToLocal(diem);
            bongDau.style.left = p.x;
            bongDau.style.top = p.y;
            bool trung = dich.worldBound.Contains(diem);
            dich.EnableInClassList("vk-co-muc", trung && muc > 0);
            if (!ep && muc < D["INK_CHARGES"].I && loMuc.worldBound.Contains(diem))
            {
                Sfx("ink");
                muc = D["INK_CHARGES"].I;
                VeMuc();
                cho.text = ChuSo["giuDau"].S;
            }
        }

        static (float min,float max) VungLuc(bool thuTha) => thuTha ? (.22f,.92f) : (.36f,.8f);
        float Nhe => VungLuc(td.thuTha).min;
        float Manh => VungLuc(td.thuTha).max;
        public static bool VuaLuc(float x, bool thuTha)
        {
            var (min, max) = VungLuc(thuTha);
            return x >= min && x <= max;
        }
        void TangLuc(float dt)
        {
            if (!ep) return;
            luc = Mathf.Min(1, luc + dt * .85f);
            lucIn.style.left = Length.Percent(luc * 100);
            bongDau.style.scale = new Scale(Vector3.one * (1 - luc * .25f));
            cho.text = ChuSo[luc < Nhe ? "nhe" : luc > Manh ? "manh" : "thaDau"].S;
        }

        void InDau()
        {
            if (muc <= 0) return;
            if (!VuaLuc(luc, td.thuTha))
            {
                Sfx("miss");
                Sai("stamp:pressure");
                dich.EnableInClassList("vk-nhoe", luc > Manh);
                dich.EnableInClassList("vk-mo", luc < Nhe);
                cho.text = ChuSo[luc < Nhe ? "inNhe" : "inManh"].S;
                U.Rung(dich);
                return;
            }
            CatDau();
            Dong(pheDuyet);
        }

        void CatDau()
        {
            if (khuon == null) return;
            ep = false;
            khuon.RemoveFromHierarchy();
            dich.RemoveFromHierarchy();
            khuon = null;
            dau.gameObject.SetActive(false);
            vanh.gameObject.SetActive(true);
            maySoi.enabled = false;
            maySoi.orthographicSize = 2.4f;
            maySoi.transform.SetPositionAndRotation(vanh.position + Vector3.up * 5,
                Quaternion.LookRotation(Vector3.down, Vector3.forward));
            cho.text = ChuSo["kiemXong"].S;
        }
    }
}
