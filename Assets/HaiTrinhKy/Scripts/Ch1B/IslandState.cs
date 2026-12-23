using System;
using System.Collections.Generic;

namespace HTK
{
    /// <summary>
    /// Luật chơi 1B, không phụ thuộc cảnh 3D (GDD 4, Chương 1B): nhận chỉ dụ → đặt miếu, dựng bia → trồng cây →
    /// khắc chữ → đóng 10 cọc → rời đảo. Thiếu cây thì tàu buôn mắc cạn, quay lại trồng bù; không có thua.
    /// </summary>
    public class IslandState
    {
        public const int Stakes = 10;
        public readonly int TreesNeeded;
        public bool Ordered { get; private set; }
        public bool Inscribed { get; private set; }
        public bool Aground { get; private set; }
        public readonly HashSet<string> Placed = new(), Recorded = new();
        public readonly HashSet<int> Trees = new(), Planted = new();
        public int HammerSlot { get; private set; }
        public float HammerDepth { get; private set; }
        public int GoodHits { get; private set; }
        public int TotalHits { get; private set; }
        public int Mistakes { get; private set; }
        public event Action Changed;

        public IslandState(int treesNeeded) => TreesNeeded = treesNeeded;
        void Notify() => Changed?.Invoke();

        /// <summary>Đủ mọi việc trừ cây</summary>
        public bool CoreDone => Inscribed && Planted.Count == Stakes && Recorded.Contains("mieu") && Recorded.Contains("bia");
        public bool AllDone => CoreDone && Trees.Count >= TreesNeeded;

        public void ReceiveOrder() { if (Ordered) return; Ordered = true; Recorded.Add("trai"); Notify(); }
        public bool Place(string id)
        {
            if (!Ordered || (id != "mieu" && id != "bia") || !Placed.Add(id)) return false;
            Notify(); return true;
        }
        public void Record(string id) { if (Recorded.Add(id)) Notify(); }
        public bool PlantTree(int n)
        {
            if (!Ordered || Trees.Count >= TreesNeeded || !Trees.Add(n)) return false;
            Notify(); return true;
        }
        /// <summary>Trả về các ô chọn sai; rỗng là khắc đúng</summary>
        public List<int> Carve(IslandContent.Blank[] blanks, int[] picked)
        {
            var wrong = new List<int>();
            for (int i = 0; i < blanks.Length; i++) if (picked[i] < 0 || !blanks[i].options[picked[i]].ok) wrong.Add(i);
            Mistakes += wrong.Count;
            return wrong;
        }
        public void FinishInscription() { if (!Ordered || Inscribed) return; Inscribed = true; Recorded.Add("khac"); Notify(); }
        public bool StartHammer(int slot)
        {
            if (!Inscribed || slot < 1 || slot > Stakes || Planted.Contains(slot)) return false;
            HammerSlot = slot; HammerDepth = 0; Notify(); return true;
        }
        public void CancelHammer() { HammerSlot = 0; HammerDepth = 0; Notify(); }
        /// <summary>Một nhát vồ: đúng nhịp lún 1/3, lệch lún 1/6. Trả về true khi cọc đã đóng xong.</summary>
        public bool Hit(bool good)
        {
            if (HammerSlot == 0) return false;
            TotalHits++; if (good) GoodHits++;
            HammerDepth = Math.Min(1f, HammerDepth + (good ? 1f / 3 : 1f / 6) + 1e-5f);
            bool done = HammerDepth >= 1f;
            if (done) { Planted.Add(HammerSlot); HammerSlot = 0; HammerDepth = 0; }
            Notify(); return done;
        }
        public enum Leave { NotReady, Aground, Safe }
        public Leave TryLeave()
        {
            if (!CoreDone) return Leave.NotReady;
            if (Trees.Count < TreesNeeded) { Aground = true; Mistakes++; return Leave.Aground; }
            return Leave.Safe;
        }
        /// <summary>Nước dâng hết giờ: tính một lần sai và đánh đổ tối đa hai cọc đóng sau cùng. Trả về các cọc bị đổ.</summary>
        public List<int> TideRose()
        {
            var fallen = new List<int>(); if (AllDone) return fallen;
            Mistakes++; for (int n = Stakes; n > 0 && fallen.Count < 2; n--) if (Planted.Remove(n)) fallen.Add(n);
            if (fallen.Count > 0) Notify(); return fallen;
        }
        /// <summary>Cọc thứ mấy thì gặp sóng lớn lúc đang đóng</summary>
        public bool WaveComing => HammerSlot > 0 && Planted.Count is 2 or 5 or 8;
        /// <summary>Sóng lớn ập vào cọc đang đóng: không ghì giữ thì cọc trồi lên một nấc. Trả về true khi bị trồi.</summary>
        public bool BigWave(bool held)
        {
            if (HammerSlot == 0 || held) return false;
            HammerDepth = Math.Max(0, HammerDepth - 1f / 3); Notify(); return true;
        }

        /// <summary>MỘT việc kế tiếp hiện trên HUD</summary>
        public string Quest()
        {
            if (!Ordered) return "Gặp Chánh đội trưởng ở trại để nhận chỉ dụ";
            if (!Recorded.Contains("mieu")) return Placed.Contains("mieu") ? "Ghi chép về miếu vào Sổ" : "Đặt miếu ở giữa đảo";
            if (!Recorded.Contains("bia")) return Placed.Contains("bia") ? "Ghi chép về bia đá vào Sổ" : "Dựng bia đá cạnh miếu";
            if (Trees.Count < TreesNeeded) return $"Trồng cây quanh miếu ({Trees.Count}/{TreesNeeded})";
            if (!Inscribed) return "Về trại khắc chữ lên cọc mốc";
            if (Planted.Count < Stakes) return $"Đóng cọc dọc bờ đông ({Planted.Count}/{Stakes})";
            return "Xong việc rồi. Lên ghe bầu để trở về";
        }
        public string Hint(IslandContent.Hints h)
        {
            if (!Ordered) return h.order;
            if (!Recorded.Contains("mieu")) return h.mieu;
            if (!Recorded.Contains("bia")) return h.bia;
            if (Trees.Count < TreesNeeded) return h.trees;
            if (!Inscribed) return h.inscribe;
            return Planted.Count < Stakes ? h.stakes : h.leave;
        }
        public int StepsDone => (Ordered ? 1 : 0) + (Recorded.Contains("mieu") ? 1 : 0) + (Recorded.Contains("bia") ? 1 : 0) + (Trees.Count >= TreesNeeded ? 1 : 0) + (Inscribed ? 1 : 0) + (Planted.Count == Stakes ? 1 : 0);
    }
}
