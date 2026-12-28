namespace HTK
{
    /// <summary>Cầu nối giữa cảnh Game và cảnh 1B: Game mở 1B, 1B báo đã xong rồi quay về.</summary>
    public static class CauNoi
    {
        public const string CanhGame = "Game", Canh1B = "Ch1B_DaoHoangSa";
        /// <summary>1B được mở từ Game (không phải chạy riêng để thử)</summary>
        public static bool TuGame, Xong; /// <summary>Đang làm dở 1B thì bấm "Về màn hình đầu"</summary>
        public static bool Nghi; /// <summary>Hết giờ thực nghiệm ngay trên đảo: về cảnh Game để hiện trang cảm ơn</summary>
        public static bool HetGio;
        /// <summary>Con sóng đang phủ kín màn hình lúc đổi cảnh: cảnh sau nhận lấy và cho nó rút</summary>
        public static SongPhu Song;
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)] static void Dat() { TuGame = Xong = Nghi = HetGio = false; Song?.Bo(); Song = null; }
    }
}
