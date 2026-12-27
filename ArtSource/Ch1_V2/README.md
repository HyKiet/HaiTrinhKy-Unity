# Hải Trình Ký · Đảo Hoàng Sa

Mở [SoSanh.html](SoSanh.html) để kéo vạch so sánh. Mở [Dao](Dao) để xem ảnh chỉ có đèn của đảo. [Tư liệu](../Ch1_Stylized/DoiChieu.html) giải thích cách dùng ảnh Miếu Cây Dông. Họa tiết mới và đèn lồng là diễn giải mỹ thuật.

## Nguồn 3D

- [Mieu.blend](Mieu.blend) và [Mieu.fbx](Mieu.fbx) chứa miếu một gian. Unity tiếp tục dùng prefab Mieu và một vật liệu M_Mieu. Dùng bản trong Assets để chơi.
- [ThamThucVat.blend](ThamThucVat.blend) tập hợp địa hình, bãi đá, cây bụi, cỏ, hoa và ba mẫu cây đặt thành hàng để kiểm tra. Unity đặt cây theo cảnh, xử lý gió và màu đỉnh bằng shader HTK/La.
- Chỉnh ánh sáng ban ngày ở IslandGame.ApplyIslandDaylight. Cảnh lúc chưa Play có thể khác ảnh duyệt. Lúc chơi, miếu xuất hiện theo tiến độ nhiệm vụ.

## Dựng lại với Blender 5.3

Chạy từ thư mục HaiTrinhKy. Các lệnh xuất sẽ thay FBX tương ứng. Lưu thay đổi thủ công trước khi dựng lại.

```powershell
blender -b --factory-startup -P Tools/dung-cay.py -- 1B
$env:HTK_GRASS_ONLY = '1'
blender -b --factory-startup -P Tools/dung-co-da.py -- 1B
Remove-Item Env:HTK_GRASS_ONLY
blender -b --factory-startup -P Tools/ch1-tham-thuc-vat.py
blender -b --factory-startup -P Tools/ch1-kien-truc.py -- Mieu
Copy-Item ArtSource/Ch1_V2/Mieu.fbx Assets/HaiTrinhKy/Art/Models/Mieu.fbx
```

Nếu đổi đường đi trong T_Cat, dựng lại cỏ. Hệ tọa độ trên đảo lấy UV từ DiaHinh, kích thước 160 × 128 m. Vùng bo góc ở ngã rẽ dùng chung tham số trong co_cat_1b.py và HTKStylized.shader. Mặt cỏ dùng UV.y từ 2 tới 3.

## Kiểm tra trong Unity

Mở Game.unity khi đảo đang đóng. Tools → HTK → Review Island chụp vào Sau và Review Island Only chụp vào Dao. Các lệnh này thay ảnh cũ. Ảnh Truoc lưu lần chụp trước khi sửa. Phao là hình thử vật thể riêng trên nền đảo, không dùng để đánh giá màn hải trình.

Để đo lại, mở Ch1B_DaoHoangSa.unity, chọn Tools → HTK → Arm FPS sample rồi bấm Play. Camera chuyển qua ba góc cố định, Unity tự dừng Play sau khoảng 36 giây. Kết quả ghi vào live.csv. Truoc.csv và Sau.csv là hai lần đo chính thức, Pass1.csv ghi lần đo trung gian trước khi giảm số thẻ lá và tối ưu shader. Cột p95_ms là thời gian khung hình ở phân vị 95 của từng lượt.
