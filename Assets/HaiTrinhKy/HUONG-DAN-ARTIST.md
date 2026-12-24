# Hướng dẫn thay hình

## Xem cảnh 1B "Dựng mốc Hoàng Sa"

Mở `Assets/HaiTrinhKy/Scenes/Ch1B_DaoHoangSa`, bấm Play.

- W A S D hoặc nhấp chuột để đi, giữ chuột phải để xoay, lăn chuột để gần xa
- E để làm việc ở mũi tên, phím Cách để nện vồ và qua lời thoại, giữ Shift để ghì cọc khi có sóng lớn, H để xem gợi ý, M để tắt tiếng

Miếu, bình phong và bia đá bị ẩn khi bấm Play, vì người chơi phải tự dựng. Lúc chưa Play thì thấy đủ.

## Phong cách chung

Tên gọi: **stylized hand-painted, tô bóng kiểu anime (anime / cel-shaded)**. Từ khóa tìm ảnh mẫu: "stylized environment", "Genshin Impact environment", "Zelda Breath of the Wild". Mọi model, cũ hay mới, theo các điểm sau:

- **Khối**: to, tròn, ít chi tiết vụn; nhìn bóng đen của vật là nhận ra. Phóng đại nhẹ so với đời thật.
- **Cạnh**: luôn vát mềm, pháp tuyến mượt (shade smooth). Không để lộ từng mặt tam giác. Riêng núi trên sa bàn được giữ mặt phẳng.
- **Bóng**: hai mảng sáng, tối rõ; mảng sáng ngả vàng ấm, mảng tối ngả xanh tím, không ngả đen.
- **Màu**: tươi, ít sắc, chuyển từ sáng ở đỉnh xuống đậm ở chân vật. Nước chia thành vài dải màu.
- **Bề mặt**: vệt cọ to và nhẹ. Không dùng ảnh chụp, không vân nhỏ li ti.
- **Lá, bụi, hoa**: từng cụm phồng ghép từ nhiều thẻ lá, giữa các cụm có khoảng hở.
- **Không viền đen** quanh vật.

Bản đồ và tư liệu lịch sử giữ đúng nội dung, chỉ cách vẽ là theo phong cách này.

## Thay một model

1. Xuất FBX từ Blender, mặt trước hướng về -Y, đơn vị mét, gốc tọa độ ở chân vật.
2. Kéo file vào `Art/Models`.
3. Mở prefab cùng tên trong `Art/Prefabs`, ví dụ `Mieu`.
4. Đặt model mới vào trong prefab, xóa vật con tên `Model` cũ, đổi tên vật mới thành `Model`.
5. Chỉnh khung va chạm (Box hoặc Capsule Collider) ở gốc prefab cho vừa.

Sửa prefab một lần thì mọi chỗ dùng nó đều đổi theo, ví dụ tất cả cây phong ba.

Cách nhanh hơn: ghi đè đúng file FBX cũ, giữ nguyên tên file và tên ô vật liệu.

## 48 hạng mục cần làm

Danh sách ở `Data/hang-muc.json`, mỗi món có mã (A01–A16 nhân vật và đạo cụ, B01–B32 môi trường), tên file FBX và nơi dùng.

- Món có tên file: xuất FBX **đè lên đúng tên đó** trong `Art/Models`.
- Món chưa có tên file: đặt tên không dấu, ví dụ `OngNhom.fbx`, rồi báo nhóm lập trình gắn vào cảnh.
- Menu `Hải Trình Ký > Kiểm tra model của artist` in ra Console: món nào đã thay, còn hình tạm, thiếu xương hay còn ô vật liệu trống, kèm kích thước thật.

## Phòng Lưu trữ

Tủ kính, ba hiện vật, bàn, Sổ, la bàn, tay cầm đèn pin lấy từ các file `.blend` trong `ArtSource`. Sửa file `.blend` xong thì chạy `Tools/xuat-phong.py` (lệnh ghi ở đầu file) để xuất lại, file gốc không bị đụng tới.
Kệ, ghế, đèn, tranh, vỏ phòng, Thực tập sinh và Đại diện phản biện đang là hình tạm.
Ba con số nổi trong tủ kính là `SoNoi0`, `SoNoi1`, `SoNoi2` (10, 48860, 1838); ánh sáng và bụi vàng do code lo.

Màn khôi phục la bàn: ba khe đồng là `KheDong0` (cọc gỗ), `KheDong1` (hải đăng), `KheDong2` (bản đồ), ba mảnh số là `ManhDong0`, `ManhDong1`, `ManhDong2`. Tất cả là hình tạm dựng bằng `Tools/dung-hinh-tam.py`, thay bằng FBX cùng tên trong `Art/Models` là được.

## Các cảnh khác (sa bàn, la bàn, trạm bão, dựng bia, đảo xanh, hải trình)

Mỗi cảnh là một file, khối hình đang lấy tạm từ bản web:

1. Mở `ArtSource/Web/<cảnh>.blend`, ví dụ `TramBao.blend`.
2. Sửa hoặc thay hình, **giữ nguyên tên và gốc tọa độ của từng vật**: code tìm vật theo tên (`Mai`, `HaiDang`, `Tram`…).
3. Xuất FBX đè lên `Art/Models/Web/<cảnh>.fbx`.
4. Trong Unity chọn menu `Hải Trình Ký > Dựng lại cảnh Game`.

