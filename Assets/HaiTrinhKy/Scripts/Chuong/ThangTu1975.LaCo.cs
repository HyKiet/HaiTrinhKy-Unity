using UnityEngine;

namespace HTK
{
    public partial class ThangTu1975
    {
        const int DocCo=16, NgangCo=32;
        Material troiChieu, vai;
        Mesh laCo;
        Vector3[] dinhCo;
        Transform canhChieu;

        MocMay[] HoangHon(float luc)
        {
            // Trường quay tách khỏi sa bàn, không thay ánh sáng của chương sau.
            canhChieu=new GameObject("BienChieu").transform;
            canhChieu.SetParent(sk.Tam,false);
            var p=canhChieu.position=Vector3.up*96;
            var cot=Object.Instantiate(Resources.Load<GameObject>("VanKho/CotCo3"),canhChieu,false);
            foreach(var r in cot.GetComponentsInChildren<MeshRenderer>())r.sharedMaterial=sk.vatLieu;
            var shader=Resources.Load<Shader>("HTKHoangHon3");
            troiChieu=new Material(shader);
            vai=new Material(shader);
            vai.SetFloat("_Vai",1);
            Transform Tao(string ten,Mesh m,Material vl)
            {
                var o=new GameObject(ten,typeof(MeshRenderer),typeof(MeshFilter));
                o.transform.SetParent(canhChieu,false);
                o.GetComponent<MeshFilter>().sharedMesh=m;
                var h=o.GetComponent<MeshRenderer>();
                h.sharedMaterial=vl;
                h.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                return o.transform;
            }
            var nen=Tao("Chieu",Hinh.Tam,troiChieu);
            nen.localPosition=new Vector3(0,3,19);
            nen.localScale=new Vector3(100,60,1);
            dinhCo=new Vector3[(DocCo+1)*(NgangCo+1)];
            var uv=new Vector2[dinhCo.Length];
            var tam=new int[DocCo*NgangCo*6];
            int k=0;
            for(int y=0;y<=DocCo;y++)
            for(int x=0;x<=NgangCo;x++)
            {
                int i=y*(NgangCo+1)+x;
                uv[i]=new Vector2((float)x/NgangCo,(float)y/DocCo);
                if(x==0 || y==0)continue;
                int j=i-NgangCo-1;
                tam[k++]=j-1;tam[k++]=i-1;tam[k++]=i;
                tam[k++]=j-1;tam[k++]=i;tam[k++]=j;
            }
            laCo=new Mesh{name="LaCoThangTu"};
            laCo.MarkDynamic();
            laCo.vertices=dinhCo;
            laCo.uv=uv;
            laCo.triangles=tam;
            Tao("Co",laCo,vai);
            GiangCo(0);
            canhChieu.gameObject.SetActive(false);
            return new[]{
                new MocMay(luc,p+new Vector3(.9f,2.99f,-3.72f),p+new Vector3(.62f,3.25f,0),33),
                new MocMay(luc+2.8f,p+new Vector3(.24f,3.29f,-4.54f),p+new Vector3(.68f,3.16f,0),34),
                new MocMay(luc+6.4f,p+new Vector3(.55f,3.74f,-6.42f),p+new Vector3(.73f,2.93f,0),37)
            };
        }
        void GiangCo(float t)
        {
            for(int y=0;y<=DocCo;y++)
            for(int x=0;x<=NgangCo;x++)
            {
                float u=(float)x/NgangCo,v=(float)y/DocCo;
                float a=8.7f*u-4.6f*t+v*.55f;
                float z=(.107f*Mathf.Sin(a)+.038f*Mathf.Sin(2.1f*a+v))*u;
                dinhCo[y*(NgangCo+1)+x]=new Vector3(.046f+1.77f*u,
                    2.71f+v*1.18f-u*(.08f+.065f*Mathf.Cos(a)),z);
            }
            laCo.vertices=dinhCo;
            laCo.RecalculateNormals();
            laCo.RecalculateBounds();
        }
        void DonCo()
        {
            if(laCo)Object.Destroy(laCo);
            if(vai)Object.Destroy(vai);
            if(troiChieu)Object.Destroy(troiChieu);
            if(canhChieu)Object.Destroy(canhChieu.gameObject);
        }
    }
}
