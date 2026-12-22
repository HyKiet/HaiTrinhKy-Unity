# Hải Trình Ký • Nhân vật trại nhận chỉ dụ

[Mở cảnh Blender v10](HoangSa_1B_NhanVat_v10.blend) · [Cai thuyền](CaiThuyen.glb) · [Phạm Hữu Nhật](PhamHuuNhat.glb) · [Texture](NhanVat_NetCo.png)

## Cách đọc hai vai

**Cai thuyền** là nhân vật hư cấu của nhóm. Đối chiếu ba trạng thái trong [bộ chân dung PR #6](https://github.com/gamingbite/HaiTrinhKy/tree/4cfeb7bdae71118f6d6c3874936e81216ef98969/public/ui/chan-dung). Chọn vẻ trầm tĩnh làm nét mặt chính. Dấu nhận diện gồm nón lá ngả ra sau, quai nâu, tóc sẫm pha bạc, da rám, ria mép và râu ngắn. Dây dò gắn quả chì giúp nhận ra người hướng dẫn đo rạn. Nón và áo nâu trong bản gốc cũng được nhóm đánh dấu chờ duyệt.

**Chánh đội trưởng Phạm Hữu Nhật** được dựng cùng phong cách với Cai thuyền. Không có chân dung riêng trong bộ tranh đã kiểm tra. Khuôn mặt là sáng tác. Giữ mã màu áo chàm, khăn điều và đai vàng từ cảnh 1B của nhóm. Áo có nẹp trước, khuy, mảng vai, viền tay, thắt lưng, chân quấn xà cạp. Cuộn giấy không ghi văn tự. Không gán lời hư cấu của Cai thuyền cho ông.

## Chứng cứ và giới hạn

- [Cục Văn thư và Lưu trữ nhà nước](https://luutru.moha.gov.vn/lich-su-hanh-chinh-quan-dao-hoang-sa-duoi-thoi-nha-nguyen.htm) dẫn sự kiện suất đội Phạm Hữu Nhật ra Hoàng Sa năm 1836 và nội dung ghi chức vụ trên mốc. [VOV2](https://vov2.vov.vn/van-hoa-giai-tri/pham-huu-nhat-thu-linh-thuc-thi-chu-quyen-o-hoang-sa-29692.vov2) nêu năm sinh 1804 theo tư liệu dòng họ. Đây là căn cứ để chọn diện mạo người khoảng 32 tuổi trong cảnh.
- [Trung tâm Lưu trữ quốc gia I, Tìm hiểu đôi nét về trang phục triều Nguyễn](https://www.archives.org.vn/gioi-thieu-tai-lieu-nghiep-vu/tim-hieu-doi-net-ve-trang-phuc-trieu-nguyen.htm) mô tả kiểu áo song khai, viền vai, cài khuy và cách đi chân đất phổ biến ở binh lính. [Lịch sử tư tưởng quân sự Việt Nam, tập 2](https://tulieuvankien.dangcongsan.vn/van-kien-tu-lieu-ve-dang/book/sach-chinh-tri/lich-su-tu-tuong-quan-su-viet-nam-tap-2-tu-nam-1428-den-nam-1858-326) có mô tả tay áo, dây lưng và xà cạp, đồng thời phân biệt các đơn vị và phẩm cấp.
- Chưa xác minh được bộ quân phục đi biển riêng của Chánh đội trưởng trong chuyến năm 1836. Không áp nguyên quy định cấp phát cho cơ binh Bắc Hà vào thủy quân Hoàng Sa. Khăn, đai, màu áo, gương mặt và cách mang đạo cụ là diễn họa cho trò chơi. Khi công bố nên ghi “Tạo hình minh họa dựa trên tư liệu thời Nguyễn”.

## Bàn giao kỹ thuật

Hai cảnh cá nhân có máy quay chân dung. Cảnh “1B • Hai nhân vật” dùng lại hai collection của nhân vật. Trong cảnh “HTK 1B | Đảo Hoàng Sa”, chọn máy quay “1B • Nhận chỉ dụ” để xem bố cục tại trại. Điểm đứng Phạm Hữu Nhật tính theo Mark_Trai và Mark_Spawn của bản đồ hiện tại.

| File | Tam giác | Mesh | Xương |
|---|---:|---:|---:|
| CaiThuyen.glb | 4.828 | 19 | 16 |
| PhamHuuNhat.glb | 4.694 | 18 | 16 |

Texture 768 × 768 mô phỏng nét cọ bằng mã, cùng bảng UV cho hai vai. Mỗi GLB có một material và ảnh nhúng. Chân đặt gần gốc, nhìn về −Y trong Blender, +Z sau xuất glTF. File chỉ gồm nhân vật, bộ xương và đạo cụ. Bộ xương cơ bản gán cứng từng cụm vào một xương. Cần chỉnh trọng số tại khớp nếu dùng tư thế khác. Chưa có hoạt ảnh, điều khiển nét mặt, kiểm thử FPS hoặc tích hợp runtime. Số mesh tách rời phục vụ chỉnh sửa, có thể gộp khi tối ưu bản web.

![Hai nhân vật](HaiNhanVat.png)

![Trại](NhanChiDu.png)
