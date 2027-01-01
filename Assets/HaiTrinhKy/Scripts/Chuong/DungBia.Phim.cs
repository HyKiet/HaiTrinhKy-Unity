using System.Linq;
using UnityEngine;

namespace HTK
{
    public partial class DungBia
    {
        Transform tauCu, tauBuon;
        bool tauDaHien;

        void VeTau(float t)
        {
            var cho = Web.T3(-45, Mathf.Sin(t * .8f) * .23f, -100);
            var quay = Quaternion.Euler(1.3f * Mathf.Sin(t * 1.2f), -70, 2.2f * Mathf.Sin(t * 1.56f));
            tauBuon.SetPositionAndRotation(cho, quay);
        }

        void MoPhimLenDao()
        {
            var loi = g.LoiVao(def, false);
            tauCu = sk.dungBia["Tau"];
            tauDaHien = tauCu.gameObject.activeSelf;
            tauCu.gameObject.SetActive(false);
            tauBuon = new GameObject("TauHoSo").transform;
            tauBuon.SetParent(sk.Tam, false);
            var model = Object.Instantiate(Resources.Load<GameObject>("TauBao/TauBuon"), tauBuon, false);
            model.transform.Find("TauBuon_Xa").gameObject.SetActive(false);
            tauBuon.localScale = Vector3.one * 1.18f;
            VeTau(Time.time);
            var tau = tauBuon.position;
            var p = nguoi.transform.position;
            var tam = p + Vector3.up * 1.55f;
            var ngoaiKhoi = new MocMay[] {
                new(0, tau + new Vector3(27, 9, -38), tau + Vector3.up * 4, 45),
                new(2.4f, tau + new Vector3(10, 15, -29), tau + new Vector3(-2, 4, 4), 49),
                new(5.8f, tau + new Vector3(-6, 20, -21), tau + new Vector3(-10, 3, 17), 53)
            };
            var trenBo = new MocMay[] {
                new(0f, p + new Vector3(1.1f, 1.63f, 3.32f), tam - Vector3.up * .32f, 44),
                new(1.5f, p + new Vector3(3.65f, 2.1f, .38f), tam - Vector3.up * .22f, 47),
                new(2.75f, p + new Vector3(2.7f, 3.15f, -4.3f), tam, 50),
                new(3.65f, tam + new Vector3(0, Mathf.Cos(1.14f), -Mathf.Sin(1.14f)) * 5.6f, tam, 52)
            };
            void TiepDat()
            {
                sk.may.Dat(Web.T3(tam), Mathf.PI, 1.14f, 5.6f);
                sk.may.Cam.fieldOfView = 52;
                Noi(loi.Skip(1), () => briefXong = true);
            }
            void TrenBo() => g.Phim(k => PhimChuong3.Chay(sk, k, trenBo,
                System.Array.Empty<(float,float,Cau)>()), TiepDat);
            g.Phim(k => PhimChuong3.Chay(sk, k, ngoaiKhoi, new[] { (.35f, 5.74f, loi[0]) }),
                () => g.Chuyen3("xuong", () => RaXuong(TrenBo)));
        }

        void PhimDungXong()
        {
            // Mặt khắc hướng ra biển. Đi từ dấu son lên đỉnh bia rồi mở khung hình ra bãi cát.
            var a = Web.T3(nBe);
            var moc = new MocMay[] {
                MocMay.Tu(sk.may.Cam, 0, 7),
                new(1.7f, a + new Vector3(-1.7f, 1.4f, 2.95f), a + new Vector3(-.08f, 1.22f, .13f), 43),
                new(3.7f, a + new Vector3(-.6f, 2.25f, 3.55f), a + Vector3.up * 2.05f, 39),
                new(6, a + new Vector3(-2.65f, 3.35f, 6.85f), a + Vector3.up * 1.58f, 47)
            };
            var cau = ND.Nhip("steleDone").First();
            g.Phim(k => PhimChuong3.Chay(sk, k, moc, new[] { (.28f, 5.9f, cau) }), () => Xong());
        }
    }
}
