# Hải Trình Ký · Đề xuất nâng cấp giao diện 2D

> **Đã tích hợp vào game ngày 21/12.** Dùng mẫu 01 tủ kính, 03 bàn công văn và 04 Diễn đàn. Mẫu 02 chỉ lưu để đối chiếu. La bàn trong game giữ bản cũ. Phần bên dưới ghi lại đề xuất trước khi duyệt. [Ảnh chụp sau tích hợp](../../../production/qa/evidence/giao-dien-2d-2026-12-21/README.md) · [Báo cáo chơi thử](../../../production/qa/ui-giao-dien-2d-2026-12-21.md)

**21/12/2026 · Bản xem để duyệt mỹ thuật** · [Mở bản tương tác](index.html) · [Kiểm kê 53 nhóm](kiem-ke.md) · [Nguồn 9 tranh mới](nguon-tranh.md)

Nên làm **tủ kính và bàn công văn** trước. Đây là hai cảnh dùng nền 2D, có đủ ánh sáng, vật thể, lời thoại và phản hồi để kiểm tra phong cách mới trong lúc chơi. Với la bàn và Diễn đàn, giữ mô hình, sa bàn và điều khiển hiện có. Chỉ ghép trang Sổ, chân dung và chỉ dẫn quanh vùng chơi.

## Cách xem

Mở `index.html` trong Chrome từ thư mục dự án đã cài các gói phông chữ. Nhấn **1–4** để chuyển mẫu, **C** để so với ảnh của bản `4cfeb7b`, **Xem lại** để đặt lại mẫu. Mục lục bên dưới cho lọc theo màn, lớp hiển thị và tên tệp. Khi phóng ảnh, dùng **← →** để xem kế bên và **Esc** để đóng.

| [01 · Tủ kính](index.html?mau=1) | [02 · La bàn](index.html?mau=2) |
| --- | --- |
| [![Ba tủ kính dưới đèn pin, Sổ ghi manh mối và thực tập sinh](xem/01-tu-kinh.webp)](xem/01-tu-kinh.webp) | [![Mặt la bàn đồng và ba khe có hình khắc](xem/02-la-ban.webp)](xem/02-la-ban.webp) |
| Dừng chuột 0,7 giây hoặc bấm từng tủ. Con số được điền vào Sổ. | Chạm hình khắc để xem mảnh đồng nằm ở đâu. |
| **[03 · Văn khố](index.html?mau=3)** | **[04 · Diễn đàn](index.html?mau=4)** |
| [![Kính lúp, công văn dưới đèn và chuyên viên văn khố](xem/03-van-kho.webp)](xem/03-van-kho.webp) | [![Hai bên đối đáp, bàn sáng xanh và ba thẻ](xem/04-dien-dan.webp)](xem/04-dien-dan.webp) |
| Bấm kính lúp, sau đó bấm khung thoại để thử hai dấu trên một hồ sơ. | Chọn thẻ, đọc giải thích và chuyển qua cả năm vòng. |

Bản phác cho phép xem tự do. Nút Tiếp ở hai mẫu đầu chuyển mẫu. Thời gian, mực, trang Sổ và vị trí các vật chỉ minh họa bố cục. Hình la bàn và mặt bàn hội trường thay cho cảnh 3D trong trang duyệt. Phản hồi không ghi điểm, không gọi máy chủ, không đọc hoặc sửa lượt chơi. Chưa tích hợp vào game.

## Đâu là 2D

Đã đối chiếu [danh sách hoạt động](../../../src/content/scenes.ts), [nơi dựng cảnh](../../../src/app/ActivityHost.tsx) và [140 ảnh hiện trạng](../../../production/qa/evidence/giao-dien-2d-2026-12-20/README.md) ngày 20/12. Có hai cách đếm.

- **Theo hoạt động** có 7 bàn 2D, 8 sa bàn, 4 cận cảnh và 5 đoạn kể chuyện. Ba đoạn kể chuyện có phụ đề trên cảnh, hai trang tưởng niệm cần phủ kín cảnh phía sau.
- **Theo phần nhìn thấy** có 16 nhóm dùng chung, 16 nhóm 2D riêng, 16 nhóm kết hợp 3D, 3 nhóm phụ đề và 2 trang tưởng niệm. Một hoạt động có thể đổi lớp nhiều lần. Ví dụ, 1A ghép hải đồ trên giấy, đi thuyền trên sa bàn rồi trở lại phiếu ghi chép.

