# Hải Trình Ký • Ghe bầu và ghe câu Lý Sơn

## Dùng mẫu nào trong game?

Ghe bầu ba buồm là mẫu chính theo yêu cầu mỹ thuật. Ghe câu hai buồm là phương án để nhóm cân nhắc khi diễn tả đội đi Hoàng Sa. Nên ghi rõ đây là minh họa nghệ thuật. Chưa có căn cứ để khẳng định kiểu buồm, kích thước và màu sơn của chính chiếc ghe tham gia chuyến đi năm 1836.

- [Nguyễn Thanh Lợi, Ghe bầu Lý Sơn](https://vanhoahoc.edu.vn/nghien-cuu/van-hoa-viet-nam/van-hoa-ung-xu-voi-moi-truong-tu-nhien/2336-nguyen-thanh-loi-ghe-bau-ly-son-quang-ngai.html) mô tả mắt ghe, ba khoang và đệm buồm. Tạo hình mắt dài có đầu tròn về phía mũi và đuôi nhọn vuốt ngược trên mạn.
- [Bản tin Bảo tồn di sản, số 3 năm 2022, tr. 21](https://hoianheritage.net/uploads/download/files/59.pdf#page=21) mô tả buồm tứ giác có cạnh sau dài, cột chính nghiêng về mũi, cột lái trên đà mạn phải. Đây là tư liệu đối chiếu từ xứ Quảng.
- [Trung tâm Quản lý Bảo tồn Di sản Văn hóa Hội An giới thiệu khảo tả của J. B. Piétri](https://hoianheritage.net/vi/trao-doi-chuyen-nganh/chuyen-de-nghien-cuu-trao-doi/mot-so-thong-tin-ve-ghe-thuyen-o-hoi-an-dau-the-ky-20-trong-tac-pham-thuyen-buom-dong-duong-cua-j-b-pietri-1028.html) cung cấp tham khảo cho má giữ cột, then, dây néo và thang dây. Tư liệu đầu thế kỷ XX, không dùng làm bản vẽ gốc năm 1836.
- [Hải thuyền Hoàng Sa](https://tuoitre.vn/nguoi-viet-chinh-phuc-dai-duong-ky-2-hai-thuyen-hoang-sa-475170.htm) và [Câu chuyện của người thợ cả](https://tuoitre.vn/nguoi-viet-chinh-phuc-dai-duong---ky-3-cau-chuyen-cua-nguoi-tho-ca-475263.htm) ghi nhận quá trình phục dựng tại Lý Sơn, nguồn sử liệu nhắc tới thuyền câu nhỏ và tư liệu truyền khẩu về hai hoặc ba cột buồm.
- [Thanh Niên, Đi Hoàng Sa bằng ghe câu hay ghe bầu?](https://thanhnien.vn/huyen-bi-dao-ly-son-di-hoang-sa-bang-ghe-cau-hay-ghe-bau-185230203000352374.htm) có thông tin về mê tre và kích thước ghe câu. Mẫu ghe câu là biến thể dùng chung nhiều chi tiết với ghe bầu, thể hiện mê đan bằng hoa văn.

## Kỹ thuật

- GheBau_LySon.glb có 11 mesh, 14.035 tam giác. Thân danh nghĩa 15 × 4 m, chưa tính đà và bánh lái. GheCau_LySon.glb có 9 mesh, 12.499 tam giác. Thân danh nghĩa 11,6 × 2,5 m.
- Hai mẫu cùng hướng mũi +X, gốc ở mặt nước. Blender dùng Z thẳng đứng, GLB dùng Y thẳng đứng. Texture Ghe_NetCo.png 1024 × 768 dùng chung bảng UV, mô phỏng nét vẽ tay bằng mã. Từng GLB có texture nhúng riêng.
- Cụm thân, mắt, lái, mui, từng bộ buồm và dây, đồ tiếp tế được tách mesh. Bánh lái và then chung một mesh. Đây là mẫu tĩnh, chưa có rig biến dạng buồm. Màu, độ phồng, dải chỉ gió, vị trí hàng hóa và đường đi dây đã được cách điệu.
- Cảnh HTK 1B dùng hai instance ghe bầu theo vị trí cũ. Hai cảnh 1A dùng biển minh họa riêng, có camera phối cảnh, sau lái và cận mắt. Mặt biển và máy quay không nằm trong GLB. Kiểm tra góc nhìn được thực hiện trong Blender, chưa tích hợp vào Three.js.

