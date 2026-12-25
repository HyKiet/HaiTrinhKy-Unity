#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.IO;
namespace HTK {
 public partial class Game {
 const string flag="HTK.ReviewAtlas";
 [MenuItem("Tools/HTK/Atlas Before")] static void Before()=>Review("Truoc");
 [MenuItem("Tools/HTK/Atlas After")] static void After()=>Review("Sau");
 static void Review(string path){
 if(EditorApplication.isPlayingOrWillChangePlaymode)return;
 SessionState.SetString(flag,path);
 EditorApplication.EnterPlaymode();
 }
 static string dir;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void AtlasPrep(){
 dir=SessionState.GetString(flag,"");if(dir=="")return;
 PhienChoi.ThuMucThu=Path.GetFullPath("Temp/Atlas-"+System.Guid.NewGuid());Directory.CreateDirectory(PhienChoi.ThuMucThu);PhienChoi.VaoThang=null;
 dir="ArtSource/GiaoDien/"+dir+"/";Directory.CreateDirectory(dir);
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void AtlasGo(){
 if(string.IsNullOrEmpty(dir))return;
 SessionState.EraseString(flag);
 var g=Object.FindAnyObjectByType<Game>();g.StartCoroutine(g.Atlas());
 }
 static IEnumerator Snap(string name,float delay=.72f){
 yield return new WaitForSecondsRealtime(delay);
 yield return new WaitForEndOfFrame();
 var im=ScreenCapture.CaptureScreenshotAsTexture();
 File.WriteAllBytes(dir+name+".jpg",im.EncodeToJPG(95));Destroy(im);
 }
 IEnumerator Atlas(){
 yield return Snap("Menu",1.5f);HoSo();yield return Snap("HoSo");MoTieuDe();MoSo(0,true);yield return Snap("CaiDat");DongSo();
 choi=true;
 foreach(var id in new[]{"intro.flashlight","intro.compass","intro.sandtable","ch1.voyage","ch1.reef","ch1.map1838","ch1.thachThuc","ch1.lapLuan","ch1.phanDon","ch2.station","ch3.conveyor","ch3.stele1956","ch3.records","ch3.april1975","ch4.bulletin","ch4.legalChart","ch4.greenIsland","ch4.forum","outro.timeline","outro.summary","outro.pledge"}){
 RoiViec();lopTrang.Clear();td=TienDo.NhayToi(id);if(td==null){Debug.LogWarning(id);continue;}
 td.BatDau(id);NoiTienDo();var h=TaoHoatDong(id);h.g=this;h.def=ND.HoatDong(id);
 lopHud.parent.EnableInClassList("tram-48860",td.man=="ch2");
 sanKhau.Mo(h.San,h.Khi,NenMan(td.man));
 if(h.San==San.SaBan){sanKhau.MoLaBan(false);sanKhau.LamMoiSaBan(h.def["focus"].S,false);}
 Hd=h;h.Vao();
 yield return Snap(id,id=="ch2.station"?3.6f:1.1f);
 if(id=="ch3.conveyor"){MoSo();yield return Snap("So");DongSo();}
 }
 RoiViec();MoKetGame();yield return Snap("Ket");MoKhoTuLieu();yield return Snap("Kho");GiamDinh(0,0);yield return Snap("GiamDinh");
 SceneManager.sceneLoaded+=AtlasIsland;
 yield return SceneManager.LoadSceneAsync(CauNoi.Canh1B);
 }
 static void AtlasIsland(Scene scene,LoadSceneMode mode){
 SceneManager.sceneLoaded-=AtlasIsland;
 var g=Object.FindAnyObjectByType<IslandGame>();g.StartCoroutine(AtlasShots(g));
 }
 static IEnumerator AtlasShots(IslandGame g){
 try{
 yield return Snap("Dao",2);g.enabled=false;g.ui.ClearModal();g.ui.HudVisible(true);yield return Snap("DaoHUD");g.ui.Note(g.Content.NoteOf("trai"),()=>{});yield return Snap("GhiChep");g.ui.ClearModal();g.ui.Hammer(1,.26f,()=>{},()=>{},"Giữ",x=>{});yield return Snap("Coc");
 }finally{EditorApplication.ExitPlaymode();}
 }
 }
}
#endif
