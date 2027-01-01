using UnityEngine;

namespace HTK
{
    public partial class DungBia
    {
        // Tọa độ theo sa bàn, chừa hành lang giữa hòm gỗ và bệ cho nhân vật đi lại.
        void BoTriDao()
        {
            void Cum(string mau, float x, float z, float y, float goc, float tiLe)
            {
                var t = DatMau(mau, new Vector3(x, y, z), goc);
                if (t) t.localScale *= tiLe;
            }
            Cum("MaiBat", 1.8f, -16.6f, 1.9f, 12, 1.12f);
            Cum("DuaBien", -10.8f, -12.4f, 2.1f, -15, 1.18f);
            Cum("DuaBien", -9.5f, -14.3f, 2.09f, 132, .76f);
            Cum("DuaBien", 10.75f, -17.5f, 1.64f, 35, .93f);

            void Bui(float x, float z, float y, float goc, float tiLe) =>
                Cum("BuiHoa", x, z, y, goc, tiLe);
            Bui(-10.4f, -11.1f, 2.1f, -41, 1.5f);
            Bui(-8.8f, -12.9f, 2.1f, 22, .91f);
            Bui(-6.7f, -12.9f, 2.1f, 4, .8f);
            Bui(-3.4f, -13.4f, 2.1f, -24, 1.24f);
            Bui(-1.7f, -12.6f, 2.1f, 40, .78f);
            Bui(-9.2f, -6.1f, 2.1f, 70, .89f);
            Bui(-8.6f, -5.4f, 2.1f, -15, .6f);
            Bui(-3.5f, -5.2f, 2.1f, 15, .67f);
            Bui(.45f, -6.9f, 2.1f, 107, .84f);
            Bui(4.87f, -7.57f, 1.98f, 36, 1.29f);
            Bui(7.1f, -8.48f, 1.92f, -9, .75f);
            Bui(-1.8f, -2.9f, 2.06f, 11, 1.1f);
            Bui(1.7f, -4.2f, 2.01f, -24, .96f);
            Bui(-7.9f, -3.1f, 2.1f, 71, 1.07f);
            Cum("DuaBien", -8.9f, -2.3f, 2.12f, 115, .77f);
            Cum("DaCat", .5f, -3.38f, 2.09f, 31, .98f);
            Bui(5.5f, -16.6f, 1.89f, 23, 1.37f);
            Cum("DaCat", -9.7f, -9.3f, 2.1f, -75, 1.15f);
            Cum("DaCat", -4.95f, -12.6f, 2.1f, 12, .93f);
            Cum("DaCat", -2f, -5.7f, 2.1f, 24, .67f);
            Cum("DaCat", 4.7f, -9.4f, 2, -10, .91f);
            Cum("Soi", -5, -6.46f, 2.125f, 15, 1.3f);
            Cum("Soi", -6, -10f, 2.125f, 30, .87f);
            Cum("Soi", -2, -10.8f, 2.125f, -25, .92f);
            Cum("Soi", -.63f, -7.1f, 2.125f, -33, .9f);
            var con = DatMau("CuaBien", new Vector3(-4.2f, 2.13f, -6.64f), -9);
            if (con) cua = new CuaCat(con);
        }

