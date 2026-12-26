# Hướng dẫn thay hình

## Xem cảnh 1B "Dựng mốc Hoàng Sa"

Mở `Assets/HaiTrinhKy/Scenes/Ch1B_DaoHoangSa`, bấm Play.

- W A S D hoặc nhấp chuột để đi, giữ chuột phải để xoay, lăn chuột để gần xa
- E để làm việc ở vật có viền sáng, phím Cách để nện vồ và qua lời thoại, giữ Shift để ghì cọc khi có sóng lớn, H để xem gợi ý, M để tắt tiếng

Miếu, bình phong và bia đá bị ẩn khi bấm Play, vì người chơi phải tự dựng. Lúc chưa Play thì thấy đủ.

## Phong cách chung

Tên gọi: **stylized hand-painted, tô bóng kiểu anime (anime / cel-shaded)**. Từ khóa tìm ảnh mẫu: "stylized environment", "Genshin Impact environment", "Zelda Breath of the Wild". Mọi model, cũ hay mới, theo các điểm sau:

- **Khối**: to, tròn, ít chi tiết vụn; nhìn bóng đen của vật là nhận ra. Phóng đại nhẹ so với đời thật.
- **Cạnh**: luôn vát mềm, pháp tuyến mượt (shade smooth). Không để lộ từng mặt tam giác. Riêng núi trên sa bàn được giữ mặt phẳng.
- **Bóng**: hai mảng sáng, tối rõ; mảng sáng ngả vàng ấm, mảng tối ngả xanh tím, không ngả đen.
- **Màu**: tươi, ít sắc, chuyển từ sáng ở đỉnh xuống đậm ở chân vật. Nước chia thành vài dải màu.
- **Bề mặt**: vệt cọ to và nhẹ. Không dùng ảnh chụp, không vân nhỏ li ti.
- **Lá, bụi, hoa**: từng cụm phồng ghép từ nhiều thẻ lá, giữa các cụm có khoảng hở.
- **Không viền đen** quanh vật. Viền vàng sáng quanh vật cần tương tác do game tự vẽ ôm theo hình model, không vẽ sẵn vào ảnh hay dựng thành lưới.

Bản đồ và tư liệu lịch sử giữ đúng nội dung, chỉ cách vẽ là theo phong cách này.

### Mẫu môi trường cho các chương

