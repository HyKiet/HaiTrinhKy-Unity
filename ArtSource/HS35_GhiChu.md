# Miếu và bình phong Hoàng Sa • 1B

Mở [HoangSa_1B_Mieu_v04.blend](HoangSa_1B_Mieu_v04.blend). Cảnh đảo dùng hai collection instance, sửa trong cảnh Miếu đá hoặc Bình phong sẽ cập nhật mẫu trên đảo. Hai bản GLB đặt gốc ở tâm chân, Blender quay mặt về −Y, sau xuất glTF quay về +Z. Khoảng cách tâm 9,5 m giữ theo bản đồ game. Bia đá là model có sẵn.

## Căn cứ tạo hình

- [Cục Văn thư và Lưu trữ nhà nước, Lịch sử hành chính quần đảo Hoàng Sa dưới thời nhà Nguyễn](https://luutru.moha.gov.vn/lich-su-hanh-chinh-quan-dao-hoang-sa-duoi-thoi-nha-nguyen.htm) dẫn sử liệu về việc dựng miếu năm 1835, bia đá bên tả và bình phong phía trước. Cảnh 1B có bối cảnh 1836, cần phân biệt năm dựng miếu với đợt cắm mốc.
- [Báo Nam Định, Hoàng Sa – Vùng lãnh thổ thiêng liêng của Tổ quốc](https://baonamdinh.vn/channel/5084/201410/hoang-sa-vung-lanh-tho-thieng-lieng-cua-to-quoc-2367694/) mô tả miếu một gian bằng đá. Mẫu thể hiện nền đá lộ khối và thân tường phủ màu vôi.
- [Trung tâm Quản lý Bảo tồn Di sản Văn hóa Hội An, mục Miếu Tổ nghề yến](https://hoianheritage.net/vi/trao-doi-chuyen-nganh/chuyen-de-nghien-cuu-trao-doi/gioi-thieu-mot-so-di-tich-xep-hang-cap-tinh-quoc-gia-o-cu-lao-cham-786.html) mô tả công trình xây quy mô năm 1848. Tham khảo mái âm dương và trang trí giao lá, giản lược bờ nóc cho miếu nhỏ.
- [Khảo tả miếu Cây Dông, Hòn Dài](https://hoianheritage.net/vi/trao-doi-chuyen-nganh/chuyen-de-nghien-cuu-trao-doi/thong-tin-ve-mieu-cay-dong-tren-hon-dai-cu-lao-cham-1248.html) là đối chiếu cùng vùng về hiên, cột tròn, cửa gỗ bốn cánh trên song dưới bản, bình phong cuốn thư và trụ sen. Di tích này có bố cục riêng, không dùng để xác nhận nguyên trạng miếu Hoàng Sa.

## Phần sáng tác cho game

Kích thước, tỉ lệ mái, ô cửa tròn, màu son – ngọc, hoa sen, lư hương, đồ án mặt trời và trăng trên sóng biển do người thiết kế lựa chọn. Hai mặt bình phong có chủ ý khác nhau. Không đặt văn tự chưa kiểm chứng. Có thể ghi trong Sổ “Minh họa nghệ thuật dựa trên sử liệu và kiến trúc ven biển miền Trung”.

Texture HS35_MauCo.png 768 × 768 dùng UV chung, vệt cọ được tạo bằng mã, màu và các lớp trang trí được thiết kế riêng. Hai GLB đều nhúng texture. Khi tích hợp có thể dùng chung một material để tránh nạp hai lần. Chưa thay asset trong repo, chưa đo FPS WebGL với các mẫu mới.

![Sân miếu](SanMieu.png)

![Miếu](MieuHoangSa.png)

![Bình phong](BinhPhong.png)
