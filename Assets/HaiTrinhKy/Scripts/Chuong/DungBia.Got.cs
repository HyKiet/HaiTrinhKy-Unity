using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static HTK.PhoiDa.CongDoan;

namespace HTK
{
    public partial class DungBia
    {
        bool dangLam, dungPhim;
        Vector2 mui, truoc, chuotCu;
        int khungTruoc;
        float lucDoi, lucGo, xaDau, xaCuoi;
        Label phanTram;
        VisualElement tienDo, nhacBia;
        J LenhDa => LoiVo["cheTac"][(int)phoi.Buoc];
        bool DaLam => phoi.Buoc == PhoiDa.CongDoan.Xong;
        float Chuyen => Mathf.SmoothStep(0,1,(Time.time-lucDoi)/.55f);

        void MoCheTac()
        {
            if (DaLam) { Cam("bia"); return; }
            g.Chuyen3("cheTac", BatDauCheTac);
        }

        void BatDauCheTac()
        {
            nguoi.Cancel();
            nguoi.locked = sk.may.khoa = dangLam = true;
            sk.XepDiem(Array.Empty<Diem>());
            banDuc.gameObject.SetActive(true);
            sk.may.tuDat = MayDuc;
            xaCuoi = 5.25f;
            DoiDoNghe();
        }

        void MayDuc(Camera c)
        {
            float xa = Mathf.Lerp(xaDau,xaCuoi,Chuyen);
            // Chừa chỗ cho tờ hướng dẫn ở bên trái.
            float rong = Mathf.Min(c.aspect,1.78f);
            var tam = bia.TransformPoint(TrenBia(new Vector2(-xa*.09f*rong,.93f)));
            var p = tam + (bia.forward - bia.up*.085f)*xa;
            c.transform.SetPositionAndRotation(p,Quaternion.LookRotation(tam-p,bia.up));
        }

        void DoiDoNghe()
        {
            xaDau = xaCuoi;
            xaCuoi = phoi.Buoc == Khac ? Mathf.Max(1.04f,1.91f/sk.may.Cam.aspect) :
                DaLam ? 3.65f : 3.98f;
            lucDoi = Time.time;
            khungTruoc = -1;
            mui = phoi.ConLai();
            chuotCu = sk.may.Chuot;
            dungPhim = true;
            duc.gameObject.SetActive(false);
            mai.gameObject.SetActive(false);
            if (DaLam && BuocDay) { BatDauQuet(); return; }
            Buoc = LenhDa["ten"].S;
            Lop.Clear();
            var giay = U.O(Lop,"giay bia-giay");
            var hang = U.O(giay,"hang gian");
            U.L(hang,"b son",LoiVo["xuong"].S);
            phanTram = U.L(hang,"b son","");
            U.L(giay,"lora bia-ten",Buoc);
            tienDo = U.O(U.O(giay,"bia-ranh"),"bia-tien");
            U.L(giay,"bia-chi",LenhDa["chi"].S);
            if (DaLam)
            {
                nhacBia = U.Nut(giay,"nut",LoiVo["nhacBia"].S,NhacBia);
                nhacBia.SetEnabled(false);
            }
            CapNhatBang();
            Sfx(phoi.Buoc == Got ? "click" : "ok",.7f);
        }

        void CapNhatBang()
        {
            int pt = Mathf.FloorToInt(phoi.TiLe*100);
            phanTram.text = pt + "%";
            tienDo.style.width = Length.Percent(pt);
        }

        void NhacBia()
        {
            if (!dangLam || BuocDay || !DaLam || Chuyen < 1 || g.Dung || g.Thoai.Dang) return;
            g.Chuyen3("vac", VacBia);
        }

        void VacBia()
        {
            dangLam = false;
            Lop.Clear();
            banDuc.gameObject.SetActive(false);
            sk.may.tuDat = null;
            TheoNguoi();
            Cam("bia");
        }

