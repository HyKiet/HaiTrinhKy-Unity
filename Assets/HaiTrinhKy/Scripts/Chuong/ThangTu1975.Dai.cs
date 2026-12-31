using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    // Hai núm điều khiển số chu kỳ và độ lệch pha trên màn hình máy thu.
    public sealed class TinHieu
    {
        public float Tan { get; private set; } = .18f;
        public float Pha { get; private set; } = .83f;
        public const float TanDung=.66f, PhaDung=.31f;
        public float SaiTan => Mathf.Abs(Tan-TanDung);
        public float SaiPha => Mathf.Abs(Pha-PhaDung);
        public float On { get; private set; }
        public bool Trung => SaiTan<.043f && SaiPha<.05f;
        public float DoRo => Mathf.Clamp01(1-(SaiTan+SaiPha)*.97f);
        public void Chinh(float tan,float pha,float dt)
        {
            Tan=Mathf.Clamp01(Tan+tan); Pha=Mathf.Clamp01(Pha+pha);
            On=Trung ? Mathf.Min(1,On+dt) : 0;
        }
    }

    public partial class ThangTu1975
    {
        readonly TinHieu tin=new();
        readonly Transform[] num=new Transform[2];
        readonly Label[] tenNum=new Label[2];
        readonly Vector2[] viTri=new Vector2[2];
        Transform dai, kimTin;
        float lechKim,vanTocKim;
        readonly MeshRenderer[] denTin=new MeshRenderer[2];
        Label doRo, chi;
        VisualElement song;
        AudioSource nhieu;
        float truoc, gocNhin;
        int van=-1;
        bool dangDo, tuDo;
        static J ChuDai => Chu["vanKho"];
        public override J GoiY => ChuDai["goiYDai"];
        public override string PhimNho => dangDo ? "radio3" : null;
        public override bool GiupDuoc => dangDo;
        public override void Giup() { nhoGiup=true; tuDo=true; }
        public override void Vao()
        {
            dangDo=true;
            sk.anNhan=true;
            Buoc=ChuDai["doDai"].S;
            dai=new GameObject("Dai1975").transform;
            dai.SetParent(sk.Tam,false);
            dai.position=Vector3.up*110;
            void Model(string ten,Transform t)
            {
                var m=Object.Instantiate(Resources.Load<GameObject>("VanKho/"+ten),t,false);
                foreach (var r in m.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial=sk.vatLieu;
            }
            Model("DaiThu",dai);
            var vu=new GameObject("DongHoKim").transform;
            vu.SetParent(dai,false);
            vu.localPosition=new Vector3(0,-.45f,.46f);
            Model("VuKe3",vu);
            kimTin=new GameObject("Kim").transform;
            kimTin.SetParent(vu,false);
            kimTin.localPosition=new Vector3(0,-.163f,.074f);
            var kim=Hinh.Tao("KimTinHieu",Hinh.Hop,sk.vatSang,Web.Mau("#a02a1a"),kimTin).transform;
            kim.localPosition=Vector3.up*.15f;
            kim.localScale=new(.015f,.30f,.013f);
            var chan=Hinh.Tao("Oc",Hinh.Cau,sk.vatLieu,Web.Mau("#573521"),kimTin).transform;
            chan.localScale=Vector3.one*.063f;
            for (int i=0;i<2;i++)
            {
                num[i]=new GameObject("Num"+i).transform;
                num[i].SetParent(dai,false);
                num[i].localPosition=new(i==0 ? .94f : -.94f,-.46f,.45f);
                Model("NumDai",num[i]);
                Model("KhiaNum3",num[i]);
                var led=denTin[i]=Hinh.Tao("DenBao",Hinh.Cau,sk.vatSang,Color.white,dai);
                led.transform.localPosition=new(i==0 ? 1.36f : -1.36f,-.46f,.46f);
                led.transform.localScale=Vector3.one*.109f;
                tenNum[i]=U.L(Lop,"b c3-num giua-chu",ChuDai["num"][i].S);
            }
            song=U.O(Lop,"");
            song.generateVisualContent+=ctx=>VeSong(ctx.painter2D);
            doRo=U.L(Lop,"c3-ro giua-chu b","");
            chi=U.L(Lop,"c3-dai giua-chu b","");
            nhieu=dai.gameObject.AddComponent<AudioSource>();
            nhieu.clip=System.Array.Find(g.am.sfx,c=>c && c.name=="radio");
            nhieu.loop=true; nhieu.volume=0; nhieu.Play();
            gocNhin=sk.may.Cam.fieldOfView;
            sk.may.khoa=true;
            sk.may.tuDat=MayDai;
            MayDai(sk.may.Cam);
            VeNum();
        }

        void MayDai(Camera c)
        {
            c.fieldOfView=38;
            c.transform.SetPositionAndRotation(dai.position+new Vector3(0,.06f,4.85f),Quaternion.LookRotation(Vector3.back));
        }

        void VeNum()
        {
            Vector2 O(float x,float y,float z) => sk.LenPanel(dai.TransformPoint(x,y,z));
            void Khung(VisualElement e,float y,float rong,float cao,float z)
            {
                var a=O(rong/2,y+cao/2,z); var b=O(-rong/2,y-cao/2,z);
                Ban3.Dat(e,a.x,a.y,b.x-a.x,b.y-a.y);
            }
            Khung(song,.34f,1.96f,.69f,.48f);
            Khung(doRo,-.811f,1.12f,.195f,.49f);
            float dich=tin.Trung ? 1 : tin.DoRo+.016f*Mathf.Sin(Time.time*23);
            lechKim=Mathf.SmoothDamp(lechKim,dich,ref vanTocKim,.115f);
            kimTin.localRotation=Quaternion.Euler(0,0,Mathf.Lerp(-47,47,lechKim));
            for (int i=0;i<2;i++)
            {
                num[i].localRotation=Quaternion.Euler(0,0,((i==0 ? tin.Tan : tin.Pha)-.5f)*264);
                var q=viTri[i]=sk.LenPanel(num[i].position);
                Ban3.Dat(tenNum[i],q.x-147,q.y+132,294,52);
                bool on=i==0 ? tin.SaiTan<.043f : tin.SaiPha<.05f;
                tenNum[i].EnableInClassList("c3-on",on);
                denTin[i].material.SetColor("_BaseColor",on ? new Color(.12f,2,.61f) :
                    Web.Mau("#ff8525")*(.72f+.25f*Mathf.Sin(Time.time*6+i)));
            }
            nhieu.volume=g.am.sfxVolume*.28f*(1-tin.DoRo);
            doRo.text=ChuDai["tin"].S+"   "+(tin.Trung ? 100 : Mathf.FloorToInt(tin.DoRo*100))+"%";
            chi.text=ChuDai[tin.Trung ? "nhanTin" : tin.SaiTan<.043f ? "chinhPha" : "chinhTan"].S;
            song.MarkDirtyRepaint();
        }

        void VeSong(Painter2D p)
        {
            var r=song.contentRect;
            for (int i=1;i<12;i++) Ban3.Chi(p,new(i*r.width/12,0),new(i*r.width/12,r.height),Web.Mau("#285655"),2);
            for (int i=1;i<5;i++) Ban3.Chi(p,new(0,i*r.height/5),new(r.width,i*r.height/5),Web.Mau("#285655"),2);
            for (int j=0;j<2;j++)
            {
                p.BeginPath();
                float a=j==0 || tin.Trung ? TinHieu.TanDung : tin.Tan;
                float b=j==0 || tin.Trung ? TinHieu.PhaDung : tin.Pha;
                for (int i=0;i<=160;i++)
                {
                    float x=i/160f;
                    float y=Mathf.Sin(((x-.5f)*(1.25f+a*3.3f)+b)*2*Mathf.PI);
                    if (j==1 && !tin.Trung) y+=Mathf.Sin(i*19+Time.time*17)*(1-tin.DoRo)*.21f;
                    var q=new Vector2(x*r.width,r.height*(.5f+y*.31f));
                    if (i==0) p.MoveTo(q); else p.LineTo(q);
                }
                p.strokeColor=Web.Mau(j==0 ? "#f2b04e" : "#70ffce"); p.lineWidth=j==0 ? 7 : 4; p.Stroke();
            }
            // Kim chạy dọc thang đo. Đèn đổi màu riêng cho tần số và pha.
            for(int i=0;i<=30;i++)
            {
                var q=new Vector2(16+(r.width-32)*i/30,7);
                Ban3.Chi(p,q,q+Vector2.up*(i%5==0 ? 15 : 7),Web.Mau("#bbd6bb"),2);
            }
            float xKim=16+(r.width-32)*(tin.Trung ? 1 : tin.DoRo);
            Ban3.Chi(p,new(xKim,1),new(xKim,31),Web.Mau("#ffad53"),5);
            for(int i=0;i<2;i++)
            {
                bool ok=i==0 ? tin.SaiTan<.043f : tin.SaiPha<.05f;
                Ban3.Tron(p,new(20+i*24,r.height-23),7,Web.Mau(ok ? "#71ffac" : "#dc793f"));
            }
            Ban3.Chi(p,new(0,r.height-6),new(tin.On*r.width,r.height-6),Web.Mau("#b1ffdb"),6);
        }

        public override void Ve(float dt)
        {
            if (!dangDo || !g.Dung) return;
            van=-1; nhieu.volume=0;
        }
        public override void Khung(float dt)
        {
            if (!dangDo) return;
            var q=Ban3.Mui(Lop);
            float keo=0;
            if (Ban3.An)
            {
                for (int i=0;i<2;i++) if (Vector2.Distance(q,viTri[i])<135) van=i;
                truoc=q.x-q.y;
            }
            if (!Ban3.Giu) van=-1;
            if (van>=0) { keo=(q.x-q.y-truoc)/338; truoc=q.x-q.y; }
            var k=Keyboard.current;
            float a=k==null ? 0 : k.dKey.ReadValue()-k.aKey.ReadValue();
            float b=k==null ? 0 : k.rightArrowKey.ReadValue()-k.leftArrowKey.ReadValue();
            float toc=dt*.46f;
            float Tu(float x) => Mathf.Clamp(x,-toc,toc);
            tin.Chinh(tuDo ? Tu(TinHieu.TanDung-tin.Tan) : a*toc+(van==0 ? keo : 0),
                tuDo ? Tu(TinHieu.PhaDung-tin.Pha) : b*toc+(van==1 ? keo : 0),dt);
            VeNum();
            if (tin.On<1) return;
            Sfx("ok");
            g.Chuyen3("tin", () => { TatDai(); ChieuPhim(); });
        }

        void TatDai()
        {
            if (!dangDo) return;
            dangDo=false;
            foreach(var h in kimTin.GetComponentsInChildren<MeshRenderer>()) Object.Destroy(h.sharedMaterial);
            foreach(var h in denTin) Object.Destroy(h.sharedMaterial);
            dai.gameObject.SetActive(false);
            sk.may.Cam.fieldOfView=gocNhin;
            sk.may.tuDat=null; sk.may.khoa=false;
            Buoc=null;
        }
        public override void Roi() { TatDai(); DonCo(); }
    }
}
