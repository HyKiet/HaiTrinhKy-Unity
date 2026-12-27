using UnityEngine;

namespace HTK
{
    /// <summary>Một chỗ có việc trên đảo 1B: nhãn, chỗ đứng, và viền sáng quanh mô hình (vật chưa dựng thì là bóng của nó).</summary>
    public class SpotMarker
    {
        public string id, label, kieu; /// <summary>Chưa tới lượt: câu báo phải làm gì trước. null là làm được ngay</summary>
        public string chua; public Vector3 foot; public float radius, lift; public bool primary; public VienSang vien;
        public Vector3 Tip => foot + Vector3.up * lift;
    }
}
