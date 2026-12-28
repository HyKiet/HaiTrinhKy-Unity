using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;
using static HTK.EditorTools.IslandBuilder;

namespace HTK.EditorTools
{
    /// <summary>
    /// Phông dự phòng cho các ký hiệu (✓ ✗ ✦ ◄ ► …) mà Be Vietnam Pro và Lora không có. Thiếu nó thì Windows vẽ thành ô vuông rỗng.
    /// Fonts/KyHieu.ttf do Tools/dung-ky-hieu.py sinh; thêm ký hiệu mới thì thêm ở đó, xóa Fonts/KyHieu.asset rồi dựng lại cảnh.
    /// </summary>
    static class ChuDuPhong
    {
        internal static PanelSettings Gan(PanelSettings p)
        {
            var f = Load<FontAsset>("Fonts/KyHieu.asset");
            if (!f)
            {
                var ttf = Load<Font>("Fonts/KyHieu.ttf"); f = FontAsset.CreateFontAsset(ttf, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, false); f.name = "KyHieu";
                AssetDatabase.CreateAsset(f, Root + "Fonts/KyHieu.asset"); f.TryAddCharacters(KyTu(ttf), out var thieu); if (!string.IsNullOrEmpty(thieu)) Debug.LogWarning("[HTK] KyHieu.ttf thiếu: " + thieu);
                f.material.name = "KyHieu"; f.atlasTexture.name = "KyHieu Atlas"; AssetDatabase.AddObjectToAsset(f.material, f); AssetDatabase.AddObjectToAsset(f.atlasTexture, f); EditorUtility.SetDirty(f);
            }
            // Bộ dựng chữ của UI Toolkit không nhận phông tĩnh: ký hiệu thành khoảng trống mà không báo lỗi trong game
            if (f.atlasPopulationMode != AtlasPopulationMode.Dynamic) { f.atlasPopulationMode = AtlasPopulationMode.Dynamic; EditorUtility.SetDirty(f); }
            var s = Load<PanelTextSettings>("Settings/ChuGiaoDien.asset"); if (!s) { s = ScriptableObject.CreateInstance<PanelTextSettings>(); AssetDatabase.CreateAsset(s, Root + "Settings/ChuGiaoDien.asset"); }
            if (s.fallbackFontAssets == null || !s.fallbackFontAssets.Contains(f)) { s.fallbackFontAssets = new() { f }; EditorUtility.SetDirty(s); }
            if (p.textSettings != s) { p.textSettings = s; EditorUtility.SetDirty(p); } AssetDatabase.SaveAssets(); return p;
        }
        /// <summary>Mọi ký tự có trong phông ký hiệu</summary>
        static string KyTu(Font f) { FontEngine.InitializeFontEngine(); FontEngine.LoadFontFace(f, 90); return new(Enumerable.Range(0x80, 0xFF80).Select(i => (char)i).Where(c => !char.IsSurrogate(c) && FontEngine.TryGetGlyphIndex(c, out var g) && g > 0).ToArray()); }
    }
}
