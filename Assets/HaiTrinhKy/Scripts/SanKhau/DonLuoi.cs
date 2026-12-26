using UnityEngine;

namespace HTK
{
    /// <summary>Vật dựng lúc chạy có lưới và vật liệu riêng: vật mất thì dọn cả hai</summary>
    public class DonLuoi : MonoBehaviour
    {
        void OnDestroy() { if (TryGetComponent<MeshFilter>(out var f) && f.sharedMesh) Destroy(f.sharedMesh); if (TryGetComponent<MeshRenderer>(out var r) && r.sharedMaterial) Destroy(r.sharedMaterial); }
    }
}
