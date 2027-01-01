using System.Collections.Generic;
using UnityEngine;
using static HTK.PhoiDa.CongDoan;

namespace HTK
{
    public partial class DungBia
    {
        readonly PhoiDa phoi = new();
        readonly List<Mesh> luoiDa = new();
        readonly List<Transform> manh = new();
        readonly List<(Transform vat, Vector3 toc, float luc)> vun = new();
        Transform biaCu, chuBia, banDuc, duc, mai;
        BuiVang buiDa;
        Mesh matDa;
        Vector3[] dinhDa;
        Color32[] mauDa;
        float[] hat;
        const float Mat = .18f;
        static Vector3 TrenBia(Vector2 q, float z = Mat) => new(-q.x,q.y,z);
        static readonly Color Sang = Web.Mau("#e9d9b8"), Sam = Web.Mau("#816f5e");

        Transform MauDa(string ten)
        {
            var mau = DatMau(ten,Vector3.zero);
            var pivot = new GameObject(ten).transform;
            pivot.SetParent(bia,false);
            mau.SetParent(pivot,false);
            return pivot;
        }

        Mesh LuoiDa(string ten, out Transform t)
        {
            var m = new Mesh { name = ten };
            luoiDa.Add(m);
            t = new GameObject(ten, typeof(MeshFilter), typeof(MeshRenderer)).transform;
            t.SetParent(bia,false);
            t.GetComponent<MeshFilter>().sharedMesh = m;
            t.GetComponent<MeshRenderer>().sharedMaterial = sk.vatLieu;
            return m;
        }

        void TaoPhoi()
        {
            biaCu = bia;
            biaCu.gameObject.SetActive(false);
            bia = new GameObject("PhoiBia1956").transform;
            bia.SetParent(sk.Tam,false);
            MauDa("Bia1956");
            chuBia = MauDa("ChuBia");
            chuBia.localPosition = Vector3.forward * .02f;
            banDuc = MauDa("BanDuc");
            duc = MauDa("DucDa");
            mai = MauDa("BanMai");
            foreach (var obj in new[] { chuBia,banDuc,duc,mai }) obj.gameObject.SetActive(false);
            buiDa = BuiVang.Tao(sk,sk.Tam,Web.Mau("#ffe5b7"),1.1f);
            var rng = new System.Random(1956);
            float So() => (float)rng.NextDouble();
            // Mép thô có các đỉnh chung để khép kín góc. Mỗi mảnh văng theo pháp tuyến cạnh.
            var ngoai = new Vector3[phoi.Vien.Count];
            for (int i = 0; i < ngoai.Length; i++)
            {
                var q = phoi.Vien[i];
                var huong = phoi.Vien[(i+1)%ngoai.Length] - phoi.Vien[(i+ngoai.Length-1)%ngoai.Length];
                ngoai[i] = TrenBia(q - Vector2.Perpendicular(huong).normalized*(.13f+.13f*So()),.13f+.11f*So());
            }
            for (int i = 0; i < ngoai.Length; i++)
            {
                int j = (i+1)%ngoai.Length;
                var a = TrenBia(phoi.Vien[i],.212f); var b = TrenBia(phoi.Vien[j],.212f);
                var c = ngoai[j]; var d = ngoai[i];
                var giua = (a+b+c+d)/4;
                var m = LuoiDa("DamDa",out var t);
                t.localPosition = giua;
                manh.Add(t);
                var v = new List<Vector3>(); var cl = new List<Color32>();
                void Tam(Vector3 x, Vector3 y, Vector3 z, Color mau)
                {
                    v.Add(x-giua); v.Add(y-giua); v.Add(z-giua);
                    cl.Add(mau); cl.Add(mau); cl.Add(mau);
                }
                Color Da() => Color.Lerp(Sam,Sang,So()*.55f);
                var dinh = giua + Vector3.forward*.045f;
                Tam(a,b,dinh,Da()); Tam(b,c,dinh,Da()); Tam(c,d,dinh,Da()); Tam(d,a,dinh,Da());
                var e = new Vector3(c.x,c.y,-.13f); var f = new Vector3(d.x,d.y,-.13f);
                var gocA = new Vector3(a.x,a.y,-.13f); var gocB = new Vector3(b.x,b.y,-.13f);
                Tam(d,c,e,Da()); Tam(d,e,f,Da()); Tam(a,d,f,Da()); Tam(a,f,gocA,Da());
                Tam(c,b,gocB,Da()); Tam(c,gocB,e,Da()); Tam(f,e,gocB,Sam); Tam(f,gocB,gocA,Sam);
                // Vạch phấn đứt nét nằm trên phần sẽ bị đục đi.
                var p = Vector3.Lerp(a,b,.08f); var q = Vector3.Lerp(a,b,.92f);
                var ra = Vector3.Cross(Vector3.forward,b-a).normalized*.019f + Vector3.forward*.022f;
                var phan = Web.Mau("#ffdd78");
                Tam(p,q,q+ra,phan); Tam(p,q+ra,p+ra,phan);
                int[] idx = new int[v.Count];
                for (int k = 0; k < idx.Length; k++) idx[k] = k;
                m.SetVertices(v); m.SetColors(cl); m.triangles = idx; m.RecalculateNormals();
            }
            matDa = LuoiDa("MatBia",out _);
            matDa.MarkDynamic();
            ChiaO(PhoiDa.Cot,PhoiDa.Hang);
            hat = new float[dinhDa.Length];
            for (int i = 0; i < hat.Length; i++) hat[i] = So();
            MatTho();
        }

