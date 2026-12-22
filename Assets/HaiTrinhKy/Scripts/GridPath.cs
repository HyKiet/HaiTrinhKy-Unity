using System;
using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>Tìm đường tránh lều, cây, miếu và mép nước: A* trên lưới 0,5 m, rồi kéo thẳng các đoạn thừa.</summary>
    public static class GridPath
    {
        const float Cell = .5f; const int MaxNodes = 30000;
        static Vector2Int Key(Vector3 p) => new(Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.z / Cell));

        /// <summary>Các điểm phải đi qua để tới cách đích không quá stop; null nếu không có đường</summary>
        public static List<Vector3> Find(Vector3 from, Vector3 to, float stop, Func<float, float, bool> free)
        {
            var memo = new Dictionary<Vector2Int, bool>(); var start = Key(from);
            bool Free(Vector2Int k) => k == start || (memo.TryGetValue(k, out var v) ? v : memo[k] = free(k.x * Cell, k.y * Cell));
            float Left(Vector2Int k) => Mathf.Max(0, Vector2.Distance(new(k.x * Cell, k.y * Cell), new(to.x, to.z)) - stop);
            var cost = new Dictionary<Vector2Int, float> { [start] = 0 }; var came = new Dictionary<Vector2Int, Vector2Int>(); var done = new HashSet<Vector2Int>();
            var open = new SortedSet<(float f, int x, int y)> { (Left(start), start.x, start.y) }; Vector2Int? end = null;
            while (open.Count > 0 && done.Count < MaxNodes)
            {
                var top = open.Min; open.Remove(top); var k = new Vector2Int(top.x, top.y); if (!done.Add(k)) continue;
                if (Left(k) <= .01f) { end = k; break; }
                for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue; var n = new Vector2Int(k.x + dx, k.y + dy); if (done.Contains(n) || !Free(n)) continue;
                    if (dx != 0 && dy != 0 && (!Free(new(k.x + dx, k.y)) || !Free(new(k.x, k.y + dy)))) continue;
                    float c = cost[k] + (dx != 0 && dy != 0 ? 1.4142f : 1) * Cell; if (cost.TryGetValue(n, out var old) && old <= c) continue;
                    cost[n] = c; came[n] = k; open.Add((c + Left(n), n.x, n.y));
                }
            }
            if (end == null) return null;
            var raw = new List<Vector3>(); for (var k = end.Value; k != start; k = came[k]) raw.Add(new(k.x * Cell, 0, k.y * Cell)); raw.Reverse();
            var path = new List<Vector3>(); var at = new Vector3(from.x, 0, from.z);
            for (int i = 0; i < raw.Count;)
            {
                int far = i; for (int j = raw.Count - 1; j > i; j--) if (Clear(at, raw[j], free)) { far = j; break; }
                path.Add(at = raw[far]); i = far + 1;
            }
            return path;
        }
        static bool Clear(Vector3 a, Vector3 b, Func<float, float, bool> free)
        {
            int n = Mathf.CeilToInt(Vector3.Distance(a, b) / .3f);
            for (int i = 1; i <= n; i++) { var p = Vector3.Lerp(a, b, i / (float)n); if (!free(p.x, p.z)) return false; }
            return true;
        }
    }
}