Lưu file `.blend` lại. Đừng chạy `Tools/xuat-canh-3d.mjs` cho cảnh đã sửa tay, vì nó ghi đè cả hai file.

## Sa bàn, cây, bụi, hoa, đá

Tất cả là hình tạm do script dựng, cách chạy ghi ở đầu mỗi file. Thay bằng FBX cùng tên là được.

- Sa bàn: `SaBanDat.fbx`, dựng bằng `Tools/dung-sa-ban.py`. Vị trí và dáng bờ biển lấy từ bản đồ thật, còn hình thì vẽ kiểu đồ chơi: đảo to hơn thật, vài đảo xê nhẹ cho khỏi dính nhau, núi và sông tượng trưng. Không dùng để đo đạc.
- Cây: `CayPhongBa`, `CayPhongBa2`, `CayBangVuong`, `CayNho` (cho sa bàn), dựng bằng `Tools/dung-cay.py`.
- Bụi, hoa, cỏ, đá: `BuiThap`, `MuongBien`, `CoCat`, `SanHo` (đá ven bờ) ở cảnh 1B; `CoCayDaoXanh`, `CoCayDungBia`, `CoCayTramBao` ở ba cảnh kia. Dựng bằng `Tools/dung-co-da.py`, chỗ đứng từng bụi, từng hòn nằm trong `Tools/cho-co-cay.json`.
- Trạm 48860 (chương 2): cả cụm nằm trong một file `Tram48860.fbx`, dựng bằng `Tools/dung-tram.py`. Mỗi vật là một object: `Nen`, `Tram` (nhà và nội thất), `TuongTruoc`, `Mai`, `MayPhat`, `BanhDa`, `BanDien`, `PhongVuBieu`, `CotSong`, `DayDien`, `KhiTuong`, `ChenGio`, `ChongChong`, `HaiDang`, `CauTau`. Muốn thay món nào thì mở file này trong Blender, thay object đó, **giữ nguyên tên và tâm xoay** rồi xuất đè. `Mai` và `TuongTruoc` phải tách riêng vì game mở mái ra để thấy trong nhà.
- Đảo của chương 2: mặt đất là `DaoTram.fbx`, dựng bằng `Tools/dung-dao-tram.py`; màu cỏ, cát, lối mòn nằm ở vật liệu `M_DatDao`, cỏ và hoa rải bằng code nên không phải làm từng khóm. Muốn đổi dáng đảo thì sửa số trong script, vì chỗ đặt cây, đá và đường đi của nhân vật được tính ra từ cùng một chỗ.
- Cây, bụi, đá của đảo này (`Art/Models/ThienNhien/`) lấy từ gói miễn phí [Stylized Nature MegaKit](https://quaternius.com/packs/stylizednaturemegakit.html) của Quaternius (giấy phép CC0), đã đổi sang vật liệu của game. Muốn thay cây nào thì ghi đè đúng file FBX đó, giữ gốc tọa độ ở chân cây.
- Đồ cầm tay của chương 2 (`HopChongNuoc`, `NapHop`, `Mon*`, `CocMoc`, `BangGo`, `GiayBay`): mỗi món một FBX, dựng bằng `Tools/dung-do-tram.py`. Kỹ thuật viên là `KyThuatVien.fbx`, giữ đúng tên xương như Thực tập sinh.
- Đại diện phản biện: `DaiDienPhanBien.fbx`, dựng bằng `Tools/dung-phan-bien.py`.
- Lá dùng shader `HTK/La`: `M_La` (cây lớn), `M_LaBui` (bụi), `M_Co` (cỏ), `M_LaSaBan` (sa bàn). Đổi màu ở `Sắc 1`, `Sắc 2`, `Màu hoa`; ảnh lá là `T_La`.

## Màu và vật liệu

- Vật liệu nằm trong `Art/Materials`, dùng shader `HTK/Stylized`.
- Màu cuối cùng = ảnh × màu đỉnh (vertex color) × `Màu phủ`.
- `Màu mảng tối`: sắc của phần bóng. `Vị trí mép sáng tối` và `Độ mềm mép`: bóng gắt hay mềm.
- `Nét cọ sơn`: độ rõ của vệt sơn phủ lên vật; `Cỡ nét cọ`: vệt to hay nhỏ. `Kim loại`, `Độ bóng`: cho đồng, sắt, gỗ đánh véc-ni.
- `Gió lay`: chỉ bật cho cây cỏ (`M_CayLa`, `M_La`).
- Nước biển: `M_Bien`. Ánh sáng: vật `MatTroi`. Tông màu chung: `Settings/HauKy_1B`.

## Nhân vật

Xương cần đúng tên: Hips, Spine, Neck, Head, UpperR/L, ForeR/L, HandR/L, ThighR/L, ShinR/L, FootR/L.
Dáng đi, vung vồ và bổ cuốc do code xoay xương, không cần làm hoạt ảnh.
File nhân vật mới (tên file khác) cần đặt Rig > Animation Type là Generic.

Người chơi là `ThucTapSinh` (hình tạm, cần làm mới trước tiên). Giữ cuộn dây đeo chéo là một mesh riêng tên `DayThung`: game giấu nó khi ở năm 2026 và cho hiện khi về năm 1836.

## Lưu ý

Menu `Hải Trình Ký > Dựng lại cảnh 1B` tạo lại cảnh từ đầu. Prefab và vật liệu đã sửa được giữ nguyên, nhưng những gì kéo thả thẳng trong cảnh sẽ mất.
