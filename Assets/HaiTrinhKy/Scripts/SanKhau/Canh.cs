using System;
using UnityEngine;

namespace HTK
{
    /// <summary>Một nhóm vật xuất từ bản web. Mỗi vật là một nút đặt đúng tâm xoay của nó, tìm theo tên.</summary>
    public class Canh : MonoBehaviour
    {
        public Transform[] vat;
        public Transform this[string ten] => Array.Find(vat, v => v.name == ten);
        public void Hien(bool co) { if (gameObject.activeSelf != co) gameObject.SetActive(co); }
    }
}
