using UnityEngine;
using UnityEngine.InputSystem;

namespace HTK
{
    /// <summary>Phím xoay và phóng to dùng chung cho mọi máy quay (góp ý G3): Q / E xoay, + / − gần xa. Phím làm việc là Space, xem Game.PhimTat và IslandGame.Update.</summary>
    public static class PhimMay
    {
        static float Hai(bool duong, bool am) => (duong ? 1 : 0) - (am ? 1 : 0);
        /// <summary>1 = E, −1 = Q</summary>
        public static float Xoay => Keyboard.current is { } k ? Hai(k.eKey.isPressed, k.qKey.isPressed) : 0;
        /// <summary>1 = lùi ra xa (−), −1 = lại gần (+)</summary>
        public static float Xa => Keyboard.current is { } k ? Hai(k.minusKey.isPressed || k.numpadMinusKey.isPressed, k.equalsKey.isPressed || k.numpadPlusKey.isPressed) : 0;
    }
}
