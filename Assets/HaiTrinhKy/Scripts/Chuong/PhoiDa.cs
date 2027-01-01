using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>Toạ độ mặt bia theo hướng người nhìn, đơn vị mét. Một lượt kéo chỉ tác động lên một công đoạn.</summary>
    public sealed class PhoiDa
    {
        public enum CongDoan { Got, Mai, Khac, Xong }
        public CongDoan Buoc { get; private set; }
        public const int Cot = 33, Hang = 71;
        public static Vector2 O(int i) => new((i % Cot - 16) * .03125f, i / Cot * .03125f - .25f);
        public readonly float[] Min = new float[Cot * Hang];
        public readonly List<Vector2> Vien = new(), Net = new();
        public readonly bool[] Tach, Khac;
        float diem;
        float Dich => Buoc switch
        {
            CongDoan.Got => Tach.Length,
            CongDoan.Mai => Min.Length * .91f,
            _ => Khac.Length
        };
        public float TiLe => Buoc == CongDoan.Xong ? 1 : Mathf.Clamp01(diem / Dich);

        public PhoiDa()
        {
            // Các cạnh khớp với vai vát của mẫu Bia1956.
            Vector2[] goc = { new(-.57f,-.34f), new(.57f,-.34f), new(.57f,1.92f),
                new(.41f,2.08f), new(-.41f,2.08f), new(-.57f,1.92f) };
            for (int i = 0; i < goc.Length; i++)
            {
                var a = goc[i]; var b = goc[(i + 1) % goc.Length];
                int n = Mathf.CeilToInt(Vector2.Distance(a,b) / .2f);
                for (int j = 0; j < n; j++) Vien.Add(Vector2.Lerp(a,b,(float)j/n));
            }
            Tach = new bool[Vien.Count];
            // Mẫu số 1956. Mỗi nét có các điểm cách nhau tối đa 9 mm, kể cả ở các khúc cong.
            void Ve(float x, params Vector2[] moc)
            {
                Vector2 P(Vector2 q) => new(x + q.x * .019f, .756f + q.y * .019f);
                Net.Add(P(moc[0]));
                for (int i = 1; i < moc.Length; i++)
                {
                    var a = P(moc[i-1]); var b = P(moc[i]);
                    int n = Mathf.CeilToInt(Vector2.Distance(a,b) / .009f);
                    for (int j = 1; j <= n; j++) Net.Add(Vector2.Lerp(a,b,(float)j/n));
                }
            }
            Ve(-.437f, new(1,13), new(5,16), new(5,0));
            Ve(-.437f, new(1,0), new(9,0));
            Ve(-.216f, new(9,10), new(7,8), new(3,8), new(1,10), new(1,14), new(3,16),
                new(7,16), new(9,14), new(9,5), new(8,2), new(5,0), new(2,0));
            Ve(.005f, new(9,16), new(2,16), new(1,9), new(3,10), new(7,10),
                new(9,8), new(9,2), new(7,0), new(3,0), new(1,2));
            Ve(.226f, new(8,16), new(5,16), new(2,14), new(1,11), new(1,2), new(3,0),
                new(7,0), new(9,2), new(9,6), new(7,8), new(3,8), new(1,6));
            Khac = new bool[Net.Count];
        }

        public Vector2 Canh(int i) => (Vien[i] + Vien[(i+1) % Vien.Count]) * .5f;
        public Vector2 ConLai()
        {
            if (Buoc == CongDoan.Got)
                for (int i = 0; i < Tach.Length; i++) if (!Tach[i]) return Canh(i);
            if (Buoc == CongDoan.Mai)
                for (int i = 0; i < Min.Length; i++) if (Min[i] < .95f) return O(i);
            for (int i = 0; i < Net.Count; i++) if (!Khac[i]) return Net[i];
            return Vector2.zero;
        }

        // Xét cả đoạn đã đi giữa hai khung hình, không phụ thuộc tốc độ lấy mẫu chuột.
        public bool Keo(Vector2 a, Vector2 b)
        {
            var d = b-a;
            float dai = d.magnitude;
            if (Buoc == CongDoan.Xong || dai < .001f) return false;
            float cu = diem;
            if (Buoc == CongDoan.Mai)
            {
                int n = Mathf.CeilToInt(dai / .035f);
                for (int j = 0; j < n; j++) Cha(a + d * ((j + .5f) / n), dai / n);
            }
            else
            {
                bool got = Buoc == CongDoan.Got;
                var da = got ? Tach : Khac;
                float r = got ? .19f : .048f;
                for (int i = 0; i < da.Length; i++)
                {
                    if (da[i]) continue;
                    var q = (got ? Canh(i) : Net[i]) - a;
                    var gan = d * Mathf.Clamp01(Vector2.Dot(q,d) / d.sqrMagnitude);
                    if ((gan-q).sqrMagnitude > r*r) continue;
                    da[i] = true;
                    diem++;
                }
            }
            if (diem >= Dich)
            {
                if (Buoc == CongDoan.Mai) System.Array.Fill(Min,1);
                Buoc++;
                diem = 0;
                return true;
            }
            return diem > cu;
        }

        void Cha(Vector2 q, float dai)
        {
            // Chỉ xét ô nằm trong tầm viên đá mài. Càng gần tâm càng ăn sâu.
            int x = Mathf.RoundToInt(q.x * 32) + 16, y = Mathf.RoundToInt(q.y * 32) + 8;
            for (int j = Mathf.Max(0,y-8); j <= Mathf.Min(Hang-1,y+8); j++)
            for (int i = Mathf.Max(0,x-8); i <= Mathf.Min(Cot-1,x+8); i++)
            {
                int k = j * Cot + i;
                float luc = 1 - (O(k)-q).sqrMagnitude / (.24f*.24f);
                if (luc <= 0 || Min[k] >= 1) continue;
                float them = Mathf.Min(1-Min[k], dai * 5 * luc);
                Min[k] += them;
                diem += them;
            }
        }
    }
}
