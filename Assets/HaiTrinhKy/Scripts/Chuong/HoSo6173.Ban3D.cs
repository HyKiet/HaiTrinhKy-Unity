using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    public partial class HoSo6173
    {
        readonly List<Transform> ghim = new();
        Transform banGo;
        MeshRenderer goc, kinh;
        int lopCu;
        float gocCu;

        Transform DaoCu(string ten)
        {
            var t = Object.Instantiate(Resources.Load<GameObject>("VanKho/"+ten),sk.Tam).transform;
            foreach(var r in t.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial=sk.vatLieu;
            return t;
        }

        VisualElement TraiBan()
        {
            if (!banGo)
            {
                sk.Mo(San.Ban,"ch3");
                banGo = DaoCu("BanChungCu3");
                var c = sk.may.Cam;
                lopCu=c.cullingMask;
                gocCu=c.fieldOfView;
                c.cullingMask=1;
                sk.DatAmb(Web.Mau("#e9d7bb"),Web.Mau("#84715b"));
                sk.may.tuDat = m => {
                    m.fieldOfView=38;
                    m.transform.SetPositionAndRotation(new Vector3(0,4.72f,.15f),
                        Quaternion.LookRotation(Vector3.down,Vector3.forward));
                };
                sk.may.tuDat(c);
            }
            foreach(var l in chiDo) if(l) l.enabled=false;
            foreach(var t in ghim) t.gameObject.SetActive(false);
            var o=Ban();
            o.style.backgroundColor=Color.clear;
            return o;
        }
        // Đổi vị trí trên bảng UI sang mặt bàn. Máy nhìn thẳng xuống để ba dấu
        // chuẩn vẫn khớp ở mọi tỉ lệ cửa sổ dù hai tấm bản đồ cách nhau 6 cm.
        Vector3 TrenBan(Vector2 q,float cao)
        {
            var r=Lop.panel.visualTree.layout;
            var tia=sk.may.Cam.ViewportPointToRay(new Vector3(q.x/r.width,1-q.y/r.height,0));
            return tia.GetPoint((cao-tia.origin.y)/tia.direction.y);
        }
        void VeBan()
        {
            if (!banGo || Lop.panel==null) return;
            if (goc)
            {
                var r=mat.worldBound;
                if (!(r.width>0)) return;
                void Dat(MeshRenderer h,float y,Vector2 lech,float xoay,float co)
                {
                    var p=TrenBan(r.center+lech,y);
                    float d=(TrenBan(r.center+Vector2.right*100+lech,y)-p).magnitude*.01f;
                    h.transform.SetPositionAndRotation(p,Quaternion.Euler(90,xoay,0));
                    h.transform.localScale=new Vector3((r.width-18)*d*co,(r.height-18)*d*co,1);
                }
                Dat(goc,.06f,Vector2.zero,0,1);
                if (can!=null) Dat(kinh,.12f,can.lech,can.goc,can.co);
                else kinh.enabled=false;
                return;
            }
            if (bangDay==null || !(bangDay.layout.width>0)) return;
            DayDo(0,Ra(vanBan),VaoGhim(namChon),nam!=null);
            DayDo(1,Ra(namChon),VaoGhim(noiChon),noi!=null);
            int i=0;
            void Ghim(Vector2 q)
            {
                if(i==ghim.Count) ghim.Add(DaoCu("Ghim3"));
                var t=ghim[i++];
                t.position=TrenBan(bangDay.LocalToWorld(q),.09f)-Vector3.up*.06f;
                if(!t.gameObject.activeSelf) t.gameObject.SetActive(true);
            }
            Ghim(Ra(vanBan));
            foreach(var (_,r) in namGhim) { Ghim(VaoGhim(r)); Ghim(Ra(r)); }
            foreach(var (_,r) in noiGhim) Ghim(VaoGhim(r));
        }

        MeshRenderer ToBanDo(bool trong)
        {
            var h=Hinh.Tao("HaiDo",Hinh.Tam,sk.vatSang,Color.white,sk.Tam);
            if(!trong)
            {
                diaHinh=DiaHinh(sk.anhToanDoXong);
                h.GetComponent<MeshFilter>().sharedMesh=diaHinh;
            }
            var m=h.material;
            m.mainTexture=sk.anhToanDoXong;
            if (trong)
            {
                m.SetColor("_BaseColor",new Color(.82f,1,1,.34f));
                m.SetFloat("_Src",(float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetFloat("_Dst",(float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite",0);
                m.renderQueue=3000;
            }
            return h;
        }
        public override void Roi()
        {
            if (banGo)
            {
                sk.may.tuDat=null;
                sk.may.Cam.cullingMask=lopCu;
                sk.may.Cam.fieldOfView=gocCu;
                if(diaHinh) Object.Destroy(diaHinh);
                if(goc) Object.Destroy(goc.sharedMaterial);
                if(kinh) Object.Destroy(kinh.sharedMaterial);
            }
            base.Roi();
        }
    }
}
