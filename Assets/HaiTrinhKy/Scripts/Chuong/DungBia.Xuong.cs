using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    // Toạ độ ngang tính từ tâm luồng. Đảo ở cuối trục dọc.
    public sealed class LuongXuong
    {
        public const float Dai = 98, Cua = 3.5f;
        public readonly Vector2[] Ran = { new(0,18), new(-10,18), new(7,38), new(-2,38),
            new(-6,59), new(3,59), new(-1,78), new(9,78) };
        public float Ngang { get; private set; }
        public float Doc { get; private set; }
        public float Toc { get; private set; }
        public float Lai { get; private set; }
        public bool Toi => Doc >= Dai && Mathf.Abs(Ngang) <= Cua;
        float troi, cho;
        public float DichLai => Doc < 22 ? -5 : Doc < 42 ? 2.5f : Doc < 63 ? -1.5f : Doc < 82 ? 4 : 0;
        public bool Di(float dt, float lai, float ga,bool dayManh=false)
        {
            if (Toi) return false;
            cho -= dt;
            troi += dt;
            Lai = Mathf.MoveTowards(Lai,Mathf.Clamp(lai,-1,1),dt*5);
            float song = Mathf.Sin(troi*1.8f);
            float muc = ga < 0 ? 0 : dayManh ? 10 : ga > 0 ? 8 : 4.6f;
            Toc = Mathf.MoveTowards(Toc,muc+song*muc*.085f,dt*6);
            Ngang = Mathf.Clamp(Ngang+(Lai*7 + song*.47f)*dt,-13,13);
            Doc = Mathf.Min(Dai,Doc+Toc*dt);
            foreach (var r in Ran)
            {
                if (cho > 0 || (new Vector2(Ngang,Doc)-r).sqrMagnitude > 3.1f*3.1f) continue;
                Doc = r.y-4.3f;
                Ngang += Ngang < r.x ? -2.4f : 2.4f;
                Toc = 0;
                cho = .7f;
                return true;
            }
            return false;
        }
    }

    public partial class DungBia
    {
        readonly LuongXuong luong = new();
        Transform xuong;
        readonly Transform[] cheo = new Transform[2];
        float phaCheo, lucDay=-1;
        bool daCheo;
        Label nhipCheo;
        BuiVang botSong;
        bool ChamNuoc => Mathf.Cos(phaCheo)>.48f;
        Vector3 ben;
        Label met;
        VisualElement tienXuong;
        bool laiXuong, hoLai;
        float botLai, phunSong, canhBao;
        Action vaoBo;

        Vector3 Bien(float x, float z) => new(ben.x+x,0,ben.z-7-LuongXuong.Dai+z);
        void RaXuong(Action ve)
        {
            vaoBo = ve;
            ben = nguoi.transform.position;
            nguoi.Release();
            nguoi.rig.them=NgoiCheo;
            xuong = new GameObject("Xuong1956").transform;
            xuong.SetParent(sk.Tam,false);
            var go = DatMau("XuongGo",Vector3.zero);
            go.SetParent(xuong,false);
            botSong=BuiVang.Tao(sk,sk.Tam,Web.Mau("#d4fff8"),1.3f);
            for(int i=0;i<2;i++)
            {
                var t=cheo[i]=new GameObject("Cheo").transform;
                t.SetParent(xuong,false);
                DatMau("MaiCheo3",Vector3.zero).SetParent(t,false);
            }
            foreach (var r in luong.Ran) DatMau("RanNgam",Web.T3(Bien(r.x,r.y)),r.y*23);
            foreach (int s in new[] { -1,1 })
                DatMau("PhaoCo",Web.T3(Bien(s*4.2f,LuongXuong.Dai)),s==-1 ? 180 : 0);
            laiXuong = true;
            Buoc = LoiVo["lai"].S;
            sk.may.tuDat = MayXuong;
            sk.may.khoa = true;
            var bang = U.O(Lop,"c3-luong");
            met = U.L(bang,"b giua-chu","");
            tienXuong = U.O(U.O(bang,"bia-ranh"),"c3-khoang");
            nhipCheo=U.L(bang,"nho giua-chu","");
            DatXuongBien();
            Sfx("wave");
        }

        void MayXuong(Camera c)
        {
            var p = xuong.position;
            c.fieldOfView = 56;
            c.transform.position = p + new Vector3(-luong.Lai*1.35f,6.6f,-9.3f);
            c.transform.LookAt(p + new Vector3(luong.Lai*1.2f,.24f,5.6f));
        }

        void DatXuongBien()
        {
            float t = Time.time;
            var p=Bien(luong.Ngang,luong.Doc);
            var lai=Quaternion.Euler(0,32*luong.Lai,0);
            var (cao,phap)=SongBien.Thuyen(p,lai*Vector3.forward,t,.65f);
            p.y=.065f+Mathf.Clamp(cao,-.14f,.15f);
            xuong.SetPositionAndRotation(p,Quaternion.FromToRotation(Vector3.up,phap)*lai*
                Quaternion.Euler(1.6f*Mathf.Cos(t*2.2f),0,1.7f*Mathf.Sin(t*1.7f)-5*luong.Lai));
            nguoi.transform.SetPositionAndRotation(xuong.TransformPoint(0,.10f,-.91f),xuong.rotation);
            for(int i=0;i<2;i++)
            {
                float s=i==0 ? 1 : -1;
                cheo[i].localPosition=new Vector3(-s*.89f,.735f,-.757f);
                float quay=-Mathf.Sin(phaCheo)*(32+s*luong.Lai*8);
                cheo[i].localRotation=Quaternion.Euler(0,(i==0 ? 0 : 180)+s*quay,15+12*Mathf.Cos(phaCheo));
            }
            nhipCheo.text=LoiVo[t<lucDay ? "luotSong" : "nhipCheo"].S;
            nhipCheo.style.color=Web.Mau(ChamNuoc ? "#81ffd6" : "#f6dca1");
            if (luong.Toc > 1 && t >= phunSong)
            {
                phunSong = t+.045f;
                foreach(var mai in cheo)
                {
                    var tip=mai.TransformPoint(-1.93f,0,0);
                    if(tip.y>.12f)continue;
                    tip.y=.03f;
                    botSong.Phun(tip,6,.14f,xuong.TransformDirection(0,.75f,-1.4f),.58f,.036f,.48f,-3);
                }
                foreach (int s in new[] {-1,1})
                    botSong.Phun(xuong.TransformPoint(s*.85f,.1f,-.25f),5,.13f,
                        xuong.TransformDirection(s*.95f,.38f,-1.7f),.28f,.043f,.6f,-2);
            }
            met.text = Time.time < canhBao ? LoiVo["vaRan"].S : luong.Doc >= LuongXuong.Dai && !luong.Toi ?
                LoiVo[luong.Ngang < 0 ? "sangPhai" : "sangTrai"].S :
                string.Format(LoiVo["conMet"].S,Mathf.CeilToInt(LuongXuong.Dai-luong.Doc));
            tienXuong.style.width = Length.Percent(100*luong.Doc/LuongXuong.Dai);
        }

        void Cheo(float dt)
        {
            var k = Keyboard.current;
            float lai = k == null ? 0 : k.dKey.ReadValue()-k.aKey.ReadValue()+k.rightArrowKey.ReadValue()-k.leftArrowKey.ReadValue();
            float ga = k == null ? 0 : k.wKey.ReadValue()-k.sKey.ReadValue()+k.upArrowKey.ReadValue()-k.downArrowKey.ReadValue();
            var p = UnityEngine.InputSystem.Pointer.current;
            if (p != null && p.press.isPressed && sk.may.TrenCanh)
                lai = (p.position.ReadValue().x / Screen.width-.5f)*4;
            if (hoLai || Time.time < botLai)
            {
                lai = (luong.DichLai-luong.Ngang)*.6f;
                ga = 1;
            }
            if (ChamNuoc && !daCheo && (k?.spaceKey.wasPressedThisFrame==true || Ban3.An && sk.may.TrenCanh))
            {
                daCheo=true;
                lucDay=Time.time+1.14f;
                Sfx("wave",.34f);
                foreach(var t in cheo) botSong.Phun(t.TransformPoint(-1.9f,0,0),24,.15f,Vector3.up*.71f,.68f,.04f,.56f,-3);
            }
            phaCheo+=dt*(3.4f+luong.Toc*.34f);
            if (!ChamNuoc) daCheo=false;
            if (luong.Di(dt,lai,ga,Time.time<lucDay))
            {
                sk.may.Rung(.23f,.3f);
                Sfx("thud"); canhBao=Time.time+1.45f;
            }
            DatXuongBien();
            if (!luong.Toi) return;
            g.Chuyen3("lenBo", LenBo);
        }

        void LenBo()
        {
            laiXuong = false;
            Lop.Clear();
            sk.may.tuDat = null;
            nguoi.rig.them=null;
            nguoi.Teleport(ben);
            nguoi.enabled = true;
            nguoi.Quay(Quaternion.LookRotation(Vector3.forward));
            Sfx("wave");
            Xep();
            vaoBo();
        }
    }
}
