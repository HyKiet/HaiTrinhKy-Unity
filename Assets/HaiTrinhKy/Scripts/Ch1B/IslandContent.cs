using System;
using UnityEngine;

namespace HTK
{
    /// <summary>Chữ, điểm đánh dấu và độ cao đảo, đọc từ Data/ch1b.json (xuất từ bản web). Sửa chữ ở file JSON, không sửa trong code.</summary>
    [Serializable]
    public class IslandContent
    {
        [Serializable] public class Line { public string id, expr, text; /// <summary>"nhat" = Chánh đội trưởng nói, bỏ trống = cai thuyền</summary>
            public string ai; }
        [Serializable] public class Note { public string id, title, source, text; public int card; }
        [Serializable] public class Option { public string text, why; public bool ok; }
        [Serializable] public class Blank { public string id, meaning; public Option[] options; }
        [Serializable] public class Part { public string text, blank; }
        [Serializable] public class Card { public string title, text, ghiChu; }
        /// <summary>Mỗi việc trên đảo thuộc năm nào; hiện ở giữa phía trên lúc xong việc</summary>
        [Serializable] public class Moc { public string lenh, mieu, coc; }
        [Serializable] public class Hints { public string order, mieu, bia, trees, inscribe, stakes, record, leave; }
        /// <summary>Câu báo khi tới một chỗ chưa đến lượt</summary>
        [Serializable] public class ChuaToi { public string mieu, bia; }
        [Serializable] public class TamDung { public string tua, nut, tiep, veDau, nhac; }
        /// <summary>Hai nhãn góc trái dưới, cùng chữ với "nhan" trong loi-choi-moi.json</summary>
        [Serializable] public class Nhan { public string that, moPhong, phongDung; }
        /// <summary>Chữ trên nhãn, nút và bảng khắc</summary>
        [Serializable] public class Chu { public string khac, nhanMoc, len, du, viecKhac, viecDong, viecVe, chon, khacXong, nutKhac, nguon, yNghia, nutMang, dong, phongDung; }
        [Serializable] public class Mark { public string id, role; public int order; public float[] p; public Vector3 Pos => new(p[0], p[1], p[2]); }

        public Line[] lines;
        public Note[] notes;
        public Blank[] blanks;
        public Part[] parts;
        public Card aground, leaveCard;
        public string safePass, tideWarning, tideTopple, waveWarning, waveHeld, waveHit, waveHold, nhip, nhipPhim, cayLon, tauHien;
        public string[] leaveLines;
        /// <summary>lam: chữ trên phím làm việc; bang: bảng phím ở góc màn hình</summary>
        [Serializable] public class Phim { public string lam, bang; }
        public Phim phim; public Hints hints; public Moc moc; public ChuaToi chuaToi; public TamDung tamDung; public Chu chu; public Nhan nhan;
        public int trees;
        public float tideSeconds;
        public Mark[] marks;
        public Heightmap height;

        public static IslandContent Load(TextAsset json) => JsonUtility.FromJson<IslandContent>(json.text);
        public Line LineOf(string id) => Array.Find(lines, l => l.id == id);
        public Note NoteOf(string id) => Array.Find(notes, n => n.id == id);
        public Mark MarkOf(string id) => Array.Find(marks, m => m.id == id);
        /// <summary>10 chỗ đóng cọc, theo số thứ tự 1..10</summary>
        public Mark[] StakeSlots()
        {
            var a = Array.FindAll(marks, m => m.id.StartsWith("Mark_Coc_") && m.order >= 1 && m.order <= IslandState.Stakes);
            Array.Sort(a, (x, y) => x.order - y.order);
            return a;
        }
    }

    /// <summary>Lưới độ cao xuất từ Blender. Trục X của Unity ngược với Blender; Z của Unity = -Y của Blender.</summary>
    [Serializable]
    public class Heightmap
    {
        public float x0, y0, step;
        public int cols, rows;
        public int[] cm;

        public float Sample(float x, float z)
        {
            float fx = (-x - x0) / step, fy = (-z - y0) / step;
            if (fx < 0 || fy < 0 || fx > cols - 1 || fy > rows - 1) return -9f;
            int i = Mathf.Min((int)fx, cols - 2), j = Mathf.Min((int)fy, rows - 2);
            float tx = fx - i, ty = fy - j;
            float a = cm[j * cols + i], b = cm[j * cols + i + 1], c = cm[(j + 1) * cols + i], d = cm[(j + 1) * cols + i + 1];
            return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty) / 100f;
        }
        public Vector3 OnGround(float x, float z) => new(x, Sample(x, z), z);
    }
}