Mở [bảng đối chiếu Chương 1](../../ArtSource/Ch1_Stylized/DoiChieu.html). Dùng ảnh Co, Dao và BoBien làm chuẩn chuyển sắc cho cảnh ngoài trời. Tham khảo [So Stylized](https://www.youtube.com/watch?v=IctATZCuI_c) về mảng màu cảnh quan. Giữ cây và vật liệu đặc trưng của từng đảo.

- Lấy hướng gió chung cho từng vạt, giữ chân lá đứng yên. Chân cỏ xanh lạnh, ngọn đón nắng vàng xanh. Để cát sáng dẫn tới điểm làm nhiệm vụ. Thử ở tầm mắt người chơi và góc xa.
- Ưu tiên đường bao và những chi tiết nhìn thấy ở khoảng cách chơi. Giảm lưới khuất trong bụi và mặt đá nhỏ trước khi tăng số lá. Đánh giá lại thời gian khung hình trên máy đích.
- Khi tái dựng di tích, lưu nguồn và ảnh tham khảo ngoài Assets, đặt ảnh Unity cạnh tư liệu. Tách phần sử liệu xác nhận khỏi chi tiết mượn từ công trình tương đồng.

### Dựng lại hình Chương 1

Từ thư mục dự án, chạy Blender nền với `-b --factory-startup -P Tools/dung-co-da.py -- 1B` để xuất cỏ, bụi, hoa và đá vào Assets. `Tools/ch1-tham-thuc-vat.py` tạo file Blender để xem lưới sau khi xuất. Màu và chuyển động cuối cùng do shader Unity quyết định. HTK/La dành UV.y lớn hơn 1,5 cho cỏ cát.

`Tools/ch1-kien-truc.py` và `Tools/ch1-phao.py` ghi bản dựng vào ArtSource/Ch1_Stylized. Khi thay FBX, giữ meta và tên mesh. Chạy Tools > HTK > Fit stele nếu đổi kích thước bia. Với cảnh Game đang mở và đảo đang đóng, dùng Tools > HTK > Review Island để chụp lại các góc kiểm tra. Ảnh Phao dùng biển 1B để duyệt riêng phao 1A.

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
4. Trong Unity chọn menu `Hải Trình Ký > Dựng lại cảnh > Cả game`, rồi dựng lại cảnh của màn có dùng model đó.

Lưu file `.blend` lại. Đừng chạy `Tools/xuat-canh-3d.mjs` cho cảnh đã sửa tay, vì nó ghi đè cả hai file.

## Sa bàn, cây, bụi, hoa, đá

Tất cả là hình tạm do script dựng, cách chạy ghi ở đầu mỗi file. Thay bằng FBX cùng tên là được.

- Bàn và la bàn trong Phòng Lưu trữ chính là bàn và la bàn trong `BanVaDaoCu.blend`, game dùng một bộ cho cả lúc đi trong phòng, lúc gắn ba mảnh đồng và lúc mở sa bàn. `Tools/dung-la-ban.py` đọc file `.blend` rồi tách ra: `BanSaBan.fbx` (bàn xẻ theo khe ván thành `NuaTruoc`, `NuaSau`, thêm `LongBan`, để bàn tách đôi cho sa bàn dâng lên) và `LaBanKy.fbx` (thân, vành, kim, triện, bánh răng xoay riêng được). Sửa bàn hay la bàn thì sửa trong file `.blend` rồi chạy lại script, đừng sửa hai FBX này. `LaBanKhe`, `LaBanManh` là bản nhẹ của ba khe và ba mảnh đồng.
- Sa bàn: `SaBanDat.fbx`, dựng bằng `Tools/dung-sa-ban.py`. Vị trí và dáng bờ biển lấy từ bản đồ thật, còn hình thì vẽ kiểu đồ chơi: đảo to hơn thật, vài đảo xê nhẹ cho khỏi dính nhau, núi và sông tượng trưng. Không dùng để đo đạc.
- Cây: `CayPhongBa`, `CayPhongBa2`, `CayBangVuong`, `CayNho` (cho sa bàn), dựng bằng `Tools/dung-cay.py`.
- Bụi, đá: `BuiThap`, `SanHo` (đá ven bờ) ở cảnh 1B; `CoCayDaoXanh`, `CoCayDungBia`, `CoCayTramBao` ở ba cảnh kia. Dựng bằng `Tools/dung-co-da.py`, chỗ đứng từng bụi, từng hòn nằm trong `Tools/cho-co-cay.json`.
- Cỏ và hoa trên đảo 1B và đảo chương 2 do game rải hàng nghìn khóm bằng GPU, không đặt tay. Khóm cỏ là `ThienNhien/CoDay.fbx` (`Tools/dung-dong-co.py`), hoa là `CoHoa.fbx`. Ở 1B, cỏ mọc theo vạt xanh vẽ trên ảnh `T_Cat`: vẽ lại ảnh rồi chạy lại script là cỏ dời theo. Màu ngọn và chân cỏ chỉnh ở vật liệu cỏ, để gần màu mặt đất bên dưới thì nhìn xa mới liền. `MuongBien` và `CoCat` không còn hiện trong cảnh.
- Công trình năm 1835, 1836 ở cảnh 1B: `Mieu`, `BinhPhong`, `BiaDa`, `CocGo`, `CayCon` (cây non và ụ đất), `DoXay` (giàn giáo, vữa, gạch), dựng bằng `Tools/dung-mieu.py`; căn cứ tư liệu ghi ở đầu file đó. Game dựng miếu lên theo từng lớp nên phải **giữ nguyên tên và gốc của từng vật trong `Mieu.fbx`**. Chữ khắc trên cọc là ảnh `T_CocGo1836`; `T_CocGoTrong` là đúng tấm gỗ đó lúc chưa khắc, game hiện dần từ ảnh trống sang ảnh có chữ nên hai ảnh phải trùng vân gỗ. Hoành phi và mặt bia để trống vì chưa có tư liệu về chữ khắc: đừng tự thêm chữ.
- Cầu gỗ ở bến `CauGo` và tàu buôn nước ngoài đi ngang ngoài khơi `TauNuocNgoai` (thân, `Cot`, `Buom`), dựng bằng `Tools/dung-ben-tau.py`. `CauGo` dùng cho cả 1B lẫn lúc ghe cập bến cuối hải trình, giữ gốc ở mép cát. Tàu không treo cờ, không có tên vì sử liệu chưa nêu tàu nước nào (`TODO(su)`). Đừng nhầm với `TauBuon` trong `Art/Resources/TauBao/`, là tàu gặp bão ở chương 2.
- Chánh đội trưởng `PhamHuuNhat.fbx` làm việc bằng lưới `PhamHuuNhat_TayKhong` (không cầm cuộn chỉ dụ), do `IslandBuilder` cắt ra từ FBX khi dựng cảnh.
- Tấm Đại Nam Nhất Thống Toàn Đồ trên ghe: `T_ToanDo` (chưa có hai cái tên) và `T_ToanDoXong`, vẽ bằng `Tools/dung-toan-do.py`. Hai ảnh phải trùng nét, chỉ khác phần tên đảo.
- Đồ trên ghe của Cai thuyền: `RuongGo`, `NapRuong` (giữ gốc nắp ở bản lề), `ConChan`; ảnh hải đồ `T_HaiDo`, ảnh trang ghi chép `T_TrangGhi`. Dựng bằng `Tools/dung-do-ghe.py`. Chữ trên ảnh chỉ là nét vẽ, chữ thật nằm ở bảng giao diện.
- Trạm 48860 (chương 2): cả cụm nằm trong một file `Tram48860.fbx`, dựng bằng `Tools/dung-tram.py`. Mỗi vật là một object: `Nen`, `Tram` (nhà và nội thất), `TuongTruoc`, `Mai`, `MayPhat`, `BanhDa`, `BanDien`, `PhongVuBieu`, `CotSong`, `DayDien`, `KhiTuong`, `ChenGio`, `ChongChong`, `HaiDang`, `CauTau`. Muốn thay món nào thì mở file này trong Blender, thay object đó, **giữ nguyên tên và tâm xoay** rồi xuất đè. `Mai` và `TuongTruoc` phải tách riêng vì game mở mái ra để thấy trong nhà.
- Đảo của chương 2: mặt đất là `DaoTram.fbx`, dựng bằng `Tools/dung-dao-tram.py`; màu cỏ, cát, lối mòn nằm ở vật liệu `M_DatDao`, cỏ và hoa rải bằng code nên không phải làm từng khóm. Muốn đổi dáng đảo thì sửa số trong script, vì chỗ đặt cây, đá và đường đi của nhân vật được tính ra từ cùng một chỗ.
- Cây, bụi, đá của đảo này (`Art/Models/ThienNhien/`) lấy từ gói miễn phí [Stylized Nature MegaKit](https://quaternius.com/packs/stylizednaturemegakit.html) của Quaternius (giấy phép CC0), đã đổi sang vật liệu của game. Muốn thay cây nào thì ghi đè đúng file FBX đó, giữ gốc tọa độ ở chân cây.
- Hộp hồ sơ của chương 2: `HopChongNuoc` (thân, gốc ở giữa đáy), `NapHop` (gốc ở trục bản lề, mép sau), `KhoaHop` (gốc ở chốt xoay), dựng bằng `Tools/dung-hop-ho-so.py`. Đổi cỡ hộp thì báo để sửa số đo trong `HopKin.cs`, vì nắp, khóa và từng món đồ nằm đúng vào đó.
- Đồ cầm tay khác của chương 2 (`Mon*`, `CocMoc`, `BangGo`, `GiayBay`): mỗi món một FBX, dựng bằng `Tools/dung-do-tram.py`. Kỹ thuật viên là `KyThuatVien.fbx`, giữ đúng tên xương như Thực tập sinh.
- Máy tính bảng: `MayTinhBang.fbx`, ảnh màn hình `T_ManHinhMay.png`, dựng bằng `Tools/dung-may-tinh-bang.py`. Màn hình phải là vật liệu thứ hai của khối vì game đổi độ sáng riêng cho nó.
- Đèn pin: `DenPin.fbx`, xuất từ `DenPin_01` bằng `Tools/xuat-phong.py`. Thực tập sinh cầm chính cây đèn này trong tay.
- Cầu tàu chương 2 dựng bằng `Tools/tram_cau.py`, xuất chung với trạm. Sàn cầu chạy liền từ mố đá trên bãi ra đầu cầu và nhân vật đi lên được, nên giữ nguyên chiều rộng, chiều dài và cao độ mặt sàn.
- Trong một model đừng để hai mặt phẳng nằm chồng khít lên nhau: đi lại trong game chỗ đó sẽ nhấp nháy. Cho mặt trên nhô ra ít nhất 1 cm, hoặc cắt bỏ mặt bị che.
- Đại diện phản biện: `DaiDienPhanBien.fbx`, dựng bằng `Tools/dung-phan-bien.py`.
- Đảo hai bên đường ghe (chương 1, chặng 1 đến 3): `DaoLon`, `DaoNho`, `ConCat`, dựng bằng `Tools/dung-dao-bien.py`. Mặt đất tô bằng màu đỉnh, chân đảo thoải xuống dưới mặt nước để sóng vỗ vào. Cây, đá, chòi trên đảo dùng lại prefab có sẵn; chỗ đứng từng món nằm trong `Data/dao-bien-cho.json`. Bến cuối chặng 3 là chính hòn đảo 1B (prefab `DaoHoangSa`, sinh tự động từ cảnh 1B, không sửa tay).
- Cuốn sổ mở ra lúc bước vào ký ức: `SoMoThan.fbx` (thân và ruột sổ), `SoMoBia.fbx` (bìa), dựng bằng `Tools/dung-so-mo.py`. Giữ gốc của bìa ở đúng bản lề, vì game xoay bìa quanh điểm đó. Tranh trên trang là `T_TrangSo.png`, chia đôi trái phải cho hai mặt giấy; vẽ đè ảnh mới cùng cỡ là được. `T_TrangSo2.png` là trang đêm bão mở đầu chương 2, chữ nhật ký bên trái lấy nguyên từ nội dung đã duyệt. Trang lật và nước tràn do game tính, không cần làm hoạt ảnh.
- Lá dùng shader `HTK/La`: `M_La` và `M_LA_*` (cây lớn), `M_LaBui` (bụi), `M_Co` (cỏ), `M_LaSaBan` (sa bàn). Đổi màu ở `Sắc 1`, `Sắc 2`, `Màu hoa`; ảnh lá là `T_La`. Chọn xanh lá ngả vàng, kể cả sắc đậm: sắc đậm có nhiều xanh dương thì tán cây bị loang xanh biển trong bóng râm.

## Màu và vật liệu

- Vật liệu nằm trong `Art/Materials`, dùng shader `HTK/Stylized`.
- Màu cuối cùng = ảnh × màu đỉnh (vertex color) × `Màu phủ`.
- `Màu mảng tối`: sắc của phần bóng. `Vị trí mép sáng tối` và `Độ mềm mép`: bóng gắt hay mềm.
- `Nét cọ sơn`: độ rõ của vệt sơn phủ lên vật; `Cỡ nét cọ`: vệt to hay nhỏ. `Kim loại`, `Độ bóng`: cho đồng, sắt, gỗ đánh véc-ni.
- `Gió lay`: chỉ bật cho cây cỏ (`M_CayLa`, `M_La`).
- Mặt biển: mọi cảnh dùng chung một kiểu sóng trong `Shaders/HTKNuoc.hlsl`. Chỉnh màu ở từng vật liệu: `M_BienHaiTrinh` (lúc lái ghe và nền biển sau các trang), `M_Bien` (biển quanh đảo ở 1B và chương 2 đến 4). Màu nông, màu sâu, bọt bờ, vệt nắng đều là ô chỉnh trong vật liệu. Vân sóng, bọt và lưới nắng là ảnh `T_SongNuoc.png`, dựng bằng `Tools/ve-song.py`: mỗi kênh màu một loại vân, nên không tô đè như ảnh thường.
- Ánh sáng: vật `MatTroi`. Tông màu chung: `Settings/HauKy_1B`.

## Nhân vật

Xương cần đúng tên: Hips, Spine, Neck, Head, UpperR/L, ForeR/L, HandR/L, ThighR/L, ShinR/L, FootR/L.
Dáng đi, vung vồ và bổ cuốc do code xoay xương, không cần làm hoạt ảnh.
File nhân vật mới (tên file khác) cần đặt Rig > Animation Type là Generic.

Người chơi là `ThucTapSinh` (hình tạm, cần làm mới trước tiên). Giữ cuộn dây đeo chéo là một mesh riêng tên `DayThung`: game giấu nó khi ở năm 2026 và cho hiện khi về năm 1836.

## Lưu ý

Menu `Hải Trình Ký > Dựng lại cảnh` tạo lại cảnh từ đầu. Prefab và vật liệu đã sửa được giữ nguyên, nhưng những gì kéo thả thẳng trong cảnh sẽ mất.
