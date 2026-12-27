using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace HTK
{
    public partial class DemBao
    {
        // Nửa chiều dài, nửa bề ngang tại mạn và chân đèn trong hệ tọa độ Unity.
        static readonly (string ten, float dai, float rong, Vector3 den)[] MauTau = {
            ("TauCa", 7.35f, 2.04f, new(0,7.10f,-.85f)),
            ("TauBuon", 10.64f, 2.73f, new(0,8.22f,-1.93f)),
            ("GheChai", 8.113f, 1.981f, new(0,9.586f,2.329f))
        };

        class Tau
        {
            public Transform t, den, quang;
            public Material sang, mo;
            public Vector2 cho;
            public Vector2[] duong;
            public float huong, doc, nghieng, toc, vanToc;
            public Vector3 vetLai;
            public int chang;
            public bool neo;
        }

        void DungTau()
        {
            for(int k=0;k<Hinh3.Length;k++) {
                var (dau,duong)=Hinh3[k];
                var m=MauTau[k];
                var cha=new GameObject(m.ten).transform;
                cha.SetParent(sk.Tam,false);
                var model=Object.Instantiate(Resources.Load<GameObject>("TauBao/"+m.ten),cha,false);
                var gan=model.transform.Find(m.ten+"_Gan").GetComponent<MeshRenderer>();
                var xa=model.transform.Find(m.ten+"_Xa").GetComponent<MeshRenderer>();
                xa.shadowCastingMode=ShadowCastingMode.Off;
                var lod=cha.gameObject.AddComponent<LODGroup>();
                lod.SetLODs(new[] {
                    new LOD(CaiDat.DoHoa==0 ? .41f : .23f,new Renderer[]{gan}),
                    new LOD(.005f,new Renderer[]{xa})
                });
                lod.RecalculateBounds();
                var d=HTK.Hinh.Tao("Den",HTK.Hinh.Non(.84f,10),sk.vatSang,Web.Mau("#ffb347")*2,cha);
                var q=HTK.Hinh.Tao("Quang",HTK.Hinh.Cau,sk.vatMo,Web.Mau("#ffb347",.31f),cha);
                d.transform.localPosition=m.den;
                q.material.SetFloat("_Mem",1);
                q.material.SetFloat("_Dst",1);
                var s=new Tau { t=cha, den=d.transform, quang=q.transform, sang=d.material, mo=q.material,
                    cho=dau, duong=duong, huong=Mathf.Atan2(duong[0].x-dau.x,duong[0].y-dau.y)+Mathf.PI*.6f };
                tau.Add(s); cha.gameObject.SetActive(D["vong"].Any(v=>v["hinh"].I==k)); // chỉ những tàu có trong dữ liệu mới ra khơi
                DatThanTau(s,false,0,k,0);
            }
        }

        // Cùng ba pha với Swell của HTKWater, ngoài rạn, trước vùng giảm biên độ.
        static float SongTai(Vector3 p, Vector3 gio, float t)
        {
            float d=p.x*gio.x+p.z*gio.z, b=-p.x*gio.z+p.z*gio.x;
            return .52f*Mathf.Sin(.31f*d-1.84f*t)
                 + .245f*Mathf.Sin(.46f*d+.19f*b-2.19f*t)
                 + .126f*Mathf.Sin(.71f*d-.39f*b-2.93f*t);
        }

        void DatThanTau(Tau s, bool neo, float toc, int k, float dt)
        {
            var m=MauTau[k];
            var p=Web.T3(s.cho.x,0,s.cho.y);
            var f=new Vector3(-Mathf.Sin(s.huong),0,Mathf.Cos(s.huong));
            var r=Vector3.Cross(Vector3.up,f);
            var gio=dao.HuongThoi;
            float t=Time.time, bao=dao.CuongDoBao;
            float a=m.dai*.61f, b=m.rong*.87f;
            float mui=SongTai(p+f*a,gio,t), lai=SongTai(p-f*a,gio,t);
            float phai=SongTai(p+r*b,gio,t), trai=SongTai(p-r*b,gio,t);
            float tam=SongTai(p,gio,t);
            // Giữ đường nước ở trọng tâm, giảm lắc dần khi tàu vào nơi trú.
            float luc=bao*Mathf.Lerp(.32f,1,Mathf.SmoothStep(0,1,Vector2.Distance(s.cho,s.duong[^1])/22));
            float doc=Mathf.Atan2(mui-lai,2*a)*Mathf.Rad2Deg;
            float nghieng=Mathf.Atan2(phai-trai,2*b)*Mathf.Rad2Deg;
            float dap=1-Mathf.Exp(-Mathf.Max(dt,Time.deltaTime)*6);
            s.doc=Mathf.Lerp(s.doc,Mathf.Clamp(doc*1.22f,-11,11)*luc,dap);
            s.nghieng=Mathf.Lerp(s.nghieng,Mathf.Clamp(nghieng*1.24f,-17,17)*luc,dap*.77f);
            s.toc=Mathf.Lerp(s.toc,toc/14,dap*.59f);
            p.y=(.38f*tam+.19f*(mui+lai)+.12f*(phai+trai))*bao;
            s.t.SetPositionAndRotation(p,Quaternion.LookRotation(f)*Quaternion.Euler(-s.doc,0,s.nghieng));

            if(neo!=s.neo) {
                s.neo=neo;
                string mau=neo ? "#7dff9a" : "#ffb347";
                s.sang.SetColor("_BaseColor",Web.Mau(mau)*2);
                s.mo.SetColor("_BaseColor",Web.Mau(mau,.31f));
            }
            // Đèn vẫn đọc được khi máy quay ở trạm.
            float co=Mathf.Clamp(Vector3.Distance(p,sk.may.transform.position)*.021f,1,3.9f);
            s.den.localScale=new Vector3(.19f,.42f,.19f)*co;
            s.quang.localPosition=m.den+Vector3.up*(.21f*co);
            s.quang.localScale=Vector3.one*(co*(1.54f+.14f*Mathf.Sin(t*3.1f+k)));
            // Điểm sau lái trễ hơn thân tàu. Khi đổi hướng, bọt cũ còn ở phía ngoài khúc cua.
            var laiHienTai = p - f * m.dai;
            s.vetLai = dt <= 0 ? laiHienTai : Vector3.Lerp(s.vetLai, laiHienTai, 1 - Mathf.Exp(-dt * 1.35f));
            float lech = Mathf.Clamp(Vector3.Dot(s.vetLai - laiHienTai, r), -5f, 5f);
            dao.VetTau(k, new Vector4(p.x,p.z,f.x,f.z), new Vector4(m.dai,m.rong,s.toc,luc), lech);
        }
    }
}
