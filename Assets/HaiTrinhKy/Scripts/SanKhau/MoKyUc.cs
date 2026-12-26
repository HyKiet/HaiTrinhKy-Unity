using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace HTK
{
    /// <summary>
    /// Bước vào ký ức: cuốn Sổ trên bàn nghiên cứu tự mở, gió biển lật trang, tranh biển trong sổ sống dậy rồi nước dâng ngập phòng.
    /// Gắn ở vật "SoMo" trong phòng (PhongBuilder.ChoKyUc). Mọi trang giấy nằm chung một lưới, mỗi khung hình tính lại vài trăm đỉnh.
    /// </summary>
    public class MoKyUc : MonoBehaviour
    {
        public PhongLuuTru phong; public Transform than, bia; public GameObject soDong; public Material giay, nuoc, hat; public Light denBien, denSo; public Texture2D tranhBao;
        /// <summary>Tổng thời gian tới lúc sóng phủ kín</summary>
        public const float Dai = 8.4f;
        const int Trang = 11, Doan = 10, To = 16, DoanTo = 4, Hat = 88, Nx = 30, Nz = 22; const float Rong = .272f, Cao = .352f, Rx = 11.1f, Rz = 8.1f;
        Mesh lGiay, lNuoc, lHat; Vector3[] vG, nG, vN, vH; Material mGiay, mNuoc, mHat; float t = -1, moTruoc; bool chay, nhanh; int tieng; SanKhau sk; SongPhu song; Color[] mauDen; float[] manhDen; Vector3 tuCho; Quaternion tuQuay; float tuGoc; int canh; bool bao; float nhipDo = 1; Color mauBien, mauSang;
        public float Luc => t;

        /// <summary>Chạy cả đoạn phim; kết thúc khi sóng đã phủ kín màn hình. XemNhanh: sóng ập tới luôn. bao: trang sổ chương 2, chữ đánh máy, tranh trạm trong đêm bão.</summary>
        public IEnumerator Chay(SanKhau sk, SongPhu song, Action<float> nhip = null, bool bao = false)
        {
            this.bao = bao; nhipDo = bao ? .86f : 1; BatDau(sk, song);
            while (!song.Kin) { t = Mathf.Min(t + Mathf.Min(Time.deltaTime, .05f * Mathf.Max(1, Time.timeScale)) * nhipDo, Dai); Tieng(); nhip?.Invoke(t); DatNguoi(); if ((nhanh || t >= LucSong) && !song.CoSong) { song.toi = bao ? 1 : 0; sk.StartCoroutine(song.Dang((Dai - LucSong) / nhipDo)); if (nhanh) sk.am.Sfx("wave"); } yield return null; }
            DonDep();
        }
        const float LucMo = 1.15f, LucLat = 2.1f, LucBien = 3.7f, LucLui = 4.9f, LucDang = 5.3f, LucSong = 7.35f, LucSet1 = 2.95f, LucSet2 = 4.75f, LucSet3 = 6.5f;
        public void XemNhanh() { if (t > .5f) nhanh = true; }

        void BatDau(SanKhau sk, SongPhu song)
        {
            DonDep(); this.sk = sk; this.song = song; t = 0; tieng = canh = 0; nhanh = false; chay = true; Dung();
            var c = sk.may.Cam.transform; tuCho = c.position; tuQuay = c.rotation; tuGoc = sk.may.Cam.fieldOfView; soDong.SetActive(false); than.gameObject.SetActive(true); bia.gameObject.SetActive(true);
            manhDen = new float[phong.den.Length]; mauDen = new Color[phong.den.Length]; for (int i = 0; i < manhDen.Length; i++) { manhDen[i] = phong.den[i].intensity; mauDen[i] = phong.den[i].color; }
            denBien.enabled = denSo.enabled = true; denBien.cookie = song.LuoiNang(); phong.Phim(May); phong.HienDoiThu(false);
            if (mauBien == default) { mauBien = denBien.color; mauSang = giay.GetColor("_BienMau"); } denBien.color = bao ? new Color(.52f, .70f, 1) : mauBien; mGiay.SetTexture("_BaseMap", bao ? tranhBao : giay.GetTexture("_BaseMap")); mGiay.SetFloat("_Bao", bao ? 1 : 0); mGiay.SetFloat("_Chop", 0); mGiay.SetColor("_BienMau", bao ? new Color(.30f, .62f, 1.05f) : mauSang);
            foreach (var (ten, mau) in new[] { ("_Shallow", new Color(.20f, .42f, .48f)), ("_Mid", new Color(.08f, .24f, .33f)), ("_Deep", new Color(.03f, .10f, .18f)), ("_Sky", new Color(.32f, .42f, .52f)) }) mNuoc.SetColor(ten, bao ? mau : nuoc.GetColor(ten)); if (bao) { phong.Bao(true); canh = -1; }
        }
        /// <summary>Trả phòng về như cũ. Gọi thừa không sao; phải gọi trước khi đổi cảnh vì phòng phóng to thì đèn cũng đổi theo.</summary>
        public void DonDep()
        {
            if (!chay) return; chay = false; t = -1; for (int i = 0; i < manhDen.Length; i++) { phong.den[i].intensity = manhDen[i]; phong.den[i].color = mauDen[i]; }
            than.gameObject.SetActive(false); bia.gameObject.SetActive(false); soDong.SetActive(true); denBien.enabled = denSo.enabled = false; denBien.cookie = null; if (bao) phong.Bao(false); bia.localRotation = Quaternion.identity; if (phong.Kieu == PhongLuuTru.Nhin.Phim) phong.DiBo();
        }
        void OnDisable() => DonDep();
        void OnDestroy() { foreach (var o in new UnityEngine.Object[] { lGiay, lNuoc, lHat, mGiay, mNuoc, mHat }) if (o) Destroy(o); }
        /// <summary>Đứng yên ở một thời điểm (chụp ảnh, xem thử)</summary>
        public void Xem(SanKhau sk, SongPhu song, float luc) { if (!chay) BatDau(sk, song); t = luc; canh = 0; DatNguoi(); }
        /// <summary>Máy quay cúi sát sổ thì giấu thực tập sinh; lúc lùi ra thì anh đứng trước bàn, ngước nhìn nước dâng</summary>
        void DatNguoi() { int c = t < .9f ? 0 : t < LucLui - .1f ? 1 : 2; if (c == canh) return; canh = c; phong.DatNguoi(c == 2, new Vector3(-.60f, 0, -.02f), 8); }

        static float M(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
        void Tieng()
        {
            (float luc, string id, float to)[] ds = { (.35f, "gear", .10f), (LucMo, "paper", 1), (LucLat, "paper", .8f), (LucLat + .22f, "paper", .7f), (LucLat + .42f, "paper", .8f), (LucLat + .60f, "paper", .7f), (LucLat + .78f, "paper", .8f), (LucLat + .96f, "paper", .7f), (LucLat + 1.2f, "paper", .9f), (LucBien, "rise", .7f), (LucDang, "wave", .8f), (LucSong, "wave", 1) };
            if (bao) ds = new[] { (.35f, "gear", .10f), (.7f, "thunder", .25f), (LucMo, "paper", 1f), (LucMo + .62f, "click", .5f), (LucMo + .74f, "click", .4f), (LucMo + .83f, "click", .5f), (LucLat, "paper", .9f), (LucLat + .22f, "paper", .7f), (LucLat + .42f, "paper", .8f), (LucLat + .60f, "paper", .7f), (LucSet1, "thunder", .7f), (LucLat + 1.25f, "paper", .9f), (LucBien, "rise", .6f), (LucSet2, "thunder", 1f), (LucDang, "wave", .8f), (LucSong, "wave", 1f) };
            if (nhanh) return; while (tieng < ds.Length && t >= ds[tieng].luc) { sk.am.Sfx(ds[tieng].id, ds[tieng].to); if (ds[tieng].id == "rise") sk.am.Nen(bao ? "nen_storm" : "nen_sea"); tieng++; }
        }

        // ---------- Máy quay ----------
        void May(Camera c)
        {
            float t = Mathf.Max(0, this.t); var so = transform.position; float dang = M(LucDang, Dai, t);
            // Ba khung nhìn: từ chỗ đang đứng lướt tới cuốn sổ, cúi sát trang tranh, rồi lùi ra sau lưng thực tập sinh thấy cả phòng ngập nước
            Vector3 p1 = so + new Vector3(.10f, .66f, -.62f), n1 = so + new Vector3(.02f, .02f, .02f), p2 = so + new Vector3(.17f, .43f, -.36f), n2 = so + new Vector3(.10f, .03f, .03f), p3 = new Vector3(1.05f, 1.92f, -2.95f), n3 = new Vector3(-.28f, 1.12f, 1.2f);
            float a = M(0, 1.7f, t), b = M(LucMo + .5f, LucBien + .5f, t), d = M(LucLui, LucSong + .2f, t); var p = Vector3.Lerp(p1, p2, b); var q = Quaternion.LookRotation(Vector3.Lerp(n1, n2, b) - p); float g = Mathf.Lerp(40, 36, b);
            p = Vector3.Lerp(tuCho, p, a); p += Vector3.up * (.18f * Mathf.Sin(a * Mathf.PI)); q = Quaternion.Slerp(tuQuay, q, M(.05f, 1.6f, t)); g = Mathf.Lerp(tuGoc, g, a);
            if (d > 0) { var v = Vector3.Lerp(p, p3, d) + new Vector3(.35f, .42f, 0) * Mathf.Sin(d * Mathf.PI); v.y -= .55f * M(LucSong - .3f, Dai, t); p = v; q = Quaternion.Slerp(q, Quaternion.LookRotation(n3 - p), M(LucLui, LucSong - .3f, t)); g = Mathf.Lerp(g, 52, d); }
            float rung = .010f * M(LucDang, LucSong, t) + .0018f * M(LucLat, LucBien, t); p += new Vector3(Mathf.PerlinNoise(t * 7, 1) - .5f, Mathf.PerlinNoise(t * 6, 5) - .5f, 0) * (rung * 2); q *= Quaternion.Euler(0, 0, 2.2f * Mathf.Sin(t * 1.5f) * dang);
            c.transform.SetPositionAndRotation(p, q); c.fieldOfView = g;
        }

        // ---------- Dựng hình ----------
        void Dung()
        {
            if (lGiay) return; mGiay = new Material(giay); mNuoc = new Material(nuoc); mHat = new Material(Resources.Load<Shader>("HTKBongNuoc"));
            int doi = (Trang + 1) * (Doan + 1) * 2 + To * (DoanTo + 1) * 2, tam = ((Trang + 1) * Doan + To * DoanTo) * 6; vG = new Vector3[doi]; nG = new Vector3[doi]; var uv = new Vector4[doi]; var ix = new int[tam]; int k = 0, v = 0;
            // Trang 0 nằm im bên phải là bức tranh; các trang sau lật từ phải sang trái, trang trên cùng lật trước. Tờ bay là giấy chép tay.
            for (int i = 0; i < Trang + 1 + To; i++) { int n = i <= Trang ? Doan : DoanTo; for (int j = 0; j <= n; j++, v += 2) { uv[v] = new((float)j / n, 0, i == 0 ? .5f : 0, 0); uv[v + 1] = new((float)j / n, 1, i == 0 ? .5f : 0, 0); if (j == n) continue; ix[k++] = v; ix[k++] = v + 1; ix[k++] = v + 2; ix[k++] = v + 2; ix[k++] = v + 1; ix[k++] = v + 3; } }
            lGiay = Luoi("KyUcGiay", vG, ix); lGiay.SetUVs(0, uv);
            vN = new Vector3[(Nx + 1) * (Nz + 1)]; ix = new int[Nx * Nz * 6]; k = 0; for (int z = 0; z < Nz; z++) for (int x = 0; x < Nx; x++) { int o = z * (Nx + 1) + x; ix[k++] = o; ix[k++] = o + Nx + 1; ix[k++] = o + 1; ix[k++] = o + 1; ix[k++] = o + Nx + 1; ix[k++] = o + Nx + 2; } lNuoc = Luoi("KyUcNuoc", vN, ix);
            vH = new Vector3[Hat * 4]; var u2 = new Vector2[Hat * 4]; ix = new int[Hat * 6]; for (int i = 0; i < Hat; i++) { for (int j = 0; j < 4; j++) u2[i * 4 + j] = new(j & 1, j >> 1); int o = i * 4; new[] { o, o + 1, o + 2, o + 2, o + 1, o + 3 }.CopyTo(ix, i * 6); } lHat = Luoi("KyUcHat", vH, ix); lHat.SetUVs(0, u2);
            static Mesh Luoi(string ten, Vector3[] v, int[] ix) { var m = new Mesh { name = ten, hideFlags = HideFlags.HideAndDontSave }; m.MarkDynamic(); m.SetVertices(v); m.SetIndices(ix, MeshTopology.Triangles, 0, false); return m; }
        }
        void LateUpdate()
        {
            if (!chay) return; float t = Mathf.Max(0, this.t), day = M(LucBien, LucBien + 1.1f, t), dang = M(LucDang, Dai, t); var so = transform.position;
            float loe = !bao ? 0 : Mathf.Max(MatDien.Loe(t, LucSet1) * .6f, MatDien.Loe(t, LucSet2), MatDien.Loe(t, LucSet3) * .8f); if (bao) sk.PhaPhong("phong", "phongToi", .7f * day, loe);
            // Đèn phòng chập chờn lúc sổ mở, rồi dịu đi nhường cho ánh biển từ trang sách
            float chop = t is > .30f and < 1.05f ? .35f + .65f * Mathf.PerlinNoise(t * 16, 3) : 1; chop *= 1 - .55f * loe * Mathf.PerlinNoise(t * 24, 8); for (int i = 0; i < manhDen.Length; i++) { phong.den[i].intensity = manhDen[i] * chop * Mathf.Lerp(1, .34f, day); phong.den[i].color = Color.Lerp(mauDen[i], new Color(.42f, .80f, .88f), day * .45f); }
            sk.DatAmb(Color.Lerp(new Color(.20f, .15f, .10f), bao ? new Color(.05f, .11f, .22f) : new Color(.045f, .20f, .24f), day) + new Color(.14f, .17f, .24f) * loe, Color.Lerp(new Color(.07f, .05f, .035f), bao ? new Color(.014f, .035f, .08f) : new Color(.012f, .07f, .095f), day)); mGiay.SetFloat("_Chop", loe * day);
            denSo.intensity = .42f * M(LucMo, LucMo + 1, t) * (1 - day) + .62f * day; denSo.color = Color.Lerp(new Color(1, .80f, .50f), bao ? new Color(.36f, .58f, 1) : new Color(.30f, .95f, .92f), day); denBien.intensity = 26 * day; if (day > 0) song.LuoiNang();
            bia.localRotation = Quaternion.Euler(0, 0, -188 * GocBia(t)); Giay(t); Hat1(t, day); if (t > LucDang) Nuoc(t);
            mGiay.SetFloat("_Day", day); mGiay.SetVector("_Den", phong.den[0].transform.position); mGiay.SetColor("_DenMau", phong.den[0].color.linear * (phong.den[0].intensity * .36f)); mGiay.SetColor("_Nen", Color.Lerp(new Color(.24f, .19f, .14f), new Color(.05f, .13f, .15f), day)); mGiay.SetVector("_Bien", so + transform.rotation * new Vector3(0, .13f, 0));
            var hop = new Bounds(new(0, 1.5f, 0), new(12, 5, 10)); Graphics.RenderMesh(new RenderParams(mGiay) { worldBounds = hop, shadowCastingMode = ShadowCastingMode.Off }, lGiay, 0, Matrix4x4.identity); if (day > 0) Graphics.RenderMesh(new RenderParams(mHat) { worldBounds = hop, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false }, lHat, 0, Matrix4x4.identity); if (t > LucDang) Graphics.RenderMesh(new RenderParams(mNuoc) { worldBounds = hop, receiveShadows = false }, lNuoc, 0, Matrix4x4.identity);
        }
        static float GocBia(float t) { float x = Mathf.Clamp01((t - LucMo) / 1.15f); return x < 1 ? x * x * (3 - 2 * x) : 1; }

        /// <summary>Trang sổ: cung giấy cong tỏa từ gáy, góc tăng dần từ 0 (nằm bên phải) tới nửa vòng (nằm bên trái). Tờ bay: tám đoạn cong lượn quanh phòng.</summary>
        void Giay(float t)
        {
            var M_ = transform.localToWorldMatrix; float mo = GocBia(t); int v = 0; float giatGio = M(LucLat, LucBien, t);
            for (int i = 0; i <= Trang; i++)
            {
                // Trang i bắt đầu lật ở lúc nào: càng về sau càng nhanh, trang cuối chậm lại cho kịp ngắm
                float dau = LucLat + (i == 0 ? 99 : 1.25f * Mathf.Pow((i - 1f) / (Trang - 1), .8f)), dai = i == Trang ? .95f : .62f, u = Mathf.Clamp01((t - dau) / dai), nangLen = i == 0 ? 0 : giatGio * (1 - u) * .05f * (.5f + .5f * Mathf.Sin(t * 13 + i * 1.7f)); float x = 0, y = i == 0 ? .0003f : .0005f * (Trang + 2 - i), cuoi = Mathf.PI + .13f - .006f * i; if (mo < .3f) y = 0;
                for (int j = 0; j <= Doan; j++, v += 2)
                {
                    float s = (float)j / Doan, e = Mathf.Clamp01(u * 1.55f - .55f * s), goc = Mathf.Lerp(nangLen * s * 6 + .10f * (1 - s) * (1 - s), cuoi - .16f * (1 - s) * (1 - s), e * e * (3 - 2 * e)); if (j > 0) { float d = Rong / Doan; x += Mathf.Cos(goc) * d; y += Mathf.Sin(goc) * d; }
                    var n = M_.MultiplyVector(new(Mathf.Sin(goc), Mathf.Cos(goc), 0)); vG[v] = M_.MultiplyPoint3x4(new(.137f - x, .0555f + y, Cao / 2)); vG[v + 1] = M_.MultiplyPoint3x4(new(.137f - x, .0555f + y, -Cao / 2)); nG[v] = nG[v + 1] = n;
                }
            }
            var so = transform.position; var mat = sk.may.Cam.transform.position; // tờ nào bay sát ống kính thì thu lại, đừng che cuốn sổ
            for (int i = 0; i < To; i++)
            {
                float r1 = Ng(i * 3), r2 = Ng(i * 3 + 1), r3 = Ng(i * 3 + 2), tu = t - (LucLat + .5f + r1 * 3.2f); float hien = M(0, .35f, tu), xa = 2.7f * (1 - Mathf.Exp(-tu * .75f)) * (.45f + .55f * r2), g = r3 * 6.28f + tu * (1.5f - .5f * r2); var c = so + new Vector3(Mathf.Cos(g) * xa * 1.25f, .10f + (1.35f * r1 + .35f) * (1 - Mathf.Exp(-tu * .8f)) + .10f * Mathf.Sin(tu * 2.3f + i), Mathf.Sin(g) * xa * .8f - .35f * M(0, 2, tu)); c.z = Mathf.Clamp(c.z, -3.4f, 2.9f);
                var q = Quaternion.Euler(28 * Mathf.Sin(tu * 2.1f + i), -g * Mathf.Rad2Deg + 90 * r2, 35 * Mathf.Sin(tu * 1.7f + i * 2) + tu * 60 * (r3 - .5f)); hien *= M(.45f, .95f, Vector3.Distance(c, mat)); float w = .21f * hien, h = .28f * hien, cong = .9f * Mathf.Sin(tu * 3.1f + i * 1.3f);
                for (int j = 0; j <= DoanTo; j++, v += 2) { float a = ((float)j / DoanTo - .5f) * cong, x = ((float)j / DoanTo - .5f) * w; var n = q * new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0); var o = c + q * new Vector3(x, .5f * cong * x * x / Mathf.Max(w, .01f), 0); var z = q * new Vector3(0, 0, h / 2); vG[v] = tu <= 0 ? so : o - z; vG[v + 1] = tu <= 0 ? so : o + z; nG[v] = nG[v + 1] = n; }
            }
            lGiay.SetVertices(vG); lGiay.SetNormals(nG);
        }
        static float Ng(int i) { float x = Mathf.Sin(i * 127.1f + 3.7f) * 43758.547f; return x - Mathf.Floor(x); }

        /// <summary>Bụi nước bay lên từ trang tranh, xoáy theo gió</summary>
        void Hat1(float t, float day)
        {
            if (day <= 0) return;
            var cam = sk.may.Cam.transform;
            float mo = M(LucLui, LucSong, t);
            var nguon = transform.position + Vector3.up * .07f;
            for (int i = 0; i < Hat; i++)
            {
                float seed = Ng(5*i), size = Ng(5*i+1);
                float life = Mathf.Repeat(t * (.33f + seed * .31f) + Ng(5*i+2), 1);
                float a = Ng(5*i+3)*6.283f + life*1.3f;
                float r = (.045f + Ng(5*i+4)*.28f + life*.21f) * (1 + 3*mo);
                float y = (.62f + seed*.44f)*life*(1 + 1.65f*mo);
                var c = nguon + new Vector3(Mathf.Cos(a)*r + r*.09f*Mathf.Sin(t*4+i), y, Mathf.Sin(a)*r*.72f);
                float rad = (.005f + .017f*size*size) * (1+1.48f*mo) * day *
                    M(0,.13f,life) * (1-M(.76f,1,life));
                float squash = 1+.07f*Mathf.Sin(i+t*4);
                var right = cam.right * (rad*squash);
                var up = cam.up * (rad/squash);
                int k = 4*i;
                vH[k] = c-right-up; vH[k+1] = c+right-up;
                vH[k+2] = c-right+up; vH[k+3] = c+right+up;
            }
            lHat.SetVertices(vH);
        }
        /// <summary>Nước trong phòng: dâng từ sàn, sóng sánh qua lại giữa bốn bức tường</summary>
        void Nuoc(float t)
        {
            float k = Mathf.Clamp01((t - LucDang) / (Dai - LucDang)), muc = -.05f + .22f * M(0, .16f, k) + 1.16f * Mathf.Pow(k, 1.35f), song = .02f + .10f * k; // qua lớp nước mỏng thật nhanh, kẻo cả sàn trắng bọt
            for (int z = 0, i = 0; z <= Nz; z++) for (int x = 0; x <= Nx; x++, i++) { float X = ((float)x / Nx - .5f) * Rx, Z = ((float)z / Nz - .5f) * Rz; vN[i] = new(X, muc + song * (.75f * Mathf.Sin(X * .57f + t * 2.6f) + .45f * Mathf.Sin(Z * .9f - t * 3.1f + X * .4f)), Z); } lNuoc.SetVertices(vN);
        }
    }
}
