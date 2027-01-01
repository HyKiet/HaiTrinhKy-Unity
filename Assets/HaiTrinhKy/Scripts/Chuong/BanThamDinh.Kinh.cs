using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    public abstract partial class BanThamDinh
    {
        // Một máy riêng cho cả lượt. Lòng vành rỗng để chữ vẫn được vẽ sắc nét bằng UI Toolkit.
        const float BanKinh = 86;
        float phong;
        VisualElement toHien, banPhong;
        Label tinh, soHieu;
        Vector2 diemSoi;
        int daSoi;
        string danhDau;
        bool DaDoc => daSoi == 3;
        bool RoNet => Mathf.Abs(phong - 1.5f) <= .105f;
        bool Nghieng => Mouse.current?.rightButton.isPressed == true || Keyboard.current?.leftAltKey.isPressed == true;
        Camera maySoi;
        RenderTexture anhSoi;
        VisualElement kinh;
        Transform vanh;

        void TaoKinh()
        {
            var goc = new GameObject("KinhLup");
            goc.transform.SetParent(sk.Tam, false);
            goc.transform.position = Vector3.down * 5000;
            vanh = goc.transform;
            var mau = Object.Instantiate(Resources.Load<GameObject>("VanKho/KinhLup"), vanh);
            foreach (var r in mau.GetComponentsInChildren<MeshRenderer>())
            {
                r.gameObject.layer = 31;
                r.sharedMaterial = sk.vatLieu;
                var mauDong = new MaterialPropertyBlock();
                mauDong.SetColor("_BaseColor", new Color(1.48f, 1.42f, 1.27f));
                r.SetPropertyBlock(mauDong);
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            anhSoi = new RenderTexture(512, 512, 24, RenderTextureFormat.ARGB32);
            maySoi = new GameObject("MaySoi").AddComponent<Camera>();
            maySoi.transform.SetParent(sk.Tam, false);
            maySoi.transform.SetPositionAndRotation(vanh.position + Vector3.up * 5,
                Quaternion.LookRotation(Vector3.down, Vector3.forward));
            maySoi.orthographic = true;
            maySoi.orthographicSize = 2.4f;
            maySoi.farClipPlane = 10;
            maySoi.cullingMask = 1 << 31;
            maySoi.clearFlags = CameraClearFlags.SolidColor;
            maySoi.backgroundColor = Color.clear;
            maySoi.allowHDR = false;
            maySoi.targetTexture = anhSoi;
            maySoi.enabled = false;
        }

        void CatKinh()
        {
            if (kinh != null) U.Hien(kinh, false);
            if (maySoi && khuon == null) maySoi.enabled = false;
        }

        public override void Roi()
        {
            BoKeo();
            CatDau();
            CatKinh();
            if (maySoi) maySoi.targetTexture = null;
            if (anhSoi) Object.Destroy(anhSoi);
        }

        void GanKinh(VisualElement to, J t)
        {
            if (!maySoi) TaoKinh();
            toHien = to;
            (tinh, soHieu) = MatGiay(to, t);
            daSoi = nhoGiup ? 3 : 0;
            danhDau = null;
            phong = 1.2f;
            DocLai();
            kinh = U.O(to, "kinh-lup hide");
            var longKinh = U.O(kinh, "vk-long-kinh");
            banPhong = U.O(longKinh, "giay cong-van");
            MatGiay(banPhong, t);
            banPhong.style.position = Position.Absolute;
            banPhong.style.transformOrigin = new TransformOrigin(0, 0);

            U.O(longKinh, "vk-anh-kinh");
            var vien = U.O(kinh, "vk-vanh");
            vien.style.backgroundImage = new StyleBackground(Background.FromRenderTexture(anhSoi));
            kinh.pickingMode = PickingMode.Ignore;
            kinh.Query<VisualElement>().ForEach(v => v.pickingMode = PickingMode.Ignore);
            KeoCongVan(to, t);
            to.RegisterCallback<WheelEvent>(v =>
            {
                if (khuon != null || g.Dung || g.Thoai.Dang) return;
                LayNet(-Mathf.Sign(v.delta.y));
                v.StopPropagation();
            });
            to.RegisterCallback<PointerMoveEvent>(v =>
            {
                if (banSao != null || khuon != null || dangDong || g.Dung || g.Thoai.Dang || toDangGiu != null) return;
                diemSoi = v.position;
                U.Hien(kinh, true);
                maySoi.enabled = true;
            });
            to.RegisterCallback<PointerLeaveEvent>(_ => CatKinh());
        }

        void LayNet(float bac) => phong = Mathf.Clamp(phong + bac * .1f, 1, 2);

        void Soi()
        {
            var k = Keyboard.current;
            if (k?.upArrowKey.wasPressedThisFrame == true) LayNet(1);
            if (k?.downArrowKey.wasPressedThisFrame == true) LayNet(-1);
            if (k?.spaceKey.isPressed == true) phong = Mathf.MoveTowards(phong, 1.5f, Time.deltaTime);
            if (!maySoi.enabled) return;
            var p = toHien.WorldToLocal(diemSoi);
            kinh.style.left = p.x;
            kinh.style.top = p.y;
            banPhong.style.scale = new Scale(new Vector3(phong, phong, 1));
            banPhong.style.left = BanKinh - p.x * phong;
            banPhong.style.top = BanKinh - p.y * phong;
            bool nghieng = Nghieng;
            vanh.rotation = Quaternion.Euler((p.y - 180) * .025f, 0, nghieng ? 16 : (p.x - 330) * .016f);
            banPhong.style.opacity = RoNet ? 1 : .18f;
            if (DaDoc) return;
            if (!RoNet) { cho.text = string.Format(ChuSo["net"].S, phong); return; }
            int cu = daSoi;
            if (tinh.worldBound.Contains(diemSoi)) daSoi |= 1;
            if (soHieu.worldBound.Contains(diemSoi) && nghieng) daSoi |= 2;
            if (daSoi != cu) { DocLai(); Sfx("click", .65f); }
            cho.text = ChuSo[DaDoc ? "kiemXong" : (daSoi & 1) == 0 ? "soiTinh" : "soiSo"].S;
        }

        void DocLai()
        {
            tinh.text = "Thuộc tỉnh   " + ((daSoi & 1) != 0 ? $"<b>{To["province"].S}</b>" : "▒▒▒▒▒▒▒");
            soHieu.text = "Căn cứ văn bản số   " + ((daSoi & 2) != 0 ? $"<b>{To["decree"].S}</b>" : "▒▒▒▒▒▒▒");
            cho.text = ChuSo[DaDoc ? "kiemXong" : "soiDau"].S;
        }

        static (Label, Label) MatGiay(VisualElement e, J t)
        {
            var giay=U.O(e,"lop");
            giay.pickingMode=PickingMode.Ignore;
            giay.generateVisualContent+=ctx=>{
                var p=ctx.painter2D;
                var r=giay.contentRect;
                var rng=new System.Random(1956);
                var muc=Web.Mau("#9a5b2a",.105f);
                for(int i=0;i<170;i++)
                {
                    var q=new Vector2((float)rng.NextDouble()*r.width,(float)rng.NextDouble()*r.height);
                    Ban3.Chi(p,q,q+new Vector2(rng.Next(2,12),rng.Next(-2,3)),muc,1);
                }
                for(int i=0;i<8;i++)
                    Ban3.Tron(p,new Vector2(48+i*1.4f,r.height-49),29-i*1.9f,Web.Mau("#864819",.017f));
                var a=new Vector2(r.width*.62f,7);
                var b=new Vector2(a.x-6,r.height-7);
                Ban3.Chi(p,a,b,muc,2);
                Ban3.Chi(p,a+Vector2.right*3,b+Vector2.right*3,Web.Mau("#fffae1",.44f),3);
            };
            U.O(e,"vk-nep");
            U.O(e,"vk-goc");
            U.O(e,"vk-dau-trang");
            U.L(e, "nho mo giua-chu", "CÔNG VĂN · " + t["year"].S);
            U.L(e, "cv-ten lora giua-chu", t["title"].S);
            U.L(e, "serif", "Về việc: quần đảo " + t["island"].S);
            var a = U.L(e, "serif", "");
            var b = U.L(e, "serif", "");
            U.L(e, "nho mo phai-chu", "Văn khố · bản lưu");
            a.text = $"Thuộc tỉnh   <b>{t["province"].S}</b>";
            b.text = $"Căn cứ văn bản số   <b>{t["decree"].S}</b>";
            return (a,b);
        }
    }
}
