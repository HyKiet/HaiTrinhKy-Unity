using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HTK
{
    /// <summary>
    /// Điều phối hoạt động 1B "Dựng mốc Hoàng Sa": nối luật chơi (IslandState) với cảnh 3D và giao diện.
    /// Hai người cùng xây dựng: IslandGame.Dung.cs; tàu buôn, lên ghe rời đảo: IslandGame.Roi.cs.
    /// Muốn thay hình một vật: mở prefab trong Art/Prefabs, không cần đụng tới file này.
    /// </summary>
    public partial class IslandGame : MonoBehaviour
    {
        public TextAsset data;
        public PlayerController player;
        public OrbitCamera cam;
        public IslandUI ui;
        public GameAudio sound;
        public NpcPose caiThuyen;
        public Transform captain, water, dongCoc;
        public GameObject mieu, binhPhong, bia, stakePrefab, treePrefab, shipPrefab; /// <summary>Vân gỗ cọc lúc chưa khắc chữ</summary>
        public Texture2D gocCocTrong;
        public BoatBob[] boats;
        public ParticleSystem sand;
        public Light sun;
        public Renderer sky;
        /// <summary>Hai đầu cầu ván: trên cát, và trên mạn ghe</summary>
        public Vector3 dock, deck;
        [Range(.1f, 1)] public float hammerZone = .44f;

        const float TideRise = .9f, StakeRaise = .3f, Reach = 2.1f;
        static readonly Vector2[] TreeOffsets = { new(7.4f, -1.6f), new(5.2f, -7.8f), new(-2.6f, -8.9f), new(-7.6f, -4.6f), new(8.6f, 4.2f), new(-8.4f, 3.6f) };

        public IslandState State { get; private set; }
        public IslandContent Content { get; private set; }
        public bool Busy { get; private set; }
        readonly List<SpotMarker> spots = new(); SpotMarker near;
        Vector3[] trees; Vector3 trai; IslandContent.Mark[] slots; float tideLeft, waterY, choKet; bool saidDone, cutscene;
        readonly Dictionary<int, Transform> standing = new(); Transform driving; float waveAt; int waveStep; bool holdButton; float strikeAt = -9, needlePhase, needle; bool striking;

        // Ánh sáng ban ngày của đảo 1B. Dùng chung cho Play Mode và máy ảnh duyệt mẫu.
        /// <summary>Hướng tới mặt trời: nắng xiên từ bên hông đường trại - miếu, cao 31 độ, để nhà, người và gò cát đổ bóng dài sang ngang</summary>
        public static readonly Vector3 HuongNang = (new Vector3(.95f, 0, .31f).normalized * Mathf.Cos(31 * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(31 * Mathf.Deg2Rad)).normalized;
        public void ApplyIslandDaylight()
        {
            sun.transform.rotation = Quaternion.LookRotation(-HuongNang);
            sun.color = new Color(1f,.943f,.835f);
            sun.intensity = 1.04f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .91f;
            sun.shadowBias = .24f;
            sun.shadowNormalBias = .26f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.6f,.77f,.98f);
            RenderSettings.ambientEquatorColor = new Color(.74f,.8f,.9f);
            RenderSettings.ambientGroundColor = new Color(.86f,.71f,.54f);
            RenderSettings.fogColor = new Color(.62f,.84f,.961f);
            RenderSettings.fogStartDistance = 26f;
            RenderSettings.fogEndDistance = 390f;
        }

        void Awake()
        {
            ApplyIslandDaylight(); AnhSang.Dat("dao1B");
            Content = IslandContent.Load(data); State = new IslandState(Content.trees); slots = Content.StakeSlots(); tideLeft = Content.tideSeconds;
            player.ground = Content.height;
            var m = mieu.transform.position;
            trees = TreeOffsets.Select(o => Content.height.OnGround(m.x + o.x, m.z + o.y)).Where(p => p.y > -.15f).Take(Content.trees).ToArray();
            foreach (var g in new[] { mieu, binhPhong, bia }) g.SetActive(false); doiTruong.dat = Content.height; KeCoc(); ThaHaiAu();
            CaiDat.Doi += ApDungCaiDat;
        }
        IEnumerator Start()
        {
            var spawn = Content.MarkOf("Mark_Spawn").Pos; var to = captain.position - spawn; to.y = 0;
            var at = spawn + to.normalized * 6; player.Teleport(Content.height.OnGround(at.x, at.z) + Vector3.up * .1f);
            player.transform.rotation = Quaternion.LookRotation(to); cam.yaw = Quaternion.LookRotation(to).eulerAngles.y;
            cam.PlayIntro(new Vector3(-62, 34, 66), new Vector3(-8, 0, 2));
            song = CauNoi.Song; CauNoi.Song = null; if (song is { CoSong: true }) StartCoroutine(SongRut());
            NoiGhi(); State.Changed += Refresh; Refresh();
            Busy = true; player.locked = true; ui.NutDung(Content.tamDung.nut, TamDung); ui.DatNhan(Content.nhan); ui.BangPhim(Content.phim.bang, Content.phim.lam);
            yield return new WaitForSeconds(2.6f);
            player.locked = false; Busy = false;
            Say(null, "open");
        }

        SongPhu song;
        /// <summary>Con sóng từ cảnh trước theo sang đây: chờ hai khung cho cảnh vẽ xong lần đầu rồi mới rút xuống, lộ hòn đảo</summary>
        IEnumerator SongRut() { ui.HudVisible(false); yield return null; yield return null; sound.Sfx("wave", .7f); yield return song.Rut(2.2f); ui.HudVisible(true); }

        // ---------- Viền sáng chỉ việc ----------
        void Refresh()
        {
            var want = new List<(string id, string label, Vector3 p, float r, float lift, bool primary)>(); var s = State; var viec = s.Viec; bool dau = true;
            if (!s.Ordered) want.Add(("captain", "Nhận chỉ dụ", captain.position, 1.2f, 2.5f, true));
            else
            {
                if (!s.Recorded.Contains("mieu")) want.Add(("mieu", s.Placed.Contains("mieu") ? "Ghi chép về miếu" : "Đặt miếu", mieu.transform.position, 5.2f, s.Placed.Contains("mieu") ? 7 : 2.4f, viec == "mieu"));
                if (!s.Recorded.Contains("bia")) want.Add(("bia", s.Placed.Contains("bia") ? "Ghi chép về bia đá" : "Dựng bia đá", bia.transform.position, 1.3f, 3, viec == "bia"));
                if (s.Trees.Count < s.TreesNeeded) for (int i = 0; i < trees.Length; i++) if (!s.Trees.Contains(i + 1)) { want.Add(("cay:" + (i + 1), "Trồng cây", trees[i], .5f, 1.6f, viec == "cay" && dau)); dau = false; }
                if (!s.Inscribed) want.Add(("trai", Content.chu.khac, trai, 1.4f, 1.9f, viec == "trai"));
                else { dau = true; foreach (var x in slots) if (!s.Planted.Contains(x.order) && s.HammerSlot != x.order) { want.Add(("coc:" + x.order, string.Format(Content.chu.nhanMoc, x.order), Ground(x), .35f, 1.7f, viec == "coc" && dau)); dau = false; } }
                if (s.CoreDone) want.Add(("ghebau", Content.chu.len, dock, 1, 2.2f, viec == "ghebau"));
            }
            foreach (var x in spots.Where(x => want.All(w => w.id != x.id)).ToList()) { spots.Remove(x); x.vien?.Bo(); }
            foreach (var w in want)
            {
                var x = spots.Find(q => q.id == w.id); if (x == null) spots.Add(x = new SpotMarker { id = w.id });
                x.label = w.label; x.foot = w.p; x.radius = w.r; x.lift = w.lift; x.primary = w.primary; x.chua = s.ChuaToi(w.id.Split(':')[0]) switch { "mieu" => Content.chuaToi.mieu, "bia" => Content.chuaToi.bia, _ => null };
                // Chưa tới lượt thì để yên, không viền sáng
                string kieu = x.chua != null ? "chua" : s.Placed.Contains(w.id) ? "vat" : "bong"; if (x.kieu != kieu) { x.vien?.Bo(); x.kieu = kieu; x.vien = x.chua != null ? null : Vien(w.id, w.p); }
            }
            ui.Quest(s.Quest(Content.chu), Mathf.Min(7, s.StepsDone + 1)); ThoiNhac();
        }
        /// <summary>Người và ghe thì viền quanh, vật chưa dựng thì hiện bóng của nó đúng chỗ sẽ đứng</summary>
        VienSang Vien(string id, Vector3 p)
        {
            if (id == "captain") return VienSang.Vat(captain); if (id == "trai") return VienSang.Vat(dongCoc); if (id == "ghebau") return VienSang.Vat(boats[0].transform); if (State.Placed.Contains(id)) return VienSang.Vat((id == "mieu" ? mieu : bia).transform);
            if (id == "mieu") return VienSang.Bong(.1f, mieu.transform, binhPhong.transform); if (id == "bia") return VienSang.Bong(.1f, bia.transform); int n = int.Parse(id[4..]);
            return id.StartsWith("cay:") ? VienSang.Bong(.16f, cayConPrefab.transform, Matrix4x4.TRS(p, Quaternion.Euler(0, n * 77, 0), Vector3.one)) : VienSang.Bong(.22f, stakePrefab.transform, Matrix4x4.TRS(p, HuongCoc(n), Vector3.one));
        }
        /// <summary>Mặt khắc chữ quay ra phía có nắng, mỗi cọc lệch một chút</summary>
        Quaternion HuongCoc(int n) => Quaternion.LookRotation(-Bang(sun.transform.forward)) * Quaternion.Euler(0, n * 47 % 24 - 12, 0);
        void OnDestroy() { CaiDat.Doi -= ApDungCaiDat; dungHinh?.Bo(); if (Dung) Time.timeScale = tocDo; foreach (var s in spots) s.vien?.Bo(); spots.Clear(); if (CauNoi.Song != song) song?.Bo(); }
        Vector3 Ground(IslandContent.Mark m) => Content.height.OnGround(m.Pos.x, m.Pos.z);
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y = 0; return Vector3.Distance(a, b); }

        // ---------- Vòng chính ----------
        void Update()
        {
            var k = Keyboard.current; var mouse = Mouse.current;
            if (k != null && k.escapeKey.wasPressedThisFrame) { if (Dung) ChoiTiep(); else TamDung(); }
            dungHinh?.Khung(Dung); if (GhiKhung()) return; if (Dung) return; bool free = !Busy && !ui.HasModal && !cutscene && !driving;
            player.locked = !free;
            near = free ? spots.Where(s => Flat(player.transform.position, s.foot) < s.radius + Reach).OrderBy(s => Flat(player.transform.position, s.foot) - s.radius - (s.primary ? .6f : 0) + (s.chua != null ? 6 : 0)).FirstOrDefault() : null;
            foreach (var s in spots) if (s.vien != null) { s.vien.an = !free || cam.Intro < 1; s.vien.ganLai = s == near; s.vien.manh = s == near ? 1 : s.primary ? .85f : .5f; }
            if (k != null)
            {
                if (k.mKey.wasPressedThisFrame) { GameAudio.Muted = !GameAudio.Muted; ui.Toast(GameAudio.Muted ? "Đã tắt tiếng" : "Đã bật tiếng"); }
                bool go = k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame;
                if (choNhip && go) bamNhip = true;
                else if (ui.Talking && go) ui.TalkNext();
                else if (State.HammerSlot > 0 && go) Strike();
                else if (free && near != null && go) Act(near.id);
                else if (free && k.hKey.wasPressedThisFrame) HienGoiY(Mathf.Max(1, mucNhac), true);
            }
            if (choNhip && mouse != null && mouse.leftButton.wasPressedThisFrame) bamNhip = true;
            if (free && mouse != null && mouse.leftButton.wasPressedThisFrame) Click(mouse.position.ReadValue());
            DemNhac(free, k, mouse); TickTide(free); TickHammer(); TickGiu();
            if (!cutscene) ui.Tags(spots, near, cam.GetComponent<Camera>(), player.transform.position, free && cam.Intro >= 1);
            caiThuyen.speaking = ui.Talking && sound.Speaking && noi != "nhat";
            if (free && !saidDone && State.AllDone && Time.time > choKet) { saidDone = true; Say(() => StartCoroutine(CaiRaGhe()), "done"); }
        }
        void Click(Vector2 at)
        {
            if (ui.Over(at)) return;
            var c = cam.GetComponent<Camera>();
            SpotMarker hit = null; float best = 60 * Screen.height / 1080f;
            foreach (var s in spots) { var p = c.WorldToScreenPoint(s.foot + Vector3.up * (s.lift * .5f)); float d = p.z > 0 ? Vector2.Distance(p, at) : 9999; if (d < best) { best = d; hit = s; } }
            if (hit != null) { WalkAndDo(hit.id); return; }
            if (Physics.Raycast(c.ScreenPointToRay(at), out var h, 200)) player.GoTo(h.point, .25f);
        }
        /// <summary>Đi tới chỗ có viền sáng rồi làm việc ở đó</summary>
        public void WalkAndDo(string id) { var s = spots.Find(x => x.id == id); if (s != null) player.GoTo(s.foot, s.radius + .9f, () => Act(id)); }

        void TickTide(bool free)
        {
            bool on = State.Ordered && !State.AllDone && !cutscene;
            if (on && free)
            {
                tideLeft -= Time.deltaTime;
                if (tideLeft <= 0) { tideLeft = Content.tideSeconds; sound.Sfx("wave"); var fall = State.TideRose(); foreach (int n in fall) if (standing.Remove(n, out var st)) StartCoroutine(Topple(st, n)); ui.Toast(fall.Count > 0 ? string.Format(Content.tideTopple, fall.Count) : Content.tideWarning); }
            }
            ui.Tide(tideLeft, on && free);
            waterY = Mathf.Lerp(waterY, on ? (1 - tideLeft / Content.tideSeconds) * TideRise : 0, 1 - Mathf.Exp(-.8f * Time.deltaTime));
            water.position = Vector3.up * waterY; foreach (var b in boats) b.tide = waterY;
        }

        // ---------- Việc trên đảo ----------
        public void Act(string id)
        {
            if (Busy || ui.HasModal || cutscene || driving) return;
            player.Cancel(); ui.HideKeys(); ui.HideHint();
            var s = spots.Find(x => x.id == id); if (s != null) player.Face(s.foot);
            if (s?.chua != null) { sound.Sfx("miss", .6f); ui.Toast(s.chua); return; }
            ThoiNhac();
            if (id == "captain") Say(() => { doiTruong.DiCung(); State.ReceiveOrder(); sound.Sfx("stamp"); ui.Toast("Đã ghi vào Sổ Hải Trình: " + Content.NoteOf("trai").title); ui.Nam(Content.moc.lenh); }, "order1", "order2", "thuy_quan", "order3", "nhat_cung", "viec_mieu"); // nghe lệnh xong thì ông đi cùng
            else if (id == "mieu" || id == "bia") { if (State.Placed.Contains(id)) OpenNote(id); else StartCoroutine(Build(id)); }
            else if (id == "trai") ui.Inscription(Content, State, sound.Sfx, xong => StartCoroutine(KhacCoc(xong)), () => StartCoroutine(MangCoc()));
            else if (id.StartsWith("cay:")) StartCoroutine(Dig(int.Parse(id[4..])));
            else if (id.StartsWith("coc:")) StartHammer(int.Parse(id[4..]));
            else if (id == "ghebau") { var r = State.TryLeave(); if (r == IslandState.Leave.Aground) StartCoroutine(RunAground()); else if (r == IslandState.Leave.Safe) StartCoroutine(Leave()); }
        }
        void Say(Action then, params string[] ids)
        {
            void Next(int i)
            {
                sound.StopVoice(); if (i >= ids.Length) { then?.Invoke(); return; }
                var l = Content.LineOf(ids[i]); sound.Voice(GiongCua(l)); noi = l.ai; ui.Talk(l.text, l.expr, Ten(l), l.ai == "nhat", () => Next(i + 1));
            }
            Next(0);
        }
        string noi; public static string GiongCua(IslandContent.Line l) => (l.ai == "nhat" ? "PhamHuuNhat_" : "CaiThuyen_") + l.id;
        static string Ten(IslandContent.Line l) => l.ai == "nhat" ? "Chánh đội trưởng Phạm Hữu Nhật" : "Cai thuyền"; static string TenNgan(IslandContent.Line l) => l.ai == "nhat" ? "Phạm Hữu Nhật" : "Cai thuyền";
        void OpenNote(string id) { sound.Sfx("paper"); ui.Note(Content.NoteOf(id), () => { sound.Sfx("stamp"); State.Record(id); cam.Zoom(1); cam.StopLook(); ui.Toast("Đã ghi vào Sổ Hải Trình: " + Content.NoteOf(id).title); NoiViec(); }); }
        void Puff(Vector3 p, int n, float spread)
        {
            for (int i = 0; i < n; i++)
            {
                var r = UnityEngine.Random.insideUnitCircle * spread;
                sand.Emit(new ParticleSystem.EmitParams { position = p + new Vector3(r.x, .1f, r.y), velocity = new Vector3(r.x, 0, r.y).normalized * UnityEngine.Random.Range(.4f, 1.6f) + Vector3.up * UnityEngine.Random.Range(1f, 2.8f), startSize = UnityEngine.Random.Range(.07f, .22f), rotation3D = UnityEngine.Random.insideUnitSphere * 180 }, 1);
            }
        }

        // ---------- Đóng cọc ----------
        void StartHammer(int n)
        {
            if (!State.StartHammer(n)) return;
            driving = LayCoc(n);
            striking = holdButton = giuXong = false; waveStep = State.WaveComing ? 1 : 0; StartCoroutine(VaoCoc(n));
        }
        void EndHammer(bool nghi = true) { ui.ClearModal(); if (nghi) { player.rig.Hold(PlayerRig.Tool.None); cam.Shot(null); } driving = null; giuXong = false; }
        void TickHammer()
        {
            if (State.HammerSlot == 0 || !driving || !giuXong) return;
            Wave(); if (!Holding) needlePhase += Time.deltaTime * (.95f + State.HammerDepth * .3f); needle = Mathf.PingPong(needlePhase, 1);
            ui.HammerTick(needle, State.HammerDepth);
            var p = driving.position; p.y = Mathf.Lerp(p.y, Content.height.Sample(p.x, p.z) + (1 - State.HammerDepth) * StakeRaise, 1 - Mathf.Exp(-18 * Time.deltaTime)); driving.position = p;
        }
        /// <summary>Đang ghì giữ cọc (Shift hoặc nút trên màn hình); lúc ghì thì không nện được</summary>
        public bool Holding => holdButton || BotHold || Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
        public bool BotHold { get; set; }
        /// <summary>1 = sắp có sóng, 2 = đang báo sóng, 0 = không có</summary>
        public int WaveStep => waveStep;
        void Wave()
        {
            if (waveStep == 0 || Time.time < waveAt) return;
            if (waveStep == 1) { waveStep = 2; waveAt = Time.time + 1.3f; sound.Sfx("rise"); ui.HammerSay(Content.waveWarning, false); if (State.Planted.Count == 2) Noi("nhat_song", 2.4f); return; }
            waveStep = 0; bool hit = State.BigWave(Holding); sound.Sfx("wave"); if (hit) sound.Sfx("miss"); Puff(driving.position, 26, .8f); Bui(driving.position, 9, .7f, new Color(.93f, .98f, 1, .8f), 1.2f); ui.HammerSay(hit ? Content.waveHit : Content.waveHeld, !hit);
        }
        /// <summary>Sóng đánh đổ: cọc bật gốc, ngã ngửa ra cát rồi nằm đó chờ dựng lại</summary>
        IEnumerator Topple(Transform t, int n)
        {
            var q = t.rotation; var p = t.position; cocNam[n] = t; if (t.Find("Model/DaKe") is { } da) da.gameObject.SetActive(false); foreach (var c in t.GetComponentsInChildren<Collider>()) c.enabled = false;
            Puff(p, 14, .5f); for (float k = 0; k < 1 && driving != t; k += Time.deltaTime / .8f) { t.SetPositionAndRotation(p + Vector3.up * (.1f * k), q * Quaternion.Euler(-88 * k * k, 0, 0)); yield return null; }
            if (driving != t) { t.SetPositionAndRotation(p + Vector3.up * .1f, q * Quaternion.Euler(-88, 0, 0)); Puff(p, 10, .6f); sound.Sfx("thud", .5f); }
        }
        public float Needle => needle;
        public void Strike() { if (State.HammerSlot > 0 && giuXong && !striking && !Holding && Time.time - strikeAt > .34f) StartCoroutine(DoStrike()); }
        IEnumerator DoStrike()
        {
            striking = true; strikeAt = Time.time; bool good = Mathf.Abs(needle - .5f) <= hammerZone / 2; player.rig.Swing();
            yield return new WaitForSeconds(.14f);
            sound.Sfx(good ? "thud" : "miss"); ui.HammerHit(good); Puff(driving.position, good ? 12 : 5, .3f); striking = false;
            var stake = driving; int slot = State.HammerSlot; if (!State.Hit(good)) yield break; standing[slot] = stake; waveStep = 0;
            var g = Content.height.OnGround(stake.position.x, stake.position.z); stake.position = g;
            yield return new WaitForSeconds(.2f); int ke = KeTiep(slot); EndHammer(ke == 0); StartCoroutine(ChenDa(stake, ke > 0)); if (ke > 0) StartHammer(ke);
            if (State.Planted.Count == IslandState.Stakes) { choKet = Time.time + 5.5f; ui.Toast(Content.chu.du); ui.Nam(Content.moc.coc); } // chờ Chánh đội trưởng nói xong rồi cai thuyền mới gọi ra ghe
        }
    }
}