        void ChiaO(int w, int h)
        {
            matDa.Clear();
            dinhDa = new Vector3[w*h];
            mauDa = new Color32[w*h];
            int[] chiSo = new int[6*(w-1)*(h-1)];
            int k = 0;
            for (int y = 0; y < h-1; y++)
            for (int x = 0; x < w-1; x++)
            {
                int i = y*w+x;
                chiSo[k++] = i; chiSo[k++] = i+w; chiSo[k++] = i+1;
                chiSo[k++] = i+1; chiSo[k++] = i+w; chiSo[k++] = i+w+1;
            }
            matDa.vertices = dinhDa;
            matDa.triangles = chiSo;
        }

        void CapNhatDa()
        {
            matDa.vertices = dinhDa;
            matDa.colors32 = mauDa;
            matDa.RecalculateNormals();
            // ChiaO gán tam giác khi đỉnh còn ở gốc. Máy cận cảnh chỉ nhìn thấy dải số.
            matDa.RecalculateBounds();
        }

        void MatTho()
        {
            for (int i = 0; i < dinhDa.Length; i++)
            {
                var q = PhoiDa.O(i);
                float n = hat[i], min = phoi.Min[i];
                float ven = Mathf.PerlinNoise(q.x*4+5,q.y*5+3);
                n=n*.62f+ven*.38f;
                dinhDa[i] = TrenBia(q,Mat + (.008f+.033f*n)*(1-min));
                mauDa[i] = Color.Lerp(Sam,Sang,(min + (.11f+.26f*n)*(1-min))*(.95f+.05f*ven));
            }
            CapNhatDa();
        }