        void KhungDa(float dt)
        {
            VangDa(dt);
            if (Chuyen < 1 || g.Dung || g.Thoai.Dang) return;
            var k = Keyboard.current;
            if (DaLam && !BuocDay)
            {
                nhacBia.SetEnabled(true);
                if (k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame)) NhacBia();
                return;
            }
            bool khac = phoi.Buoc == Khac, cha = phoi.Buoc == Mai;
            bool giu = k != null && k.spaceKey.isPressed;
            var p = UnityEngine.InputSystem.Pointer.current;
            var xy = p != null ? p.position.ReadValue() : chuotCu;
            var dir = k == null ? Vector2.zero : new Vector2(
                k.dKey.ReadValue()-k.aKey.ReadValue()+k.rightArrowKey.ReadValue()-k.leftArrowKey.ReadValue(),
                k.wKey.ReadValue()-k.sKey.ReadValue()+k.upArrowKey.ReadValue()-k.downArrowKey.ReadValue());
            bool phim = dungPhim;
            if (dir != Vector2.zero || giu) dungPhim = true;
            else if (xy != chuotCu || p != null && p.press.isPressed) dungPhim = false;
            chuotCu = xy;
            var vat = cha ? mai : duc;
            if (dungPhim) mui += dir.normalized * (dt * (khac ? .48f : 1.64f));
            else
            {
                var tia = sk.may.Cam.ScreenPointToRay(xy);
                var mat = new Plane(bia.forward,bia.TransformPoint(Vector3.forward*Mat));
                if (!mat.Raycast(tia,out float d)) return;
                var diem = bia.InverseTransformPoint(tia.GetPoint(d));
                mui = new Vector2(-diem.x,diem.y);
                giu = p != null && p.press.isPressed && !sk.may.TrenGiaoDien(xy);
            }
            float x = khac ? .54f : .91f, y = khac ? .37f : 1.55f;
            mui.x = Mathf.Clamp(mui.x,-x,x);
            mui.y = Mathf.Clamp(mui.y,.87f-y,.87f+y);
            if (DaLam)
            {
                ChamDa(giu,phim == dungPhim && khungTruoc == Time.frameCount-1);
                khungTruoc = giu ? Time.frameCount : -1;
                truoc = mui;
                return;
            }
            vat.gameObject.SetActive(true);
            float cao = giu ? .005f : .052f;
            float go = giu && !cha ? Mathf.Abs(Mathf.Sin(Time.time*29))*.028f : 0;
            vat.localPosition = TrenBia(mui,Mat + cao + go + (khac ? 0 : .035f));
            vat.localRotation = cha ? Quaternion.Euler(0,0,-18) : Quaternion.Euler(137,-46,0);
            vat.localScale = Vector3.one * (khac ? .5f : 1);
            if (!giu) { khungTruoc = -1; return; }
            bool lien = khungTruoc == Time.frameCount-1 && phim == dungPhim;
            khungTruoc = Time.frameCount;
            if (lien) KeoDa(truoc,mui);
            truoc = mui;
        }

        void KeoDa(Vector2 a, Vector2 b)
        {
            var buoc = phoi.Buoc;
            if (!phoi.Keo(a,b)) return;
            if (buoc==Mai || buoc==Khac)
            {
                var huong=bia.TransformDirection(TrenBia((b-a).normalized,.36f));
                buiDa.Phun(bia.TransformPoint(TrenBia(b,.21f)),3,.026f,huong*.34f,.14f,.006f,.53f,-.6f);
            }
            if (buoc == Got) TachManh();
            if (buoc == Mai && phoi.Buoc == Mai) MatTho();
            if (buoc == Mai && phoi.Buoc == Khac) KeNet();
            if (buoc == Khac || phoi.Buoc == Khac) HaNet();
            if (Time.time >= lucGo)
            {
                lucGo = Time.time + (buoc == Mai ? .22f : .11f);
                g.am.Sfx(buoc == Mai ? "paper" : "thud",buoc == Mai ? .24f : .48f,
                    UnityEngine.Random.Range(.92f,1.15f)*(buoc == Khac ? 1.5f : 1));
            }
            if (buoc != Got)
                buiDa.Phun(bia.TransformPoint(TrenBia(b,.204f)),5,.016f,Vector3.up*.25f,.23f,
                    buoc == Khac ? .005f : .013f,.28f,-1);
            if (buoc != phoi.Buoc) DoiDoNghe();
            else CapNhatBang();
        }

        void GiupDa(int soNet)
        {
            if (DaLam)
            {
                if (Quet)
                {
                    float y = .49f+sach/4*.43f;
                    DonVun(new Vector2(-.6f,y),new Vector2(.6f,y));
                }
                else if (BuocDay) GiupDay();
                else NhacBia();
                return;
            }
            var buoc = phoi.Buoc;
            for (int i = 0; i < soNet && phoi.Buoc == buoc; i++)
            {
                var q = phoi.ConLai();
                var x = Vector2.right * (buoc == Mai ? .29f : .04f);
                KeoDa(q-x,q+x);
            }
        }

        void DonDa()
        {
            if (dangLam || canBia) sk.may.tuDat = null;
            if (biaCu) biaCu.gameObject.SetActive(true);
            foreach (var m in luoiDa) UnityEngine.Object.Destroy(m);
        }
    }
}
