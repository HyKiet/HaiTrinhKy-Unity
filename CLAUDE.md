# Hải Trình Ký (Unity)

Game giáo dục 3D về chủ quyền Hoàng Sa – Trường Sa, đồng thời là công cụ thực nghiệm của khóa luận (hạn 15/03/2027).
Nhóm: 3 người vibecoding và 1 artist (chị Linh, làm Blender, không viết code).
Hiện mới có Chương 1B. Các chương khác chuyển dần từ bản web `../hai-trinh-ky`.

## Nguồn sự thật

1. GDD: `../hai-trinh-ky/design/gdd/hai-trinh-ky-gdd.md`, bản sao chỉ đọc của Google Docs. Muốn đổi thì sửa trên Google Docs trước. Mục 13 và 14 ghi "chờ nhóm duyệt": hỏi trước khi làm theo.
2. Nội dung đã duyệt của các chương chưa chuyển: `../hai-trinh-ky/src/content/`. Chỉ đọc, không sửa gì trong `../hai-trinh-ky`.
3. Nội dung đã chuyển: `Assets/HaiTrinhKy/Data/`.

Hai nguồn mâu thuẫn thì dừng và hỏi, không tự chọn.

## Bản đồ

| Ở đâu | Là gì |
| --- | --- |
| `Assets/HaiTrinhKy/` | Toàn bộ code và nội dung game |
| `…/Scripts/Ch1B/IslandState.cs` | Luật chơi 1B, không phụ thuộc cảnh 3D nên test được |
| `…/Scripts/Ch1B/IslandGame.cs` | Nối luật chơi 1B với cảnh và giao diện |
| `…/Scripts/Chung/` | Thứ dùng chung: người chơi, máy quay, âm thanh |
| `…/Data/Ch1B/ch1b.json`, `ch1b_vitri.json` | Chữ và số liệu 1B; vị trí từng vật trên đảo |
| `…/Editor/IslandBuilder.cs` | Sinh cảnh 1B, vật liệu, prefab |
| `…/HUONG-DAN-ARTIST.md` | Cách thay model, quy ước xương và vật liệu |
| `Assets/Settings/` | Cấu hình URP. `SampleSceneProfile` tên như file mẫu nhưng đang được dùng, đừng xóa |
| `ArtSource/` | File Blender gốc, Unity không đọc |

## Lệnh

Điều khiển Editor bằng Unity CLI (skill `unity:unity-cli`), Editor phải đang mở project. Không cài Unity MCP.

- Kiểm tra: `/kiem-tra`. Build: `/build-windows`.
- Dựng lại cảnh 1B: `unity command editor invoke_menu --path "Hải Trình Ký/Dựng lại cảnh 1B"`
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
- Muốn đổi cảnh 1B thì sửa `IslandBuilder.cs` rồi dựng lại: thứ kéo thả thẳng trong cảnh sẽ mất. Builder giữ nguyên prefab, vật liệu và file trong `Settings/` đã có, nên sửa thông số của chúng trong builder không có tác dụng; sửa thẳng asset.
- FBX: tắt `bakeAxisConversion`; nhân vật có xương dùng Generic.

**Làm việc chung**
- Thêm hoặc nâng package phải hỏi trước.
- Mỗi việc một nhánh (`feat/…`, `fix/…`, `chore/…`), commit nhỏ, tiêu đề tiếng Việt. Không push, không merge vào `main` khi chưa được đồng ý.
- Hai người không cùng sửa cảnh, prefab hay `IslandBuilder.cs` một lúc, vì file cảnh rất khó gộp.

## Bẫy đã gặp

- Editor không ở phía trước thì Play đứng ở khung hình 1. `/kiem-tra` đã lo việc này. Tự Play thì chạy trước `unity command editor set_auto_tick` và `unity command editor.playmode set_run_in_background`, xác nhận `Time.frameCount` có tăng, xong thì chạy lại cả hai với `--enabled false`.
- Đổi nhánh hay `git restore` làm đổi file cảnh đang mở thì Unity hiện hộp thoại "modified externally" và chặn mọi lệnh `unity command` (mã thoát 18). Nhờ người dùng bấm **Reload** trong Unity.
- Lệnh thêm package có thể báo mất kết nối dù đã cài xong, do Editor nạp lại script. Đọc `Packages/manifest.json` và `packages-lock.json` trước khi chạy lại.

## Xong việc nghĩa là

1. `/kiem-tra` bản đầy đủ báo ĐẠT, và đã nhìn ảnh nếu thay đổi có hình. Chỉ sửa tài liệu thì không cần.
2. Luật chơi mới có test trong `Tests/`.
3. `git status` không có file lạ; thay đổi đã commit trên nhánh riêng.
4. Báo lại: đã đổi gì, đã kiểm tra gì, phần nào chưa kiểm tra được, còn `TODO(su)` nào.