        // Lưới mịn tập trung ở dải năm. Tính trước điểm gần nét nhất để chỉ hạ đúng phần đã khắc.
        const int RongNet = 161, CaoNet = 83;
        readonly List<(int i, int net, float sau)> ranh = new();
        void KeNet()
        {
            ChiaO(RongNet,CaoNet);
            for (int i = 0; i < dinhDa.Length; i++)
            {
                int y = i/RongNet;
                float cao = y == 0 ? -.25f : y == CaoNet-1 ? 1.9375f : .66f + (y-1)/160f;
                var q = new Vector2(i%RongNet / 160f - .5f,cao);
                dinhDa[i] = TrenBia(q);
                mauDa[i] = Sang;
            }
            // Chỉ xét các đỉnh trong phạm vi 4 ô quanh mỗi mẫu của nét.
            var gan = new float[dinhDa.Length];
            var net = new int[dinhDa.Length];
            System.Array.Fill(gan,.022f*.022f);
            for (int k = 0; k < phoi.Net.Count; k++)
            {
                var p = phoi.Net[k];
                int x = Mathf.RoundToInt((p.x+.5f)*160);
                int y = Mathf.RoundToInt((p.y-.66f)*160)+1;
                for (int j = y-4; j <= y+4; j++)
                for (int u = x-4; u <= x+4; u++)
                {
                    int i = j*RongNet+u;
                    float d = (dinhDa[i]-TrenBia(p)).sqrMagnitude;
                    if (d >= gan[i]) continue;
                    gan[i] = d;
                    net[i] = k;
                }
            }
            for (int i = 0; i < gan.Length; i++)
                if (gan[i] < .022f*.022f) ranh.Add((i,net[i],1-Mathf.Sqrt(gan[i])/.022f));
            chuBia.gameObject.SetActive(true);
        }

        void HaNet()
        {
            var muc = Web.Mau("#49281e"); var phan = Web.Mau("#cf761e");
            Color vienSang=Web.Mau("#b99670"), vienToi=Web.Mau("#825638");
            foreach (var (i,net,sau) in ranh)
            {
                bool da = phoi.Khac[net];
                dinhDa[i].z = Mat - (da ? .026f*sau : 0);
                // Vát hai mép rãnh, một bên hứng nắng và một bên chìm trong bóng.
                float canh = dinhDa[i].x+phoi.Net[net].x;
                var toi=Color.Lerp(canh<0 ? vienSang : vienToi,muc,sau*1.8f);
                mauDa[i]=Color.Lerp(Sang,da ? toi : phan,sau*(da ? 6 : 2));
            }
            CapNhatDa();
        }

        void TachManh()
        {
            for (int i = 0; i < manh.Count; i++)
            {
                var t = manh[i];
                if (!t || !phoi.Tach[i]) continue;
                var q = phoi.Canh(i);
                var huong = (t.localPosition - TrenBia(q,t.localPosition.z)).normalized;
                var vang = huong*(1.18f+.41f*Mathf.Sin(i*7.6f)) + Vector3.forward*(1.2f+.25f*Mathf.Cos(i*4));
                vun.Add((t,vang,Time.time));
                manh[i] = null;
                buiDa.Phun(t.position,11,.075f,Vector3.up*.34f,.52f,.017f,.38f,-2);
            }
        }

        void VangDa(float dt)
        {
            for (int i = vun.Count-1; i >= 0; i--)
            {
                var (t,v,luc) = vun[i];
                if (v == Vector3.zero) continue;
                float a = Mathf.Clamp01((Time.time-luc)/.48f);
                v.z -= 9.8f*dt;
                var q = t.localPosition + v*dt;
                float matBan=-.148f+.038f*Mathf.Abs(Mathf.Sin(i*3.1f));
                if (q.z < matBan)
                {
                    q.z = matBan;
                    if(v.z < -1.8f)
                        buiDa.Phun(bia.TransformPoint(q),4,.033f,Vector3.up*.15f,.18f,.009f,.42f,-.55f);
                    v = Mathf.Abs(v.z) < .95f ? Vector3.zero :
                        new Vector3(v.x*.43f,v.y*.43f,-v.z*.34f);
                }
                t.localPosition = q;
                t.Rotate((240+i*7)*dt,120*dt,(i%2==0 ? 270 : -260)*dt);
                t.localScale = Vector3.one*Mathf.Lerp(1,.24f,a);
                vun[i] = (t,v,luc);
            }
        }
    }
}
