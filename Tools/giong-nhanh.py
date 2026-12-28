# Đọc nhanh 1,2 lần mà giữ cao độ (bản web dùng tốc độ này). Gọi bởi xuat-noi-dung.mjs: blender -b -P giong-nhanh.py -- <vào> <ra>
import aud, glob, os, sys
vao, ra = sys.argv[sys.argv.index('--') + 1:]
os.makedirs(ra, exist_ok=True)
for p in glob.glob(os.path.join(vao, '*.mp3')):
    if p[:-4].endswith(('-b', '-c')): continue  # giọng của nhân vật b, c: bản Unity không dùng
    s = aud.Sound.file(p).timeStretchPitchScale(1 / 1.2, 1.0, aud.STRETCHER_QUALITY_CONSISTENT if hasattr(aud, 'STRETCHER_QUALITY_CONSISTENT') else 0, True)
    s.write(os.path.join(ra, os.path.basename(p)[:-4] + '.ogg'), 44100, 1, aud.FORMAT_FLOAT32, aud.CONTAINER_OGG, aud.CODEC_VORBIS, 96000, 4096)
print('[giọng]', len(glob.glob(os.path.join(ra, '*.ogg'))), 'file')
