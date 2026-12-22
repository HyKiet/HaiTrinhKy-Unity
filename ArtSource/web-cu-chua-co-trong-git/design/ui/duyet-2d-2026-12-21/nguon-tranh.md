# Tranh dùng để duyệt bố cục

Ngày 21/12/2026 · Công cụ **OpenAI ImageGen** (`image_gen`) · [Về bản đề xuất](README.md)

Bốn ảnh người dùng gửi là tham chiếu cho hai tờ tranh A và B. Lượt C dùng chân dung thực tập sinh tách từ A. Tách từng ô và nén WebP bằng Sharp. Chữ, con số, thẻ tên, đồng hồ và phản hồi nằm trong [mã bản xem](mau.js). Bốn [ảnh toàn màn hình](xem/) là ảnh chụp kết quả ghép lớp bằng Chrome, dùng riêng để duyệt.

| Tệp WebP | Mô tả tạo tranh | Vị trí và vai trò | Kích thước | Nền trong suốt | Byte |
| --- | --- | --- | ---: | --- | ---: |
| [thuc-tap.webp](tranh/thuc-tap.webp) | [A](#a) | Trên trái · Thực tập sinh ngạc nhiên | 625×620 | Có | 92882 |
| [chuyen-vien.webp](tranh/chuyen-vien.webp) | [A](#a) | Trên phải · Chuyên viên văn khố | 625×620 | Có | 81758 |
| [khao-sat.webp](tranh/khao-sat.webp) | [A](#a) | Dưới trái · Khảo sát viên trẻ | 625×607 | Có | 86592 |
| [phan-bien.webp](tranh/phan-bien.webp) | [A](#a) | Dưới phải · Đại diện phản biện | 625×607 | Có | 78856 |
| [tu-kinh.webp](tranh/tu-kinh.webp) | [B](#b) | Trên trái · Ba tủ kính | 764×508 | Không | 76646 |
| [la-ban.webp](tranh/la-ban.webp) | [B](#b) | Trên phải · Mặt la bàn | 764×508 | Không | 113436 |
| [van-kho.webp](tranh/van-kho.webp) | [B](#b) | Dưới trái · Bàn kiểm công văn | 764×508 | Không | 90280 |
| [dien-dan.webp](tranh/dien-dan.webp) | [B](#b) | Dưới phải · Bàn hội trường | 764×508 | Không | 63318 |
| [thuc-tap-vui.webp](tranh/thuc-tap-vui.webp) | [C](#c) | Thực tập sinh khi tìm đủ số | 625×625 | Có | 79424 |

**Tổng cộng 763.192 byte** cho 9 ảnh mới. Các tệp này nằm ngoài gói tải của game. Tái sử dụng [giấy dó](../../../public/ui/vat-lieu/giay-do.webp), [son](../../../public/ui/vat-lieu/son.webp), [trang đôi](../../../public/ui/so/trang-doi.webp), [khung bảng](../../../public/ui/khung/bang.webp), [hình thẻ 3](../../../public/ui/the/the-3.webp) và [hình thẻ 8](../../../public/ui/the/the-8.webp). Giấy phép phông kèm theo các gói Be Vietnam Pro và Lora của dự án.

Các chân dung đều hư cấu. Bàn xanh chỉ thể hiện ánh sáng. Tranh nền là phác thảo phối cảnh nên chưa thể tách từng vật để chơi. Chưa chuyển ảnh sang `public/ui` hoặc thay [danh mục chính thức](../../../public/ui/manifest.md). Các nhãn `TODO(su)` của hình và thẻ dùng lại vẫn có hiệu lực. Khi làm bản chính thức, ghi riêng các hình gợi hiện vật thời Nguyễn để duyệt sử liệu.

## A

Bốn chân dung · `exec-90430029-3fe3-438a-86e6-1936280ec172.png`

```text
Dùng bốn ảnh tham chiếu đi kèm làm chỉ dẫn nghệ thuật để vẽ lại MỘT tờ chân dung cắt sẵn trên nền trong suốt cho bản xem thử giao diện game Hải Trình Ký. Bố cục vuông 2x2, mỗi góc một người đứng riêng rẽ từ đỉnh đầu đến dưới khuỷu tay, không vật cản, minh họa tách nền chính xác, trọn tóc và hai vai, không ai đè lên ai. Phong cách minh họa truyện tranh điện ảnh Việt Nam dành cho người trưởng thành, đường viền đen nâu sắc thanh như ảnh tham chiếu, màu tô khối sáng tối sạch, rất nhẹ chất liệu gouache, viền sáng hổ phách một bên tóc, gương mặt biểu cảm, mắt tự nhiên, trang phục đời thường. Mỗi gương mặt tương đồng trong ngôn ngữ đồ họa, vai trò hư cấu.
Góc trên trái là thực tập sinh năm 2026 nam Việt Nam 22 tuổi, tóc ngắn đen hơi rối rẽ mái, kính gọng tròn đen, áo khoác hoodie xanh xám trên sơ mi trắng, khẽ há miệng ngạc nhiên nhìn 3/4 về bên TRÁI như thực tập sinh trong hình đèn pin. Trên phải là chuyên viên văn khố Việt Nam nữ ngoài 40 tuổi với kính oval, tóc đen búi gọn, áo công sở dài tay màu ô liu trang nhã cổ bẻ với cúc trơn, vẻ nghiêm nghị thận trọng nhìn 3/4 về bên PHẢI, phong cách thập niên 1950, không đồng phục. Dưới trái là nữ khảo sát viên Việt Nam 27 tuổi tóc đen cột thấp gọn, áo sơ mi xanh cổ vịt và áo khoác ngoài màu xanh lam đậm, tự tin, mắt nhìn người bên phải, hướng 3/4 sang PHẢI. Dưới phải là đại diện phản biện nam ngoài 60 tuổi tóc bạc chải sau, không râu, áo vest tối, cà vạt đen, ánh mắt chất vấn, một bên lông mày nhướn, nhìn 3/4 về bên TRÁI. Tất cả nhìn vào nửa còn lại của ô của riêng mình. Đây là các nhân vật hư cấu mới, không mô phỏng nhân vật lịch sử hoặc người có thật. Không bị cắt đầu, vai hay tóc. 4 nhân vật không chạm các đường chia ngang giữa hai hàng và dọc giữa hai cột. Không có phông cảnh, bệ, chữ, bóng thoại, nhãn, logo, hình mờ, cờ hoặc quân phục. Nền alpha trong suốt.
```

## B

Bốn bối cảnh · `exec-ed019685-a3b6-4de9-b46c-e5e0efdfae17.png`

```text
Chuyển bốn ảnh tham chiếu người dùng cung cấp thành MỘT tờ tranh bối cảnh sạch (background atlas) cho game phiêu lưu Hải Trình Ký. Vẽ lại bối cảnh dưới các lớp giao diện. Tờ tranh khổ ngang 3:2, bốn ô bằng nhau xếp lưới 2 cột × 2 hàng, cắt CHÍNH XÁC tại 50% ngang và 50% dọc. Bốn tranh riêng biệt tỉ lệ 3:2 tràn sát mép ô, sát nhau hoàn toàn. Không viền, không khe, không dải trắng hay đen ngăn cách. Giữ cách chiếu sáng điện ảnh, nét vẽ tay viền mảnh kiểu truyện tranh phiêu lưu có chiều sâu, tô bóng mượt, vật liệu gỗ, giấy và đồng, phối cảnh góc nhìn người chơi như các hình tham chiếu. Gỡ toàn bộ lớp giao diện, chữ, số, nhãn, đồng hồ, biểu trưng, các bảng, sổ mở bên trái, khung thoại đáy, chân dung và watermark ở cả bốn ô. Giữ các điểm chính ở 60% giữa mỗi ô, chừa trên cùng 15% và dưới cùng 18% tối, tương phản nhẹ để sau này ghép chữ bằng mã. Mỗi bức là một cảnh đẹp độc lập.
TRÊN TRÁI dựa vào ảnh tủ kính: nhìn thẳng ba tủ gỗ cổ cao đứng sát nhau trong phòng lưu trữ tối, mỗi tủ kính có một hiện vật thẻ tre mờ không chữ, một bàn tay áo dài ở rất sát rìa phải cầm đèn pin đen rọi chùm sáng xiên qua bụi vào tủ thứ nhất, bàn gỗ chân tủ và la bàn đồng nhỏ.
TRÊN PHẢI dựa vào ảnh la bàn: đặc tả lớn mặt la bàn hàng hải bằng đồng cổ tinh xảo đặt trên mặt bàn gỗ, chiếm 56% chiều rộng và nằm giữa ô, kim la bàn và hoa gió ở chính giữa, ba khe trống lắp mảnh, đèn pin bạc chiếu từ phía trái, bàn tay phải người lớn đang lắp một miếng đồng trơn từ bên phải, tia sáng vàng dịu. Không chữ số hay ký hiệu trên đồng.
DƯỚI TRÁI dựa vào ảnh chương 3: văn khố thập niên 1950 ban đêm, đèn bàn đồng ở trên phải, chồng bìa hồ sơ ở trái, băng chuyền cơ khí nằm ngang có tờ giấy trống xếp ngay ngắn, phía trước có đôi bàn tay người lớn, kính lúp đang soi tờ giấy màu kem NGANG tầm giữa khung, lọ mực son và dấu gỗ đỏ cạnh phải. Chỉ bề mặt giấy trống.
DƯỚI PHẢI dựa vào ảnh hội trường: phòng họp hiện đại xanh hải quân, hai dãy bàn gỗ và ghế trống đối xứng thành hình chữ U ôm quanh bàn kính phát sáng màu lam ngọc ở giữa ô; trên mặt bàn chỉ là sóng nước biển trừu tượng lấp lánh dưới kính, vài đường cong ánh sáng như sóng lan mặt nước. Tuyệt đối không có bản đồ, châu lục, địa giới, ký hiệu, đường ranh hay chữ. Không người ở ô này.
Cấm mọi chữ viết, số, ký tự, cờ, quân phục hoặc bản đồ trên cả tờ tranh. Không chép ký hiệu góc dưới của hình gốc.
```

## C

Biểu cảm vui của thực tập sinh · `exec-97e79a30-33e0-45dc-bb9b-02a6a5e6a72c.png`

```text
Chỉnh đúng nhân vật hư cấu thực tập sinh Việt Nam 22 tuổi trong ảnh đầu vào thành biểu cảm vui mừng tự hào nhẹ sau khi giải được câu đố, mỉm cười tươi, mắt sáng, lông mày thư giãn. Giữ y nguyên góc nhìn 3/4 về bên trái, độ nghiêng đầu, kính tròn, tóc, áo khoác xanh xám và sơ mi trắng, tỉ lệ người, ánh viền vàng ở trái, nét viền truyện tranh, bóng đổ, màu sắc và khoảng hở sát mép. Bán thân đơn độc trên nền trong suốt alpha, khung vuông. Không chữ, vật dụng hoặc nền.
```
