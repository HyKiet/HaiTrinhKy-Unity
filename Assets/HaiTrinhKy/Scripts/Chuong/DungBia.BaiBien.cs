using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    public partial class DungBia
    {
        readonly List<(Transform cay, Quaternion goc, float gocGio)> hangCay = new();
        readonly Transform[] haiAu = new Transform[6];
        readonly Transform[] dauChan = new Transform[26];
        readonly List<Vector3> boCat = new();
        int ngon, lanBot;
        float dotSong;
        Vector3 chanCu;
        MeshCollider bai;
        BuiVang botBo;
        Material mauChan, mauChim;

        Mesh deGiay;

        static Mesh TaoDeGiay()
        {
            // Mũi và gót tách nhau, rìa mờ để bám màu cát.
            var v=new List<Vector3>();
            var m=new List<Color32>();
            var id=new List<int>();
            void Vet(float tam,float rong,float dai)
            {
                int g=v.Count;
                v.Add(Vector3.forward*tam);
                m.Add(new Color32(255,255,255,180));
                for(int i=0;i<16;i++)
                {
                    float a=i*Mathf.PI/8;
                    float x=Mathf.Cos(a),z=Mathf.Sin(a);
                    v.Add(new Vector3(rong*Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.68f),0,
                        tam+dai*Mathf.Sign(z)*Mathf.Pow(Mathf.Abs(z),.68f)));
                    m.Add(new Color32(255,255,255,90));
                    id.Add(g);id.Add(g+1+(i+1)%16);id.Add(g+1+i);
                }
            }
            Vet(.42f,.92f,.55f);
            Vet(-.59f,.78f,.34f);
            var mesh=new Mesh{name="VetGiay"};
            mesh.SetVertices(v);mesh.SetColors(m);mesh.SetTriangles(id,0);
            mesh.RecalculateNormals();
            return mesh;
        }

        void BaiBien(MeshCollider cat,Vector3 benDo)
        {
            bai=cat;
            chanCu=benDo;
            botBo=BuiVang.Tao(sk,sk.Tam,Web.Mau("#cffcf1"),1.3f);
            mauChan=new Material(sk.vatSang);
            mauChan.SetColor("_BaseColor",Web.Mau("#624a32"));
            mauChan.SetFloat("_ZWrite",0);
            mauChan.SetFloat("_Src",(float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mauChan.SetFloat("_Dst",(float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mauChan.renderQueue=3000;
            deGiay=TaoDeGiay();
            mauChim=new Material(sk.vatSang);
            mauChim.SetColor("_BaseColor",Web.Mau("#fff6d8"));
            Transform Tao(string ten,Mesh mesh,Material m)
            {
                var o=new GameObject(ten,typeof(MeshRenderer),typeof(MeshFilter));
                o.transform.SetParent(sk.Tam,false);
                o.GetComponent<MeshRenderer>().sharedMaterial=m;
                o.GetComponent<MeshFilter>().sharedMesh=mesh;
                return o.transform;
            }
            for(int i=0;i<haiAu.Length;i++) haiAu[i]=Tao("HaiAu",Hinh.HaiAu,mauChim);
            for(int i=0;i<dauChan.Length;i++)
            {
                var t=dauChan[i]=Tao("DauChan",deGiay,mauChan);
                t.localScale=Vector3.zero;
            }
            // Tìm mép nước bằng lưới thật, kể cả đoạn bãi cong ở hai bên bến.
            for(int i=-30;i<=30;i++)
            {
                float x=benDo.x+i*.92f;
                for(float z=benDo.z-14;z<benDo.z+25;z+=.35f)
                {
                    if(!cat.Raycast(new Ray(new Vector3(x,6,z),Vector3.down),out var h,9) || h.point.y<0) continue;
                    boCat.Add(h.point);
                    if(i%3==0)
                    {
                        var r=DatMau("SanHo3",Web.T3(new Vector3(x,-.94f,z-2.6f-1.8f*Mathf.Cos(i))),i*54);
                        r.localScale*=.95f;
                    }
                    break;
                }
            }
        }

        void GioBien(float dt)
        {
            if(dt<=0)return;
            float t=Time.time;
            foreach(var (cay,goc,a) in hangCay)
            {
                float gio = Mathf.Sin(t*1.95f+a)+.4f*Mathf.Sin(t*4.4f+a);
                cay.rotation=Quaternion.Euler(.7f*gio,0,1.45f*gio)*goc;
            }
            for(int i=0;i<haiAu.Length;i++)
            {
                float a=t*.23f+i*.47f;
                var h=haiAu[i];
                h.position=new Vector3(19*Mathf.Sin(a)-3,5.1f+i*.53f+Mathf.Cos(2*a),-28+13*Mathf.Cos(a));
                h.rotation=Quaternion.LookRotation(new Vector3(19*Mathf.Cos(a),0,-13*Mathf.Sin(a)))*
                    Quaternion.Euler(0,0,14*Mathf.Sin(a));
                h.localScale=new Vector3(.49f,.8f*Mathf.Sin(t*7+i),.61f);
            }
            if(t>=dotSong && boCat.Count>0)
            {
                dotSong=t+.07f;
                for(int i=0;i<12;i++)
                {
                    var q=boCat[lanBot++%boCat.Count];
                    float phase=Mathf.Sin(t*2.5f+q.x*.27f);
                    if(phase<-.12f)continue;
                    q.z+=phase*.48f-.56f;
                    q.y=.035f;
                    botBo.Phun(q,6,.43f,new Vector3(.12f,.32f,.92f),.22f,.064f,.67f,-1.3f);
                }
            }
            var p=nguoi.transform.position;
            float d=(p-chanCu).sqrMagnitude;
            if(!DiDuoc || d>4){chanCu=p;return;}
            if(d<.25f)return;
            chanCu=p;
            var buoc=p+nguoi.transform.right*(ngon%2==0 ? -.12f : .12f);
            if(!bai.Raycast(new Ray(buoc+Vector3.up,Vector3.down),out var cham,2))return;
            var vet=dauChan[ngon++%dauChan.Length];
            vet.SetPositionAndRotation(cham.point+cham.normal*.006f,
                Quaternion.LookRotation(Vector3.ProjectOnPlane(nguoi.transform.forward,cham.normal),cham.normal));
            vet.localScale=new Vector3(.072f,1,.154f);
        }

        void NgoiCheo(Rig rig)
        {
            float nhip=Mathf.Sin(phaCheo);
            rig.Set("Spine",.12f+.18f*nhip);
            rig.Set("Head",-.07f-.1f*nhip);
            for(int i=0;i<2;i++)
            {
                float s=i==0 ? -1 : 1;
                string benTay=i==0 ? "L" : "R";
                rig.Set("Thigh"+benTay,-1.59f,0,.09f*s);
                rig.Set("Shin"+benTay,1.15f);
                var tay=cheo[i].TransformPoint(.60f,0,0);
                rig.Voi(benTay,tay,xuong.TransformDirection(s,-.65f,-.32f));
                // Khi khuỷu đã duỗi hết, cán trượt theo bàn tay thay vì kéo dài cánh tay.
                var tayNguoi=rig.Bone(i==0 ? "HandL" : "HandR");
                if(tayNguoi) cheo[i].position+=tayNguoi.position-tay;
            }
        }
    }
}
