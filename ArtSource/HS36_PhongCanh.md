# Hải Trình Ký · Hoàng Sa 1B · Cảnh quan 1836

Mở HoangSa_1B_PhongCanh_v11.blend trong Blender. Trong scene **HTK 1B | Đảo Hoàng Sa**, chọn camera rồi nhấn Ctrl + Num 0 để đổi góc, F12 để xem đúng ánh sáng và màu Cycles. Bản lưu dùng góc 02 ở bến.

| Camera | Mục đích |
| --- | --- |
| 01 • Toàn đảo | Xem dải nước cạn, đường đi, khu miếu và trại |
| 02 • Nhìn ra khơi | Kiểm tra bố cục ghe, vệt nắng, đường bờ và mây |
| 03 • Lối vào miếu | Kiểm tra khoảng trống trước bình phong và tán cây |
| 04 • Mép cồn | Góc phụ để khảo sát bờ tây |

## Căn cứ tạo hình

- [Báo Đắk Lắk dẫn sử triều Nguyễn](https://baodaklak.vn/channel/3721/201209/vua-minh-mang-va-nhung-viec-lam-cua-vuong-trieu-nguyen-o-hoang-sa-2186661/) ghi lại việc trồng cây làm dấu cho thuyền và mô tả Bạch Sa năm 1835. Bãi sáng, cây xanh, mép đá san hô và dáng thấp của đảo là các đặc trưng chọn đưa vào cảnh.
- [Tuổi Trẻ Cuối Tuần mô tả địa hình quần đảo](https://cuoituan.tuoitre.vn/ve-dep-cua-hoang-sa-mot-phan-lanh-tho-viet-nam-537354.htm) có dữ liệu về bụi cây và rạn quanh đảo Hoàng Sa. Đây là tham khảo địa mạo hiện đại. Không đồng nhất vị trí cồn trong sử liệu với một tọa độ hiện đại.
- Phong ba, bàng vuông và muống biển theo định hướng mỹ thuật của GDD. Dáng tán, vị trí từng cây, đường mòn, màu nước, mây và hướng nắng là diễn giải cho game. Kích thước theo bản đồ chơi.

## Chỉnh sửa

Collection **HS36 • Gió trên cồn trắng** chứa các nhóm môi trường. Lưới DiaHinh giữ nguyên 15.651 đỉnh, dùng UV HS36 UV. Các mẫu cây cỏ, đá và biển cũ được ẩn. Không chỉnh script gameplay.

Ba texture tạo bằng thuật toán mô phỏng nét vẽ, đã đóng gói trong Blend và có bản PNG rời để artist tô tiếp. Chọn Image Editor, mở đúng ảnh, dùng Image > Replace để thay, sau đó pack lại.

- HS36_Sand.png · 2048 × 1536 · tâm đảo, phạm vi 160 × 128 m.
- HS36_Reef.png · 3072 × 2432 · mặt nước 280 × 220 m, kéo màu rìa ra chân trời. Màu cạn sâu dựa trên cao độ lưới, thêm mảng rạn cách điệu.
- HS36_Clouds.png · 4096 × 1024 · màu vòm trời. Mặt trời là mesh riêng.

Để dựng lại từ bản sao v10 trong cùng thư mục, chạy lần lượt Lagoon.py, Sky.py, Dune.py trong Blender, mỗi script một lần. Đường dẫn D ở đầu mỗi script cần trỏ đến thư mục HTK-1B trên máy. Lưu sang tệp mới.

## Trước khi đưa vào Three.js

Đây là cảnh tĩnh để duyệt mỹ thuật. Vệt phản sáng được bố trí cho góc bến. Với camera tự do nên tính phản sáng theo hướng nhìn và mặt trời trong shader nước. Tách các cụm cây và đá để dùng instancing, chuyển cỏ xa và đá vụn sang atlas, kiểm tra LOD và hiệu năng trên thiết bị đích. Không dùng mặt biển hoặc vòm trời làm collider.
