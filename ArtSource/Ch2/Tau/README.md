# Tàu cứu hộ trong đêm bão

Mở **SoSanh.html** để đối chiếu sáu góc máy và xem video từ Unity. Ảnh gốc nằm ở `Truoc`, kết quả ở `Sau`. Hai lệnh trong menu **Tools → HTK** ghi vào thư mục tạm `Review` khi đang mở cảnh Ch2_Tram48860 và chưa vào Play Mode.

- **Review boats** chụp sáu ảnh, ghi số khung hình và thời gian từng góc vào frames.csv. Tệp mesh.csv liệt kê cả hai mức chi tiết. Unity chỉ hiển thị một mức mỗi tàu tại một thời điểm.
- **Film boats** quay video 720p ở 30 khung hình/giây. Kịch bản quay tách riêng khỏi phép đo FPS.

## Chỉnh sửa model

Mỗi tệp Blender gồm hai lưới `_Gan` và `_Xa` cùng gốc. Lưới xa được ẩn khi mở tệp. Đường nước ở Z = 0, mũi hướng -Y. Đơn vị là mét. Màu sơn dùng thuộc tính màu đỉnh, khoang sáng dùng vật liệu SANG. Giữ cả hai tên lưới khi xuất FBX vào Assets/HaiTrinhKy/Art/Resources/TauBao.

| Tệp | Chiều dài thân | Tam giác gần | Tam giác xa |
| --- | ---: | ---: | ---: |
| TauCa.blend | 14,70 m | 7.416 | 1.158 |
| TauBuon.blend | 21,28 m | 8.660 | 1.728 |
| GheChai.blend | 16,23 m | 6.777 | 1.217 |

Từ thư mục dự án, chạy `blender -b --factory-startup --python-exit-code 1 -P Tools/dung-tau-bao.py` để dựng lại cả ba tệp Blender và FBX. Lệnh này ghi đè các chỉnh sửa tay trên những tệp cùng tên. Giữ tệp .meta để Unity giữ nguyên GUID và liên kết vật liệu.

Nếu đổi kích thước thân hoặc chiều cao cột, cập nhật bảng MauTau trong Chuong2.Tau.cs. Hàm SongTai dùng cùng hướng gió và ba thành phần sóng với Swell trong HTKWater.shader. Khi đổi biên độ, bước sóng hay tốc độ, sửa cả hai nơi để tàu tiếp tục bám sóng.
