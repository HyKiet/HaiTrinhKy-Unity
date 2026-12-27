using System;
using System.Collections.Generic;

namespace HTK
{
    /// <summary>
    /// Luật chơi 1B, không phụ thuộc cảnh 3D (GDD 4, Chương 1B): nhận chỉ dụ → dựng miếu → lập bia → trồng cây →
    /// khắc chữ → đóng 10 cọc → rời đảo. Phải ghi chép xong miếu và bia mới được trồng cây, khắc cọc. Trồng cây thì được bỏ qua:
    /// thiếu cây tàu buôn sẽ mắc cạn, quay lại trồng bù; không có thua.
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
        /// <summary>Miếu và bia dựng xong, đã ghi vào Sổ</summary>
        public bool MocXong => Recorded.Contains("mieu") && Recorded.Contains("bia");

        /// <summary>MỘT việc nên làm lúc này: captain, mieu, bia, cay, trai (khắc chữ), coc, ghebau. Ai bỏ qua cây mà đi khắc cọc thì cho đóng cho xong cọc đã.</summary>
        public string Viec => !Ordered ? "captain" : !Recorded.Contains("mieu") ? "mieu" : !Recorded.Contains("bia") ? "bia"
            : Inscribed && Planted.Count < Stakes ? "coc" : Trees.Count < TreesNeeded ? "cay" : !Inscribed ? "trai" : "ghebau";
        /// <summary>Việc phải làm trước khi tới lượt chỗ này ("mieu" hoặc "bia"); null là làm được rồi</summary>
        public string ChuaToi(string cho) => cho is "captain" or "mieu" || MocXong ? null : !Recorded.Contains("mieu") ? "mieu" : cho == "bia" ? null : "bia";

        public void ReceiveOrder() { if (Ordered) return; Ordered = true; Recorded.Add("trai"); Notify(); }
        public bool Place(string id)
        {
            if (!Ordered || (id != "mieu" && id != "bia") || ChuaToi(id) != null || !Placed.Add(id)) return false;
            Notify(); return true;
        }
        public void Record(string id) { if (Recorded.Add(id)) Notify(); }
        public bool PlantTree(int n)
        {
            if (!MocXong || Trees.Count >= TreesNeeded || !Trees.Add(n)) return false;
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
        public void FinishInscription() { if (!MocXong || Inscribed) return; Inscribed = true; Recorded.Add("khac"); Notify(); }
        public bool StartHammer(int slot)
        {
            if (!Inscribed || slot < 1 || slot > Stakes || Planted.Contains(slot)) return false;
            HammerSlot = slot; HammerDepth = 0; Notify(); return true;
        }
        public void CancelHammer() { HammerSlot = 0; HammerDepth = 0; Notify(); }
        /// <summary>Một nhát vồ: đúng nhịp lún 1/2, lệch lún 1/4. Trả về true khi cọc đã đóng xong.</summary>
        public bool Hit(bool good)
        {
            if (HammerSlot == 0) return false;
            TotalHits++; if (good) GoodHits++;
            HammerDepth = Math.Min(1f, HammerDepth + (good ? 1f / 2 : 1f / 4) + 1e-5f);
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
            HammerDepth = Math.Max(0, HammerDepth - 1f / 4); Notify(); return true;
        }

        /// <summary>MỘT việc kế tiếp hiện trên HUD</summary>
        public string Quest() => Viec switch
        {
            "captain" => "Gặp Chánh đội trưởng ở trại để nhận chỉ dụ",
            "mieu" => Placed.Contains("mieu") ? "Ghi chép về miếu vào Sổ" : "Đặt miếu ở giữa đảo",
            "bia" => Placed.Contains("bia") ? "Ghi chép về bia đá vào Sổ" : "Dựng bia đá cạnh miếu",
            "cay" => $"Trồng cây quanh miếu ({Trees.Count}/{TreesNeeded})",
            "trai" => "Về trại khắc chữ lên cọc mốc",
            "coc" => $"Đóng cọc dọc bờ đông ({Planted.Count}/{Stakes})",
            _ => "Xong việc rồi. Lên ghe bầu để trở về"
        };
        public string Hint(IslandContent.Hints h) => Viec switch
        {
            "captain" => h.order, "mieu" => Placed.Contains("mieu") ? h.record : h.mieu, "bia" => Placed.Contains("bia") ? h.record : h.bia,
            "cay" => h.trees, "trai" => h.inscribe, "coc" => h.stakes, _ => h.leave
        };
        public int StepsDone => (Ordered ? 1 : 0) + (Recorded.Contains("mieu") ? 1 : 0) + (Recorded.Contains("bia") ? 1 : 0) + (Trees.Count >= TreesNeeded ? 1 : 0) + (Inscribed ? 1 : 0) + (Planted.Count == Stakes ? 1 : 0);
    }
}
