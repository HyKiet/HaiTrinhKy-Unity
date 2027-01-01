# Hải Trình Ký (Unity)

Game giáo dục 3D về chủ quyền Hoàng Sa – Trường Sa, đồng thời là công cụ thực nghiệm của khóa luận (hạn 15/03/2027).
Nhóm: 3 người vibecoding và 1 artist (chị Linh, làm Blender, không viết code).
Cả game đã chuyển từ bản web `../hai-trinh-ky` sang: màn mở đầu, bốn chương, màn kết. Người chơi là một Thực tập sinh nam; mở mỗi trang sổ thì hóa thân thành người của thời đó (khối `vai` trong `loi-choi-moi.json`: tên, chân dung), về Phòng Lưu trữ thì lại là Thực tập sinh. Mọi nhân vật khác là NPC. Luồng: cảnh `Game` là chính, tới hoạt động `ch1.markers` thì mở cảnh `Ch1B_DaoHoangSa` rồi quay về.

## Nguồn sự thật

1. GDD: `../hai-trinh-ky/design/gdd/hai-trinh-ky-gdd.md`, bản sao chỉ đọc của Google Docs. Muốn đổi thì sửa trên Google Docs trước. Mục 13 và 14 ghi "chờ nhóm duyệt": hỏi trước khi làm theo.
2. Nội dung đã duyệt: `../hai-trinh-ky/src/content/`. Chỉ đọc, không sửa gì trong `../hai-trinh-ky`.
3. Bản dùng trong Unity: `Assets/HaiTrinhKy/Data/`. `Data/Web/` do `Tools/` xuất ra từ bản web, chạy lại là ghi đè nên không sửa tay.

Hai nguồn mâu thuẫn thì dừng và hỏi, không tự chọn.

## Bản đồ

