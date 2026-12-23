using System;
using UnityEngine;

namespace HTK
{
    /// <summary>Tiếng động, tiếng sóng nền và giọng đọc. Tên clip = tên file (giọng: CaiThuyen_order1...).</summary>
    public class GameAudio : MonoBehaviour
    {
        public AudioClip[] sfx, voices;
        public AudioClip sea;
        [Range(0, 1)] public float seaVolume = .35f, sfxVolume = .7f, voiceVolume = 1;
        AudioSource seaSrc, sfxSrc, voiceSrc;

        void Awake()
        {
            seaSrc = Add(sea, true, seaVolume); sfxSrc = Add(null, false, sfxVolume); voiceSrc = Add(null, false, voiceVolume);
            if (sea) seaSrc.Play();
        }
        AudioSource Add(AudioClip c, bool loop, float v)
        {
            var a = gameObject.AddComponent<AudioSource>(); a.clip = c; a.loop = loop; a.volume = v; a.playOnAwake = false; a.spatialBlend = 0; return a;
        }
        public void Sfx(string id) { var c = Array.Find(sfx, x => x && x.name == id); if (c) sfxSrc.PlayOneShot(c); }
        public void Voice(string id)
        {
            voiceSrc.Stop(); var c = Array.Find(voices, x => x && x.name == id);
            if (c) { voiceSrc.clip = c; voiceSrc.Play(); }
        }
        public void StopVoice() => voiceSrc.Stop();
        public bool Speaking => voiceSrc.isPlaying;
        void Update() => seaSrc.volume = seaVolume * (Speaking ? .55f : 1);
        public static bool Muted { get => AudioListener.volume == 0; set => AudioListener.volume = value ? 0 : 1; }
    }
}
