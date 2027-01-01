using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    public partial class BangChuyen
    {
        enum Kho { Di, Keo, Mang, Chuyen, Ghep, Ban }
        Kho kho;
        readonly Transform[] ngan = new Transform[3];
        readonly Label[] the = new Label[3];
        readonly string[] namKe = { "1939", "1838", "1956" };
        static Vector3 Ke(int i) => new((i - 1) * 2.5f, 0, 3.8f);
        static Vector3 ChoBan => new(3.85f, 0, -.15f);
        PlayerController nv;
        Transform tap, canhQuat;
        float hatBui;
        BuiVang bui;
        Label quai;
        int chon = -1;
        float mo, batDau;
        bool giu;
        public override string PhimNho => kho == Kho.Ghep ? null : kho == Kho.Ban ? base.PhimNho : kho == Kho.Keo ? "keoTu" : "diKho";
        public override J GoiY => kho == Kho.Ghep ? ChuSo["goiYGhep"] : kho == Kho.Ban ? base.GoiY : ChuSo["goiYKho"];

        public override void Vao()
        {
            sk.Mo(San.Ban, "ch3");
            Transform Mau(string ten, Vector3 p)
            {
                var t = Object.Instantiate(Resources.Load<GameObject>("VanKho/" + ten), sk.Tam).transform;
                t.position = p;
                foreach (var r in t.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = sk.vatLieu;
                return t;
            }
            void Can(Vector3 p, Vector3 co)
            {
                var t = new GameObject("CanKho").transform;
                t.SetParent(sk.Tam, false);
                t.position = p;
                t.gameObject.AddComponent<BoxCollider>().size = co;
            }
            Mau("PhongVanKho", Vector3.zero);
            ChieuQuaCua();
            Can(new(0,-.1f,0), new(13,.2f,19));
            Can(new(0,1,4), new(13,2,1.5f));
            Can(new(0,1,-5), new(13,2,.4f));
            foreach (int ben in new[] {-1,1}) Can(new(ben*5.82f,1,0), new(.45f,2,11));
            Can(ChoBan + Vector3.up * .5f, new(2.65f,1,1.35f));
            Mau("BanTraCuu", ChoBan);
            var banGo = new Vector3(-3.85f,0,.28f);
            Mau("BanTraCuu",banGo);
            Can(banGo+Vector3.up*.5f,new(2.65f,1,1.35f));
            Mau("MayChu3",banGo+new Vector3(.05f,1.04f,-.14f));
            var quat = banGo+new Vector3(-.83f,1.48f,.19f);
            Mau("Quat3",quat);
            canhQuat=Mau("CanhQuat3",quat+new Vector3(0,.59f,-.07f));
            Mau("DongHo3",new Vector3(0,4.37f,4.15f));
            sk.DatDen(Web.T3(banGo+new Vector3(.88f,1.47f,.37f)),Web.Mau("#ffc069"),2.6f);
            sk.DatDen(Web.T3(ChoBan + new Vector3(.88f,1.47f,.37f)), Web.Mau("#ffd684"), 3);
            for (int i = 0; i < 3; i++)
            {
                int a = i;
                Mau("TuVanKho", Ke(i));
                ngan[i] = Mau("NganKeo", Ke(i) + Vector3.up * .87f);
                Mau("TepGiay3",ngan[i].position).SetParent(ngan[i],true);
                the[i] = U.L(Lop, "vk-ke b giua-chu", namKe[i]);
                the[i].RegisterCallback<ClickEvent>(_ => { if (kho == Kho.Di) Di(a); else if (kho == Kho.Mang) Di(-1); });
            }
            tap = Mau("TapHoSo", ngan[2].position + Vector3.up * .1f);
            quai = U.L(Lop, "vk-ke vk-keo b giua-chu hide", ChuSo["quai"].S);
            quai.RegisterCallback<PointerDownEvent>(e =>
            {
                if (kho != Kho.Keo || e.button != 0 || g.Dung || g.Thoai.Dang) return;
                batDau = e.position.y - mo * 148;
                giu = true;
                quai.CapturePointer(e.pointerId);
            });
            quai.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (giu && !g.Dung && kho == Kho.Keo) mo = Mathf.Clamp01((e.position.y - batDau) / 148);
            });
            quai.RegisterCallback<PointerUpEvent>(e => { giu = false; quai.ReleasePointer(e.pointerId); });
            quai.RegisterCallback<PointerCaptureOutEvent>(_ => giu = false);
            nv = Object.Instantiate(sk.dao.nguoi, sk.Tam);
            nv.gameObject.SetActive(true);
            foreach (var r in nv.rig.model.GetComponentsInChildren<Renderer>(true)) r.enabled=true;
            nv.enabled = true;
            nv.locked = true;
            nv.cam = sk.may.Cam.transform;
            nv.speed = 3.7f;
            // Không dùng mực nước của đảo 48860 trên mặt sàn phẳng y = 0.
            nv.minGround = 0;
            sk.DatAmb(new Color(.69f,.64f,.55f), new Color(.35f,.24f,.19f));
            bui = BuiVang.Tao(sk, sk.Tam, new Color(1.1f,.75f,.38f), .9f);
            nv.Teleport(new(0,.05f,-3.15f));
            nv.Quay(Quaternion.identity);
            var m = sk.may;
            m.khoa = true;
            m.Cam.cullingMask = ~0;
            m.Cam.fieldOfView = 53;
            m.tuDat = MayKho;
            Buoc = ChuSo["timHoSo"].S;
            Physics.SyncTransforms();
        }

        void MayKho(Camera cam)
        {
            var p = nv.transform.position;
            var tam = new Vector3(p.x * .6f, 1.26f, p.z + 1.32f);
            var tu = tam + new Vector3(0, 2.13f, -5.25f);
            if (kho == Kho.Keo)
            {
                tam = Ke(chon) + new Vector3(0,1.18f,-.4f);
                tu = tam + new Vector3(-1.72f,1.57f,-1.44f);
            }
            float k = 1 - Mathf.Exp(-9 * Time.deltaTime);
            cam.transform.position = Vector3.Lerp(cam.transform.position, tu, k);
            cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, Quaternion.LookRotation(tam - tu), k);
        }
        int Gan()
        {
            int i = Mathf.Clamp(Mathf.RoundToInt(nv.transform.position.x / 2.5f) + 1, 0, 2);
            return Vector3.Distance(nv.transform.position, Ke(i)) < 2.22f ? i : -1;
        }
        void Di(int i)
        {
            if (nv.locked || g.Dung || g.Thoai.Dang) return;
            if (i < 0 && kho == Kho.Mang)
                nv.GoTo(ChoBan, 1.92f, Tra);
            else if (i >= 0 && kho == Kho.Di)
                nv.GoTo(Ke(i) - Vector3.forward * 1.5f, .4f, () => Mo(i));
        }
        void Mo(int i)
        {
            if (kho != Kho.Di || i < 0 || Gan() != i || g.Dung || g.Thoai.Dang) return;
            nv.Cancel();
            nv.Face(Ke(i));
            nv.rig.dang.Lam(DangLam.Kieu.Giu);
            mo = 0;
            chon = i;
            kho = Kho.Keo;
            Buoc = ChuSo["moTu"].S;
            Sfx("click");
        }
        void Rut()
        {
            giu = false;
            bui.Phun(ngan[chon].position + new Vector3(0,.25f,-.16f), 42, .24f, Vector3.up*.41f, .75f, .027f, .94f);
            if (chon != 2)
            {
                nv.rig.dang.Lam(DangLam.Kieu.Khong);
                Sai("archive:drawer");
                g.Bao(ChuSo["saiTu"].S);
                Sfx("miss");
                Buoc = ChuSo["timHoSo"].S;
                kho = Kho.Di;
                return;
            }
            kho = Kho.Mang;
            Sfx("paper");
            nv.rig.dang.Lam(DangLam.Kieu.Khieng);
            Buoc = ChuSo["veBan"].S;
            g.Bao(Buoc);
            the[0].text = ChuSo["banTra"].S;
        }
        void Tra()
        {
            if (kho != Kho.Mang || Vector3.Distance(nv.transform.position, ChoBan) > 2.12f) return;
            kho = Kho.Chuyen;
            nv.Cancel();
            nv.locked = true;
            nv.Face(ChoBan);
            Sfx("paper");
            Hen(.36f, () => g.Chuyen3("phucChe", () => { sk.Mo(San.Ban, "ch3", "phong"); TraiManh(); }));
        }
        public override void Khung(float dt)
        {
            if (kho == Kho.Ghep) { GhepGiay(); return; }
            if (kho == Kho.Ban) { base.Khung(dt); return; }
            var e = Keyboard.current?.spaceKey;
            if (kho == Kho.Keo)
            {
                if (e != null && e.isPressed) mo += dt * 1.24f;
                if (mo >= .99f) Rut();
            }
            else if (e != null && e.wasPressedThisFrame)
            {
                if (kho == Kho.Di) Mo(Gan()); else Tra();
            }
        }
        public override void Ve(float dt)
        {
            if (kho == Kho.Ban) { base.Ve(dt); return; }
            if (kho == Kho.Ghep)
            {
                if (g.Dung || g.Thoai.Dang) { camGiay = -1; chaKeo = false; }
                return;
            }
            if (!nv) return;
            if (canhQuat && !g.Dung)
            {
                canhQuat.Rotate(Vector3.forward,dt*320,Space.World);
                if(Time.time>hatBui)
                {
                    hatBui=Time.time+.14f;
                    foreach(int ben in new[]{-1,1})
                        bui.Phun(new Vector3(ben*3.75f,2.65f,2.85f),3,.79f,new Vector3(-ben*.11f,-.1f,-.16f),.15f,.012f,2);
                    bui.Phun(ChoBan+new Vector3(.35f,1.75f,0),2,.68f,Vector3.up*.08f,.08f,.009f,1.86f);
                }
            }
            bool nghi = g.Dung || g.Thoai.Dang || g.DangVao;
            nv.locked = nghi || kho == Kho.Keo || kho == Kho.Chuyen;
            if (nghi) { nv.Cancel(); giu = false; }
            if (kho != Kho.Keo) mo = Mathf.MoveTowards(mo, 0, dt * 2.6f);
            void Nhan(Label l, Vector3 p, bool hien)
            {
                U.Hien(l, hien && !nghi);
                if (!hien || nghi) return;
                var q = sk.LenPanel(p);
                l.style.left = Mathf.Clamp(q.x, 158, Lop.layout.width - 158);
                l.style.top = Mathf.Clamp(q.y, 202, Lop.layout.height - 95);
            }
            for (int i=0; i<3; i++)
            {
                ngan[i].position = Ke(i) + Vector3.up * .87f - Vector3.forward * (chon == i ? mo*.82f : 0);
                if (kho == Kho.Di) the[i].text = (Gan()==i ? "Space   " : "") + namKe[i];
                Nhan(the[i], Ke(i) + new Vector3(0, 1.81f, -.54f), kho == Kho.Di);
            }
            if (kho == Kho.Mang)
            {
                Nhan(the[0], ChoBan + Vector3.up * 1.65f, true);
                tap.position = nv.rig.GiuaTay;
                tap.rotation = nv.transform.rotation * Quaternion.Euler(-90, 0, 0);
            }
            else if (kho == Kho.Chuyen)
                tap.position = Vector3.Lerp(tap.position, ChoBan + Vector3.up * 1.04f, dt*9);
            else tap.position = ngan[2].position + Vector3.up*.1f;
            if (chon >= 0) Nhan(quai, ngan[chon].position + new Vector3(0,.23f,-.58f), kho==Kho.Keo);
        }
        public override void Giup() { if (kho == Kho.Ban) base.Giup(); else { nhoGiup = true; Bot(); } }
        public override void Bot()
        {
            if (kho == Kho.Ghep) { GiupGhep(); return; }
            if (kho == Kho.Ban) { base.Bot(); return; }
            if (kho == Kho.Keo) { mo=1; return; }
            if (nv && !nv.Walking) Di(kho == Kho.Mang ? -1 : 2);
        }
        public override void Roi()
        {
            if(vetNang) Object.Destroy(vetNang);
            if(tia) Object.Destroy(tia);
            if (nv) { nv.Release(); sk.may.tuDat = null; }
            base.Roi();
        }
    }
}
