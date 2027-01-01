using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    // Các bảng dùng chung hệ toạ độ của UI Toolkit, kể cả khi đổi độ phân giải lúc kéo.
    static class Ban3
    {
        public static void Dat(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute;
            e.style.left = x; e.style.top = y; e.style.width = w; e.style.height = h;
        }
        public static Vector2 Mui(VisualElement e)
        {
            var q = UnityEngine.InputSystem.Pointer.current?.position.ReadValue() ?? Vector2.zero;
            return e.WorldToLocal(RuntimePanelUtils.ScreenToPanel(e.panel,new Vector2(q.x,Screen.height-q.y)));
        }
        public static bool An => UnityEngine.InputSystem.Pointer.current?.press.wasPressedThisFrame == true;
        public static bool Giu => UnityEngine.InputSystem.Pointer.current?.press.isPressed == true;
        public static void Tron(Painter2D p, Vector2 q, float r, Color mau)
        {
            p.BeginPath(); p.Arc(q,r,0,360); p.fillColor=mau; p.Fill();
        }
        public static void Chi(Painter2D p, Vector2 a, Vector2 b, Color mau, float w)
        {
            p.BeginPath(); p.MoveTo(a); p.LineTo(b); p.strokeColor=mau; p.lineWidth=w; p.Stroke();
        }
        public static float Cach(Vector2 p, Vector2 a, Vector2 b)
        {
            var v = b-a;
            return Vector2.Distance(p,a+v*Mathf.Clamp01(Vector2.Dot(p-a,v)/Mathf.Max(.001f,v.sqrMagnitude)));
        }
    }

    public partial class BangChuyen
    {
        readonly VisualElement[] manh = new VisualElement[6];
        readonly Vector2[] viTri = new Vector2[6];
        readonly int[] goc = { 2,0,3,1,0,2 };
        readonly bool[] khop = new bool[6];
        readonly bool[] keoDan = new bool[60];
        VisualElement matGhep, miengDan;
        Label nhacGhep;
        int camGiay = -1, du, dan;
        Vector2 lechTay, tuKeo;
        bool chaKeo;
        static Vector2 OGiay(int i) => new(590+i%2*260,218+i/2*158);

        void TraiManh()
        {
            kho = Kho.Ghep;
            g.Bao("");
            Buoc = ChuSo["phucChe"].S;
            var to = SoVanKho.CongVan("DOCS_1956_A")[0];
            var so = new[] { ChuSo["congVan"].S, to["year"].S, to["island"].S,
                to["province"].S, ChuSo["soHieu"].S, to["decree"].S };
            var nen = Ban("ban-chong");
            matGhep = U.O(nen,"c3-mat");
            nhacGhep = U.L(matGhep,"c3-nhac b giua-chu","");
            Ban3.Dat(nhacGhep,100,2,1240,67);
            int[] cho = { 5,0,2,3,1,4 };
            for (int i = 0; i < 6; i++)
            {
                int j = i;
                var q = OGiay(j);
                var o = U.L(matGhep,"c3-o giua-chu b",ChuSo["oGiay"][i].S);
                Ban3.Dat(o,q.x-129,q.y-78,258,156);
                var v = viTri[i] = new Vector2(245+950*(cho[i]%2),163+232*(cho[i]/2));
                var e = manh[i] = U.O(matGhep,"c3-manh");
                e.generateVisualContent += ctx => MeGiay(ctx.painter2D,j);
                U.L(e,"lora giua-chu c3-chu",so[i]);
                DatManh(j,v);
            }
            miengDan = U.O(matGhep,"");
            Ban3.Dat(miengDan,0,0,1440,750);
            miengDan.pickingMode = PickingMode.Ignore;
            miengDan.generateVisualContent += ctx =>
            {
                if (du < 6) return;
                for (int i=0; i<keoDan.Length; i++)
                {
                    var q = VetDan(i);
                    Ban3.Chi(ctx.painter2D,q-Vector2.one*2,q+Vector2.one*2,
                        Web.Mau(keoDan[i] ? "#338171" : "#b13d23"),7);
                }
            };
            GoiGhep();
            Sfx("paper");
        }

        void MeGiay(Painter2D p, int i)
        {
            // Hai mép ghép dùng cùng một đường gấp khúc, đi theo hai chiều ngược nhau.
            Vector2[] v = { new(14,14),new(274,14),new(274,172),new(14,172) };
            p.BeginPath(); p.MoveTo(v[0]);
            for (int j=0;j<4;j++)
            {
                bool x = j%2==0;
                bool xe = j switch { 0 => i>=2, 1 => i%2==0, 2 => i<4, _ => i%2==1 };
                int ma = x ? i+(j==2 ? 2 : 0) : i/2+20;
                for (int k=1;k<=18;k++)
                {
                    float a = j>=2 ? 18-k : k;
                    float d = xe && k<18 ? 10*Mathf.Sin(ma*9+a*7.8f) : 0;
                    var q = Vector2.Lerp(v[j],v[(j+1)%4],k/18f);
                    p.LineTo(q+(x ? Vector2.up : Vector2.right)*d);
                }
            }
            p.ClosePath(); p.fillColor = Web.Mau(khop[i] ? "#fae8bb" : "#f3dcaa"); p.Fill();
            p.strokeColor=Web.Mau("#975f39"); p.lineWidth=2; p.Stroke();
            for (int k=0;k<3;k++)
                Ban3.Chi(p,new(49,125+k*8),new(239-24*k,125+k*8),Web.Mau("#be945f"),1.6f);
            Ban3.Chi(p,new(49,49),new(239,49),Web.Mau("#a57843"),2);
            Ban3.Tron(p,new(144,49),5,Web.Mau("#9b3924"));
        }

        void DatManh(int i, Vector2 q)
        {
            viTri[i]=q;
            Ban3.Dat(manh[i],q.x-144,q.y-93,288,186);
            manh[i].style.rotate = new Rotate(Angle.Degrees(90*goc[i]));
        }

        void GoiGhep()
        {
            nhacGhep.text = du<6 ? string.Format(ChuSo["ghepGiay"].S,du) :
                string.Format(ChuSo["danGiay"].S,Mathf.RoundToInt(dan*100f/keoDan.Length));
        }

        void ThaManh(int i)
        {
            camGiay = -1;
            if (Vector2.Distance(viTri[i],OGiay(i)) < 85 && goc[i]==0)
            {
                khop[i]=true; du++;
                DatManh(i,OGiay(i));
                manh[i].MarkDirtyRepaint();
                Sfx("pop"); GoiGhep();
                if (du==6) { miengDan.BringToFront(); miengDan.MarkDirtyRepaint(); }
            }
            else
            {
                U.Rung(manh[i]);
                if (Vector2.Distance(viTri[i],OGiay(i)) < 85) nhacGhep.text = ChuSo["xoayGiay"].S;
            }
        }

        static Vector2 VetDan(int i) => i<20 ? new(720,151+i*23.6f) :
            new(473+(i%20)*26,i<40 ? 297 : 455);

        void MietKeo(Vector2 a, Vector2 b)
        {
            if ((a-b).sqrMagnitude < 1) return;
            for (int i=0;i<keoDan.Length;i++)
                if (!keoDan[i] && Ban3.Cach(VetDan(i),a,b)<41) { keoDan[i]=true; dan++; }
            GoiGhep();
            miengDan.MarkDirtyRepaint();
            if (dan<keoDan.Length) return;
            kho=Kho.Chuyen;
            Sfx("ok"); nhacGhep.text=ChuSo["daGhep"].S;
            Hen(.4f,()=>g.Chuyen3("soi",()=>{ kho=Kho.Ban; Buoc=null; base.Vao(); }));
        }

        void GhepGiay()
        {
            var q=Ban3.Mui(matGhep);
            if (du==6)
            {
                if (Ban3.Giu && chaKeo) MietKeo(tuKeo,q);
                chaKeo=Ban3.Giu; tuKeo=q; return;
            }
            int i=camGiay;
            if (i<0)
            {
                for (int j=matGhep.childCount-1;j>=0;j--)
                {
                    int a=Array.IndexOf(manh,matGhep[j]);
                    if (a<0 || khop[a]) continue;
                    var d=q-viTri[a];
                    if (goc[a]%2==1) d=new(d.y,d.x);
                    if (Mathf.Abs(d.x)<135 && Mathf.Abs(d.y)<84) { i=a; break; }
                }
                if (i<0) return;
                if (Ban3.An)
                {
                    camGiay=i; lechTay=q-viTri[i]; manh[i].BringToFront(); Sfx("paper");
                }
            }
            var k=Keyboard.current;
            int buoc = k?.qKey.wasPressedThisFrame==true ? -1 :
                k?.eKey.wasPressedThisFrame==true || Mouse.current?.rightButton.wasPressedThisFrame==true ? 1 : 0;
            if (buoc!=0)
            {
                goc[i]=(goc[i]+buoc+4)%4;
                DatManh(i,viTri[i]); Sfx("click");
                if (camGiay<0 && goc[i]==0) ThaManh(i);
            }
            if (camGiay<0) return;
            var den=q-lechTay;
            DatManh(i,new(Mathf.Clamp(den.x,144,1296),Mathf.Clamp(den.y,139,627)));
            if (!Ban3.Giu) ThaManh(i);
        }

        void GiupGhep()
        {
            for (int i=0;i<6;i++)
                if (!khop[i]) { goc[i]=0; DatManh(i,OGiay(i)); ThaManh(i); return; }
            int k=Array.IndexOf(keoDan,false)/20*20;
            MietKeo(VetDan(k),VetDan(k+19));
        }
    }
}
