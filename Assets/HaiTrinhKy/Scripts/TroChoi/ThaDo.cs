using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Luật thả dây dò nhìn ngang: ghe trôi trên mặt nước, thả chì thẳng xuống, chì chạm đáy thì đọc được độ sâu; vướng cá thì phải kéo lên thả lại.
    /// x tính bằng mét cảnh (sang phải), độ sâu tính bằng sải. Thuần luật, test được. Hình do MatCat vẽ.
    /// </summary>
    public class ThaDo
    {
        public enum Pha { Cho, Xuong, Cham, Keo }
        public enum Vua { Khong, Cham, Vuong }
        public class Ca { public float x, sau, tam, bien, toc, r = 1.5f, pha; public bool quay; }
        /// <summary>Các mốc đáy (x, độ sâu) xếp từ trái sang phải</summary>
        public readonly Vector2[] day; public readonly Ca[] ca; public readonly float rong, dong;
        public float x, v, sau, gio; public Pha pha; public Vua vua; public int lai; public int ketQua { get; private set; } float cho;

        public ThaDo(IEnumerable<Vector2> day, IEnumerable<Ca> ca, float rong, float dong) { this.day = day.OrderBy(p => p.x).ToArray(); this.ca = ca.ToArray(); this.rong = rong; this.dong = dong; Boi(0); }
        public float Day(float x)
        {
            if (x <= day[0].x) return day[0].y; for (int i = 1; i < day.Length; i++) if (x <= day[i].x) { float t = (x - day[i - 1].x) / Mathf.Max(.01f, day[i].x - day[i - 1].x); return Mathf.Lerp(day[i - 1].y, day[i].y, t * t * (3 - 2 * t)); } return day[^1].y;
        }
        public bool Tha() { if (pha != Pha.Cho) return false; pha = Pha.Xuong; sau = 0; return true; }
        void Boi(float dt) { foreach (var c in ca) { float cu = c.x; c.pha += dt * c.toc; c.x = c.tam + Mathf.Sin(c.pha) * c.bien; if (dt > 0) c.quay = c.x < cu; } }
        public void Buoc(float dt)
        {
            gio += dt; Boi(dt); float muon = pha == Pha.Cho ? lai * 14 + dong * Mathf.Sin(gio * .55f) : 0; v += (muon - v) * (1 - Mathf.Exp(-dt * (pha == Pha.Cho ? 3 : 9))); x += v * dt; if (Mathf.Abs(x) > rong) { x = Mathf.Sign(x) * rong; v = 0; }
            if (pha == Pha.Xuong)
            {
                sau += 6.5f * dt; if (ca.Any(c => Mathf.Abs(c.x - x) < c.r && Mathf.Abs(c.sau - sau) < .45f)) { vua = Vua.Vuong; pha = Pha.Keo; return; }
                if (sau >= Day(x)) { sau = Day(x); ketQua = Mathf.RoundToInt(sau); vua = Vua.Cham; pha = Pha.Cham; cho = .75f; }
            }
            else if (pha == Pha.Cham) { if ((cho -= dt) <= 0) pha = Pha.Keo; }
            else if (pha == Pha.Keo) { sau -= 19 * dt; if (sau <= 0) { sau = 0; pha = Pha.Cho; } }
        }

        /// <summary>Mặt cắt dải rạn có ba luồng: đáy luồng phẳng đúng độ sâu trong LEGS, giữa các luồng là rạn nhô</summary>
        public static ThaDo BaLuong(int[] sauLuong, float[] xLuong)
        {
            const float ran = 1.5f; var p = new List<Vector2>(); var ca = new List<Ca>(); for (int i = 0; i < 3; i++) { float c = xLuong[i]; p.Add(new(c - 8.6f, ran)); p.Add(new(c - 5.6f, sauLuong[i])); p.Add(new(c + 5.6f, sauLuong[i])); p.Add(new(c + 8.6f, ran)); }
            for (int i = 0; i < 3; i++) if (sauLuong[i] >= 3) ca.Add(new Ca { tam = xLuong[i], sau = 1.7f, bien = 5, toc = 1.1f + .25f * i, pha = i * 2 }); return new(p, ca, 26, 0) { x = 0 };
        }
        /// <summary>Mặt cắt quanh vành rạn: các mỏm san hô (x, độ sâu) nhô lên giữa đáy sâu</summary>
        public static ThaDo VanhRan(J d)
        {
            var p = new List<Vector2>(); float sauDay = d["day"].F; foreach (var m in d["mom"]) { float x = m[0].F; p.Add(new(x - 5.2f, sauDay + 1.2f * Mathf.Sin(x))); p.Add(new(x - 1.9f, m[1].F)); p.Add(new(x + 1.9f, m[1].F)); p.Add(new(x + 5.2f, sauDay + 1.2f * Mathf.Cos(x))); }
            return new(p, d["ca"].Select((c, i) => new Ca { tam = c[0].F, sau = c[1].F, bien = c[2].F, toc = c[3].F, pha = i * 1.7f }), d["rong"].F, d["dong"].F);
        }
        public const float NuaMom = 2.6f;
    }
}
