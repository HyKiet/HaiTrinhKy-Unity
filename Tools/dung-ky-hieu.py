"""Phông nhỏ cho các dấu ✓ ✗ ← → … mà Be Vietnam Pro và Lora không có (thiếu là hiện ô vuông rỗng).
Lấy đúng những dấu game dùng từ Noto Sans Symbols 2, Symbols, Math (giấy phép OFL, có sẵn trong thư mục của Blender).
Chạy:  uv run --with fonttools --with brotli python Tools/dung-ky-hieu.py
Thêm dấu mới thì thêm vào DAU rồi chạy lại; test MoiKyTuTrongGameDeuCoPhong báo dấu nào còn thiếu.
"""
import glob, io, sys
from fontTools.ttLib import TTFont
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.pens.transformPen import TransformPen
from fontTools.pens.cu2quPen import Cu2QuPen
from fontTools.fontBuilder import FontBuilder

DAU = '←→⏱▒▦▲△▴▸►▼▾◄◆◉♣✓✗✣✦⟲⟳'
RA = 'Assets/HaiTrinhKy/Fonts/KyHieu.ttf'
sys.stdout.reconfigure(encoding='utf-8')
noi = sorted(glob.glob('C:/Program Files/Blender Foundation/Blender */*/datafiles/fonts'))[-1]
nguon = [TTFont(f'{noi}/{t}') for t in ('NotoSansSymbols2-Regular.woff2', 'NotoSansSymbols-VariableFont_wght.woff2', 'NotoSansMath-Regular.woff2', 'DejaVuSansMono.woff2')]
ten, cmap, glyf, do = ['.notdef'], {}, {'.notdef': TTGlyphPen(None).glyph()}, {'.notdef': (500, 0)}
for c in DAU:
    f = next((f for f in nguon if ord(c) in f.getBestCmap()), None)
    if f is None: raise SystemExit(f'không phông nào có {c}')
    g = f.getBestCmap()[ord(c)]; k = 1000 / f['head'].unitsPerEm; gs = f.getGlyphSet(); p = TTGlyphPen(None)
    gs[g].draw(TransformPen(Cu2QuPen(p, 1, reverse_direction='CFF ' in f), (k, 0, 0, k, 0, 0)))
    t = f'u{ord(c):04X}'; ten.append(t); cmap[ord(c)] = t; glyf[t] = p.glyph(); do[t] = (round(gs[g].width * k), 0)
b = FontBuilder(1000, isTTF=True); b.setupGlyphOrder(ten); b.setupCharacterMap(cmap); b.setupGlyf(glyf)
b.setupHorizontalMetrics({t: (do[t][0], b.font['glyf'][t].xMin if hasattr(b.font['glyf'][t], 'xMin') else 0) for t in ten})
b.setupHorizontalHeader(ascent=950, descent=-250); b.setupOS2(sTypoAscender=950, sTypoDescender=-250, usWinAscent=950, usWinDescent=250)
b.setupNameTable({'familyName': 'HTK Ky Hieu', 'styleName': 'Regular', 'copyright': 'Subset of Noto Sans Symbols 2, Noto Sans Symbols, Noto Sans Math (Google, SIL OFL 1.1) and DejaVu Sans Mono (Bitstream Vera licence)', 'licenseDescription': 'SIL Open Font License 1.1'}); b.setupPost()
b.save(RA); print('đã ghi', RA, len(cmap), 'dấu')
