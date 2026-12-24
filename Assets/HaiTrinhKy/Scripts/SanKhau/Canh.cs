using System;
using UnityEngine;

namespace HTK
{
    /// <summary>Một nhóm vật xuất từ bản web. Mỗi vật là một nút đặt đúng tâm xoay của nó, tìm theo tên.</summary>
    public class Canh : MonoBehaviour
    {
        public Transform[] vat;
        public Transform this[string ten] => Array.Find(vat, v => v.name == ten);
        (Vector3 p, Quaternion q)[] goc;
        /// <summary>Trả mọi vật về chỗ dựng trong Editor và bật hiện lại, trước khi một hoạt động dùng cảnh</summary>
        public void DatLai() { goc ??= Array.ConvertAll(vat, v => (v.localPosition, v.localRotation)); for (int i = 0; i < vat.Length; i++) { vat[i].SetLocalPositionAndRotation(goc[i].p, goc[i].q); vat[i].gameObject.SetActive(true); } }
        public void Hien(bool co) { if (gameObject.activeSelf != co) gameObject.SetActive(co); }
    }
}
