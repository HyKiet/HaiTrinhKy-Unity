# Cây cỏ đảo Hoàng Sa

**Bản hiện tại** dùng lại cây phong ba, bàng vuông, bụi thấp và cỏ cát của Ch1_V2. Chỉ MuongBien dùng hoa đỏ PT_Poppy_02. [Xem ảnh hiện tại](FlowersOnly/Co.png).

## Bản thử toàn bộ Polytope trước đây

[Xem 8 góc so sánh](SoSanh.html). Ảnh do camera Unity Editor chụp, chỉ bật đèn của đảo. Nguồn là [Polytope Studio Nature Free](https://assetstore.unity.com/packages/3d/environments/low-poly-environment-nature-free-lowpoly-medieval-fantasy-series-187052). Dự án dùng shader URP 17 và giữ lại địa hình, miếu và đá.

| Prefab cũ | Mẫu trong bản thử |
| --- | --- |
| CayPhongBa, CayPhongBa2 | PT_Fruit_Tree_01_green với hai dáng tán |
| CayBangVuong | PT_Pine_Tree_03_green |
| BuiThap | PT_Generic_Shrub_01_green |
| CoCat | PT_Grass_02 |
| MuongBien | PT_Poppy_02 |

Giữ tên prefab cũ để bảo toàn tham chiếu trong cảnh và nhiệm vụ. Tên này không còn mô tả đúng loài cây. Mẫu thông và hoa đỏ là lựa chọn mỹ thuật.

## Dựng lại

1. Khi thay đổi lối đi, chạy `blender -b --factory-startup -P Tools/polytope-points.py` từ thư mục HaiTrinhKy để tạo points.csv.
2. Dừng Play. Chọn Tools → HTK → Bake island flowers để dựng riêng hoa. Lệnh Polytope → Replace all island vegetation sẽ thay cả cây và cỏ bằng bản thử.
3. Mở Game khi đảo đã đóng. Chọn Tools → HTK → Review island flowers để cập nhật ảnh trong FlowersOnly.
4. Để đo, mở cảnh đảo, chọn Tools → HTK → Arm FPS sample rồi bấm Play. Unity tự dừng sau khi ghi ArtSource/Ch1_V2/live.csv. Lưu riêng lần đo để so sánh.

## Kết quả đo bản thử toàn bộ Polytope

Play Mode, RTX 3060 Laptop, Direct3D 12, 2127 × 1197, PC, VSync tắt. Hai vòng, ba góc cố định, mỗi góc 4 giây mỗi vòng. Tổng số khung chia tổng thời gian đo. Không dùng kết quả để dự báo bản build hoặc thiết bị khác.

- [Trước khi thay cây](../Ch1_V2/Sau.csv) đạt 236,43 FPS.
- [Polytope ban đầu](Pass1.csv) đạt 189,10 FPS.
- [Sau khi chỉnh LOD và giảm lưới bụi](FPS.csv) đạt 205,38 FPS.
