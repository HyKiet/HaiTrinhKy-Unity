#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
namespace HTK
{
    public partial class Game
    {
        public void TestGio(DemBao bao)
        {
            StopAllCoroutines();
            RoiViec();
            bao.def=ND.HoatDong("ch2.storm");
            LopViec.RemoveFromClassList("dang-noi");
            Hd=bao;
            enabled=false;
            foreach(var layer in LopViec.parent.Children())
                if(layer!=LopViec) layer.style.display=DisplayStyle.None;
        }
    }
    public partial class DemBao
    {
        const string TestBao="HTK.XemHuongBao";
        [MenuItem("Tools/HTK/Review storm directions")]
        static void ThuGio()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="Ch2_Tram48860")
                throw new System.InvalidOperationException();
            SessionState.SetBool(TestBao,true);
            EditorApplication.EnterPlaymode();
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void ChayThu()
        {
            if(!SessionState.GetBool(TestBao,false)) return;
            SessionState.EraseBool(TestBao);
            var game=Object.FindAnyObjectByType<Game>();
            var bao=new DemBao {g=game};
            game.sanKhau.StartCoroutine(bao.ChupGio());
        }
        IEnumerator ChupGio()
        {
            const string dir="ArtSource/Ch2/ThoiTiet/";
            Directory.CreateDirectory(dir);
            void Anh(string ma)=>ScreenCapture.CaptureScreenshot(Path.GetFullPath(dir+ma+".png"));
            try {
                yield return new WaitForSecondsRealtime(3);
                g.TestGio(this);
                sk.Mo(San.TramBao,"baoDao");
                MoTram(true);
                sk.mo.enabled=false;
                Time.timeScale=1;
                nha=Cho(tram["Tram"]); banhDa=tram["BanhDa"]; chen=tram["ChenGio"]; chong=tram["ChongChong"];
                gocMay=tram["MayPhat"].position;gocCot=tram["CotSong"].position;gocCotQ=tram["CotSong"].rotation;
                DungTauVaDen();
                dao.nguoi.rig.them=Dang;
                File.WriteAllText(dir+"DoGio.txt","");
                for(i=0;i<3;i++) {
                    var v=Vong(i);
                    string gio=v["gio"].S;
                    Lop.Clear();banDo=null;
                    phuong=Do(gio);dao.phuongGio=phuong;
                    p=P.RaVuon;DocGio();
                    IEnumerator Cho(float n) {
                        float until=Time.time+n;
                        while(Time.time<until) {
                            Ve(Time.deltaTime);
                            yield return null;
                        }
                    }
                    yield return Cho(1.35f);
                    if(hienXoay>.01f) throw new System.Exception("Lộ hướng bão trước khi trả lời");
                    if(i==0) { Anh("DongHo"); yield return Cho(.14f); }
                    foreach(var (ma,cap,n) in nut)
                        if(ma==v[cap ? "ma":"gio"].S)ChonGio(ma,cap,n);
                    if(!capXong || !huongXong) throw new System.Exception("DoGio");
                    VaoXoay();
                    yield return Cho(1.45f);
                    if(i==0) { Anh("LuongGio"); yield return Cho(.14f); }
                    dao.nguoi.Quay(Quaternion.LookRotation(DaoTram.HuongLa(Do(gio)+180)));
                    KhungXoay(.36f);
                    if(p!=P.TamBao) throw new System.Exception("Xoay");
                    HoiTam(v,gio);
                    ChonTam(TamBao(gio),null);
                    if(banDo.tam!=Do(TamBao(gio))) throw new System.Exception("TamBao");
                    yield return Cho(1.07f);
                    if(i==2) { Anh("BanDo"); yield return Cho(.14f); }
                    Lop.Clear();
                    LiaTam(Web.T3(dao.ChoNguoi),Web.T3(DaoTram.HuongLa(banDo.tam)));
                    yield return Cho(2.42f);
                    Anh("Tam"+i);
                    float lech=Vector3.Angle(Vector3.ProjectOnPlane(sk.may.transform.forward,Vector3.up),huongTam);
                    if(lech>2 || hienXoay<.95f) throw new System.Exception("Máy quay lệch hướng bão");
                    File.AppendAllText(dir+"DoGio.txt",$"{gio} -> {TamBao(gio)}   Sai số phương vị {lech:F2}°   Độ hiện {hienXoay:P1}\n");
                    yield return Cho(.43f);
                    p=P.Phim;
                    yield return Cho(.65f);
                }
                Roi();
                File.AppendAllText(dir+"DoGio.txt","Done");
            } finally { EditorApplication.ExitPlaymode(); }
        }
    }
}
#endif
