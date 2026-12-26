#if UNITY_EDITOR
using UnityEditor;
using UnityEngine.UIElements;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.IO;
namespace HTK {
 public partial class Game {
 const string flag="HTK.ReviewAtlas";
 [MenuItem("Tools/HTK/Atlas Before")] static void Before()=>Review("Truoc");
 [MenuItem("Tools/HTK/Atlas After")] static void After()=>Review("Sau");
 [MenuItem("Tools/HTK/Atlas Responsive")] static void Responsive()=>Review("Responsive");
 [MenuItem("Tools/HTK/Atlas Hai Do")] static void VoyageReview()=>Review("HaiDo");
 [MenuItem("Tools/HTK/Atlas Tram")] static void ReviewTram()=>Review("Tram");
 [MenuItem("Tools/HTK/Atlas Song tin")] static void ReviewSongTin()=>Review("SongTin");
 static bool CheckLayout => dir.EndsWith("/Responsive/");
 static void Review(string path){
 if(EditorApplication.isPlayingOrWillChangePlaymode)return;
 if(SceneManager.GetActiveScene().name!="Game"){Debug.LogWarning("Mở cảnh Game để chụp đủ các chương.");return;}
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
 var g=Object.FindAnyObjectByType<Game>();if(!g){EditorApplication.ExitPlaymode();return;}if(CheckLayout || dir.EndsWith("/Tram/") || dir.EndsWith("/HaiDo/")) File.WriteAllText(dir+"layout.tsv","screen\tview\tpanel\tissues\n");g.StartCoroutine(g.Atlas());
 }
 static IEnumerator Snap(string name,float delay=.72f){
 yield return new WaitForSecondsRealtime(delay);
 yield return new WaitForEndOfFrame();
 var im=ScreenCapture.CaptureScreenshotAsTexture();
 File.WriteAllBytes(dir+name+".jpg",im.EncodeToJPG(95));Destroy(im);
 if (CheckLayout) yield return Layouts(name);
 }