Ngoài bảng dưới có [bìa, hồ sơ, cài đặt và chuyển cảnh](kiem-ke.md#nhom-01), [nhật ký, HUD, thoại, gợi ý, phần thưởng, Sổ, thẻ, chọn việc và kết màn](kiem-ke.md#nhom-07), [đồng bộ, kho và giám định sau kết](kiem-ke.md#nhom-51). Màn chọn việc, kết màn và kết game còn có mã ở `ActivityPicker`, `SceneComplete` và `GameEnd` trong `ActivityHost.tsx`. Các bảng phát triển trong `src/dev` nằm ngoài giao diện người chơi.

| Màn | Hoạt động | Mã trong game | Nền hoặc lớp chính | Nhóm kiểm kê |
| --- | --- | --- | --- | --- |
| Mở đầu · 1 | Soi đèn pin | `intro.flashlight` | Bàn 2D | [17](kiem-ke.md#nhom-17) |
| Mở đầu · 2 | Khôi phục la bàn | `intro.compass` | Sa bàn 3D | [18](kiem-ke.md#nhom-18) |
| Mở đầu · 3 | Làm quen sa bàn | `intro.sandtable` | Sa bàn 3D | [19](kiem-ke.md#nhom-19) |
| Chương 1 · A | Hải trình | `ch1.voyage` | Sa bàn 3D | [20](kiem-ke.md#nhom-20) · [21](kiem-ke.md#nhom-21) · [22](kiem-ke.md#nhom-22) |
| Chương 1 · B | Dựng mốc Hoàng Sa | `ch1.markers` | Cận cảnh 3D | [23](kiem-ke.md#nhom-23) · [24](kiem-ke.md#nhom-24) · [25](kiem-ke.md#nhom-25) · [26](kiem-ke.md#nhom-26) · [27](kiem-ke.md#nhom-27) |
| Chương 1 · C | Đo rạn Hoàng Sa | `ch1.reef` | Sa bàn 3D | [28](kiem-ke.md#nhom-28) |
| Chương 1 · Kết | Đại Nam Nhất Thống Toàn Đồ | `ch1.map1838` | Bàn 2D | [29](kiem-ke.md#nhom-29) |
| Chương 2 · A | Dựng trạm và khảo sát | `ch2.station` | Sa bàn 3D | [30](kiem-ke.md#nhom-30) |
| Chương 2 · B | Đêm bão | `ch2.storm` | Cận cảnh 3D | [31](kiem-ke.md#nhom-31) |
| Chương 2 · C | Hộp hồ sơ | `ch2.archiveBox` | Bàn 2D | [32](kiem-ke.md#nhom-32) · [33](kiem-ke.md#nhom-33) · [34](kiem-ke.md#nhom-34) |
| Chương 2 · Kết | San Francisco 1951 · Geneva 1954 | `ch2.handover` | Phụ đề phim | [35](kiem-ke.md#nhom-35) |
| Chương 3 · A | Đêm trước chuyến tàu (1956) | `ch3.conveyor` | Bàn 2D | [36](kiem-ke.md#nhom-36) · [37](kiem-ke.md#nhom-37) |
| Chương 3 · B | Dựng bia 1956 | `ch3.stele1956` | Cận cảnh 3D | [38](kiem-ke.md#nhom-38) |
| Chương 3 · C | Hồ sơ 1961 và 1973 | `ch3.records` | Bàn 2D | [39](kiem-ke.md#nhom-39) |
| Chương 3 · 4/1975 | Tháng 4/1975 | `ch3.april1975` | Phụ đề phim | [40](kiem-ke.md#nhom-40) |
| Chương 3 · Tưởng niệm | Tưởng niệm 1974 | `ch3.memorial1974` | Tưởng niệm | [41](kiem-ke.md#nhom-41) |
| Chương 4 · A | Bản tin 1982–1994 | `ch4.bulletin` | Phụ đề phim | [42](kiem-ke.md#nhom-42) |
| Chương 4 · Tưởng niệm | Tưởng niệm Gạc Ma 1988 | `ch4.memorial1988` | Tưởng niệm | [43](kiem-ke.md#nhom-43) |
| Chương 4 · B | Hải đồ pháp lý | `ch4.legalChart` | Sa bàn 3D | [45](kiem-ke.md#nhom-45) · [46](kiem-ke.md#nhom-46) |
| Chương 4 · D | Đảo xanh và số hóa 2026 | `ch4.greenIsland` | Cận cảnh 3D | [44](kiem-ke.md#nhom-44) |
| Chương 4 · C | Diễn đàn Luật Biển | `ch4.forum` | Sa bàn 3D | [47](kiem-ke.md#nhom-47) |
| Màn kết · 1 | Thanh trượt thời gian | `outro.timeline` | Sa bàn 3D | [48](kiem-ke.md#nhom-48) |
| Màn kết · 2 | Thẻ Căn Cước Hải Trình | `outro.summary` | Bàn 2D | [49](kiem-ke.md#nhom-49) |
| Màn kết · 3 | Lời cam kết | `outro.pledge` | Bàn 2D | [50](kiem-ke.md#nhom-50) |

### Những lớp dễ nhầm với tranh 2D

- **Nhãn trong không gian.** [Nhãn đảo](../../../src/engine3d/diorama/SignLabels.tsx), [phao](../../../src/scenes3d/layers/index.tsx), [điểm tương tác](../../../src/engine3d/closeup/ClickSpot.tsx) và [góc sau](../../../src/engine3d/thirdPerson/ThirdPerson.tsx) bám vị trí trong cảnh. Giữ chữ 3D, nút hỗ trợ bàn phím và [lớp HTML cố định](../../../src/engine3d/htmlLayer.ts). Kiểm tra cả lúc xoay và chuyển máy. Không dán nhãn tĩnh trên ảnh.
- **Bàn số hóa 4D.** Viền, thanh tiến độ và bảng cuộn là 2D. [Thân tàu trong kính](../../../src/scenes3d/HullScan.tsx) vẫn cần mô hình và vùng quét.
- **Sổ và ảnh thẻ.** Trang trái của mẫu là phần tra nhanh. Giữ đường vào Sổ đầy đủ bằng Tab, trạng thái khóa, EXP, huy hiệu, 18 thẻ và trang cài đặt. Cần kiểm riêng [ảnh thẻ xuất từ canvas](../../../src/ui/notebook/cardImage.ts) vì nó không tự nhận kiểu chữ từ trang Sổ.

## Chuyển bốn ảnh tham chiếu thành giao diện chơi được

| Mẫu | Những lớp cần chuẩn bị | Điều phải giữ khi đưa vào game |
| --- | --- | --- |
| Tủ kính | Nền phòng tối và ba mặt kính, tay cầm đèn tách nền, vùng rọi bám chuột, ba nhãn số và ba dòng Sổ mở dần. So sánh [046](../../../production/qa/evidence/giao-dien-2d-2026-12-20/sau/046-tu-kinh.webp). | [Tọa độ hiện hành](../../../src/content/intro.ts) là 22%, 50%, 78% theo vùng phòng. Khi có Sổ bên trái phải tính lại **cùng một vùng** cho tranh và điểm bấm. Giữ [dừng 700 ms hoặc bấm](../../../src/chapters/intro/IntroActivities.tsx). Không lộ đáp án trước khi tìm. |
| La bàn | Phản chiếu vàng nhạt trên mép giấy, ký hiệu cọc, hải đăng và cuộn bản đồ. Thu Sổ khi sa bàn dâng. | [BronzeCompass](../../../src/engine3d/diorama/BronzeCompass.tsx) nhận chọn mảnh rồi chọn khe, [introStore](../../../src/state/introStore.ts) kiểm tra kết quả. Giữ âm khớp, lỗi, nút ẩn và hoạt cảnh. Vị trí minh họa trên tranh không thay tọa độ mô hình. |
| Văn khố 3A và 3C | Tách mặt bàn, đèn, ray băng chuyền, hồ sơ nền, giấy đang đọc, kính lúp, lọ mực, hai cán dấu và vết in. Thay phần tra nhanh trong Sổ theo luật từng nhịp. | [Paper và ConveyorDesk](../../../src/chapters/ch3/Ch3Activities.tsx) điều khiển vùng soi theo chuột, điều kiện gợi ý và chuyển tờ. [Mực dùng 3 lần](../../../src/content/ch3.ts) rồi nạp. Thời gian 9 hoặc 4,5 giây, hệ số Thư thả 1,8. Hết giờ vẫn theo nhánh tự duyệt. 3C còn bước chồng lớp. |
| Diễn đàn 4C | Hai bán thân hướng vào nhau, hai bóng thoại tách khỏi ba thẻ, tên bên dưới và năm nấc sáng. Dùng mặt biển trừu tượng để duyệt màu. | [Forum](../../../src/chapters/ch4/Ch4Activities.tsx) giữ sa bàn và vùng sáng của game. [Năm vòng](../../../src/content/ch4Forum.ts) có ba thẻ mỗi vòng, đồng hồ 30 giây khi không thoại và không Thư thả. [Debate](../../../src/ui/minigames/debate/Debate.tsx) còn dùng cho 2C, nơi có thẻ yếu và phương án kể theo trí nhớ. Giữ riêng hai bộ luật. |

### Hướng mỹ thuật

Giữ ánh sáng và chất cọ của [bản đã duyệt](../style-guide.md). Theo bốn ảnh mới, tăng độ rõ của nét mực trên nhân vật, bóng đổ dưới giấy và ánh đồng ở vật đang dùng. Tủ kính có quầng sáng nhỏ. Bàn giấy có vùng đèn ấm. Hội trường dùng ánh biển lạnh để các thẻ màu kem tách khỏi bàn. Cảnh tưởng niệm giữ nền yên và chữ ngà.

- **Màu và chữ.** Giấy `#F6E6C5`, mực `#281810`, son `#91291B`, vàng đèn `#F3D49B`, ngọc `#5ACCCF` cho vùng đã bật. Lora cho thoại, tên và đầu mục. Be Vietnam Pro cho nhiệm vụ, thẻ và điều khiển. Dựng chữ bằng mã để giữ đủ dấu.
- **Bố cục.** Ở 1280×720, trang Sổ chiếm khoảng 21–26% chiều rộng, nhiệm vụ ở giữa phía trên, đồng hồ bên phải, thoại ở 20–24% dưới cùng. Khi cần xoay, đi lại hoặc đọc chữ lớn, thu trang tra nhanh thành thẻ gáy. Ưu tiên nút và đích bấm. Tránh đặt đồng thời hàng thẻ lẫn khung thoại dài ở đáy.
- **Tương tác.** Khung giấy có góc cố định, thân co giãn. Phân biệt trạng thái thường, rê chuột, bàn phím, nhấn, đã chọn và khóa. Đúng và sai có hình, chữ, màu và âm báo theo cài đặt. Hiệu ứng chỉ chạy lúc đổi trạng thái. Tôn trọng giảm chuyển động.
- **Nhân vật.** Chọn thực tập sinh nam đeo kính của hồ sơ `c` để duyệt. Giữ chuyên viên văn khố và khảo sát viên là nữ theo [tranh hiện hành](../../../public/ui/manifest.md), thay cách vẽ và trang phục cho bản phác. Trước khi thay thật cần đối chiếu cả 3 hồ sơ, 23 chân dung, hình người kể và [bộ biểu cảm](../../../src/content/characters.ts) mà [Portrait](../../../src/ui/dialogue/Portrait.tsx) đang gọi. Năm ảnh bán thân mới chỉ minh họa hướng vẽ.
- **Tư liệu.** Giữ địa hình, đường bờ, công văn, nhãn, số liệu và lời thoại từ game. Không lấy chữ hoặc ranh giới từ ảnh mẫu, không đưa các thanh tín nhiệm, tiền, năng lượng và hệ số minh họa vào luật chơi. Không vẽ tư liệu như bản gốc, cờ, quân phục hoặc người thật. Chuyển hình gợi thời Nguyễn sang danh sách duyệt sử liệu.

## Thứ tự triển khai sau khi duyệt

| Đợt | Việc làm | Điều kiện đi tiếp |
| --- | --- | --- |
| 1 · Bộ chung và hai bàn | Làm khung nhiệm vụ, thẻ tên, bán thân, Sổ tra nhanh, đồng hồ, nút và dấu ở [bộ giao diện](../../../src/ui/kit/) và [kiểu chung](../../../src/index.css). Thử hai cảnh tủ kính và công văn. | Soi trúng ba mặt kính, đúng thứ tự hé số, đọc được hồ sơ khi soi, nạp mực, hết giờ, hai nhịp và phản hồi sai đều hoạt động. |
| 2 · Lớp trên 3D | Ghép HUD ở la bàn, Diễn đàn, sa bàn các chương và bốn cận cảnh. Kiểm lại lớp thoại, phím tương tác và gợi ý. | Xoay và chọn được đích, chuyển cảnh không mất nhãn, ba thẻ vẫn bấm được sau phản hồi. |
| 3 · Phần còn lại | Bìa, chọn hồ sơ, cài đặt, sáu trang dẫn, Sổ, thẻ, hải đồ, cọc, điện đài, hộp, lớp giấy, phim, tưởng niệm, kết, kho và giám định. | Đối chiếu đủ [53 nhóm](kiem-ke.md) ở trạng thái thường, sai, khóa và hoàn tất khi áp dụng. Bỏ qua nhận đúng chuột, giữ sự tĩnh lặng của hai trang tưởng niệm. |
| 4 · Nghiệm thu | Chụp lại các trạng thái, so với 140 ảnh, chạy kiểm thử và đo máy thật. | Không đổi nhãn, đường chơi, thống kê hoặc nội dung thí nghiệm. Đạt các tiêu chí dưới đây. |

Phạm vi tích hợp hiện có là `src/ui`, `src/index.css` và `src/app` khi cần. Một số tọa độ tủ, bố cục giấy, kính và dấu nằm trực tiếp trong `src/chapters`. Nếu cần đổi cấu trúc tại đó, phải thống nhất mở rộng phạm vi trước. Giữ hướng phụ thuộc hiện hành, không nhập Three hay React Three Fiber vào giao diện. Không đổi mô hình, hợp đồng dữ liệu, GDD, nội dung hoặc thư viện.

### Mốc kiểm tra

- Đo ở 1280×720, 1366×768, 1920×1080 và 1024×768. Kiểm ba mức chữ 16, 18 và 20 px. Chia lượt đọc tối đa 40 từ và bảo toàn nguyên văn. Thử bàn phím, chuột, tắt âm, giảm chuyển động, Tab và các lớp đè nhau. Kiểm riêng ảnh xuất thẻ 1080×1350.
- Thử phiên tự do, có mã và tiếp tục. Giữ nguyên chữ nút và `aria-label`. Phiên `?code=` ẩn Thư thả, xếp hạng, chia sẻ và mục tự chọn sau kết. Không lưu lời cam kết phiên này. Giữ bộ đếm, điều kiện hỗ trợ, ghi nhận sai và mở thẻ.
- Gói hình giao diện hiện có 62 tệp WebP, 1.051.706 byte. Mục tiêu xấp xỉ 4 MB cho cả gói chính thức. Dùng lại vật liệu, chỉ tải nền và chân dung cần thiết, cạnh ảnh tối đa 1024 px. Đo tối thiểu 30 FPS ở chất lượng Thấp. Cập nhật danh mục và xem lại 9 hình đang gắn `TODO(su)`.
- Theo [ghi chú đối chiếu GDD](../../../production/qa/ui-audit-2026-12-20.md#các-điểm-lệch-cần-nhóm-quyết-định-riêng) và [báo cáo sau tích hợp](../../../production/qa/ui-giao-dien-2d-2026-12-20.md), 1A vẫn dùng ba luồng A/W/D hoặc bấm phao, S thả dây. Giữ các góc máy, mốc 1490 và nhãn hiện hành. Diễn đàn đã có chân dung nhỏ. Hai điểm logic về ô số 0 và thẻ yếu ở chương 2 cần nhóm phụ trách xem riêng.

### Kết quả kiểm tra lần này

Đã kiểm trang duyệt cục bộ và bản HTML đóng gói khi ngắt mạng trong Chrome. Đọc đủ 140 ảnh, chuyển hiện trạng và đề xuất, lọc, tìm tiếng Việt không dấu, thử ba tủ, ba khe, kính lúp, dấu duyệt và năm vòng phản biện. Không có lỗi JavaScript trong các lượt kiểm. Ở 1280×720 các nút, nhiệm vụ, trang Sổ và dòng trạng thái nằm trong khung. Trang duyệt còn được thử ở 1920×1080, 1024×768 và 390×844. Khung phác họa thu phóng nguyên tỉ lệ nên chưa dùng kết quả này để kết luận cỡ chữ khi chơi trên màn nhỏ.

`npm run lint` thành công với 39 cảnh báo có sẵn. `npm test` đạt 185/185. `npm run build` thành công, gói `r3f` vẫn vượt ngưỡng 1.500 kB. Chưa chạy lại `npm run test:play` hoặc đo FPS cho mẫu vì mẫu đứng riêng. Khi tích hợp cần chạy lại cả hai trên game.