        CuaCat cua;
        sealed class CuaCat
        {
            readonly Transform goc, trai, phai, chanA, chanB, mai;
            readonly Quaternion gocT, gocP;
            readonly Vector3 cho, chan, than;
            float gio, chay = -1, buoc;
            Vector3 lucGiatMinh;
            public CuaCat(Transform t)
            {
                goc = t; cho = t.position;
                t.localScale *= .67f;
                trai = t.Find("CangT"); phai = t.Find("CangP");
                chanA = t.Find("ChanA"); chanB = t.Find("ChanB"); mai = t.Find("Mai");
                gocT = trai.localRotation; gocP = phai.localRotation;
                chan = chanA.localPosition; than = mai.localPosition;
            }
            public void GiatMinh()
            {
                if (chay >= 0) return;
                lucGiatMinh = goc.position;
                chay = 0;
            }
            public void Ve(float dt)
            {
                if (dt <= 0 || !goc) return;
                gio += dt;
                Vector3 p;
                if (chay < 0)
                {
                    float ngang = Mathf.Clamp(Mathf.Sin(gio * 1.23f) * 1.45f, -1, 1);
                    p = cho + new Vector3(.59f, 0, .14f) * ngang;
                }
                else
                {
                    chay += dt;
                    p = Vector3.Lerp(lucGiatMinh, cho + new Vector3(-.85f, 0, 1.42f),
                        Mathf.SmoothStep(0, 1, chay / .76f));
                }
                float ds = Vector3.Distance(p, goc.position);
                goc.position = p;
                buoc += ds * 32;
                float nhip = Mathf.Sin(buoc) * Mathf.Clamp01(ds / dt * 2);
                chanA.localPosition = chan + new Vector3(.064f * nhip, .065f * Mathf.Max(0, nhip), 0);
                chanB.localPosition = chan + new Vector3(-.064f * nhip, .065f * Mathf.Max(0, -nhip), 0);
                mai.localPosition = than + Vector3.up * (.022f * Mathf.Abs(nhip));
                float nang = chay < 0 ? 8 + 8 * Mathf.Sin(4 * gio) : 30 * Mathf.Clamp01(1 - chay);
                trai.localRotation = Quaternion.AngleAxis(nang, Vector3.forward) * gocT;
                phai.localRotation = Quaternion.AngleAxis(-nang, Vector3.forward) * gocP;
            }
        }

        Transform vo;
        Vector3 viTriVo;
        Quaternion gocVo;
        bool camVo;
        float nhacLuc, goLuc = -10;
        bool choVo => daDau && kim == null && !camVo && !xong && Time.time >= dauLuc + 1.05f;
        void DatVo(Transform van)
        {
            if (!van) return;
            vo = DatMau("VoGo", Vector3.zero);
            if (!vo) return;
            // Hệ trục mặt ván theo thế giới, không áp lại phép đổi trục Z-up của FBX.
            var huongVan = Quaternion.Euler(0, -18, 0);
            viTriVo = van.position + huongVan * new Vector3(-.74f, .31f, -.43f);
            gocVo = huongVan * Quaternion.Euler(0, 114, 0);
            vo.SetPositionAndRotation(viTriVo, gocVo);
        }

        void VeVo(float t)
        {
            if (!vo || !camVo) return;
            // Trục -X chạy từ đầu vồ tới tay cầm. Xoay quanh hai tay, nện sát chân bia.
            var tay = nguoi.rig.GiuaTay;
            float pha = Mathf.Clamp01((t - goLuc) / .38f);
            float nang = pha < .32f ? 1 - pha / .32f : Mathf.SmoothStep(0, 1, (pha - .32f) / .68f);
            float co = kim == null ? .88f : .7f;
            float can = 1.08f * co;
            float dap = Mathf.Asin(Mathf.Clamp((nBe.y + Dinh + .448f * co - tay.y) / can, -1, 1)) * Mathf.Rad2Deg;
            float goc = kim == null ? 50 : Mathf.Lerp(dap, 59, nang);
            var quay = Quaternion.LookRotation(Vector3.up, nguoi.transform.right) * Quaternion.Euler(0, -goc, 0);
            var dauVo = tay + quay * Vector3.right * can;
            float ve = xong ? Mathf.SmoothStep(0, 1, (t - goLuc - .25f) / .6f) : 0;
            vo.localScale = Vector3.one * Mathf.Lerp(co, 1, ve);
            vo.position = Vector3.Lerp(dauVo, viTriVo, ve);
            vo.rotation = Quaternion.Slerp(quay, gocVo, ve);
        }
    }
}