| Ở đâu | Là gì |
| --- | --- |
| `Assets/HaiTrinhKy/` | Toàn bộ code và nội dung game |
| `…/Scripts/Ch1B/IslandState.cs` | Luật chơi 1B, không phụ thuộc cảnh 3D nên test được |
| `…/Scripts/Ch1B/IslandGame*.cs` | Nối luật chơi 1B với cảnh và giao diện: `.Dung` dựng miếu, bia, trồng cây, đóng cọc có hoạt cảnh; `.Khac` khắc chữ lên cọc rồi khiêng bài gỗ ra bờ; `.Roi` lên ghe và về sa bàn; `.Nhac` câu chỉ việc kế, hải âu nhắc ở giây 10 và 20, bảng tạm dừng (Esc). |
| `…/Scripts/Ch1B/DoiTruong.cs`, `Chung/DangLam.cs` | Chánh đội trưởng đi cùng và làm cùng người chơi; các dáng làm việc (đào, khiêng, trát, giữ cọc) dùng chung cho mọi nhân vật có xương |
| `…/Scripts/Khung/` | Điều phối cả game (`Game`), hộp thoại, tiến độ, bản lưu, nhật ký thực nghiệm |
| `…/Scripts/Chuong/` | Từng hoạt động, mỗi lớp một `HoatDong`. Thêm hoạt động: thêm lớp và một dòng ở `Game.TaoHoatDong` |
| `…/Scripts/TroChoi/`, `SanKhau/` | Luật chơi dùng lại (ghép ô, giữ nhịp); cảnh 3D, máy quay, ánh sáng từng cảnh |
| `…/Scripts/Chung/` | Thứ dùng chung: người chơi, máy quay, âm thanh, cầu nối Game với 1B |
| `…/Data/Web/`, `chu-chuong.json` | Nội dung các chương; chữ kể chuyện vốn nằm trong code bản web |
| `…/UI/Game.uss`, `UI/Web/` | Giao diện và ảnh |
| `…/Khung/BangCaiDat.cs`, `SanKhau/HaiAu.cs`, `Editor/ChuDuPhong.cs` | Bảng Cài đặt dùng chung cho Sổ Hải Trình và 1B; hải âu (bay đàn, đậu, bay tới chỉ chỗ); gắn font ký hiệu dự phòng `Fonts/KyHieu.ttf` (do `Tools/dung-ky-hieu.py` cắt) để ◆ ✦ ▸ không thành ô vuông. `KyHieu.asset` phải để Dynamic: bộ dựng chữ của UI Toolkit bỏ qua phông tĩnh |
| `…/Editor/TatThuThap.cs` | Tắt Engine Diagnostics (Unity tự gửi số liệu), vì công tắc này nằm trong `Library/` riêng từng máy |
| `…/Data/loi-choi-moi.json` | Lối chơi mới (GDD mục 17), gộp đè lên `Data/Web` lúc chạy. Đổi thứ tự hoạt động, thêm chữ mới ở đây |
| `…/Scripts/Chuong/PhongKyUc.cs`, `SanKhau/PhongLuuTru.cs`, `Editor/PhongBuilder.cs` | Hoạt động trong Phòng Lưu trữ; máy quay và đèn của phòng; xếp đồ vào phòng |
| `…/Scripts/Chuong/Chuong2*.cs`, `SanKhau/DaoTram.cs`, `Editor/DaoBuilder.cs` | Chương 2 trên đảo đi lại được: từng hoạt động; trời, gió, đi bộ, máy quay của đảo; xếp đảo vào cảnh |
| `…/Scripts/Chuong/HaiTrinh.cs`, `HaiTrinh.Bien.cs`, `SanKhau/CanhThuyen.cs`, `LuotMay.cs`, `TroChoi/HangPhim.cs` | Hải trình chương 1: luật và chữ từng chặng; biển, trời, máy quay; sân khấu trên sàn ghe (rương, trải hải đồ, trang ghi chép bay ra); nối hai góc máy bằng cú lướt; hàng phím nhỏ ở đáy màn hình |
| `…/SanKhau/MatCat.cs`, `Shaders/HTKCat.hlsl`, `HTKDayCat.shader`, `HTKMatCat.shader` | Biển cắt đứng nhìn chéo ở cảnh dò luồng và đo rạn, luật ở `TroChoi/ThaDo.cs`. `MatCat.SoMau` phải bằng cỡ mảng `_MCSauDay` trong shader |
| `…/SanKhau/DongCo.cs`, `Shaders/HTKCoDay.shader`, `XemDongCo.cs` | Cỏ hoa rải bằng GPU, chung cho đảo 1B và chương 2; ba mức chi tiết chung một bộ cánh nên đổi mức không thấy nhảy. Khóm cỏ và mặt nạ 1B do `Tools/dung-dong-co.py` sinh |
| `…/SanKhau/SanKhau.cs`: `CacKhi`, `DoiKhi` | Trời của từng cảnh, chuyển dần sang nhau. Sa bàn phải cùng trời với cảnh sắp vào: khai ở `HoatDong.TroiSaBan` |
| `…/Scripts/AnhSang/AnhSang.cs`, `Shaders/HTKAnhSang.hlsl` | Không khí từng trời: chỉnh màu, độ lóa, khe khuất (GTAO), nắng hắt từ đất, mép bóng ấm, bóng mây. Cảnh chỉ gọi `AnhSang.Dat("tên trời")`; số nằm trong bảng `Cac`. Volume này đè lên `HauKy_*` nên sửa bloom, màu ở đây chứ không sửa trong `Settings/` |
| `…/Scripts/AnhSang/TiaSang.cs`, `Shaders/HTKTiaSang.shader` | Tia nắng, quầng đèn, chùm đèn pin trong không khí (nửa độ phân giải). Gắn trong `Assets/Settings/PC_Renderer.asset` |
| `Tools/anh_sang/` | `chup.sh` chụp 23 góc máy cố định và đo ms mỗi khung, `do.py` (OpenCV) so hai bộ ảnh. Chụp bộ "trước" rồi mới đổi ánh sáng |
| `…/SanKhau/VienSang.cs`, `Shaders/Resources/HTKVien.shader` | Viền sáng quanh vật có việc cần làm. Mỗi `Diem` phải có `vien`; không vẽ vòng tròn hay mũi tên dưới chân vật nữa |
| `…/SanKhau/MoKyUc.cs`, `SongPhu.cs`, `Khung/Game.KyUc.cs` | Chuyển cảnh có hình: sổ tự mở rồi nước dâng ngập phòng (bước vào ký ức), sóng phủ rồi rút (ra biển, về phòng, sang 1B và ngược lại). Chương 2 dùng trang đêm bão (`TrangBao`) |
| `…/Khung/KhungPhim.cs`, `SanKhau/MatDien.cs`, `SoSang.cs`, `Shaders/HTKMuaKinh.shader` | Đoạn phim ngắn nối cảnh: khung phim (phụ đề, bấm để xem nhanh), đường máy quay `MocMay`; các đoạn trong phòng (vào phòng, mất điện, ba đốm sáng chui vào tủ kính ở `MatDien.BaDom.cs`, ánh sáng sổ tụ vào la bàn, có điện lại). Thêm phim: gọi `Game.Phim`. Không cắt cảnh đột ngột: dùng `Game.HoaCanh` để tan cảnh này vào cảnh kia |
| `…/SanKhau/SanKhau.LaBan.cs`, `BanMo.cs`, `Shaders/HTKSaBanBien.shader` | Màn la bàn ngay trên bàn của Phòng Lưu trữ (một la bàn duy nhất: prefab `LaBanKy`), bàn tách đôi, sa bàn dâng lên từ khoảng hở (hải đồ giấy loang thành biển) rồi khép lại |
| `…/Chuong/ToanDo1838.cs`, `SanKhau/BuiVang.cs`, `SoHien.cs` | Cảnh trải Đại Nam Nhất Thống Toàn Đồ trên ghe với Cai thuyền; bụi vàng và nét mực hiện dần |
| `…/Chuong/Chuong2.Bao.cs`, `SanKhau/LuongBao.cs`, `SongTin.cs`, `DaiBay.cs`, `Shaders/Resources/HTKDaiBay.shader`, `HTKMatSong.shader` | Đêm bão: dải gió cuốn về tâm bão sau khi đo gió; sóng tin tỏa từ ăng ten, chấm gạch Morse bay tới tàu |
| `…/Chuong/BanDoSang.cs` | Bản đồ nhỏ ở trạm chương 2: người chơi ghim mốc 1932, 1933, 1938 (theo thứ tự năm) lên đúng quần đảo khai ở `sang` (trong `loi-choi-moi.json`) thì quần đảo sáng lên |
| `…/TroChoi/GhepManh.cs`, `SoiMau.cs` | Ghép tờ giấy bị xé (số mảnh ở `manh`), soi ba mẫu vật bằng kính lúp ở trạm chương 2. Mẫu vật là hư cấu, ảnh ở `Resources/MauVat` do `Tools/dung-mau-vat.py` dựng |
| `nhan` trong `loi-choi-moi.json`, `.nhan-that` trong `Game.uss` | Nhãn "Tư liệu thật" / "Tình huống mô phỏng" ở góc dưới trái (`IslandUI.DatNhan`, `KhungNhan` trong `Game.Hud`). Hoạt động mới phải khai nhãn ở `hoatDong` |
| `…/Chung/PhimMay.cs` | Phím chung (góp ý G3): Space làm việc (`Game.PhimTat`), Q / E xoay, + / − gần xa. Mọi việc phải làm được chỉ bằng chuột; ghe lái bằng cách nhấp mặt nước (`LaiGhe.LaiToi`, `ThaDo.dich`) |
| `…/Khung/PhienMay.cs`, `SanKhau/DungHinh.cs`, `StreamingAssets/thuc-nghiem.json` | Phần sống qua mọi cảnh: nhật ký chung của Game và 1B, giờ chơi, hết giờ thực nghiệm (`phut`); đứng hình cảnh 3D khi mở Sổ hay tạm dừng |
| `…/Chuong/Chuong2.Hop.cs`, `SanKhau/HopKin.cs` | Hộp hồ sơ chương 2: đồ bay vào ô trong lòng hộp, đậy nắp, gài khóa, hai người khiêng đi |
| `…/SanKhau/MayChieu.cs`, `Shaders/HTKBongMuc.shader` | Máy tính bảng chiếu Đại diện phản biện ra giữa phòng; người dựng dần theo `PhongLuuTru.MucHien` |
| `…/SanKhau/KhepRan.cs`, `VanhSang.cs`, `VetSang.cs` | Đo rạn xong: cột sáng và cả đoàn mừng trên ghe, rồi đường sáng khép vành rạn trên sa bàn. `VetSang` dựng nét, quạt, cột sáng dùng lại được |
| `…/Shaders/HTKNuoc.hlsl` | Mặt nước chung của mọi biển, trừ sa bàn. `SONG_LON` ở đây và `SanKhau/SongBien.cs` phải trùng số, để thuyền nhấp nhô đúng mặt nước |
| `…/Editor/DaoBienBuilder.cs`, `Data/dao-bien-cho.json` | Đảo dọc hải trình; chỗ cây đá do `Tools/dung-dao-bien.py` sinh. Bến cuối chặng 3 là chính hòn đảo 1B (prefab `DaoHoangSa`, cùng cầu gỗ `CauGo`): đổi đất, cây, trại hay cầu ở 1B thì chạy thêm menu `Dựng lại cảnh > Prefab đảo của hải trình`. Đảo năm 1836 là cồn cát san hô thấp, cỏ thưa, bụi thấp, không cây to, không hoa, không đồi (test `DaoNam1836LaConCat`); đất vẽ bằng `Tools/ve-cat-1b.py` |
| `…/Editor/TrungMat.cs`, `Tools/trung_mat.py` | Dò hai mặt nằm chồng khít nhau trong model (chỗ đó nhấp nháy khi đi lại). `DoVatTests` chạy trên nhà trạm chương 2 |
| `…/Data/hang-muc.json` | 48 hạng mục của chị Linh. Menu `Hải Trình Ký > Kiểm tra model của artist` báo cái nào đã thay |
| `…/Data/Ch1B/ch1b.json`, `ch1b_vitri.json` | Chữ và số liệu 1B; vị trí từng vật trên đảo |
| `…/Editor/GameBuilder.cs`, `CanhMan.cs`, `IslandBuilder.cs` | Sinh cảnh Game; cảnh riêng từng màn và menu mở cảnh, góc nhìn; sinh cảnh 1B, vật liệu, prefab |
| `…/HUONG-DAN-ARTIST.md` | **Phong cách chung** của game (stylized vẽ tay, tô bóng kiểu anime): đọc trước khi làm hình. Cách thay model, quy ước xương và vật liệu |
| `Assets/Settings/` | Cấu hình URP. `SampleSceneProfile` tên như file mẫu nhưng đang được dùng, đừng xóa |
| `ArtSource/` | File Blender gốc, Unity không đọc |
| `…/Data/sa-ban.json` | Chỗ đứng của đảo và công trình trên sa bàn, do `Tools/dung-sa-ban.py` sinh từ bản đồ thật, gộp đè lên `Data/Web`. Không sửa tay |
| `Tools/` | Xuất nội dung, ảnh, tiếng, khối 3D từ bản web; `xuat-phong.py` xuất model phòng và đèn pin của chị Linh (thêm tên vật ở cuối lệnh để chỉ xuất món đó), `dung-la-ban.py` dựng la bàn và xẻ đôi cái bàn, `dung-may-tinh-bang.py` dựng máy tính bảng, `dung-hop-ho-so.py` dựng hộp hồ sơ, `dung-hinh-tam.py` dựng hình tạm, `dung-tram.py` dựng Trạm 48860 (cầu tàu ở `tram_cau.py`, đổi số đo cầu thì sửa cả `SanCau` trong `DaoTram.cs`), `dung-phan-bien.py` giữ khung xương và đầu cho mọi nhân vật dựng bằng code (đừng xuất thẳng từ đây, dùng `dung-vai.py`; hàm dựng khối chung: `hinh.py`, `khoi_min.py`, `khoi.py`), `dung-cay.py` dựng cây, `dung-co-da.py` dựng bụi, hoa, cỏ, đá (chỗ đứng ở `cho-co-cay.json`), `lay-ban-do.py` rồi `dung-sa-ban.py` dựng sa bàn, `dung-dao-tram.py` dựng đảo chương 2 (đất, mặt nạ cỏ, chỗ cây đá), `nhap-cay-co.py` đổi gói cây CC0 của Quaternius sang vật liệu của game, `dung-do-tram.py` và `dung-ky-thuat-vien.py` dựng đồ và NPC chương 2, `dung-troi.py` vẽ mây, `ve-son.py` vẽ texture nét cọ, `ve-song.py` vẽ ảnh sóng, `dung-dao-bien.py` dựng đảo chặng 3, `dung-do-ghe.py` dựng rương, hải đồ và trang ghi chép trên ghe, `dung-dong-co.py` dựng khóm cỏ, `ve-cat-1b.py` vẽ mặt cát đảo 1B, `dung-hai-au.py` dựng hải âu, `vet_khac.py` vẽ vết đục trên bài gỗ và xóa chữ Hán khỏi ảnh gỗ của tủ kính, `dung-vai.py` dựng nhân vật từng thời (thủy thủ học việc, Cai thuyền, kỹ thuật viên khí tượng, Đại diện phản biện) và lớp ảnh để `ve-chan-dung.py` vẽ chân dung mực và màu nước, `tranh-luu-tru.ps1` vẽ hai tranh khắc gỗ treo tường, `dung-so-mo.py` cắt cuốn sổ mở được và vẽ trang tranh, `dung-mieu.py` dựng miếu, bình phong, bia, bài gỗ, cây con, giếng ở trại và miếu cổ phía tây nam (tô bóng khuất bằng `to_ao.py`), `dung-ben-tau.py` dựng cầu gỗ và tàu buôn nước ngoài, `dung-toan-do.py` vẽ Toàn Đồ (nét vẽ trên giấy cũ: `giay.py`). Cách chạy ghi ở đầu mỗi file |

