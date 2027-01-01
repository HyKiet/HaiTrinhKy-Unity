using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    public partial class HoSo6173
    {
        readonly LineRenderer[] chiDo=new LineRenderer[4];
        Mesh diaHinh;
        VisualElement phieu, matSau;
        float lat;
        bool xemSau;

        void LatGiay(float dt)
        {
            float toi=xemSau ? 1 : 0;
            if(lat==toi)return;
            lat=Mathf.MoveTowards(lat,toi,dt*2.3f);
            float k=Mathf.Cos(lat*Mathf.PI);
            U.Hien(phieu,k>=0);
            U.Hien(matSau,k<0);
            var e=k>=0 ? phieu : matSau;
            e.style.scale=new Scale(new Vector3(Mathf.Max(.012f,Mathf.Abs(k)),1+.06f*Mathf.Sin(lat*Mathf.PI),1));
        }

        void DayDo(int n,Vector2 tu,Vector2 den,bool hien)
        {
            for(int j=0;j<2;j++)
            {
                int i=n*2+j;
                var l=chiDo[i];
                if(!hien) { if(l) l.enabled=false; continue; }
                if(!l)
                {
                    var o=new GameObject("ChiDo");
                    o.transform.SetParent(sk.Tam,false);
                    l=chiDo[i]=o.AddComponent<LineRenderer>();
                    l.sharedMaterial=sk.vatSang;
                    l.positionCount=19;
                    l.numCapVertices=4;
                    l.startWidth=l.endWidth=j==0 ? .024f : .017f;
                    l.startColor=l.endColor=Web.Mau(j==0 ? "#361d19" : "#ed4925");
                }
                l.enabled=true;
                for(int k=0;k<19;k++)
                {
                    float u=k/18f;
                    float day=4*u*(1-u);
                    var q=Vector2.Lerp(tu,den,u)+Vector2.up*(day*18);
                    if(j==0)q+=new Vector2(2,4+day*4);
                    l.SetPosition(k,TrenBan(bangDay.LocalToWorld(q),j==0 ? .032f : .076f+.042f*day));
                }
            }
        }

        // Lấy màu từ chính bản đồ 1838. Phần nổi là hiệu ứng giấy dập,
        // không phải số đo độ cao. Giữ mốc và đường bờ đúng theo tờ gốc.
        Mesh DiaHinh(Texture ban)
        {
            const int w=144,h=94;
            var rt=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32);
            var cu=RenderTexture.active;
            var anh=new Texture2D(w,h,TextureFormat.RGBA32,false);
            Color32[] pix;
            try
            {
                Graphics.Blit(ban,rt);
                RenderTexture.active=rt;
                anh.ReadPixels(new Rect(0,0,w,h),0,0);
                pix=anh.GetPixels32();
            }
            finally
            {
                RenderTexture.active=cu;
                RenderTexture.ReleaseTemporary(rt);
                Object.Destroy(anh);
            }
            var v=new Vector3[w*h];
            var uv=new Vector2[w*h];
            var mau=new Color32[w*h];
            var tam=new int[(w-1)*(h-1)*6];
            int n=0;
            for(int y=0;y<h;y++)
            for(int x=0;x<w;x++)
            {
                int i=y*w+x;
                var p=pix[i];
                var q=uv[i]=new Vector2(x/(w-1f),y/(h-1f));
                float cao=Mathf.InverseLerp(4,48,p.r-p.b)*(.38f+.62f*Mathf.PerlinNoise(x*.22f,y*.21f));
                v[i]=new Vector3(q.x-.5f,q.y-.5f,-.043f*cao);
                float sang=i>w ? Mathf.Clamp01(.98f+(v[i-w].z-v[i].z)*8) : 1;
                mau[i]=new Color(sang,sang,sang,1);
                if(x==0 || y==0)continue;
                tam[n++]=i-w-1; tam[n++]=i-1; tam[n++]=i;
                tam[n++]=i-w-1; tam[n++]=i; tam[n++]=i-w;
            }
            var m=new Mesh{name="BanDoNoi1838",vertices=v,uv=uv,colors32=mau,triangles=tam};
            m.RecalculateNormals();
            return m;
        }
    }
}
