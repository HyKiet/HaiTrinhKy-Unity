using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    public partial class DungBia
    {
        BanDap dap;
        void InBanDap()
        {
            Buoc = LoiVo["inBia"].S;
            nguoi.rig.dang.Lam(DangLam.Kieu.Khong);
            sk.may.tuDat = c =>
            {
                var tam = bia.TransformPoint(new Vector3(0,1.01f,.18f));
                c.transform.SetPositionAndRotation(tam+bia.forward*3.48f,Quaternion.LookRotation(-bia.forward));
                c.fieldOfView = 42;
            };
            dap = new BanDap(Lop,g.am,() => g.Chuyen3("daDung",() =>
            {
                dap.Don();
                dap = null;
                sk.may.tuDat = null;
                Lop.Clear();
                Buoc = LoiVo["luuDap"].S;
                PhimDungXong();
            }));
        }
    }

    // Cùng một mẫu dùng cho giấy đang in, hiện vật trong sổ và thẻ chứng cứ.
    public sealed class BanDap
    {
        static J Chu => ND.Chu["vanKho"];
        public static Label Mau(VisualElement cha, bool gon)
        {
            var to=ND.G["ch3"]["RULES_1956"][0];
            var ten=to["island"].S.ToUpperInvariant();
            string nam=to["year"].S, so=to["decree"].S;
            var e=U.L(cha,"lora giua-chu c3-in"+(gon ? " c3-gon" : ""),gon ?
                $"{ten}   ·   {nam}\n{so}" :
                $"✦\n\n{ten}\n——  ◆  ——\n\n<size=108>{nam}</size>\n\n——  ◆  ——\n{so}");
            return e;
        }

        const int W=100,H=158;
        readonly Texture2D giay = new(W,H,TextureFormat.RGBA32,false);
        readonly Color32[] mau = new Color32[W*H];
        readonly VisualElement mat, lop, tam, tui, keo;
        readonly Label nhac, so;
        readonly GameAudio am;
        readonly Action xong;
        float luc;
        int buoc, den;
        Vector2 truoc;
        bool giu;
        public BanDap(VisualElement cha,GameAudio tieng,Action sau)
        {
            xong=sau; am=tieng;
            var trai=U.O(cha,"giay bia-giay");
            so=U.L(trai,"b son","");
            U.L(trai,"lora bia-ten",Chu["inBia"].S);
            nhac=U.L(trai,"bia-chi","");
            mat=U.O(cha,"c3-dap");
            lop=U.O(mat,"c3-cat");
            var e=Mau(lop,false);
            Ban3.Dat(e,0,0,400,632);
            for (int i=0;i<mau.Length;i++)
            {
                byte n=(byte)(Mathf.PerlinNoise(i%W*.16f,i/W*.16f)*20);
                mau[i]=new Color32((byte)(227+n),(byte)(207+n),(byte)(162+n),255);
            }
            giay.SetPixels32(mau);giay.Apply(false);
            tam=U.Anh(lop,"",giay);
            Ban3.Dat(tam,0,0,400,632);
            keo=U.O(mat,"c3-cuon");
            tui=U.O(mat,"c3-tui");
            U.O(tui,"c3-can");
            Keo(0);
            Doi(0);
        }

        void Keo(float y)
        {
            float h=Mathf.Clamp(y,0,632);
            lop.style.height=h;
            keo.style.top=h-17;
        }
        void Doi(int i)
        {
            buoc=i; giu=false;
            so.text=Chu["buocDap"][i].S;
            nhac.text=Chu["chiDap"][i].S;
            U.Hien(tui,i==1);
            U.Hien(keo,i!=1);
            am.Sfx(i==2 ? "ok":"paper",.6f);
        }

        void In(Vector2 a,Vector2 b)
        {
            if ((a-b).sqrMagnitude<1) return;
            bool khac=false;
            for (int y=Mathf.Max(0,(int)(Mathf.Min(a.y,b.y)/4)-20); y<=Mathf.Min(H-1,(int)(Mathf.Max(a.y,b.y)/4)+20); y++)
            for (int x=Mathf.Max(0,(int)(Mathf.Min(a.x,b.x)/4)-20); x<=Mathf.Min(W-1,(int)(Mathf.Max(a.x,b.x)/4)+20); x++)
            {
                int i=x+(H-1-y)*W;
                if (mau[i].a==0) continue;
                float d=Ban3.Cach(new Vector2(x*4,y*4),a,b);
                byte alpha=(byte)(Mathf.Clamp01((d-60)/18)*255);
                if (alpha>=mau[i].a) continue;
                if (alpha==0) den++;
                mau[i].a=alpha; khac=true;
            }
            if (!khac) return;
            giay.SetPixels32(mau);giay.Apply(false);
            so.text=Chu["buocDap"][1].S+"   "+Mathf.FloorToInt(den*100f/mau.Length)+"%";
            if (Time.time>luc) { luc=Time.time+.25f; am.Sfx("paper",.21f,.74f); }
            if (den<mau.Length*.91f) return;
            U.Hien(tam,false); Doi(2);
        }

        public void Ngat() => giu=false;
        public void Khung()
        {
            var q=Ban3.Mui(mat);
            if (buoc==1)
            {
                tui.style.left=Mathf.Clamp(q.x,0,400)-55;
                tui.style.top=Mathf.Clamp(q.y,0,632)-55;
            }
            if (Ban3.An && q.x>=-30 && q.x<=430 && q.y>=-46 && q.y<=678 &&
                (buoc==1 || Mathf.Abs(q.y-keo.style.top.value.value-17)<76))
            { giu=true; truoc=q; }
            if (!Ban3.Giu) { giu=false; return; }
            if (!giu) return;
            if (buoc==1) In(truoc,q);
            else
            {
                Keo(q.y);
                if (buoc==0 && q.y>=590) { Keo(632); Doi(1); }
                else if (buoc==2 && q.y<38) { xong(); return; }
            }
            truoc=q;
        }

        public void Giup()
        {
            if (buoc==0) { Keo(632); Doi(1); return; }
            if (buoc==2) { xong(); return; }
            for (int i=0; i<6 && buoc==1; i++) In(new(0,48+106*i),new(400,48+106*i));
        }
        public void Don() => UnityEngine.Object.Destroy(giay);
    }
}
