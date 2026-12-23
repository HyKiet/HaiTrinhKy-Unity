---
name: kiem-tra
description: Kiểm tra game Unity trước khi báo xong - biên dịch, test, bot chơi trọn game từ màn đầu tới màn kết, chụp ảnh, đọc lỗi console. Dùng sau mỗi thay đổi code, cảnh, asset hoặc nội dung.
---

- Trong lúc làm: `bash .claude/skills/kiem-tra/kiem-tra.sh nhanh` (biên dịch và test, khoảng 15 giây).
- Trước khi báo xong: `bash .claude/skills/kiem-tra/kiem-tra.sh` (thêm bot chơi thử, khoảng 2 phút, đặt timeout 300000).

Sau bản đầy đủ, mở các ảnh `Screenshots/bot_*.png` liên quan tới thay đổi và nhìn thật: bot chỉ biết luật chơi chạy đúng, không biết hình có đẹp hay chữ có tràn khung.

Script tự dừng nếu có người đang Play hoặc cảnh chưa lưu. Đừng tự dừng Play hay bỏ thay đổi của họ, hãy hỏi.

Đổi luồng chơi 1B thì sửa `choi-thu-1b.cs`; hoạt động khác thì sửa hàm `Bot()` của chính nó. Bot gọi thẳng hàm của game; đổi phím hay chuột thì phải thử tay.
