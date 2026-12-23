# Hướng dẫn thay hình

## Xem cảnh 1B "Dựng mốc Hoàng Sa"

Mở `Assets/HaiTrinhKy/Scenes/Ch1B_DaoHoangSa`, bấm Play.

- W A S D hoặc nhấp chuột để đi, giữ chuột phải để xoay, lăn chuột để gần xa
- E để làm việc ở mũi tên, phím Cách để nện vồ và qua lời thoại, H để xem gợi ý, M để tắt tiếng

Miếu, bình phong và bia đá bị ẩn khi bấm Play, vì người chơi phải tự dựng. Lúc chưa Play thì thấy đủ.

## Thay một model

1. Xuất FBX từ Blender, mặt trước hướng về -Y, đơn vị mét, gốc tọa độ ở chân vật.
2. Kéo file vào `Art/Models`.
3. Mở prefab cùng tên trong `Art/Prefabs`, ví dụ `Mieu`.
4. Đặt model mới vào trong prefab, xóa vật con tên `Model` cũ, đổi tên vật mới thành `Model`.
5. Chỉnh khung va chạm (Box hoặc Capsule Collider) ở gốc prefab cho vừa.

Sửa prefab một lần thì mọi chỗ dùng nó đều đổi theo, ví dụ tất cả cây phong ba.

Cách nhanh hơn: ghi đè đúng file FBX cũ, giữ nguyên tên file và tên ô vật liệu.

## Các cảnh khác (sa bàn, la bàn, trạm bão, dựng bia, đảo xanh, hải trình)

Mỗi cảnh là một file, khối hình đang lấy tạm từ bản web:

1. Mở `ArtSource/Web/<cảnh>.blend`, ví dụ `TramBao.blend`.
2. Sửa hoặc thay hình, **giữ nguyên tên và gốc tọa độ của từng vật**: code tìm vật theo tên (`Mai`, `HaiDang`, `Tram`…).
3. Xuất FBX đè lên `Art/Models/Web/<cảnh>.fbx`.
4. Trong Unity chọn menu `Hải Trình Ký > Dựng lại cảnh Game`.

Lưu file `.blend` lại. Đừng chạy `Tools/xuat-canh-3d.mjs` cho cảnh đã sửa tay, vì nó ghi đè cả hai file.

## Màu và vật liệu

- Vật liệu nằm trong `Art/Materials`, dùng shader `HTK/Stylized`.
- Màu cuối cùng = ảnh × màu đỉnh (vertex color) × `Màu phủ`.
- `Màu mảng tối`: sắc của phần bóng. `Vị trí mép sáng tối` và `Độ mềm mép`: bóng gắt hay mềm.
- `Gió lay`: chỉ bật cho cây cỏ (`M_CayLa`).
- Nước biển: `M_Bien`. Ánh sáng: vật `MatTroi`. Tông màu chung: `Settings/HauKy_1B`.

## Nhân vật

Xương cần đúng tên: Hips, Spine, Neck, Head, UpperR/L, ForeR/L, HandR/L, ThighR/L, ShinR/L, FootR/L.
Dáng đi, vung vồ và bổ cuốc do code xoay xương, không cần làm hoạt ảnh.
File nhân vật mới (tên file khác) cần đặt Rig > Animation Type là Generic.

`ThuyThu` (người chơi) đang là hình tạm, ghép từ Phạm Hữu Nhật và Cai thuyền. Đây là model cần làm mới trước tiên.

## Lưu ý

Menu `Hải Trình Ký > Dựng lại cảnh 1B` tạo lại cảnh từ đầu. Prefab và vật liệu đã sửa được giữ nguyên, nhưng những gì kéo thả thẳng trong cảnh sẽ mất.
