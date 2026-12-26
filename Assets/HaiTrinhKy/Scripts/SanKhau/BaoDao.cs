using UnityEngine;
using UnityEngine.Rendering;

namespace HTK
{
    public partial class SanKhau
    {
        // Một lưới tĩnh cho toàn bộ vệt mưa. UV.x là cạnh, UV.y là đầu/đuôi.
        Mesh muaDao;
        Material hatMua;
        Vector2 troiMua;
        int soHat;
        bool trongBao;
        float henSet, lucSet, treSam;
        Vector4 viTriSet;
        readonly System.Random rngBao = new System.Random(48860);
        float NgauNhien() => (float)rngBao.NextDouble();

        void OnDestroy()
        {
            TamBong(170);
            if (muaDao) Destroy(muaDao);
            if (hatMua) Destroy(hatMua);
        }

        void TaoHatMua(int n)
        {
            if (!hatMua)
                hatMua = new Material(Resources.Load<Shader>("HTKMuaDao"));
            if (muaDao) Destroy(muaDao);
            muaDao=TaoLuoiMua(n);
            soHat=n;
        }

        internal static Mesh TaoLuoiMua(int n)
        {
            var rng = new System.Random(937);
            var v = new Vector3[n*4];
            var uv = new Vector2[n*4];
            var tri = new int[n*6];
            for (int j=0; j<n; j++)
            {
                var seed = new Vector3((float)rng.NextDouble(),(float)rng.NextDouble(),(float)rng.NextDouble());
                int i = j*4, k=j*6;
                for (int u=0; u<4; u++) {
                    v[i+u]=seed;
                    uv[i+u]=new Vector2((u&1)*2-1,u/2);
                }
                tri[k]=i; tri[k+1]=tri[k+4]=i+1;
                tri[k+2]=tri[k+3]=i+2; tri[k+5]=i+3;
            }
            var muaDao = new Mesh { name="Mua48860", vertices=v, uv=uv, triangles=tri,
                bounds=new Bounds(Vector3.zero,Vector3.one*128) };
            muaDao.UploadMeshData(true);
            return muaDao;
        }

        void VeMuaDao()
        {
            float t=Time.time, dt=Time.deltaTime, bao=dao.CuongDoBao;
            if (!trongBao) {
                trongBao=true;
                henSet=t+3.5f; lucSet=-100; treSam=-1;
            }
            int n=CaiDat.DoHoa==0 ? 1250 : 3200;
            if (soHat!=n) TaoHatMua(n);
            var cam=may.transform;
            Vector3 gio=dao.HuongThoi;
            troiMua += new Vector2(gio.x,gio.z)*((6+6*dao.GioHinh)*dt);
            troiMua.x=Mathf.Repeat(troiMua.x,48);
            troiMua.y=Mathf.Repeat(troiMua.y,48);
            if (t>=henSet && bao>.72f)
            {
                // Sét cố định trên đường chân trời trong suốt một lần phóng điện.
                var huong=Vector3.ProjectOnPlane(cam.forward,Vector3.up).normalized;
                if (huong.sqrMagnitude<.1f) huong=Vector3.forward;
                huong=Quaternion.AngleAxis((NgauNhien()<.5f?-1:1)*(18+NgauNhien()*14),Vector3.up)*huong;
                viTriSet=new Vector4(huong.x,huong.z,NgauNhien()*57,NgauNhien());
                henSet=t+5.6f+NgauNhien()*4.8f;
                lucSet=t;
                treSam=t+.48f+viTriSet.w*.93f;
            }
            if (treSam>=0 && t>=treSam) {
                treSam=-1;
                am.Sfx("thunder", (.88f-.29f*viTriSet.w)*bao);
            }
            float age=t-lucSet;
            Chop=bao*Mathf.SmoothStep(0,1,age/.044f)*Mathf.Exp(-age*4.75f)*1.22f;
            if (Chop<.003f) Chop=0;
            Shader.SetGlobalVector("_HTKSet",viTriSet);
            Shader.SetGlobalFloat("_HTKChop",Chop);
            if (Chop>0) ApAmb(Chop*.39f);
            hatMua.SetVector("_Dich",new Vector4(troiMua.x,troiMua.y,n<2000?1.22f:1,0));
            var rp=new RenderParams(hatMua) {worldBounds=new Bounds(cam.position,Vector3.one*128),
                camera=may.Cam, shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false};
            Graphics.RenderMesh(rp,muaDao,0,Matrix4x4.identity);
        }
    }

    public partial class DaoTram
    {
        public float CuongDoBao {get;private set;}
        public float GioHinh {get;private set;}
        Mesh luoiBien, bienGoc;
        MeshFilter locBien;
        int mucBien;
        static readonly int[] ViTriTau = {Shader.PropertyToID("_Tau0"),Shader.PropertyToID("_Tau1"),Shader.PropertyToID("_Tau2")};
        static readonly int[] KichCoTau = {Shader.PropertyToID("_Co0"),Shader.PropertyToID("_Co1"),Shader.PropertyToID("_Co2")};

        static readonly int LechLai = Shader.PropertyToID("_LechLai");
        Vector4 lechLai;

        public void VetTau(int k, Vector4 viTri, Vector4 kichCo, float lech)
        {
            nuoc.SetVector(ViTriTau[k],viTri);
            nuoc.SetVector(KichCoTau[k],kichCo);
            lechLai[k] = lech;
            if (k == ViTriTau.Length - 1) nuoc.SetVector(LechLai, lechLai);
        }

        void XoaVetTau()
        {
            if(nuoc) foreach(int id in KichCoTau) nuoc.SetVector(id,Vector4.zero);
        }

        void SongDao(float bao)
        {
            if (!locBien) {
                locBien=matBien.GetComponent<MeshFilter>();
                bienGoc=locBien.sharedMesh;
            }
            if (bao<=0) {
                if (locBien.sharedMesh==luoiBien) locBien.sharedMesh=bienGoc;
                return;
            }
            int n=CaiDat.DoHoa==0 ? 96 : 152;
            if (mucBien!=n) {
                if(luoiBien) Destroy(luoiBien);
                mucBien=n;
                luoiBien=LuoiSong(n,matBien.lossyScale);
            }
            if(locBien.sharedMesh!=luoiBien) locBien.sharedMesh=luoiBien;
        }

        internal static Mesh LuoiSong(int n,Vector3 s)
        {
            // Giữ lưới dày đến hết tuyến tàu, thưa dần ra chân trời. Giữ nguyên kích thước mặt biển cũ.
            int w=n+1;
            var pts=new Vector3[w*w];
            var idx=new int[n*n*6];
            float Met(int i,float scale) {
                float u=2f*i/n-1, a=Mathf.Abs(u);
                if (a>.9999f) return Mathf.Sign(u)*5;
                return Mathf.Sign(u)*(a*165+Mathf.Pow(a,24)*130)/Mathf.Abs(scale);
            }
            for(int z=0;z<=n;z++) for(int x=0;x<=n;x++) {
                int i=z*w+x,k=(z*n+x)*6;
                pts[i]=new Vector3(Met(x,s.x),0,Met(z,s.z));
                if (x==n || z==n) continue;
                idx[k]=i; idx[k+1]=idx[k+3]=i+w;
                idx[k+2]=idx[k+5]=i+1; idx[k+4]=i+w+1;
            }
            var luoiBien=new Mesh {name="Song48860",vertices=pts,triangles=idx,
                bounds=new Bounds(Vector3.zero,new Vector3(10,4,10))};
            luoiBien.UploadMeshData(true);
            return luoiBien;
        }
    }
}