## Lệnh

Điều khiển Editor bằng Unity CLI (skill `unity:unity-cli`), Editor phải đang mở project. Không cài Unity MCP.

- Kiểm tra: `/kiem-tra`. Build: `/build-windows`.
- Chơi thử từ giữa game: menu `Hải Trình Ký > Chơi thử` (từng màn, từng hoạt động; thêm hoạt động thì thêm dòng ở `Editor/ChoiThu.cs`), hoặc `HaiTrinhKy.exe -vao ch2` (nhận cả id hoạt động như `ch2.storm`). Lưu riêng, không gửi nhật ký.
- Dựng lại cảnh: `unity command editor invoke_menu --path "Hải Trình Ký/Dựng lại cảnh/Cả game (nhanh, không nhập lại FBX và ảnh)"` (hoặc tên màn, xem `Editor/CanhMan.cs`). Bản build chỉ dùng `Game` và 1B; cảnh riêng của từng màn để chơi thử và xem bố cục, đổi builder thì dựng lại **cả game lẫn từng màn**, không thì chơi thử từ menu sẽ thiếu đồ và kẹt (có test `CanhRiengTungManDuDoNhuCanhGame`)
- Tìm lệnh khác: `unity command --query <từ khóa>`; xem tham số: `unity command <lệnh> --help`

