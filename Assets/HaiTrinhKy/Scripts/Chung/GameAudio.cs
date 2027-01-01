using System;
using UnityEngine;

namespace HTK
{
    /// <summary>Tiếng động, tiếng sóng nền và giọng đọc. Tên clip = tên file (giọng: CaiThuyen_order1...).</summary>
    public class GameAudio : MonoBehaviour
    {
        /// <summary>voices: bản thử không có giọng đọc (góp ý D1) nên để trống; thu giọng xong thì gắn lại ở đây</summary>
        public AudioClip[] sfx, voices = { };
        public AudioClip sea;
        [Range(0, 1)] public float seaVolume = .35f, sfxVolume = .7f, voiceVolume = 1;
        AudioSource seaSrc, sfxSrc, voiceSrc;

        void Awake()
        {
            if (CauNoi.TuGame) { seaVolume *= CaiDat.Nhac / .6f; sfxVolume = CaiDat.HieuUng; voiceVolume = CaiDat.Giong; }
            seaSrc = Add(sea, true, seaVolume); sfxSrc = Add(null, false, sfxVolume); voiceSrc = Add(null, false, voiceVolume);
            if (sea) seaSrc.Play();
        }
        AudioSource Add(AudioClip c, bool loop, float v)
        {
            var a = gameObject.AddComponent<AudioSource>(); a.clip = c; a.loop = loop; a.volume = v; a.playOnAwake = false; a.spatialBlend = 0; return a;
        }
        public void Sfx(string id) => Sfx(id, 1);
        /// <summary>to: 0–1; tocDo: phát chậm hơn cho trầm xuống (tiếng gỗ sập, bánh răng nặng)</summary>
        public void Sfx(string id, float to, float tocDo = 1)
        {
            var c = Array.Find(sfx, x => x && x.name == id); if (!c) return; if (tocDo == 1) { sfxSrc.PlayOneShot(c, to); return; }
            if (!chamSrc) chamSrc = Add(null, false, sfxVolume); chamSrc.volume = sfxVolume * to; chamSrc.pitch = tocDo; chamSrc.clip = c; chamSrc.Play();
        }
        /// <summary>Đổi nền âm của màn (nen_archive, nen_sea, nen_storm, nen_office), chuyển êm</summary>
        public void Nen(string id) { nenMoi = id == null ? null : Array.Find(sfx, x => x && x.name == id); }
        [NonSerialized] public float nenVolume = .33f; AudioClip nenMoi; float nenMuc; AudioSource chamSrc;
        public void Volume(float hieuUng, float giong) { sfxVolume = hieuUng; voiceVolume = giong; if (!sfxSrc) return; sfxSrc.volume = hieuUng; voiceSrc.volume = giong; }
        public void Voice(string id)
        {
            voiceSrc.Stop(); var c = Array.Find(voices, x => x && x.name == id);
            if (c) { voiceSrc.clip = c; voiceSrc.Play(); }
        }
        public void StopVoice() => voiceSrc.Stop();
        /// <summary>Tạm dừng game thì giọng đọc cũng dừng, chơi tiếp thì đọc nốt câu</summary>
        public void TamNgung(bool co) { if (!voiceSrc) return; if (co) voiceSrc.Pause(); else voiceSrc.UnPause(); }
        public bool Speaking => voiceSrc.isPlaying;
        void Update()
        {
            if (sea) { seaSrc.volume = seaVolume * (Speaking ? .55f : 1); return; }
            bool doi = seaSrc.clip != nenMoi; nenMuc = Mathf.MoveTowards(nenMuc, doi ? 0 : 1, Time.unscaledDeltaTime * .8f);
            if (doi && nenMuc <= 0) { seaSrc.clip = nenMoi; if (nenMoi) seaSrc.Play(); }
            seaSrc.volume = nenVolume * nenMuc * (Speaking ? .45f : 1);
        }
        public static bool Muted { get => AudioListener.volume == 0; set => AudioListener.volume = value ? 0 : 1; }
    }
}