 // Đo layout sau khi UI Toolkit đã tính xong các ràng buộc. Chỉ thay panel bản sao ở Play Mode.
 static IEnumerator Layouts(string name){
 var doc=Object.FindAnyObjectByType<UIDocument>();
 var panel=doc.panelSettings;
 var root=doc.rootVisualElement.Q(className:"root");
 var target=panel.targetTexture;
 foreach(var (w,h,size) in new[]{(1280,960,1f),(1440,900,1f),(1680,720,1.125f),(1280,720,1.25f)}){
 var rt=RenderTexture.GetTemporary(w,h,24);
 try {
 panel.targetTexture=rt;
 U.CoGiaoDien(panel,root,size);
 for(int j=0;j<4;j++) yield return new WaitForEndOfFrame();
 var r=root.worldBound;
 var issues=new System.Collections.Generic.List<string>();
 if(Mathf.Abs(r.width/r.height-(float)w/h)>.01f) issues.Add("ratio");
 void Check(VisualElement el){
 if(el.resolvedStyle.visibility==Visibility.Hidden || el.resolvedStyle.display==DisplayStyle.None || el.resolvedStyle.opacity<.05f)return;
 var rect=el.worldBound;
 var cls=string.Join(".",el.GetClasses());
 if(el.ClassListContains("thoai-mat") || el.ClassListContains("hs-mat"))
     if(Mathf.Abs(rect.width-rect.height)*w/r.width>1.01f)issues.Add("avatar "+rect);
 if(el.ClassListContains("so-mo") && Mathf.Abs(rect.width/rect.height-1.74f)>.01f) issues.Add("book "+rect);
 if(el is TextElement te && te.isElided) issues.Add("elided "+cls);
 if(el is ScrollView)return;
 if(el is TextElement || el.ClassListContains("thoai") || el.ClassListContains("so-mo")){
 if(rect.width>0 && rect.height>0 && (rect.xMin<r.xMin-3 || rect.xMax>r.xMax+3 || rect.yMin<r.yMin-3 || rect.yMax>r.yMax+3)) issues.Add(cls+" "+rect);
 }
 foreach(var child in el.Children())Check(child);
 }
 Check(root);
 var title=root.Q(className:"hud-giua");
 if(title!=null && title.resolvedStyle.display!=DisplayStyle.None){
 foreach(var side in new[]{"hud-trai","hud-phai"}){
 var e=root.Q(className:side);
 if(e!=null && e.resolvedStyle.display!=DisplayStyle.None && e.worldBound.Overlaps(title.worldBound))issues.Add("HUD "+side);
 }
 }
 File.AppendAllText(dir+"layout.tsv",$"{name}\t{w}x{h}\t{r.width:F0}x{r.height:F0}\t{string.Join(" | ",issues)}\n");
 if(name=="Thoai" || name=="CaiDat" || name=="DaoThoai" || name=="ch3.april1975"){
 var prev=RenderTexture.active;RenderTexture.active=rt;
 var img=new Texture2D(w,h,TextureFormat.RGBA32,false);
 img.ReadPixels(new Rect(0,0,w,h),0,0);img.Apply();
 RenderTexture.active=prev;File.WriteAllBytes(dir+name+"-"+w+"x"+h+".png",img.EncodeToPNG());Destroy(img);
 }
 }finally{panel.targetTexture=target;U.CoGiaoDien(panel,root,CaiDat.CoChu);RenderTexture.ReleaseTemporary(rt);}
 }
 yield return null;
 }
 IEnumerator Atlas(){
 if(dir.EndsWith("/SongTin/")){
     try { yield return TourSongTin(); }
     finally { EditorApplication.ExitPlaymode(); }
     yield break;
 }
 if(dir.EndsWith("/MachTram/") || dir.EndsWith("/MachThieu/")){
     try { yield return ChoiMachTram(); }
     finally { Time.timeScale=1; EditorApplication.ExitPlaymode(); }
     yield break;
 }
 if(dir.EndsWith("/HaiDo/") || dir.EndsWith("/Tram/")){
     try { yield return dir.EndsWith("/Tram/") ? TourTram() : TourHaiDo(); }
     finally { EditorApplication.ExitPlaymode(); }
     yield break;
 }
 yield return Snap("Menu",1.5f);HoSo();yield return Snap("HoSo");MoTieuDe();MoSo(0,true);yield return Snap("CaiDat");DongSo();
 if(CheckLayout){
 lopTrang.Clear();
 var line=ND.CacCau(ND.G["narration"]["SCENE_ENTRY"]["ch2"]).First(c=>c.nguoi=="intern");
 Thoai.Noi(line);Thoai.Tiep();yield return Snap("Thoai");Thoai.Xoa();
 var after=ND.G["narration"]["AFTER_OPENING"];
 foreach(var sample in new[]{
 new Cau("phanBien","calm",ND.G["loiChoi"]["phanDon"]["vong"][0]["noi"].S),
 ND.CacCau(after["ch4.greenIsland"]).First(c=>c.nguoi=="khaoSatVien"),
 ND.CacCau(after["ch3.stele1956"]).First(c=>c.nguoi=="chuyenVien"),
 ND.Nhip("sandtableDone").First(c=>c.nguoi=="narrator")}){
 Thoai.Noi(sample);Thoai.Tiep();yield return Snap(sample.nguoi);Thoai.Xoa();
 }
 TrangNhatKy("ch2");yield return Snap("NhatKy",1.8f);
 }
 choi=true;
 foreach(var id in new[]{"intro.flashlight","intro.compass","intro.sandtable","ch1.voyage","ch1.reef","ch1.map1838","ch1.thachThuc","ch1.lapLuan","ch1.phanDon","ch2.station","ch2.storm","ch2.archiveBox","ch2.handover","ch3.conveyor","ch3.stele1956","ch3.records","ch3.april1975","ch4.bulletin","ch4.legalChart","ch4.greenIsland","ch4.forum","outro.timeline","outro.summary","outro.pledge"}){
 if(!CheckLayout && id.StartsWith("ch2.") && id!="ch2.station")continue;
 RoiViec();lopTrang.Clear();td=TienDo.NhayToi(id);if(td==null){Debug.LogWarning(id);continue;}
 td.BatDau(id);NoiTienDo();var h=TaoHoatDong(id);h.g=this;h.def=ND.HoatDong(id);
 lopHud.parent.EnableInClassList("tram-48860",td.man=="ch2");
 sanKhau.Mo(h.San,h.Khi,NenMan(td.man));
 if(h.San==San.SaBan){sanKhau.MoLaBan(false);sanKhau.LamMoiSaBan(h.def["focus"].S,false);}
 Hd=h;h.Vao();
 // Đợi máy quay cúi xuống bàn sau khi trải hải đồ.
 if (id=="ch1.voyage" || CheckLayout && id=="ch1.map1838"){
 float limit=Time.realtimeSinceStartup+15f;
 while(h.AnHud && Time.realtimeSinceStartup<limit) yield return null;
 }
 yield return Snap(id,id=="ch2.storm"?7f:id=="ch2.station"?3.6f:1.1f);
 if(CheckLayout && id=="ch2.archiveBox"){Thoai.BoQua();yield return Snap("Hop",1.6f);}
 if(CheckLayout && id=="ch2.storm" && h is DemBao bao){Thoai.BoQua();yield return new WaitForSecondsRealtime(1.6f);Thoai.BoQua();bao.AtlasDoGio();yield return Snap("DoGio",1.4f);}
 if(id=="ch3.conveyor"){MoSo();yield return Snap("So");if(CheckLayout){MoThe(1);yield return Snap("The");}DongSo();}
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
 yield return Snap("Dao",2);g.enabled=false;g.ui.ClearModal();g.ui.HudVisible(true);yield return Snap("DaoHUD");g.ui.Note(g.Content.NoteOf("trai"),()=>{});yield return Snap("GhiChep");g.ui.ClearModal();g.ui.Hammer(1,0,.44f,()=>{},()=>{},"Giữ",x=>{});yield return Snap("Coc");
 if(CheckLayout){
 g.ui.ClearModal();var l=g.Content.lines.First(x=>x.ai!="nhat");
 g.ui.Talk(l.text,l.expr,"Cai thuyền",false,()=>{});g.ui.TalkNext();yield return Snap("DaoThoai");
 g.ui.ClearModal();g.ui.Inscription(g.Content,g.State,_=>{},a=>a(),()=>{});yield return Snap("Khac");
 g.ui.ClearModal();g.ui.Aground(g.Content.aground,()=>{});yield return Snap("MacCan");
 }
 }finally{EditorApplication.ExitPlaymode();}
 }
 }
 public partial class DemBao { internal void AtlasDoGio()=>DocGio(); }
}
#endif
