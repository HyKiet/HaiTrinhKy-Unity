using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    public partial class DungBia
    {
        readonly DayBia dayBia = new();
        readonly CanMuc mucCan = new();
        Vector2[] Moc => dayBia.Moc;
        int nut => dayBia.Nut;
        Vector2 lech => mucCan.Lech;
        readonly Transform[] dam = new Transform[12];
        Transform[] day;
        Transform choi, dauDay, dichDay, dai;
        int sach;
        bool canBia;
        Vector2 bam;
        VisualElement botNuoc;
        bool Quet => sach < dam.Length;
        bool BuocDay => !dayBia.Xong;
        J LenhPhu => LoiVo[canBia ? "canBia" : Quet ? "quet" : "buocBia"];
        Transform Vat(Transform cha,string ten,Mesh mesh,string mau)
            => Hinh.Tao(ten,mesh,sk.vatLieu,Web.Mau(mau),cha).transform;

        void BatDauQuet()
        {
            choi = MauDa("ChoiDa3");
            choi.localRotation = Quaternion.Euler(90,0,0);
            choi.gameObject.SetActive(false);
            for (int i=0;i<dam.Length;i++)
            {
                var t = dam[i] = Vat(bia,"Vun",Hinh.Hop,i%2==0 ? "#97724d" : "#b59267");
                t.localPosition = TrenBia(new Vector2((i%4-1.5f)*.235f,.49f+i/4*.43f),.228f);
                t.localRotation = Quaternion.Euler(16,17,i*53);
                t.localScale = new Vector3(.095f,.062f,.044f)*(1+.25f*Mathf.Sin(i*7));
                t.localPosition += new Vector3(.036f*Mathf.Sin(i*3),.052f*Mathf.Cos(i*5),0);
            }
            mui = new Vector2(-.4f,.49f);
            choi.localPosition=TrenBia(mui,.29f);
            choi.gameObject.SetActive(true);
            Lenh();
        }

        void Lenh()
        {
            Lop.Clear();
            Buoc = LenhPhu["ten"].S;
            var giay = U.O(Lop,"giay bia-giay");
            U.L(giay,"b son",LoiVo["xuong"].S);
            U.L(giay,"lora bia-ten",Buoc);
            tienDo = U.O(U.O(giay,"bia-ranh"),"bia-tien");
            U.L(giay,"bia-chi",LenhPhu["chi"].S);
            Tien(0);
            khungTruoc = -1;
        }
        void Tien(float u) => tienDo.style.width = Length.Percent(100*Mathf.Clamp01(u));

        void DonVun(Vector2 a,Vector2 b)
        {
            if ((a-b).sqrMagnitude < .00001f) return;
            foreach (var t in dam)
            {
                if (!t.gameObject.activeSelf) continue;
                var q = t.localPosition;
                if (Ban3.Cach(new Vector2(-q.x,q.y),a,b) > .185f) continue;
                t.gameObject.SetActive(false);
                buiDa.Phun(t.position,12,.04f,bia.TransformDirection(TrenBia((b-a).normalized,.45f)),.35f,.013f,.4f,-2);
                sach++;
            }
            Tien((float)sach/dam.Length);
            if (Quet) return;
            choi.gameObject.SetActive(false);
            foreach(var v in vun) v.vat.gameObject.SetActive(false);
            vun.Clear();
            dai = new GameObject("DayVanChuyen").transform;
            dai.SetParent(bia,false);
            day=new Transform[Moc.Length-1];
            for(int i=0;i<day.Length;i++)
            {
                day[i] = Vat(dai,"Day",Hinh.Hop,"#b47a38");
                day[i].gameObject.SetActive(false);
                var m = Vat(dai,"Nut",Hinh.Cau,"#89572c");
                m.localPosition = TrenBia(Moc[i],.22f);
                m.localScale = Vector3.one*.085f;
            }
            dauDay = Vat(dai,"DauDay",Hinh.Cau,"#e35a32");
            dichDay = Vat(dai,"DichDay",Hinh.Cau,"#ffcf49");
            dauDay.localScale = Vector3.one*.12f;
            dichDay.localScale = Vector3.one*.15f;
            dauDay.localPosition = dichDay.localPosition = TrenBia(Moc[0],.26f);
            mui = Moc[0];
            Sfx("paper");
            Lenh();
        }
        void CangDay(Vector2 cuoi,int so)
        {
            if (so == 0) return;
            var t = day[so-1];
            var a = TrenBia(Moc[so-1],.225f);
            var v = TrenBia(cuoi,.225f)-a;
            t.localPosition = a+v*.5f;
            t.localScale = new Vector3(.041f,.041f,v.magnitude);
            t.gameObject.SetActive(v.sqrMagnitude>.0001f);
            if (t.gameObject.activeSelf) t.localRotation = Quaternion.LookRotation(v,Vector3.forward);
        }
        void ThatNut()
        {
            CangDay(dayBia.Dau,nut-1);
            dauDay.localPosition = TrenBia(dayBia.Dau,.26f);
            Tien((float)nut/Moc.Length);
            Sfx("click");
            if (BuocDay) { dichDay.localPosition = TrenBia(Moc[nut],.26f); return; }
            dauDay.gameObject.SetActive(false);
            dichDay.gameObject.SetActive(false);
            DoiDoNghe();
        }
        void ChamDa(bool giu,bool lien)
        {
            if (Quet)
            {
                choi.gameObject.SetActive(true);
                choi.localPosition = TrenBia(mui,giu ? .219f : .29f);
                if (giu && lien) DonVun(truoc,mui);
                return;
            }
            dichDay.localScale = Vector3.one*(.145f+.035f*Mathf.Sin(Time.time*6));
            dauDay.localScale = Vector3.one*.1f;
            if (dayBia.Keo(mui,giu)) ThatNut();
            else CangDay(dayBia.DangKeo ? mui : dayBia.Dau,nut);
        }

        void GiupDay()
        {
            if (dayBia.Keo(dayBia.Dau,true)) { ThatNut(); return; }
            if (nut>0 && nut<Moc.Length && dayBia.Keo(Moc[nut],true)) ThatNut();
        }

        void MoCanBia()
        {
            canBia = true;
            nguoi.Cancel();
            nguoi.locked = sk.may.khoa = true;
            sk.XepDiem(System.Array.Empty<Diem>());
            sk.may.tuDat = c => {
                var tam = Web.T3(nBe+new Vector3(.75f,Dinh+Lun+.91f,-.35f));
                c.transform.position = tam+new Vector3(.17f,.54f,4.8f);
                c.transform.LookAt(tam);
            };
            Lenh();
            botNuoc = U.O(tienDo.parent.parent,"");
            botNuoc.style.height = 210;
            botNuoc.pickingMode = PickingMode.Ignore;
            botNuoc.generateVisualContent += ctx => {
                var p = ctx.painter2D;
                var o = new Vector2(botNuoc.contentRect.width*.5f,105);
                Ban3.Tron(p,o,99,Web.Mau("#b68442"));
                Ban3.Tron(p,o,93,Web.Mau("#153f41"));
                foreach(var d in new[]{Vector2.right,Vector2.up})
                    Ban3.Chi(p,o-88*d,o+88*d,Web.Mau("#759586"),2);
                Ban3.Tron(p,o,20,Web.Mau("#ffde8a"));
                Ban3.Tron(p,o,17,Web.Mau("#153f41"));
                var q = o+new Vector2(lech.x,-lech.y)*76;
                Ban3.Tron(p,q,11,Web.Mau(mucCan.Vung>0 ? "#98ffc2" : "#ffd976"));
                Ban3.Tron(p,q-Vector2.one*3,3,Color.white);
            };
        }
        void CanThang(float dt)
        {
            var k = Keyboard.current;
            var dich = Vector2.zero;
            if (k != null) dich += dt*new Vector2(
                k.dKey.ReadValue()-k.aKey.ReadValue()+k.rightArrowKey.ReadValue()-k.leftArrowKey.ReadValue(),
                k.wKey.ReadValue()-k.sKey.ReadValue()+k.upArrowKey.ReadValue()-k.downArrowKey.ReadValue());
            var q = Ban3.Mui(Lop);
            if (Ban3.Giu && !Ban3.An && khungTruoc == Time.frameCount-1)
                dich += new Vector2(q.x-bam.x,bam.y-q.y)/240;
            bam=q;
            khungTruoc=Ban3.Giu ? Time.frameCount : -1;
            bool dung = mucCan.Chinh(dich,dt);
            Tien(mucCan.Vung);
            botNuoc.MarkDirtyRepaint();
            if(!dung) return;
            canBia = false;
            daDat = true;
            sk.may.tuDat = null;
            Lop.Clear();
            Sfx("ok");
            TheoNguoi();
            Xep();
        }
    }
}
