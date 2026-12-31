using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    public partial class HoSo6173
    {
        readonly List<(J moc,Rect o)> namGhim = new(), noiGhim = new();
        VisualElement bangDay, day;
        Button traCuu;
        Rect vanBan;
        Rect namChon, noiChon;
        bool dangKeoDay;
        Vector2 dauDay;
        static Vector2 Ra(Rect o) => new(o.xMax+19,o.center.y);
        static Vector2 VaoGhim(Rect o) => new(o.xMin-19,o.center.y);

        void MoSo()
        {
            dangGhep=true;
            dangKeoDay=false;
            Buoc=ChuSo["noiDay"].S;
            nam=noi=null;
            namGhim.Clear(); noiGhim.Clear();
            bangDay=U.O(TraiBan(),"c3-mat");
            void Dat(VisualElement e,Rect r) => Ban3.Dat(e,r.x,r.y,r.width,r.height);
            void Tieu(string k,int x)
            {
                var e=U.L(bangDay,"lora c3-muc giua-chu",ChuSo[k].S);
                Ban3.Dat(e,x-215,24,430,70);
            }
            Tieu(so.So==0 ? "banDap" : "soHieu",248);
            Tieu("nam",720); Tieu("noi",1192);
            vanBan=new Rect(48,276,400,174);
            lat=0; xemSau=false;
            if (so.So==0) phieu=BanDap.Mau(bangDay,true);
            else phieu=U.L(bangDay,"giay lora giua-chu c3-so",so.To["decree"].S);
            Dat(phieu,vanBan);
            matSau=U.O(bangDay,"giay c3-ho-so");
            Ban3.Dat(matSau,48,232,400,262);
            U.L(matSau,"b son giua-chu",so.To["decree"].S);
            U.O(matSau,"vk-nep");
            U.L(matSau,"giua-chu nho",so.To["text"].S);
            U.Hien(matSau,false);
            var thuTu=so.Moc.OrderByDescending(m=>m["year"].I).ToArray();
            for (int i=0;i<thuTu.Length;i++)
            {
                var m=thuTu[(i+1)%thuTu.Length];
                var r=new Rect(605,148+i*162,230,108);
                namGhim.Add((m,r));
                Dat(U.L(bangDay,"giay lora giua-chu c3-so",m["year"].S),r);
            }
            var tinh=so.Moc.GroupBy(m=>(m["island"].S,m["province"].S)).Select(x=>x.First()).Reverse().ToArray();
            for (int i=0;i<tinh.Length;i++)
            {
                var m=tinh[i];
                var r=new Rect(982,363+(i-(tinh.Length-1)*.5f)*202-72,420,144);
                noiGhim.Add((m,r));
                Dat(U.L(bangDay,"giay lora giua-chu c3-so",m["island"].S+"\n"+m["province"].S),r);
            }
            day=U.O(bangDay,"");
            Ban3.Dat(day,0,0,1440,750);
            day.pickingMode=PickingMode.Ignore;
            day.generateVisualContent+=v=>VeDay(v.painter2D);
            nhac=U.L(bangDay,"c3-nhac giua-chu b",ChuSo["keoNam"].S);
            Ban3.Dat(nhac,166,625,908,82);
            traCuu=U.Nut(bangDay,"nut",ChuSo["tra"].S,()=>
            {
                if (!dangGhep || so.Xong || g.DangVao) return;
                xemSau=!xemSau;
                traCuu.text=ChuSo[xemSau ? "latLai" : "tra"].S;
                Sfx("paper");
            });
            Ban3.Dat(traCuu,1098,631,231,70);
            if (nhoGiup) nhac.text=so.To["text"].S;
        }

        void VeDay(Painter2D p)
        {
            var son=Web.Mau("#b12e1b"); var kim=Web.Mau("#ffc66b");
            void Ghim(Vector2 a,bool sang)
            {
                p.BeginPath(); p.Arc(a,18,0,360);
                p.strokeColor=sang ? kim : son; p.lineWidth=3; p.Stroke();
            }
            void Day(Vector2 a,Vector2 b)
            {
                var m=(a+b)*.5f+Vector2.up*(dangKeoDay ? 15 : 34);
                foreach (var (mau,d) in new[]{ (Web.Mau("#512117"),10f),(Web.Mau("#ed5332"),6f) })
                {
                    p.BeginPath(); p.MoveTo(a); p.QuadraticCurveTo(m,b);
                    p.strokeColor=mau; p.lineWidth=d; p.Stroke();
                }
            }
            Vector2 tu=Ra(vanBan);
            if (nam!=null) tu=Ra(namChon);
            if (dangKeoDay) Day(tu,dauDay);
            Ghim(Ra(vanBan),nam==null);
            foreach (var (_,r) in namGhim)
            {
                Ghim(VaoGhim(r),nam==null || r==namChon);
                if (nam!=null && r==namChon) Ghim(Ra(r),true);
            }
            foreach (var (_,r) in noiGhim) Ghim(VaoGhim(r),nam!=null);
        }

        void KeoDay()
        {
            var q=Ban3.Mui(bangDay);
            bool Trong(Rect r) => r.Contains(q) || Vector2.Distance(q,Ra(r))<26 || Vector2.Distance(q,VaoGhim(r))<26;
            if (Ban3.An && Trong(vanBan))
            {
                nam=noi=null;
                dangKeoDay=true;
            }
            else if (Ban3.An && nam!=null && Trong(namChon)) dangKeoDay=true;
            if (!dangKeoDay) return;
            dauDay=q;
            day.MarkDirtyRepaint();
            if (Ban3.Giu) return;
            dangKeoDay=false;
            foreach (var (m,r) in nam==null ? namGhim : noiGhim)
                if (Trong(r)) { NoiGhim(m,r); break; }
        }

        void NoiGhim(J m,Rect r)
        {
            day.MarkDirtyRepaint();
            if (nam==null)
            {
                nam=m; namChon=r;
                nhac.text=ChuSo["keoNoi"].S; Sfx("click");
                return;
            }
            noi=m; noiChon=r;
            if (!so.Ghep(nam,noi))
            {
                nam=noi=null;
                Sai("records:match"); Sfx("bad"); nhac.text=ChuSo["saiDay"].S;
                U.Rung(nhac);
                return;
            }
            dangGhep=false;
            traCuu.SetEnabled(false);
            Sfx("stamp");
            nhac.text=ChuSo["xong"].S+"  ·  "+nam["year"].S+"  ·  "+noi["island"].S;
            Hen(.92f,()=>{ if (so.Xong) g.Chuyen3("banDo", ChongBanDo); else MoSo(); });
        }

        void NoiDungGhim()
        {
            var m=so.To;
            var a=namGhim.First(x=>x.moc["year"].I==m["year"].I);
            var b=noiGhim.First(x=>x.moc["island"].S==m["island"].S && x.moc["province"].S==m["province"].S);
            nam=null; dangKeoDay=false;
            NoiGhim(a.moc,a.o); NoiGhim(b.moc,b.o);
        }
    }
}
