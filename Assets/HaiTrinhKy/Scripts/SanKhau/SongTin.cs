using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>Đèn phát theo mã Morse. Hai gợn mờ trong mưa gợi hướng truyền, đèn cột buồm đáp lại.</summary>
    public class SongTin : MonoBehaviour
    {
        const float Toi = 1.95f, Het = 5.7f;
        static readonly int Manh = Shader.PropertyToID("_Manh"), Pha = Shader.PropertyToID("_Pha");
        Transform may, cot, denTau;
        MeshRenderer dinh, song, dap;
        Light den;
        float[] nhip;
        float luc, sang;
        bool daToi;
        public System.Action DaToi;
        static readonly Dictionary<char, string> BangMorse = new() { ['A'] = ".-", ['E'] = ".", ['G'] = "--.", ['N'] = "-.", ['S'] = "...", ['W'] = ".--", ['X'] = "-..-", ['7'] = "--...", ['8'] = "---..", ['9'] = "----." };
        /// <summary>Mã Morse thành dãy bật tắt: chấm một nhịp, gạch ba nhịp, giữa hai chữ nghỉ ba nhịp</summary>
        public static float[] Morse(string s) { var r = new List<float>(); foreach (var c in s) { if (!BangMorse.TryGetValue(c, out var m)) { r.Add(0); r.Add(0); continue; } foreach (var x in m) { for (int i = 0; i < (x == '-' ? 3 : 1); i++) r.Add(1); r.Add(0); } r.Add(0); r.Add(0); } return r.ToArray(); }

        public static SongTin Tao(SanKhau sk, Transform cha, Transform cot)
        {
            var o = new GameObject("SongTin").AddComponent<SongTin>();
            o.transform.SetParent(cha, false);
            o.may = sk.may.Cam.transform;
            o.cot = cot;
            MeshRenderer Quang(string ten, Color mau)
            {
                var r = Hinh.Tao(ten, Hinh.Tam, sk.vatQuang, Color.white, o.transform);
                r.sharedMaterial.SetColor("_Mau", mau);
                r.sharedMaterial.SetFloat("_Tia", 0);
                r.enabled = false;
                return r;
            }
            o.dinh = Quang("DinhCot", new(1.2f, .76f, .32f));
            o.dap = Quang("DenNhan", new(1.15f, .83f, .46f));
            var mat = new GameObject("SongTrongMua", typeof(MeshFilter), typeof(MeshRenderer));
            mat.transform.SetParent(o.transform, false);
            mat.GetComponent<MeshFilter>().sharedMesh = Hinh.Tam;
            o.song = mat.GetComponent<MeshRenderer>();
            o.song.sharedMaterial = new Material(Resources.Load<Shader>("HTKMatSong"));
            o.song.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            o.song.receiveShadows = o.song.enabled = false;
            o.den = new GameObject("DenDap").AddComponent<Light>();
            o.den.transform.SetParent(o.transform, false);
            o.den.type = LightType.Point;
            o.den.color = Web.Mau("#ffcf86");
            o.den.range = 8;
            o.den.shadows = LightShadows.None;
            o.den.enabled = false;
            return o;
        }

        public void Phat(string chuoi, Transform den)
        {
            luc = Time.time;
            daToi = false;
            denTau = den;
            nhip = Morse(chuoi);
            sang = 0;
        }

        public void Tat()
        {
            denTau = null;
            song.enabled = dinh.enabled = dap.enabled = den.enabled = false;
        }

        void Halo(MeshRenderer r, Vector3 diem, float size, float manh)
        {
            r.transform.SetPositionAndRotation(diem, may.rotation);
            r.transform.localScale = Vector3.one * size;
            r.sharedMaterial.SetFloat(Manh, manh);
        }

        public void Ve(float dt)
        {
            if (!denTau) return;
            float t = Time.time - luc;
            if (!daToi && t >= Toi) { daToi = true; DaToi?.Invoke(); }
            if (t >= Het) { Tat(); return; }

            // Cột nghiêng theo gió. Gợn chỉ lan một quãng ngắn, không chạm biển.
            dinh.enabled = song.enabled = t < Toi;
            if (song.enabled)
            {
                var dau = cot.position + cot.up * 16;
                var huong = Vector3.ProjectOnPlane(denTau.position - dau, Vector3.up).normalized;
                song.transform.SetPositionAndRotation(dau + huong * 15,
                    Quaternion.LookRotation(huong) * Quaternion.Euler(90, 0, 0));
                song.transform.localScale = new Vector3(56, 32, 1);
                song.sharedMaterial.SetFloat(Pha, t / Toi);
                int k = (int)(t / Toi * nhip.Length);
                sang = Mathf.Lerp(sang, k < nhip.Length ? nhip[k] : 0, 1 - Mathf.Exp(-dt * 38));
                Halo(dinh, dau, 5.4f, (.24f + sang * 1.05f) * Mathf.Clamp01((Toi - t) * 3));
            }

            // Ánh hắt ngắn trên buồm, bám vào đèn thật kể cả lúc tàu nghiêng.
            dap.enabled = den.enabled = daToi;
            if (!daToi) return;
            float n = t - Toi;
            float chop = Mathf.SmoothStep(0, 1, n / .14f) * Mathf.Exp(-n * 2.9f)
                       + .73f * Mathf.Exp(-Mathf.Pow((n - .62f) / .17f, 2));
            float giu = Mathf.Clamp01((Het - t) * .8f) * Mathf.Clamp01(n * 8);
            var viTri = denTau.position + denTau.up * (denTau.lossyScale.y * .5f);
            float co = Mathf.Clamp(Vector3.Distance(viTri, may.position) * .078f, 3.1f, 10);
            Halo(dap, viTri, co * (1 + .3f * chop), giu * .18f + chop * 1.35f);
            den.transform.position = viTri;
            den.intensity = giu * 1.5f + 14 * chop;
        }

        void OnDestroy()
        {
            if (song) Destroy(song.sharedMaterial);
            if (dinh) Destroy(dinh.sharedMaterial);
            if (dap) Destroy(dap.sharedMaterial);
        }
    }
}

