# Hải Trình Ký (Unity)

Game giáo dục 3D về chủ quyền Hoàng Sa – Trường Sa, đồng thời là công cụ thực nghiệm của khóa luận (hạn 15/03/2027).
Nhóm: 3 người vibecoding và 1 artist (chị Linh, làm Blender, không viết code).
Cả game đã chuyển từ bản web `../hai-trinh-ky` sang: màn mở đầu, bốn chương, màn kết. Người chơi chỉ là một Thực tập sinh nam, mọi nhân vật khác là NPC. Luồng: cảnh `Game` là chính, tới hoạt động `ch1.markers` thì mở cảnh `Ch1B_DaoHoangSa` rồi quay về.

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
| `…/Scripts/Ch1B/IslandGame.cs` | Nối luật chơi 1B với cảnh và giao diện |
| `…/Scripts/Khung/` | Điều phối cả game (`Game`), hộp thoại, tiến độ, bản lưu, nhật ký thực nghiệm |
| `…/Scripts/Chuong/` | Từng hoạt động, mỗi lớp một `HoatDong`. Thêm hoạt động: thêm lớp và một dòng ở `Game.TaoHoatDong` |
| `…/Scripts/TroChoi/`, `SanKhau/` | Luật chơi dùng lại (ghép ô, đối đáp, giữ nhịp); cảnh 3D, máy quay, ánh sáng từng cảnh |
| `…/Scripts/Chung/` | Thứ dùng chung: người chơi, máy quay, âm thanh, cầu nối Game với 1B |
| `…/Data/Web/`, `chu-chuong.json` | Nội dung các chương; chữ kể chuyện vốn nằm trong code bản web |
| `…/UI/Game.uss`, `UI/Web/` | Giao diện và ảnh |
| `…/Data/loi-choi-moi.json` | Lối chơi mới (GDD mục 17), gộp đè lên `Data/Web` lúc chạy. Đổi thứ tự hoạt động, thêm chữ mới ở đây |
| `…/Scripts/Chuong/PhongKyUc.cs`, `SanKhau/PhongLuuTru.cs`, `Editor/PhongBuilder.cs` | Hoạt động trong Phòng Lưu trữ; máy quay và đèn của phòng; xếp đồ vào phòng |
| `…/Scripts/Chuong/Chuong2*.cs`, `SanKhau/DaoTram.cs`, `DongCo.cs`, `Editor/DaoBuilder.cs` | Chương 2 trên đảo đi lại được: từng hoạt động; trời, gió, đi bộ, máy quay của đảo; rải cỏ hoa; xếp đảo vào cảnh |
| `…/Data/hang-muc.json` | 48 hạng mục của chị Linh. Menu `Hải Trình Ký > Kiểm tra model của artist` báo cái nào đã thay |
| `…/Data/Ch1B/ch1b.json`, `ch1b_vitri.json` | Chữ và số liệu 1B; vị trí từng vật trên đảo |
| `…/Editor/GameBuilder.cs`, `IslandBuilder.cs` | Sinh cảnh Game; sinh cảnh 1B, vật liệu, prefab |
| `…/HUONG-DAN-ARTIST.md` | **Phong cách chung** của game (stylized vẽ tay, tô bóng kiểu anime): đọc trước khi làm hình. Cách thay model, quy ước xương và vật liệu |
| `Assets/Settings/` | Cấu hình URP. `SampleSceneProfile` tên như file mẫu nhưng đang được dùng, đừng xóa |
| `ArtSource/` | File Blender gốc, Unity không đọc |
| `…/Data/sa-ban.json` | Chỗ đứng của đảo và công trình trên sa bàn, do `Tools/dung-sa-ban.py` sinh từ bản đồ thật, gộp đè lên `Data/Web`. Không sửa tay |
| `Tools/` | Xuất nội dung, ảnh, tiếng, khối 3D từ bản web; `xuat-phong.py` xuất model phòng của chị Linh, `dung-hinh-tam.py` dựng hình tạm, `dung-tram.py` dựng Trạm 48860, `dung-phan-bien.py` dựng Đại diện phản biện (hàm dựng khối chung: `hinh.py`, `khoi_min.py`, `khoi.py`), `dung-cay.py` dựng cây, `dung-co-da.py` dựng bụi, hoa, cỏ, đá (chỗ đứng ở `cho-co-cay.json`), `lay-ban-do.py` rồi `dung-sa-ban.py` dựng sa bàn, `dung-dao-tram.py` dựng đảo chương 2 (đất, mặt nạ cỏ, chỗ cây đá), `nhap-cay-co.py` đổi gói cây CC0 của Quaternius sang vật liệu của game, `dung-do-tram.py` và `dung-ky-thuat-vien.py` dựng đồ và NPC chương 2, `dung-troi.py` vẽ mây, `ve-son.py` vẽ texture nét cọ. Cách chạy ghi ở đầu mỗi file |

## Lệnh

Điều khiển Editor bằng Unity CLI (skill `unity:unity-cli`), Editor phải đang mở project. Không cài Unity MCP.

- Kiểm tra: `/kiem-tra`. Build: `/build-windows`.
- Chơi thử từ giữa game: menu `Hải Trình Ký > Chơi thử`, hoặc `HaiTrinhKy.exe -vao ch2` (nhận cả id hoạt động như `ch2.storm`). Lưu riêng, không gửi nhật ký.
- Dựng lại cảnh: `unity command editor invoke_menu --path "Hải Trình Ký/Dựng lại cảnh 1B"` (hoặc `cảnh Game`)
- Tìm lệnh khác: `unity command --query <từ khóa>`; xem tham số: `unity command <lệnh> --help`

## Quy tắc

**Nội dung**
- Không tự viết hay sửa dữ kiện lịch sử (năm, tên người, số hiệu văn bản, trích dẫn). Chữ chưa duyệt ghi `TODO(su)`.
- Lời thoại là tiếng Việt nói tự nhiên, mỗi nhân vật một giọng. Đổi câu đã có giọng đọc thì báo để thu lại `Audio/Voice`.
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
- Painter2D: `ClosePath()` sau đường cong vẽ thêm tia về góc (0, 0). Kéo `LineTo` về điểm đầu, như trong `Net.cs`.
- Lệnh thêm package có thể báo mất kết nối dù đã cài xong, do Editor nạp lại script. Đọc `Packages/manifest.json` và `packages-lock.json` trước khi chạy lại.

## Xong việc nghĩa là

1. `/kiem-tra` bản đầy đủ báo ĐẠT, và đã nhìn ảnh nếu thay đổi có hình. Chỉ sửa tài liệu thì không cần.
2. Luật chơi mới có test trong `Tests/`.
3. `git status` không có file lạ; thay đổi đã commit trên nhánh riêng.
4. Báo lại: đã đổi gì, đã kiểm tra gì, phần nào chưa kiểm tra được, còn `TODO(su)` nào.