## Nghiệm thu hình khi dựng mô hình 3D

Mỗi lần sửa mô hình đều phải qua `Tools/nghiem_thu/` (OpenCV, chạy bằng `../.venv/Scripts/python.exe`, cách gọi ở đầu `nghiem_thu.py`). Kết quả từng vòng và `nhat_ky.md` nằm trong `ArtSource/NghiemThu/<Tên>/`; `Mieu` là mẫu để chép `cau_hinh.json` cho mô hình mới.

1. Mô hình mới: viết `cau_hinh.json` (ảnh tham chiếu, đường bao thô, mốc căn máy, cặp bộ phận được phép chạm nhau), chạy `mat_na.py`, `can_may.py`, xem `kiem_mat_na.jpg`, rồi `moc`. Script dựng phải nhận `--kho=<file.blend>` như `dung-mieu.py`.
2. Sửa script dựng mô hình, chạy `vong "đã sửa gì"`, xem đúng hai ảnh `chan_doan.jpg` và `goc_truoc_sau.jpg`, rồi `chot "nhận xét"` hoặc `bo "lý do"` (bỏ thì tự trả lại script dựng từ bản `.txt` của vòng đã chốt).
3. Không đổi máy quay, mặt nạ, vùng xét hay danh sách cặp được phép chạm để lấy điểm: sửa mô hình, không sửa phép đo. Hết `vong_toi_da` thì dừng và báo.
4. Công cụ không ghi vào `Assets`. Chốt xong, người dùng đồng ý mới xuất FBX.

