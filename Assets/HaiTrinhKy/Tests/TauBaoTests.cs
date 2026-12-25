using NUnit.Framework;
using UnityEngine;

namespace HTK.Tests
{
    public class TauBaoTests
    {
        [TestCase("TauCa")]
        [TestCase("TauBuon")]
        [TestCase("GheChai")]
        public void HaiMucTauDungChungVatLieu(string ten)
        {
            var g=Resources.Load<GameObject>("TauBao/"+ten);
            Assert.IsNotNull(g);
            var gan=g.transform.Find(ten+"_Gan");
            var xa=g.transform.Find(ten+"_Xa");
            Assert.IsNotNull(gan);
            Assert.IsNotNull(xa);
            var vl=gan.GetComponent<MeshRenderer>().sharedMaterials;
            Assert.AreEqual(2,vl.Length);
            foreach(var m in vl) Assert.IsNotNull(m);
            CollectionAssert.AreEqual(vl,xa.GetComponent<MeshRenderer>().sharedMaterials);
            long TamGiac(Transform t) {
                var mesh=t.GetComponent<MeshFilter>().sharedMesh;
                long count=0;
                for(int i=0;i<mesh.subMeshCount;i++) count+=mesh.GetIndexCount(i)/3;
                return count;
            }
            Assert.Greater(TamGiac(xa),0);
            Assert.Less(TamGiac(xa),TamGiac(gan)/3);
        }
    }
}
