# Hải Trình Ký

Game giáo dục 3D về chủ quyền Hoàng Sa – Trường Sa, làm bằng Unity. Khóa luận tốt nghiệp.
Có đủ màn mở đầu, bốn chương và màn kết, chơi khoảng 33 phút.

Artist: chỉ cần làm mục 1 và 2 dưới đây, rồi đọc [HUONG-DAN-ARTIST.md](Assets/HaiTrinhKy/HUONG-DAN-ARTIST.md).

## 1. Cài máy mới (Windows, làm một lần)

1. Cài [Git](https://git-scm.com/download/win), bấm Next tới hết. Bản này có sẵn Git LFS (tải file nặng) và Git Bash.
2. Cài [Unity Hub](https://unity.com/download), đăng nhập, lấy giấy phép Personal miễn phí.
3. Mở PowerShell, cài Unity CLI:

   ```powershell
   irm https://unity.com/install.ps1 | iex
   ```

4. Mở PowerShell mới, cài đúng phiên bản Unity của nhóm (khác một số cũng không được):

   ```powershell
   unity install 6000.7.1f1
   ```

5. Người viết code cài thêm [Claude Code](https://claude.com/claude-code), rồi gõ `/plugin` để cài plugin `unity`.

## 2. Tải và mở project

```powershell
git lfs install
git clone https://github.com/HyKiet/HaiTrinhKy-Unity.git HaiTrinhKy
cd HaiTrinhKy
unity open .
```

Lần đầu Unity mất nhiều phút để nhập file. Cần có mạng, vì một gói tải từ GitHub.

## 3. Chơi thử

Trên thanh menu của Unity, chọn **Hải Trình Ký**:

- **Chơi thử**: vào thẳng một màn hay một hoạt động. Đang chơi mà chọn chỗ khác thì game tự dừng rồi vào chỗ mới. Lưu riêng, không đụng bản lưu thật.
- **Mở cảnh**: mở cảnh của một màn để nhìn; bấm nút ▶ ở giữa phía trên là chơi đúng màn đó. Bấm lại để dừng.
- **Góc nhìn các màn**: xem nhanh từng khung cảnh khi chưa chơi.

Phím trong 1B: **W A S D** hoặc nhấp chuột để đi, giữ **chuột phải** để xoay, **E** để làm việc ở vật có viền sáng, **Cách** để nện vồ và qua lời thoại, giữ **Shift** để ghì cọc khi có sóng lớn, **H** gợi ý, **M** tắt tiếng.

Trong Phòng Lưu trữ đi bằng **W A S D** hoặc nhấp chuột, **E** để dùng đồ. Các phần khác chơi bằng chuột; **Cách** để qua lời thoại, **Tab** để mở Sổ Hải Trình, lái ghe bằng **A D**, căng buồm chạy nhanh bằng **W**, thả dây dò bằng **S** (gần rạn thì chuyển sang góc nhìn ngang: **A D** dịch ghe, **S** thả chì, **Cách** về lái ghe khi đã tìm ra luồng sâu).

Buổi thực nghiệm: ở màn hình đầu bấm "Tôi có mã người chơi", hoặc mở bản Windows bằng `HaiTrinhKy.exe -code P01`. Muốn gửi nhật ký lên Supabase thì đặt file `Assets/StreamingAssets/supabase.json` dạng `{"url":"…","anonKey":"…"}` trước khi build; file này không vào git.

Sửa gì trong lúc đang ▶ sẽ mất khi dừng. Dừng rồi hãy sửa.

## 4. Làm việc với Claude Code

Mở Unity trước, rồi mở Claude Code tại thư mục này và nói việc cần làm bằng tiếng Việt. Luật của nhóm nằm ở [CLAUDE.md](CLAUDE.md), Claude tự đọc.

| Gõ | Để làm gì |
| --- | --- |
| `/kiem-tra` | Biên dịch, chạy test, cho bot chơi trọn game rồi chụp ảnh (khoảng 2 phút) |
| `/build-windows` | Đóng gói bản chơi trên Windows vào `Builds/HaiTrinhKy_Windows` (khoảng 2 phút) |

Không dùng Claude thì chạy trong Git Bash: `bash .claude/skills/kiem-tra/kiem-tra.sh` hoặc `bash .claude/skills/build-windows/build.sh`.

Gửi bản chơi cho người khác: nén cả thư mục `Builds/HaiTrinhKy_Windows`, trừ thư mục con có chữ `ButDontShipIt`. Người nhận giải nén rồi mở `HaiTrinhKy.exe`.

## 5. Quy trình nhánh

`main` luôn chơi được. Mỗi việc một nhánh:

```powershell
git switch main
git pull
git switch -c feat/ten-viec      # sửa lỗi: fix/…   việc vặt: chore/…
# làm việc, chạy /kiem-tra
git add -A
git commit -m "feat: mô tả ngắn"
git push -u origin feat/ten-viec
```

Sau đó mở Pull Request trên GitHub và nhờ một người khác xem trước khi gộp vào `main`.

- Lưu cảnh trong Unity (**Ctrl+S**) trước khi commit.
- File `.meta` luôn commit cùng file của nó.
- Báo nhóm trước khi sửa cảnh hoặc prefab, để hai người không sửa cùng một file.

## Gặp trục trặc

| Hiện tượng | Cách xử lý |
| --- | --- |
| Model hoặc ảnh hỏng, file chỉ nặng khoảng 130 byte | Chưa tải file nặng: `git lfs pull` |
| Unity hỏi vào Safe Mode | Code đang lỗi biên dịch. Đọc dòng đỏ trong Console, hoặc nhờ Claude sửa |
| Unity hỏi "scene(s) have been modified externally" sau khi đổi nhánh | Bấm **Reload** |
| Claude báo không thấy Editor | Mở project bằng Unity trước, chờ nhập xong |
| Mở cảnh thấy trống hoặc sai | Menu **Hải Trình Ký > Dựng lại cảnh**, chọn đúng màn |

## Nguồn mô hình cây cỏ

Cây, bụi, hoa, cỏ, đá trên đảo của chương 2 lấy từ gói [Stylized Nature MegaKit](https://quaternius.com/packs/stylizednaturemegakit.html) của Quaternius, giấy phép CC0 (dùng tự do, không bắt buộc ghi nguồn). `Tools/nhap-cay-co.py` đổi sang vật liệu của game.

Hoa đỏ lấy từ gói Lowpoly Environment của Polytope Studio trên Unity Asset Store. Giấy phép Asset Store không cho đăng file gốc ở repo công khai nên thư mục `Assets/Polytope Studio` không có trên GitHub: ai cần thì tự tải gói đó về. Thiếu gói thì game vẫn chạy, chỉ không có hoa đỏ.

## Nguồn bản đồ

Sa bàn dựng từ dữ liệu mở: đường viền rạn và đảo © những người đóng góp [OpenStreetMap](https://www.openstreetmap.org/copyright) (giấy phép ODbL); độ cao và độ sâu từ [Terrain Tiles](https://registry.opendata.aws/terrain-tiles/) (Mapzen; SRTM, GMTED2010, ETOPO1).
