---
name: build-windows
description: Build bản Windows của Hải Trình Ký và mở thử file .exe. Dùng khi cần bản chơi thử để gửi giảng viên, chị Linh hay người chơi.
---

1. Chạy `/kiem-tra` trước nếu code đã đổi từ lần kiểm tra cuối. Build từ `main` nếu bản này để gửi đi.
2. `bash .claude/skills/build-windows/build.sh` (khoảng 2 phút, đặt timeout 600000).
   Bản gửi nhóm chơi thử tới hết một chương: `bash .claude/skills/build-windows/ban-thu.sh ch2`, ra `Builds/HaiTrinhKy_ChoiThu.zip`, lưu riêng và không gửi nhật ký.
3. Báo lại đường dẫn, dung lượng, và commit đã build (`git log -1 --oneline`).

Build nằm ở `Builds/`, không vào git. Script chỉ biết game mở được và log không có lỗi, không biết game chơi đúng.
