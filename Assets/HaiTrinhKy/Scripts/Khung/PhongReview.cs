#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEditor;
using System.Linq;
using UnityEngine.UIElements;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HTK
{
    public static class PhongReview
    {
        const string key = "HTK.PhongReview";
        [MenuItem("Tools/HTK/Room Before")] static void Before() => Start("Truoc");
        [MenuItem("Tools/HTK/Room After")] static void After() => Start("Sau");
        static void Start(string version)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().name != "Game") return;
            SessionState.SetString(key, version);
            EditorApplication.EnterPlaymode();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Prep()
        {
            if (SessionState.GetString(key, "") == "") return;
            PhienChoi.ThuMucThu = Path.GetFullPath("Temp/PhongReview-" + System.Guid.NewGuid());
            Directory.CreateDirectory(PhienChoi.ThuMucThu);
            PhienChoi.VaoThang = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Run()
        {
            var version = SessionState.GetString(key, "");
            if (version == "") return;
            SessionState.EraseString(key);
            var game = Object.FindAnyObjectByType<Game>();
            game.StartCoroutine(Shoot(game, version));
        }

        static IEnumerator Shoot(Game game, string version)
        {
            var dir = "ArtSource/Phong2026/" + version + "/";
            Directory.CreateDirectory(dir);
            yield return new WaitForSecondsRealtime(1);
            try
            {
                game.sanKhau.Mo(San.Phong, "phong");
                var p = game.sanKhau.phong;
                p.DatDen(true);
                p.nguoi.gameObject.SetActive(false);
                yield return new WaitForSecondsRealtime(.5f);
                game.sanKhau.roNen = true;
                game.sanKhau.MoSau(false, true);
                var cam = game.sanKhau.may.Cam;
                var rt = RenderTexture.GetTemporary(1560, 960, 24);
                var im = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
                void Shot(string name, Vector3 pos, Vector3 aim, float fov)
                {
                    var old = RenderTexture.active;
                    var target = cam.targetTexture;
                    cam.targetTexture = rt; cam.aspect = 1.625f;
                    cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(aim - pos));
                    cam.fieldOfView = fov; cam.nearClipPlane = .015f;
                    cam.Render();
                    RenderTexture.active = rt;
                    im.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0); im.Apply();
                    File.WriteAllBytes(dir + name + ".jpg", im.EncodeToJPG(96));
                    cam.targetTexture = target; RenderTexture.active = old;
                }
                Shot("Ban", new(1.1f,1.46f,-1.98f),new(1.1f,.99f,-3.49f),43);
                Shot("May",new(.85f,1.26f,-2.68f),new(.82f,1.045f,-3.54f),39);
                Shot("Den",new(1.55f,1.28f,-2.55f),new(1.55f,1.05f,-3.52f),38);
                Shot("CuaSo",new(2.8f,1.85f,0),new(5.5f,1.95f,0),46);
                Shot("HoangSa",new(-3.7f,2,2.7f),new(-3.7f,2,3.9f),49);
                Shot("TruongSa",new(3.7f,2,2.7f),new(3.7f,2,3.9f),49);
                Shot("BanDo",new(1.54f,1.56f,2),new(1.54f,1.56f,3.52f),54);
                Shot("Truc",new(1.2f,1.14f,2.85f),new(1.19f,1.115f,3.45f),22);
                Shot("Phong",new(-.28f,1.7f,-2.35f),new(0,1.38f,3.5f),55);
                p.DatDen(false);p.Bao(true);p.ChopNgoai(.55f);
                Shot("Bao",new(2.8f,1.85f,0),new(5.5f,1.95f,0),46);
                Shot("TatDien",new(1.1f,1.46f,-1.98f),new(1.1f,.99f,-3.49f),43);
                RenderTexture.ReleaseTemporary(rt);
                Object.Destroy(im);
                if (version == "Sau")
                {
                    p.DatDen(true); p.Bao(false);
                    var root = game.GetComponent<UIDocument>().rootVisualElement;
                    root.Q(className: "lop-trang").Clear();
                    foreach (var sample in new[] {
                        ("So", ND.Nhip("sandtableDone").First(c => c.nguoi == "narrator")),
                        ("PhanBien", new Cau("phanBien","calm",ND.G["loiChoi"]["phanDon"]["vong"][0]["noi"].S)),
                        ("PhanBien2", new Cau("phanBien","flustered",ND.G["loiChoi"]["phanDon"]["vong"][1]["noi"].S))
                    })
                    {
                        game.Thoai.Noi(sample.Item2); game.Thoai.Tiep();
                        yield return new WaitForSecondsRealtime(.85f);
                        yield return new WaitForEndOfFrame();
                        var snap = ScreenCapture.CaptureScreenshotAsTexture();
                        File.WriteAllBytes(dir + sample.Item1 + ".jpg", snap.EncodeToJPG(96));
                        Object.Destroy(snap); game.Thoai.Xoa();
                    }
                }
            }
            finally { EditorApplication.ExitPlaymode(); }
        }
    }
}
#endif
