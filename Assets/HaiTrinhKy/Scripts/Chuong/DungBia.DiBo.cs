using System;
using UnityEngine;

namespace HTK
{
    public partial class DungBia
    {
        PlayerController nguoi;
        bool DiDuoc => briefXong && !canBia && !dangLam && !choSua && !xong && kim == null &&
            (!daDau || choVo || camVo) && !g.Dung && !g.Thoai.Dang && !g.DangVao;
        public override string PhimNho => laiXuong ? "laiXuong" : dap != null ? null : dangLam ? (DaLam ? null : "cheTac") : kim != null ? id : DiDuoc ? "dao" : null;

        void LenDao()
        {
            var dat = sk.dungBia["Dat"].GetComponentInChildren<MeshFilter>();
            var mat = new GameObject("MatCat1956").transform;
            mat.SetParent(sk.Tam, false);
            mat.SetPositionAndRotation(dat.transform.position, dat.transform.rotation);
            mat.localScale = dat.transform.lossyScale;
            var cat = mat.gameObject.AddComponent<MeshCollider>();
            cat.sharedMesh = dat.sharedMesh;
            void Can(float x, float z, float rong, float sau, float cao)
            {
                var t = new GameObject("VatCan").transform;
                t.SetParent(sk.Tam, false);
                t.position = Web.T3(x, 1.85f + cao / 2, z);
                t.gameObject.AddComponent<BoxCollider>().size = new Vector3(rong, cao, sau);
            }
            Can(nBe.x, nBe.z, 2.8f, 2.18f, 1.25f);
            Can(6.72f, -12.4f, 3.38f, 2.3f, 1.15f);
            Can(-1.75f, -9.15f, 2.4f, 1.1f, .76f);
            Can(1.8f, -16.6f, 4.6f, 2.7f, 2.5f);
            Can(-10.8f, -12.4f, .46f, .46f, 4);
            Can(-9.5f, -14.3f, .38f, .38f, 3);
            Can(-8.9f, -2.3f, .38f, .38f, 3);
            Can(10.75f, -17.5f, .46f, .46f, 4);
            Physics.SyncTransforms();
            // La bàn và tìm đường dùng toạ độ web. Va chạm bàn chân theo đúng lưới cát.
            var cao = new Heightmap { x0 = -140, y0 = -110, step = 2, cols = 141, rows = 111 };
            cao.cm = new int[cao.cols * cao.rows];
            for (int i = 0; i < cao.cm.Length; i++)
            {
                var tu = new Vector3(-cao.x0 - i % cao.cols * cao.step, 6, -cao.y0 - i / cao.cols * cao.step);
                cao.cm[i] = cat.Raycast(new Ray(tu, Vector3.down), out var h, 12) ? Mathf.RoundToInt(h.point.y * 100) : -900;
            }

            nguoi = sk.nguoiBia = UnityEngine.Object.Instantiate(sk.dao.nguoi, sk.Tam);
            nguoi.gameObject.SetActive(true);
            // Cuối chương 2 tắt các renderer của nhân vật gốc.
            foreach (var r in nguoi.rig.model.GetComponentsInChildren<Renderer>(true)) r.enabled=true;
            nguoi.enabled = true;
            nguoi.locked = true;
            nguoi.cam = sk.may.Cam.transform;
            nguoi.ground = cao;
            nguoi.minGround = .2f;
            nguoi.speed = 5.4f;
            // Trồng ven bãi theo độ cao thật, chừa lối từ xuồng tới hòm.
            void Dat(string ten,float x,float z,float co,float goc)
            {
                var q = cao.OnGround(x,z);
                if (q.y < .17f) return;
                var t = DatMau(ten,Web.T3(q),goc);
                t.localScale *= co;
                if (ten!="SaoBien3") hangCay.Add((t,t.rotation,x*.39f+z*.18f));
                if (ten == "PhongBa3") Can(-x,z,.54f,.54f,2.5f);
            }
            foreach (var q in new Vector2[] { new(-12,-20),new(-10,-23),new(-1,-21),
                new(6,-18),new(11,-8),new(1,-2),new(-8,-6) })
                Dat("PhongBa3",q.x,q.y,1+.19f*Mathf.Sin(q.x),q.y*23);
            for(int i=0;i<36;i++)
            {
                float z=-33+i*.7f;
                float x=-6+(i%2==0 ? 1 : -1)*(3+1.8f*Mathf.Sin(i*1.7f)+(i>15 ? 6 : 0));
                Dat(i<9 || i%5==0 ? "SaoBien3" : "MuongBien3",x,z,.8f+.21f*Mathf.Cos(i),i*137);
            }
            var p = cao.OnGround(-6, -34);
            BaiBien(cat,p);
            nguoi.Teleport(p + Vector3.up * .1f);
            nguoi.Quay(Quaternion.LookRotation(Vector3.forward));
            var m = sk.may;
            m.phimXoay = false;
            m.khoa = true;
            m.Cam.fieldOfView = 52;
            m.Dat(Web.T3(p) + Vector3.up * 1.25f, 1.77f, 1.36f, 9);
            TheoNguoi();
        }

