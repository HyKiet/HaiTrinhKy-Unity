using UnityEngine;

namespace HTK
{
    // Vị trí tính trên mặt phôi, cùng hệ tọa độ với nét khắc.
    public sealed class DayBia
    {
        public readonly Vector2[] Moc = {
            new(-.55f,.34f),new(.55f,.34f),new(.55f,1.54f),new(-.55f,1.54f),new(-.55f,.34f)
        };
        public int Nut { get; private set; }
        public bool Xong => Nut==Moc.Length;
        public bool DangKeo { get; private set; }
        public Vector2 Dau => Moc[Mathf.Max(0,Nut-1)];
        public bool Keo(Vector2 q,bool giu)
        {
            if (!giu || Xong) { DangKeo=false; return false; }
            if ((q-Dau).magnitude < .19f) DangKeo=true;
            if (!DangKeo || (q-Moc[Nut]).magnitude >= .17f) return false;
            Nut++;
            return true;
        }
    }

    public sealed class CanMuc
    {
        public Vector2 Lech { get; private set; } = new(.61f,-.46f);
        public float Vung { get; private set; }
        public bool Chinh(Vector2 dich,float dt)
        {
            Lech=Vector2.ClampMagnitude(Lech+dich,1);
            Vung=Lech.magnitude<=.14f ? Mathf.Min(1,Vung+dt/.8f) : 0;
            return Vung>=1;
        }
    }
}
