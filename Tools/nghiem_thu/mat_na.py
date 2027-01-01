# Tách mặt nạ đen trắng của ảnh tham chiếu. Đường bao thô do người (hoặc Claude) chấm trong cau_hinh.json, GrabCut chỉnh lại theo màu.
# Chạy: .venv python Tools/nghiem_thu/mat_na.py ArtSource/NghiemThu/<Tên>
import cv2, json, sys, os, numpy as np
d = sys.argv[1]; c = json.load(open(d + '/cau_hinh.json', encoding='utf8')); im = cv2.imread(c['tham_chieu']); h, w = im.shape[:2]
tho = np.zeros((h, w), np.uint8)
for p in c['duong_bao']: cv2.fillPoly(tho, [np.array(p, np.int32)], 255)
b = c.get('bien_do', 9); k = lambda n: cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * n + 1,) * 2)
trong, ngoai = cv2.erode(tho, k(b), borderValue=255), cv2.dilate(tho, k(b))
m = np.where(trong > 0, cv2.GC_FGD, np.where(ngoai == 0, cv2.GC_BGD, np.where(tho > 0, cv2.GC_PR_FGD, cv2.GC_PR_BGD))).astype(np.uint8)
cv2.setRNGSeed(1); cv2.grabCut(im, m, None, np.zeros((1, 65)), np.zeros((1, 65)), 4, cv2.GC_INIT_WITH_MASK)
a = np.where((m == 1) | (m == 3), 255, 0).astype(np.uint8); a = cv2.morphologyEx(a, cv2.MORPH_OPEN, k(1)); a = cv2.morphologyEx(a, cv2.MORPH_CLOSE, k(2))
n, lb, st, _ = cv2.connectedComponentsWithStats(a); a = np.where(lb == 1 + st[1:, 4].argmax(), 255, 0).astype(np.uint8)
cv2.imwrite(d + '/mat_na_tham_chieu.png', a)
v = im.copy(); v[a == 0] = v[a == 0] // 4; cs, _ = cv2.findContours(a, cv2.RETR_LIST, cv2.CHAIN_APPROX_NONE); cv2.drawContours(v, cs, -1, (0, 255, 255), 1)
cv2.imwrite(d + '/kiem_mat_na.jpg', v)