        void TheoNguoi()
        {
            var m = sk.may;
            m.gioiXa = new(2.6f, 9);
            m.gioiNghieng = new(.8f, 1.56f);
            var f = nguoi.transform.forward;
            m.Luot(Cho(nguoi.transform) + Vector3.up * 1.6f, 5.6f, briefXong ? 8 : 2.3f,
                Mathf.Atan2(f.x, -f.z), 1.14f);
        }

        void CanBe()
        {
            nguoi.Cancel();
            nguoi.locked = sk.may.khoa = true;
            var m = sk.may;
            m.gioiXa = new(3, 15);
            var ben = nguoi.transform.position - Web.T3(nBe);
            float ph = -Mathf.Atan2(ben.x, ben.z) - Mathf.PI / 2;
            var phai = new Vector3(Mathf.Cos(ph), 0, -Mathf.Sin(ph));
            m.Luot(nBe + phai * 1.45f + Vector3.up * 1.55f, 7, 4, ph, 1.2f);
        }

        void BuocChan()
        {
            if (!DiDuoc && !nguoi.locked) nguoi.Cancel();
            nguoi.locked = sk.may.khoa = !DiDuoc;
            if (!DiDuoc) return;
            var m = sk.may;
            m.dTam = Cho(nguoi.transform) + Vector3.up * 1.55f;
            if (nguoi.Walking)
            {
                var f = nguoi.transform.forward;
                m.dPhuong += Mathf.DeltaAngle(m.dPhuong * Mathf.Rad2Deg, Mathf.Atan2(f.x, -f.z) * Mathf.Rad2Deg)
                    * Mathf.Deg2Rad * (1 - Mathf.Exp(-3 * Time.deltaTime));
            }
        }

        void NhiemVu(string ma, string loi, Vector3 p, float r, float cao, Transform vat, Action lam)
        {
            Buoc = LoiVo[loi].S;
            var d = new Diem { id = ma, nhan = Buoc, cho = p, r = r, cao = cao, xa = true,
                chinh = true, vien = VienSang.Vat(vat) };
            void ThucHien()
            {
                if (!DiDuoc || !sk.TrongTam(d) || sk.CacDiem.Count != 1 || sk.CacDiem[0] != d) return;
                nguoi.Cancel();
                nguoi.Face(Web.T3(p));
                lam();
            }
            d.lam = () =>
            {
                if (!DiDuoc) return;
                if (sk.TrongTam(d)) ThucHien();
                else nguoi.GoTo(Web.T3(p), r + .78f, ThucHien);
            };
            sk.XepDiem(new[] { d });
        }

        void Xep()
        {
            if (xong || choSua || daDau && !camVo && !choVo)
            {
                Buoc = LoiVo[xong ? "daDung" : choSua ? "suaGiay" : "daIn"].S;
                sk.XepDiem(Array.Empty<Diem>());
            }
            else if (kim != null)
            {
                Buoc = LoiVo["go"].S;
                sk.XepDiem(new[] { new Diem { id = "nen", nhan = LoiVo["nen"].S, cho = nBe,
                    r = 1.04f, cao = 3.2f, anNhan = true, lam = Nen, vien = VienSang.Vat(bia) } });
            }
            else if (camVo) NhiemVu("be", "mangVo", nBe, 1.45f, 3.6f, bia, BatDauNen);
            else if (choVo) NhiemVu("vo", "nhacVo", Cho(vo), 1, .72f, vo, CamVo);
            else if (cam == "bia") NhiemVu("be", "datBia", nBe, 1.45f, 1.3f, be, DatBia);
            else if (cam == "dau") NhiemVu("be", "dongDau", nBe, 1.45f, 3.6f, be, DongDau);
            else if (!daDat) NhiemVu("bia", DaLam ? "layBia" : "taoBia", nBia - Vector3.forward * .86f, 1.4f, .74f, bia, MoCheTac);
            else NhiemVu("dau", "layDau", nDau, 1.25f, 1.65f, dau, () => Cam("dau"));
        }

        void Cam(string vat)
        {
            Sfx("click");
            cam = vat;
            if (vat=="bia") dai.gameObject.SetActive(true);
            nguoi.rig.dang.Lam(vat == "bia" ? DangLam.Kieu.Vai : DangLam.Kieu.Khieng);
            nguoi.speed = vat == "bia" ? 3.8f : 5.4f;
            Xep();
        }

        void DatXuong()
        {
            cam = null;
            nguoi.rig.dang.Lam(DangLam.Kieu.Khong);
            nguoi.speed = 5.4f;
        }
    }
}
