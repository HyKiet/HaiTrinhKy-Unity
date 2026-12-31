using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>Đường máy trên sa bàn theo đúng thứ tự năm lá cờ trong ký ức tháng Tư.</summary>
    public partial class ThangTu1975 : HoatDong
    {
        public override bool DungGoiY => !dangDo;
        const float Dau = 2.15f, Nhip = 3.36f;
        void ChieuPhim()
        {
            var dao = Nhom("ch3", "APRIL_1975").ToArray();
            var moc = new List<MocMay>();
            var chu = new List<(float, float, Cau)>();
            var tam = new Vector3[dao.Length];
            var den = new MeshRenderer[dao.Length];
            var noi = new Transform[dao.Length];
            var song = new Transform[dao.Length];
            var giua = Vector3.zero;
            sk.anNhan = true;
            for (int i = 0; i < dao.Length; i++)
            {
                string ma = "co-" + dao[i]["island"].S;
                var co = ND.G["structures"]["STRUCTURES"].First(x => x["id"].S == ma);
                var a = tam[i] = Web.T3(co["x"].F, co["y"].F, co["z"].F);
                giua += a;
                float luc = Dau + Nhip * i;
                var cau = string.Format(Chu["april"]["line"].S, dao[i]["date"].S, dao[i]["name"].S);
                chu.Add((luc, luc + Nhip - .05f, new Cau("narrator", null, cau)));
                var tamCo = a + Vector3.up * .05f;
                float ben = i%2==0 ? -1 : 1;
                if(i>0)
                {
                    var giuaDao=(tam[i-1]+tamCo)*.5f;
                    moc.Add(new(luc-.72f,giuaDao+new Vector3(-.25f,1.54f,1.28f),giuaDao,39));
                }
                moc.Add(new(luc,tamCo+new Vector3(-.49f+.18f*ben,.98f,1.08f),tamCo,36));
                moc.Add(new(luc+1.95f,tamCo+new Vector3(-.42f-.18f*ben,.69f,.96f),tamCo,33));
            }
            giua /= dao.Length;
            moc.Insert(0, new(0, tam[0] + new Vector3(-1, 2.3f, 2), tam[0], 40));
            float ket = Dau + Nhip * dao.Length;
            float cat=ket+3.7f;
            var can=HoangHon(cat);
            chu.Add((cat+.45f, cat+6.15f, new Cau("narrator", null, Chu["april"]["last"].S)));
            moc.Add(new(ket + 2, giua + new Vector3(-1.9f, 4.5f, 3.3f), giua, 36));
            moc.Add(new(ket + 3.7f, giua + new Vector3(-1.95f, 4.8f, 3.5f), giua, 36));

            int sang = 0;
            void BatDen(int i)
            {
                sk.DungCongTrinh("co-" + dao[i]["island"].S);
                var vong=song[i]=Hinh.Tao("LanSong",Hinh.Vong(.955f),sk.vatSang,Web.Mau("#ffce68"),sk.Tam).transform;
                vong.position=tam[i]+Vector3.up*.042f;
                vong.localScale=Vector3.zero;
                if(i>0)
                {
                    var t=noi[i]=Hinh.Tao("MachTin",Hinh.Hop,sk.vatSang,Web.Mau("#f1be68"),sk.Tam).transform;
                    t.rotation=Quaternion.LookRotation(tam[i]-tam[i-1]);
                    t.localScale=Vector3.zero;
                }
                var d = den[i] = Hinh.Tao("DenDao", Hinh.Tam, sk.vatQuang, Color.white, sk.Tam);
                d.transform.position = tam[i] + Vector3.up * .08f;
                d.transform.localScale = Vector3.one * .48f;
                d.transform.rotation = sk.may.Cam.transform.rotation;
                d.material.SetColor("_Mau", new Color(1.8f, 1.12f, .34f));
                d.material.SetFloat("_Manh", 1.15f);
                d.material.SetFloat("_Tia", .48f);
            }
            void VeDen(float t)
            {
                while (sang < dao.Length && t >= Dau + Nhip * sang)
                {
                    BatDen(sang++);
                    Sfx("pop");
                }
                for (int i = 0; i < sang; i++)
                {
                    float u = Mathf.Clamp01((t - Dau - Nhip * i) / .88f);
                    song[i].localScale=Vector3.one*Mathf.Lerp(.025f,.34f,u);
                    if(u>=1) song[i].gameObject.SetActive(false);
                    if(i>0)
                    {
                        var v=(tam[i]-tam[i-1])*Mathf.SmoothStep(0,1,u);
                        noi[i].position=tam[i-1]+v*.5f+Vector3.up*.038f;
                        noi[i].localScale=new(.009f,.006f,v.magnitude);
                    }
                    den[i].transform.rotation = sk.may.Cam.transform.rotation;
                    den[i].material.SetFloat("_Loang", u);
                    den[i].material.SetFloat("_Manh", 1.12f + .52f * (1 - u) + .08f * Mathf.Sin(t * 4 + i));
                }
            }

            g.Phim(k => PhimChuong3.Chay(sk,k,moc,chu,t=>{
                VeDen(t);
                float u=t-cat;
                if(u>=0)
                {
                    if(!canhChieu.gameObject.activeSelf)canhChieu.gameObject.SetActive(true);
                    GiangCo(u);
                }
                if(u>5.9f) k.Loa(Mathf.SmoothStep(0,1,(u-5.9f)/.5f),Web.Mau("#ffdeb0"));
                else if(u>=-.5f)
                    k.Loa(Mathf.SmoothStep(1,0,Mathf.Abs(u)/.48f),Web.Mau("#ffdc9e"));
            },can:can), () =>
            {
                // Xem nhanh vẫn phải dựng đủ cờ trước khi mở lời kết.
                VeDen(ket+4);
                canhChieu.gameObject.SetActive(false);
                sk.may.Dat(Web.T3(giua), -.51f, .69f, 6.25f);
                sk.may.Cam.fieldOfView = 36;
                Noi("april1975Done", () => Xong());
            });
        }
        public void Bot() { if (dangDo) tuDo=true; else if (g.Thoai.Dang) g.Thoai.BoQua(); }
    }
}