## Quy tắc

**Nội dung**
- Không tự viết hay sửa dữ kiện lịch sử (năm, tên người, số hiệu văn bản, trích dẫn). Chữ chưa duyệt ghi `TODO(su)`.
- Lời thoại là tiếng Việt nói tự nhiên, mỗi nhân vật một giọng. Game không có giọng đọc (bỏ ngày 01/01/2027); chỉ giữ cơ chế phát vì Chương 3 còn gọi `StopVoice()`.
- Bản thẩm định sử 31/12/2026 được ưu tiên khi khác góp ý cũ. Chữ trong bản đó chép nguyên văn.
- Không đặt lên hình thứ chưa có tư liệu: chữ trên bài gỗ, khuôn mặt Phạm Hữu Nhật (chỉ thấy từ sau vai, mặt 3D để trống), bia chủ quyền 1933 và 1938, biển số 48860 trên nhà trạm.
- Chữ trong game đặt ở `Data/`, không viết thẳng trong code.

**Riêng tư**
- Không ghi tên, email, IP hay chữ tự do của người chơi vào log.
- Không commit `.env` hay khóa API.

**Unity**
- Di chuyển, đổi tên, xóa asset qua Unity (`unity command asset move`, `asset delete`) để giữ `.meta`.
- Không sửa tay `.unity`, `.prefab`, `.asset` khi Editor đang mở.
- Muốn đổi cảnh thì sửa `IslandBuilder.cs` (1B) hoặc `GameBuilder.cs` (Game) rồi dựng lại: thứ kéo thả thẳng trong cảnh sẽ mất. Builder giữ nguyên prefab, vật liệu và file trong `Settings/` đã có, nên sửa thông số của chúng trong builder không có tác dụng; sửa thẳng asset.
- FBX: tắt `bakeAxisConversion`; nhân vật có xương dùng Generic.

