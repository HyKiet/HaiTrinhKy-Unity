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
    /// Muốn thay hình một vật: mở prefab trong Art/Prefabs, không cần đụng tới file này.
    /// </summary>
    public class IslandGame : MonoBehaviour
    {
        public TextAsset data;
        public PlayerController player;
        public OrbitCamera cam;
        public IslandUI ui;
        public GameAudio sound;
        public NpcPose caiThuyen;
        public Transform captain, water;
        public GameObject mieu, binhPhong, bia, stakePrefab, treePrefab, shipPrefab;
        public BoatBob[] boats;
        public ParticleSystem sand;
        public Light sun;
        public Renderer sky;
        public Material markerMaterial, markerSideMaterial;
        /// <summary>Đầu cầu ván trên cát, và chỗ bước lên boong</summary>
        public Vector3 dock, deck;
        [Range(.1f, 1)] public float hammerZone = .26f;

        const float TideRise = .9f, StakeRaise = .3f, Reach = 2.1f;
        static readonly Vector2[] TreeOffsets = { new(7.4f, -1.6f), new(5.2f, -7.8f), new(-2.6f, -8.9f), new(-7.6f, -4.6f), new(8.6f, 4.2f), new(-8.4f, 3.6f) };

        public IslandState State { get; private set; }
        public IslandContent Content { get; private set; }
        public bool Busy { get; private set; }
        readonly List<SpotMarker> spots = new(); SpotMarker near;
        Vector3[] trees; IslandContent.Mark[] slots; float tideLeft, waterY, idle; bool saidDone, cutscene;
        readonly Dictionary<int, Transform> standing = new(); Transform driving; float waveAt; int waveStep; bool holdButton; float strikeAt = -9, needlePhase, needle; bool striking;

        void Awake()
        {
            Content = IslandContent.Load(data); State = new IslandState(Content.trees); slots = Content.StakeSlots(); tideLeft = Content.tideSeconds;
            player.ground = Content.height;
            var m = mieu.transform.position;
            trees = TreeOffsets.Select(o => Content.height.OnGround(m.x + o.x, m.z + o.y)).Where(p => p.y > -.15f).Take(Content.trees).ToArray();
            foreach (var g in new[] { mieu, binhPhong, bia }) g.SetActive(false);
        }
        IEnumerator Start()
        {
            var spawn = Content.MarkOf("Mark_Spawn").Pos; var to = captain.position - spawn; to.y = 0;
            var at = spawn + to.normalized * 6; player.Teleport(Content.height.OnGround(at.x, at.z) + Vector3.up * .1f);
            player.transform.rotation = Quaternion.LookRotation(to); cam.yaw = Quaternion.LookRotation(to).eulerAngles.y;
            cam.PlayIntro(new Vector3(-62, 34, 66), new Vector3(-8, 0, 2));
            State.Changed += Refresh; Refresh();
            Busy = true; player.locked = true;
            yield return new WaitForSeconds(2.6f);
            player.locked = false; Busy = false;
            Say(null, "open");
        }

        // ---------- Mũi tên chỉ việc ----------
        void Refresh()
        {
            var want = new List<(string id, string label, Vector3 p, float r, float lift, bool primary)>();
            var s = State; bool m = s.Recorded.Contains("mieu"), b = s.Recorded.Contains("bia"), t = s.Trees.Count >= s.TreesNeeded;
            if (!s.Ordered) want.Add(("captain", "Nhận chỉ dụ", captain.position, 1.2f, 2.5f, true));
            else
            {
                if (!m) want.Add(("mieu", s.Placed.Contains("mieu") ? "Ghi chép về miếu" : "Đặt miếu", mieu.transform.position, 5.2f, s.Placed.Contains("mieu") ? 7 : 2.4f, true));
                if (!b) want.Add(("bia", s.Placed.Contains("bia") ? "Ghi chép về bia đá" : "Dựng bia đá", bia.transform.position, 1.3f, 3, m));
                if (!t) { bool first = true; for (int i = 0; i < trees.Length; i++) if (!s.Trees.Contains(i + 1)) { want.Add(("cay:" + (i + 1), "Trồng cây", trees[i], .5f, 1.6f, m && b && first)); first = false; } }
                if (!s.Inscribed) want.Add(("trai", "Khắc chữ lên cọc", captain.position, 1.2f, 2.5f, m && b && t));
                else { bool first = true; foreach (var x in slots) if (!s.Planted.Contains(x.order) && s.HammerSlot != x.order) { want.Add(("coc:" + x.order, "Cọc " + x.order, Ground(x), .35f, 1.7f, m && b && t && first)); first = false; } }
                if (s.CoreDone) want.Add(("ghebau", "Lên ghe bầu, trở về", dock, 1, 2.2f, s.AllDone));
            }
            foreach (var x in spots.Where(x => want.All(w => w.id != x.id)).ToList()) { spots.Remove(x); Destroy(x.gameObject); }
            foreach (var w in want)
            {
                var x = spots.Find(q => q.id == w.id); if (!x) { x = SpotMarker.Create(transform, markerMaterial); spots.Add(x); }
                x.id = w.id; x.label = w.label; x.foot = w.p; x.radius = w.r; x.lift = w.lift; x.primary = w.primary;
                x.GetComponent<MeshRenderer>().sharedMaterial = w.primary ? markerMaterial : markerSideMaterial;
            }
            ui.Quest(s.Quest(), Mathf.Min(7, s.StepsDone + 1)); idle = 0;
        }
        Vector3 Ground(IslandContent.Mark m) => Content.height.OnGround(m.Pos.x, m.Pos.z);
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y = 0; return Vector3.Distance(a, b); }

        // ---------- Vòng chính ----------
        void Update()
        {
            var k = Keyboard.current; var mouse = Mouse.current;
            bool free = !Busy && !ui.HasModal && !cutscene;
            player.locked = !free;
            near = free ? spots.Where(s => Flat(player.transform.position, s.foot) < s.radius + Reach).OrderBy(s => Flat(player.transform.position, s.foot) - s.radius - (s.primary ? .6f : 0)).FirstOrDefault() : null;
            foreach (var s in spots) s.gameObject.SetActive(free && Vector3.Distance(cam.transform.position, s.Tip) > 4.5f);
            if (k != null)
            {
                if (k.mKey.wasPressedThisFrame) { GameAudio.Muted = !GameAudio.Muted; ui.Toast(GameAudio.Muted ? "Đã tắt tiếng" : "Đã bật tiếng"); }
                bool go = k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame;
                if (ui.Talking && (go || k.eKey.wasPressedThisFrame)) ui.TalkNext();
                else if (State.HammerSlot > 0 && go) Strike();
                else if (free && near && (k.eKey.wasPressedThisFrame || go)) Act(near.id);
                else if (free && k.hKey.wasPressedThisFrame) ui.Hint(State.Hint(Content.hints));
                if (k.anyKey.wasPressedThisFrame) idle = 0;
            }
            if (free && mouse != null && mouse.leftButton.wasPressedThisFrame) Click(mouse.position.ReadValue());
            if (free) { idle += Time.deltaTime; if (idle > 45) { idle = 0; ui.Hint(State.Hint(Content.hints)); } } else ui.HideHint();
            TickTide(free); TickHammer();
            if (!cutscene) ui.Tags(spots, near, cam.GetComponent<Camera>(), player.transform.position, free && cam.Intro >= 1);
            caiThuyen.speaking = ui.Talking && sound.Speaking;
            if (free && !saidDone && State.AllDone) { saidDone = true; Say(null, "done"); }
        }
        void Click(Vector2 at)
        {
            idle = 0; if (ui.Over(at)) return;
            var c = cam.GetComponent<Camera>();
            SpotMarker hit = null; float best = 60 * Screen.height / 1080f;
            foreach (var s in spots) { var p = c.WorldToScreenPoint(s.transform.position + Vector3.up * .5f); float d = p.z > 0 ? Vector2.Distance(p, at) : 9999; if (d < best) { best = d; hit = s; } }
            if (hit) { WalkAndDo(hit.id); return; }
            if (Physics.Raycast(c.ScreenPointToRay(at), out var h, 200)) player.GoTo(h.point, .25f);
        }
        /// <summary>Đi tới mũi tên rồi làm việc ở đó</summary>
        public void WalkAndDo(string id) { var s = spots.Find(x => x.id == id); if (s) player.GoTo(s.foot, s.radius + .9f, () => Act(id)); }

        void TickTide(bool free)
        {
            bool on = State.Ordered && !State.AllDone && !cutscene;
            if (on && free)
            {
                tideLeft -= Time.deltaTime;
                if (tideLeft <= 0) { tideLeft = Content.tideSeconds; sound.Sfx("wave"); var fall = State.TideRose(); foreach (int n in fall) if (standing.Remove(n, out var st)) StartCoroutine(Topple(st)); ui.Toast(fall.Count > 0 ? string.Format(Content.tideTopple, fall.Count) : Content.tideWarning); }
            }
            ui.Tide(tideLeft, on && free);
            waterY = Mathf.Lerp(waterY, on ? (1 - tideLeft / Content.tideSeconds) * TideRise : 0, 1 - Mathf.Exp(-.8f * Time.deltaTime));
            water.position = Vector3.up * waterY; foreach (var b in boats) b.tide = waterY;
        }

        // ---------- Việc trên đảo ----------
        public void Act(string id)
        {
            if (Busy || ui.HasModal || cutscene) return;
            player.Cancel(); ui.HideKeys(); ui.HideHint();
            var s = spots.Find(x => x.id == id); if (s) player.Face(s.foot);
            if (id == "captain") Say(() => { State.ReceiveOrder(); sound.Sfx("stamp"); ui.Toast("Đã ghi vào Sổ Hải Trình: " + Content.NoteOf("trai").title); }, "order1", "order2", "order3");
            else if (id == "mieu" || id == "bia") { if (State.Placed.Contains(id)) OpenNote(id); else StartCoroutine(Build(id)); }
            else if (id == "trai") ui.Inscription(Content, State, sound.Sfx, () => { State.FinishInscription(); ui.Toast("Đã khắc xong. Mang cọc ra bờ đông."); });
            else if (id.StartsWith("cay:")) StartCoroutine(Dig(int.Parse(id[4..])));
            else if (id.StartsWith("coc:")) StartHammer(int.Parse(id[4..]));
            else if (id == "ghebau") { var r = State.TryLeave(); if (r == IslandState.Leave.Aground) StartCoroutine(RunAground()); else if (r == IslandState.Leave.Safe) StartCoroutine(Leave()); }
        }
        void Say(Action then, params string[] ids)
        {
            void Next(int i)
            {
                sound.StopVoice(); if (i >= ids.Length) { then?.Invoke(); return; }
                var l = Content.LineOf(ids[i]); sound.Voice("CaiThuyen_" + l.id); ui.Talk(l.text, l.expr, () => Next(i + 1));
            }
            Next(0);
        }
        void OpenNote(string id) { sound.Sfx("paper"); ui.Note(Content.NoteOf(id), () => { sound.Sfx("stamp"); State.Record(id); cam.Zoom(1); cam.StopLook(); ui.Toast("Đã ghi vào Sổ Hải Trình: " + Content.NoteOf(id).title); }); }
        void Puff(Vector3 p, int n, float spread)
        {
            for (int i = 0; i < n; i++)
            {
                var r = UnityEngine.Random.insideUnitCircle * spread;
                sand.Emit(new ParticleSystem.EmitParams { position = p + new Vector3(r.x, .1f, r.y), velocity = new Vector3(r.x, 0, r.y).normalized * UnityEngine.Random.Range(.4f, 1.6f) + Vector3.up * UnityEngine.Random.Range(1f, 2.8f), startSize = UnityEngine.Random.Range(.07f, .22f), rotation3D = UnityEngine.Random.insideUnitSphere * 180 }, 1);
            }
        }
        /// <summary>Lùi ra khỏi nền móng trước khi công trình mọc lên</summary>
        IEnumerator StepBack(Vector3 c, float r)
        {
            var p = player.transform.position; var d = p - c; d.y = 0; if (d.magnitude >= r) yield break;
            // Miếu: luôn lùi ra phía mặt tiền để không bị kẹt giữa miếu và bia
            var to = c + (d.magnitude < .3f ? Vector3.forward : d.normalized) * (r + .3f);
            bool ok = false; player.GoTo(to, .25f, () => ok = true); float t = 0; while (!ok && (t += Time.deltaTime) < 2) yield return null;
            player.Cancel(); player.Face(c);
        }
        IEnumerator Build(string id)
        {
            Busy = true; bool m = id == "mieu"; var main = m ? mieu : bia; var c = main.transform.position;
            yield return StepBack(c, m ? 6.2f : 2); cam.Zoom(m ? 1.7f : 1.1f); cam.LookToward(m ? c + Vector3.back * 2 : c);
            State.Place(id); float dur = m ? 2.6f : 1.9f; var parts = m ? new[] { mieu, binhPhong } : new[] { bia };
            var home = parts.Select(p => p.transform.position).ToArray(); float h = m ? 7.5f : 3.2f; int thuds = 0;
            foreach (var p in parts) p.SetActive(true);
            for (float t = 0; t < dur; t += Time.deltaTime)
            {
                float k = t / dur; if (k >= thuds * .36f && thuds < 3) { thuds++; sound.Sfx("thud"); Puff(c, m ? 40 : 14, m ? 4 : 1); }
                // ba nhịp dựng, mỗi nhịp nhô lên một đoạn
                float seg = Mathf.Min(2.999f, k * 3), rise = (Mathf.Floor(seg) + Mathf.SmoothStep(0, 1, Mathf.Clamp01((seg % 1) * 1.5f))) / 3;
                for (int i = 0; i < parts.Length; i++) parts[i].transform.position = home[i] + Vector3.down * (h * (1 - rise));
                yield return null;
            }
            for (int i = 0; i < parts.Length; i++) parts[i].transform.position = home[i];
            sound.Sfx("pop"); Busy = false; OpenNote(id);
        }
        IEnumerator Dig(int n)
        {
            Busy = true; var p = trees[n - 1]; yield return Approach(p, 1.15f);
            player.rig.Hold(PlayerRig.Tool.Hoe);
            for (int i = 0; i < 3; i++) { player.rig.Swing(); yield return new WaitForSeconds(.38f); sound.Sfx("thud"); Puff(p, 10, .3f); yield return new WaitForSeconds(.24f); }
            yield return new WaitForSeconds(.2f); player.rig.Hold(PlayerRig.Tool.None);
            var tree = Instantiate(treePrefab, p, Quaternion.Euler(0, n * 77, 0), transform); foreach (var col in tree.GetComponentsInChildren<Collider>()) col.enabled = false;
            StartCoroutine(Grow(tree.transform, .36f + .04f * n)); State.PlantTree(n); sound.Sfx("pop"); Busy = false;
            int left = State.TreesNeeded - State.Trees.Count;
            ui.Toast(left > 0 ? $"Cây đã bén đất. Còn {left} chỗ trồng." : "Đủ cây quanh miếu. Thuyền bè sẽ nhận ra đảo từ xa.");
        }
        static IEnumerator Grow(Transform t, float size)
        {
            for (float k = 0; k < 1; k += Time.deltaTime / 1.1f) { float e = 1 - Mathf.Pow(1 - k, 3); t.localScale = Vector3.one * (size * (e + .18f * Mathf.Sin(k * Mathf.PI) * (1 - k))); yield return null; }
            t.localScale = Vector3.one * size;
        }
        /// <summary>Đứng đúng tầm dụng cụ, quay mặt vào việc</summary>
        IEnumerator Approach(Vector3 p, float dist)
        {
            var d = player.transform.position - p; d.y = 0; var to = p + (d.sqrMagnitude < .01f ? Vector3.forward : d.normalized) * dist;
            bool ok = false; player.GoTo(to, .12f, () => ok = true); float t = 0; while (!ok && (t += Time.deltaTime) < 1.2f) yield return null;
            player.Cancel(); player.Face(p); yield return new WaitForSeconds(.2f);
        }

        // ---------- Đóng cọc ----------
        void StartHammer(int n)
        {
            if (!State.StartHammer(n)) return;
            var x = slots.First(q => q.order == n); driving = Instantiate(stakePrefab, Ground(x) + Vector3.up * StakeRaise, Quaternion.Euler(0, n * 36, 0), transform).transform;
            needlePhase = 0; striking = false; holdButton = false; cam.Zoom(.62f); waveStep = State.WaveComing ? 1 : 0; waveAt = Time.time + 1.2f;
            StartCoroutine(Approach(driving.position, .95f)); player.rig.Hold(PlayerRig.Tool.Mallet);
            ui.Hammer(n, hammerZone, Strike, () => { if (striking) return; State.CancelHammer(); Destroy(driving.gameObject); EndHammer(); }, Content.waveHold, on => holdButton = on);
        }
        void EndHammer() { ui.ClearModal(); player.rig.Hold(PlayerRig.Tool.None); cam.Zoom(1); driving = null; }
        void TickHammer()
        {
            if (State.HammerSlot == 0 || !driving) return;
            Wave(); if (!Holding) needlePhase += Time.deltaTime * (2.2f + State.HammerDepth * 1.2f); needle = (Mathf.Sin(needlePhase) + 1) / 2;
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
            if (waveStep == 1) { waveStep = 2; waveAt = Time.time + 1.5f; sound.Sfx("rise"); ui.HammerSay(Content.waveWarning, false); return; }
            waveStep = 0; bool hit = State.BigWave(Holding); sound.Sfx("wave"); if (hit) sound.Sfx("miss"); Puff(driving.position, 26, .8f); ui.HammerSay(hit ? Content.waveHit : Content.waveHeld, !hit);
        }
        IEnumerator Topple(Transform t)
        {
            var q = t.rotation; var p = t.position; Puff(p, 14, .5f); for (float k = 0; k < 1; k += Time.deltaTime / .8f) { t.SetPositionAndRotation(p + Vector3.down * (.25f * k * k), q * Quaternion.Euler(84 * k * k, 0, 0)); yield return null; }
            yield return new WaitForSeconds(1.5f); Destroy(t.gameObject);
        }
        public float Needle => needle;
        public void Strike() { if (State.HammerSlot > 0 && !striking && !Holding && Time.time - strikeAt > .42f) StartCoroutine(DoStrike()); }
        IEnumerator DoStrike()
        {
            striking = true; strikeAt = Time.time; bool good = Mathf.Abs(needle - .5f) <= hammerZone / 2; player.rig.Swing();
            yield return new WaitForSeconds(.16f);
            sound.Sfx(good ? "thud" : "miss"); ui.HammerHit(good); Puff(driving.position, good ? 12 : 5, .3f); striking = false;
            var stake = driving; int slot = State.HammerSlot; if (!State.Hit(good)) yield break; standing[slot] = stake; waveStep = 0;
            var g = Content.height.OnGround(stake.position.x, stake.position.z); stake.position = g;
            yield return new WaitForSeconds(.25f); EndHammer();
            if (State.Planted.Count == IslandState.Stakes) ui.Toast("Đủ 10 cọc mốc dọc bờ đông!");
        }

        // ---------- Tàu buôn và rời đảo ----------
        /// <summary>Ngả nắng về chiều trong cảnh tàu buôn (0 = ban ngày, 1 = chiều tối)</summary>
        IEnumerator Dusk(float to)
        {
            day ??= (sun.color, sun.intensity, RenderSettings.fogColor, RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor); var d = day.Value; float from = dusk;
            for (float t = 0; t <= 1; t += Time.deltaTime / 2.5f)
            {
                dusk = Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, t));
                sun.color = Color.Lerp(d.sun, new Color(1, .62f, .36f), dusk); sun.intensity = Mathf.Lerp(d.power, .95f, dusk); sky.material.SetColor("_BaseColor", Color.Lerp(Color.white, new Color(1, .70f, .60f), dusk));
                RenderSettings.fogColor = Color.Lerp(d.fog, new Color(.93f, .68f, .56f), dusk); RenderSettings.ambientSkyColor = Color.Lerp(d.top, new Color(.62f, .55f, .72f), dusk); RenderSettings.ambientEquatorColor = Color.Lerp(d.side, new Color(.78f, .60f, .58f), dusk);
                yield return null;
            }
        }
        (Color sun, float power, Color fog, Color top, Color side)? day; float dusk;

        IEnumerator Ship(bool aground, Action<Transform> started)
        {
            var from = new Vector3(-175, 0, -55); Vector3[] path;
            if (aground)
            {
                var goal = new Vector3(-18, 0, 8); var p = from; var step = (goal - from).normalized;
                while (Vector3.Distance(p, goal) > 5 && Content.height.Sample(p.x, p.z) < -1.5f) p += step;
                path = new[] { from, Vector3.Lerp(from, p, .5f), p };
            }
            else path = new[] { from, new Vector3(-105, 0, 5), new Vector3(-150, 0, 85) };
            var ship = Instantiate(shipPrefab, from, Quaternion.identity).transform; ship.localScale *= 1.4f; started(ship);
            // Mũi ghe trong model hướng về -X
            var bow = Quaternion.Euler(0, 90, 0); float dur = 6.5f; float tilt = 0;
            Vector3 At(float t) => aground ? Vector3.Lerp(path[0], path[2], t) : Vector3.Lerp(Vector3.Lerp(path[0], path[1] * 1.0f, t), Vector3.Lerp(path[1], path[2], t), t);
            for (float t = 0; t < 1; t += Time.deltaTime / dur)
            {
                float e = aground ? 1 - Mathf.Pow(1 - t, 1.6f) : t; var p = At(e); var d = At(Mathf.Min(1, e + .02f)) - At(Mathf.Max(0, e - .02f)); d.y = 0;
                ship.SetPositionAndRotation(p + Vector3.up * (.15f * Mathf.Sin(Time.time * 1.1f)), Quaternion.LookRotation(d) * bow * Quaternion.Euler(1.8f * Mathf.Sin(Time.time * 1.3f), 0, 0)); yield return null;
            }
            if (!aground) yield break;
            sound.Sfx("bad"); sound.Sfx("wave"); var rest = ship.rotation; var at = ship.position;
            for (float t = 0; t < 1; t += Time.deltaTime / .9f) { tilt = Mathf.SmoothStep(0, 17, t); ship.SetPositionAndRotation(at + Vector3.down * (.5f * t), rest * Quaternion.Euler(tilt, 0, tilt * .25f)); yield return null; }
        }
        IEnumerator RunAground()
        {
            cutscene = true; Busy = true; ui.HudVisible(false); StartCoroutine(Dusk(1)); ui.Caption("Chiều tối, một tàu buôn xuất hiện ngoài khơi…"); Transform ship = null; var look = new Vector3(-150, 6, -45);
            cam.Shot(() => { if (ship) look = Vector3.Lerp(look, ship.position + Vector3.up * 5, 1 - Mathf.Exp(-3 * Time.deltaTime)); return (new Vector3(-24, 13, 30), look, 34f); });
            yield return Ship(true, s => ship = s); yield return new WaitForSeconds(.5f);
            bool back = false; ui.Aground(Content.aground, () => back = true); while (!back) yield return null;
            Destroy(ship.gameObject); StartCoroutine(Dusk(0)); cam.Shot(null); ui.HudVisible(true); cutscene = false; Busy = false; Refresh();
        }
        IEnumerator Leave()
        {
            cutscene = true; Busy = true; ui.HudVisible(false); foreach (var s in spots) s.gameObject.SetActive(false);
            var body = player.transform; player.Release();
            cam.Shot(() => (new Vector3(dock.x + 13, 6.5f, dock.z + 4), Vector3.Lerp(dock, deck, .6f) + Vector3.up * 1.5f, 48f));
            IEnumerator Walk(Vector3 to, float dur)
            {
                var a = body.position; var d = to - a; d.y = 0; player.rig.speed = d.magnitude / dur;
                for (float t = 0; t < 1; t += Time.deltaTime / dur) { body.position = Vector3.Lerp(a, to, t); body.rotation = Quaternion.Slerp(body.rotation, Quaternion.LookRotation(d), .15f); yield return null; }
                body.position = to; player.rig.speed = 0;
            }
            yield return Walk(dock, Mathf.Max(.3f, Flat(body.position, dock) / 4)); yield return Walk(deck, Vector3.Distance(dock, deck) / 5.5f);
            body.SetParent(boats[0].transform, true); boats[0].Sail(); sound.Sfx("wave"); yield return new WaitForSeconds(4);
            StartCoroutine(Dusk(1)); ui.Caption(Content.safePass); Transform ship = null; var look = new Vector3(-140, 8, -30);
            cam.Shot(() => { if (ship) look = Vector3.Lerp(look, ship.position + Vector3.up * 5, 1 - Mathf.Exp(-3 * Time.deltaTime)); return (new Vector3(-24, 13, 30), look, 34f); });
            yield return Ship(false, s => ship = s);
            sound.Sfx("paper"); ui.Ending(Content.leaveLines, Content.leaveCard, () =>
            {
                if (!CauNoi.TuGame) { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); return; }
                CauNoi.TuGame = false; CauNoi.Xong = true; CauNoi.SoLoi = State.Mistakes; SceneManager.LoadScene(CauNoi.CanhGame);
            });
        }
    }
}
