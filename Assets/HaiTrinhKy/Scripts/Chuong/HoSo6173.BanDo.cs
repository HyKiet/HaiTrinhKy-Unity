using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    public sealed class CanBanDo
    {
        public Vector2 lech;
        public float goc, co;
        public bool Khop => lech.magnitude <= 13 && Mathf.Abs(goc) <= 2 && Mathf.Abs(co - 1) <= .031f;
        public float sang { get; private set; }
        public bool Soi(bool den, float dt)
        {
            sang = den && Khop ? Mathf.Min(1, sang + dt / .6f) : 0;
            return sang >= 1;
        }
        public void Dich(Vector2 p, float xoay, float tiLe)
        {
            lech = new(Mathf.Clamp(p.x, -202, 202), Mathf.Clamp(p.y, -122, 122));
            goc = Mathf.Clamp(goc + xoay, -26, 26);
            co = Mathf.Clamp(co + tiLe, .76f, 1.24f);
        }
        public CanBanDo(int lop)
        {
            lech = lop == 1 ? new(-114,56) : new(128,-66);
            co = lop == 1 ? .88f : 1.12f;
            goc = lop == 1 ? -12 : 16;
        }
    }

    public partial class HoSo6173
    {
        CanBanDo can;
        VisualElement mat, lop, sang, thanh, huong;
        Label trangThai, namLop, chuThich;
        bool keoLop, giuDen;
        int lopSo;

        void ChongBanDo()
        {
            Buoc = ChuSo["canDo"].S;
            var ban = TraiBan();
            var hang = U.O(ban, "hang giua");
            mat = U.O(hang, "vk-hop-sang");
            mat.style.backgroundColor=Color.clear;
            goc=ToBanDo(false);
            kinh=ToBanDo(true);
            sang = U.O(mat, "vk-den");
            Moc(mat, false);
            huong = U.O(hang, "giay vk-chi-dan");
            namLop = U.L(huong, "lora b son", "");
            U.L(huong, "nho", ChuSo["chiCan"].S);
            trangThai = U.L(huong, "b vk-do-lech", "");
            var nutDen = U.L(huong, "vk-cong-tac giua-chu b", ChuSo["giuSoi"].S);
            nutDen.RegisterCallback<PointerDownEvent>(e => { giuDen = true; nutDen.CapturePointer(e.pointerId); });
            nutDen.RegisterCallback<PointerUpEvent>(e => { giuDen = false; nutDen.ReleasePointer(e.pointerId); });
            nutDen.RegisterCallback<PointerCaptureOutEvent>(_ => giuDen = false);
            thanh = U.O(U.O(huong, "vk-thuoc"), "vk-do-sang");
            U.Nut(huong, "nut nut-nhe giua-nut", ChuSo["datLai"].S, () => can = new CanBanDo(lopSo));
            lop = U.O(mat, "vk-giay-kinh");
            Moc(lop, true);
            chuThich = U.L(lop, "vk-chu-thich b", "");
            chuThich.pickingMode = PickingMode.Ignore;
            Vector2 diemKeo = default;
            lop.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.button != 0 || g.Dung) return;
                keoLop = true;
                diemKeo = mat.WorldToLocal(e.position) - can.lech;
                lop.CapturePointer(e.pointerId);
            });
            lop.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (keoLop && !g.Dung) can.Dich(mat.WorldToLocal(e.position) - diemKeo, 0, 0);
            });
            lop.RegisterCallback<PointerUpEvent>(e => { keoLop = false; lop.ReleasePointer(e.pointerId); });
            lop.RegisterCallback<PointerCaptureOutEvent>(_ => keoLop = false);
            LopMoi();
        }

        static void Moc(VisualElement cha, bool di)
        {
            foreach (var p in new[] {new Vector2(.51f,.29f),new Vector2(.58f,.66f),new Vector2(.35f,.42f)})
            {
                var o = U.O(cha, di ? "vk-tam-do" : "vk-vong-do");
                o.style.left = Length.Percent(p.x*100);
                o.style.top = Length.Percent(p.y*100);
                o.pickingMode = PickingMode.Ignore;
            }
        }

        void LopMoi()
        {
            can = new CanBanDo(++lopSo);
            namLop.text = Chu["records"]["maps"][0].S + "   /   " + Chu["records"]["maps"][lopSo].S;
            var luat = Luat[lopSo - 1];
            chuThich.text = $"{luat["year"].S}  ·  {luat["island"].S}\n{luat["province"].S}  ·  {luat["decree"].S}";
            chuThich.style.top = lopSo == 1 ? 64 : 416;
            chuThich.style.right = 18;
            lop.EnableInClassList("vk-ban-sau", lopSo == 2);
            giuDen = keoLop = false;
            Sfx("paper");
        }

        public override void Khung(float dt)
        {
            if (dangGhep) { LatGiay(dt); KeoDay(); return; }
            if (can == null) { base.Khung(dt); return; }
            var k = Keyboard.current;
            float Truc(Key a, Key b) => k == null ? 0 : (k[a].isPressed ? 1 : 0) - (k[b].isPressed ? 1 : 0);
            float toc = k != null && k.shiftKey.isPressed ? .3f : 1;
            var dich = new Vector2(Truc(Key.D,Key.A),Truc(Key.S,Key.W));
            float lan = Mouse.current?.scroll.ReadValue().y ?? 0;
            can.Dich(can.lech + dich * (165 * dt * toc), Truc(Key.E,Key.Q) * 34 * dt * toc,
                Mathf.Clamp(lan, -1, 1) * .02f + Truc(Key.UpArrow, Key.DownArrow) * .24f * dt * toc);
            bool den = giuDen || (k != null && k.spaceKey.isPressed);
            bool xong = can.Soi(den, dt);
            lop.style.translate = new Translate(can.lech.x,can.lech.y);
            lop.style.rotate = new Rotate(Angle.Degrees(can.goc));
            lop.style.scale = new Scale(Vector3.one * can.co);
            sang.style.opacity = den ? .48f : 0;
            mat.EnableInClassList("vk-trung", can.Khop);
            thanh.style.width = Length.Percent(100 * can.sang);
            trangThai.text = can.Khop ? ChuSo["trungMoc"].S :
                string.Format(ChuSo["doLech"].S, can.lech.x, can.lech.y, can.goc, can.co*100);
            if (!xong) return;
            Sfx("ok");
            var vet = U.O(mat, "vk-moc-khop");
            vet.pickingMode = PickingMode.Ignore;
            vet.style.top = lopSo == 1 ? 117 : 314;
            vet.style.left = lopSo == 1 ? 377 : 435;
            if (lopSo == 1) { LopMoi(); return; }
            can = null;
            Buoc = ChuSo["luu"].S;
            lop.RemoveFromHierarchy();
            huong.Clear();
            U.L(huong, "lora b", Chu["records"]["done"].S);
            chong = true;
            U.Nut(huong, "nut giua-nut", ChuSo["luu"].S, Luu);
        }
        public override void Ve(float dt)
        {
            base.Ve(dt);
            VeBan();
            if (g.Dung || g.Thoai.Dang)
            {
                keoLop = giuDen = false;
                if (dangKeoDay) { dangKeoDay=false; day.MarkDirtyRepaint(); }
            }
        }
        void CanTuDong()
        {
            can.Dich(Vector2.zero, -can.goc, 1-can.co);
            giuDen = true;
        }
    }
}