**Làm việc chung**
- Thêm hoặc nâng package phải hỏi trước.
- Mỗi việc một nhánh (`feat/…`, `fix/…`, `chore/…`), commit nhỏ, tiêu đề tiếng Việt. Không push, không merge vào `main` khi chưa được đồng ý.
- Hai người không cùng sửa cảnh, prefab hay `IslandBuilder.cs` một lúc, vì file cảnh rất khó gộp.

## Bẫy đã gặp

- Editor không ở phía trước thì Play đứng ở khung hình 1. `/kiem-tra` đã lo việc này. Tự Play thì chạy trước `unity command editor set_auto_tick` và `unity command editor.playmode set_run_in_background`, xác nhận `Time.frameCount` có tăng, xong thì chạy lại cả hai với `--enabled false`.
- Đổi nhánh hay `git restore` làm đổi file cảnh đang mở thì Unity hiện hộp thoại "modified externally" và chặn mọi lệnh `unity command` (mã thoát 18). Nhờ người dùng bấm **Reload** trong Unity.
- Chơi thử bằng lệnh mà nhảy thẳng tới một hoạt động sẽ ghi đè bản lưu chơi tự do của máy. Đặt `PhienChoi.ThuMucThu` trước (menu Chơi thử và bot đã tự lo).
- AO của URP 6.7 chỉ đọc từ Volume (`ScreenSpaceAmbientOcclusionVolumeOverride`); số trong Renderer Feature không có tác dụng.
- Nhiễu trong shader cộng dồn theo thời gian thì băm bằng số nguyên (`MayBam` trong `HTKDao.hlsl`): băm kiểu `frac(p * 123.34)` ở tọa độ lớn bị gãy thành đường thẳng.
- Painter2D: `ClosePath()` sau đường cong vẽ thêm tia về góc (0, 0). Kéo `LineTo` về điểm đầu, như trong `Net.cs`.
- Lệnh thêm package có thể báo mất kết nối dù đã cài xong, do Editor nạp lại script. Đọc `Packages/manifest.json` và `packages-lock.json` trước khi chạy lại.

## Xong việc nghĩa là

1. `/kiem-tra` bản đầy đủ báo ĐẠT, và đã nhìn ảnh nếu thay đổi có hình. Chỉ sửa tài liệu thì không cần.
2. Luật chơi mới có test trong `Tests/`.
3. `git status` không có file lạ; thay đổi đã commit trên nhánh riêng.
4. Báo lại: đã đổi gì, đã kiểm tra gì, phần nào chưa kiểm tra được, còn `TODO(su)` nào.
