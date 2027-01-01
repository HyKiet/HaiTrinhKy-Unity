using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    public partial class BangChuyen
    {
        Mesh vetNang;
        Material tia;
        void ChieuQuaCua()
        {
            var v=new List<Vector3>();
            var cl=new List<Color32>();
            var id=new List<int>();
            Color32 Anh(byte a) => new(255,212,138,a);
            void Dai(Vector3 a,Vector3 b,Vector3 rong,byte dau,byte cuoi)
            {
                int k=v.Count;
                v.Add(a-rong); v.Add(a+rong); v.Add(b-rong); v.Add(b+rong);
                cl.Add(Anh(dau)); cl.Add(Anh(dau)); cl.Add(Anh(cuoi)); cl.Add(Anh(cuoi));
                id.AddRange(new[]{k,k+1,k+2,k+2,k+1,k+3});
            }
            foreach(int ben in new[]{-1,1})
            for(int i=0;i<4;i++)
            {
                var tren=new Vector3(ben*(3.89f+i*.56f),3.97f,4.25f);
                var duoi=tren+new Vector3(-ben*2.15f,-3.94f,-4.45f);
                for(int m=1;m<=5;m++)
                    Dai(tren,duoi,Vector3.right*(.16f+m*.027f),7,0);
                for(int j=0;j<3;j++)
                {
                    var p=duoi+new Vector3(ben*.53f,0,1.12f)*j;
                    Dai(p,p+new Vector3(ben*.48f,0,1.02f),Vector3.right*.237f,31,57);
                }
            }
            vetNang=new Mesh{name="NangCuaSo"};
            vetNang.SetVertices(v);vetNang.SetColors(cl);vetNang.SetTriangles(id,0);
            vetNang.RecalculateNormals();
            tia=new Material(sk.vatSang){renderQueue=3010};
            tia.SetFloat("_ZWrite",0);
            tia.SetFloat("_Src",(float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            tia.SetFloat("_Dst",(float)UnityEngine.Rendering.BlendMode.One);
            var o=new GameObject("NangXien",typeof(MeshFilter),typeof(MeshRenderer));
            o.transform.SetParent(sk.Tam,false);
            o.GetComponent<MeshFilter>().sharedMesh=vetNang;
            o.GetComponent<MeshRenderer>().sharedMaterial=tia;
        }
    }
}
