"""Nghiệm thu hình cho mô hình 3D: dựng -> chụp máy quay khóa -> OpenCV -> cổng số liệu -> người xem chốt.
  python Tools/nghiem_thu/nghiem_thu.py <Tên> moc                     chụp mốc ban đầu (vòng 0) và khóa máy quay
  python Tools/nghiem_thu/nghiem_thu.py <Tên> vong "đã sửa gì"        chạy một vòng sau khi sửa mô hình
  python Tools/nghiem_thu/nghiem_thu.py <Tên> chot "nhận xét hình"    sau khi đã xem ảnh: nhận vòng vừa chạy làm mốc mới
  python Tools/nghiem_thu/nghiem_thu.py <Tên> bo "lý do"              bỏ vòng vừa chạy
Dùng python của môi trường KLTN/.venv, chạy từ thư mục HaiTrinhKy. Không bao giờ ghi vào Assets."""
import sys, os, json, glob, shutil, hashlib, subprocess, datetime, cv2
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); sys.stdout.reconfigure(encoding='utf8'); import phan_tich as P
ten, lenh, ghi = sys.argv[1], sys.argv[2], ' '.join(sys.argv[3:]); d = f'ArtSource/NghiemThu/{ten}'; c = json.load(open(d + '/cau_hinh.json', encoding='utf8')); c['goc_ten'] = list(c['goc'])
B = os.environ.get('BLENDER') or sorted(glob.glob('C:/Program Files/Blender Foundation/Blender */blender.exe'))[-1]
ft = d + '/trang_thai.json'; tt = json.load(open(ft, encoding='utf8')) if os.path.exists(ft) else {'vong': -1, 'chot': None, 'cho': None, 'dat': False}
luu = lambda: json.dump(tt, open(ft, 'w', encoding='utf8'), ensure_ascii=False, indent=1)
def nk(s): open(d + '/nhat_ky.md', 'a', encoding='utf8').write(s + '\n'); print(s)
def dau(): return hashlib.sha256(open(d + '/khoa.json', 'rb').read() + open(d + '/mat_na_tham_chieu.png', 'rb').read() + json.dumps([c['day_xet'], c['tiep_xuc_hop_le']]).encode()).hexdigest()
def bl(*a):
    r = subprocess.run([B, '-b', *a], capture_output=True, text=True, encoding='utf8', errors='replace', timeout=300); 
    if r.returncode or 'Traceback' in r.stdout + r.stderr: sys.exit('Blender lỗi:\n' + (r.stdout + r.stderr)[-2500:])
def chay(n):
    v = f'{d}/vong{n:02d}'; os.makedirs(v, exist_ok=True); s, *a = c['lenh_dung']; shutil.copy(s, v + '/' + os.path.basename(s) + '.txt')
    bl('--factory-startup', '--python-exit-code', '1', '-P', s, '--', *a, f'--kho={v}/mo_hinh.blend'); bl(v + '/mo_hinh.blend', '--factory-startup', '--python-exit-code', '1', '-P', 'Tools/nghiem_thu/chup.py', '--', d + '/khoa.json', v); return v
def in_so(r): return f"IoU {r['iou']:.4f} · lệch TB {r['lech_tb_px']:.2f} px · p95 {r['lech_p95_px']:.1f} px · F6 {r['f_bien_6px']:.3f} · khe hở {sum(g['lo_px'] for g in r['goc'].values())} px · xuyên {sum(g['xuyen'] for g in r['goc'].values())} điểm · {r['tam_giac']} tam giác"
def xet(v, truoc): mask = cv2.imread(d + '/mat_na_tham_chieu.png', 0); r, t = P.phan_tich(v, truoc, c, mask, c['tham_chieu']); json.dump(r, open(v + '/chi_so.json', 'w', encoding='utf8'), ensure_ascii=False, indent=1); return r, t
gio = datetime.datetime.now().strftime('%Y-%m-%d %H:%M')
if lenh == 'moc':
    if tt['vong'] >= 0: sys.exit('Đã có mốc.')
    v = chay(0); r, _ = xet(v, None); tt.update(vong=0, chot=0, khoa=dau()); luu(); nk(f'# Nhật ký nghiệm thu: {ten}\n\n## Vòng 0 · mốc · {gio}\n- {in_so(r)}'); print(json.dumps(r['vung'], ensure_ascii=False)); print({k: g['cap'] for k, g in r['goc'].items()})
elif lenh == 'vong':
    if tt['cho'] is not None: sys.exit(f"Vòng {tt['cho']} chưa chốt hoặc bỏ.")
    if tt['vong'] >= c['vong_toi_da']: sys.exit(f"Đã hết {c['vong_toi_da']} vòng: dừng, báo người dùng.")
    if dau() != tt['khoa']: sys.exit('Máy quay, mặt nạ hoặc vùng xét đã bị đổi: không chấm. Phải sửa mô hình, không sửa phép đo.')
    n = tt['vong'] + 1; v = chay(n); r, t = xet(v, f"{d}/vong{tt['chot']:02d}"); ok, tot, hong = P.cong(r, t); tt.update(vong=n, cho=n, dat=ok); luu()
    nk(f"\n## Vòng {n} (so với vòng {tt['chot']}) · {gio}\n- Sửa: {ghi}\n- Trước: {in_so(t)}\n- Sau: {in_so(r)}\n- Cổng số liệu: {'ĐẠT' if ok else 'KHÔNG ĐẠT'} · tốt hơn: {', '.join(tot) or 'không'} · xấu đi: {'; '.join(hong) or 'không'}"); print(json.dumps(r['vung'][:5], ensure_ascii=False))
elif lenh == 'chot':
    if tt['cho'] is None or not tt['dat']: sys.exit('Không có vòng nào đạt cổng số liệu để chốt.')
    if not ghi: sys.exit('Phải ghi nhận xét sau khi xem ảnh.')
    tt.update(chot=tt['cho'], cho=None); luu(); nk(f"- Xem hình: {ghi}\n- **CHỐT vòng {tt['chot']}**")
elif lenh == 'bo': n = tt['cho']; tt.update(cho=None); luu(); nk(f'- **BỎ vòng {n}**: {ghi}')
