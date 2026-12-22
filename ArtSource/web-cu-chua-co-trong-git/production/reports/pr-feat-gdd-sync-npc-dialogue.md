# Báo cáo PR: feat/gdd-sync-npc-dialogue (01/12/2026)

## Tóm tắt

PR này đưa code theo GDD bản 30/11/2026 (lần 2):

- **Bỏ góc nhìn thứ nhất.** Hoạt động 1B "Dựng mốc Hoàng Sa" làm lại thành cận cảnh 3/4 ngay trên sa bàn.
- **Thêm vòng lặp thứ tư: đối thoại qua chân dung NPC 2D.** Từ lúc vào game tới hết Chương 1, nhân vật nói lời dẫn trong khung thoại.
- **Thêm màn hình vào game** (bìa Sổ Hải Trình, hồ sơ thực tập sinh).

Hai quyết định kiến trúc ghi ở [ADR-0002](../../docs/architecture/adr-0002-can-canh-3-4-va-chan-dung-npc.md) và [ADR-0003](../../docs/architecture/adr-0003-man-hinh-vao-game.md), cả hai đang ở trạng thái **Proposed**, chờ nhóm đọc và chấp nhận.

> ⚠️ **Cần 2 người duyệt:** PR có đổi `src/contracts/` (`ActivityStage` đổi `'firstPerson'` → `'closeup'`, thêm `contracts/dialogue.ts`). Schema log **không đổi** (telemetry không ghi stage), nên không tăng `TELEMETRY_SCHEMA_VERSION`.

## Đã làm gì

### 1. Tài liệu (GDD, ADR)
- Chép lại GDD từ Google Docs (revision `AHj4eMSz…`) vào `design/gdd/hai-trinh-ky-gdd.md`, giữ nguyên câu chữ gốc.
- Viết ADR-0002 (cận cảnh 3/4 + chân dung NPC) và ADR-0003 (màn hình vào game).
- Cập nhật `design/gdd/systems-index.md`, `docs/MAP-DESIGN.md` ("Góc nhìn thứ nhất" → "Cận cảnh 3/4") và dòng `engine3d/` trong `CLAUDE.md`.

### 2. Cận cảnh 3/4 thay góc nhìn thứ nhất (GDD 3 "Khoảnh khắc cận cảnh & mặt cắt")
- Mới: `engine3d/closeup/CloseupCamera.tsx` (camera lướt tới công trình, xoay trong cung hẹp), `engine3d/closeup/ClickSpot.tsx` (chỗ phát sáng để nhấp), `engine3d/orbitKeys.ts` (Q/E xoay, +/− phóng to).
- `scenes3d/Ch1Island.tsx` làm lại: đặt miếu, dựng bia, trồng cây, đóng 10 cọc, nước dâng thấy được trên cảnh 3D, tàu buôn tránh rạn hoặc mắc cạn.
- `state/fpStore.ts` → `state/closeupStore.ts`, `ui/hud/FirstPersonHud.tsx` → `ui/hud/CloseupHud.tsx`.
- **Đã xóa:** `engine3d/FirstPerson.tsx`, `engine3d/Hotspot.tsx`.
- `state/ch1Store.ts`: thêm `placed` (miếu/bia đã đặt) và `tide` (mực nước, không lưu). Bản lưu cũ từ thời góc nhìn thứ nhất vẫn đọc được: miếu và bia đã ghi chép thì được coi là đã đặt.

### 3. Hệ thống chân dung NPC 2D (GDD 3 vòng lặp (4), GDD 7, GDD 10)
- Hợp đồng `contracts/dialogue.ts`: `SpeakerId` (6 nhân vật + `narrator`), `Expression`, `DialogueLine`, `CharacterDef`.
- Nội dung: `content/characters.ts` (6 nhân vật, 4 avatar, Sổ Hải Trình làm người dẫn), `content/dialogues.ts` (ai nói lời dẫn của hoạt động nào), `content/narration.ts` (kịch bản dẫn truyện Màn mở đầu + Chương 1).
- `state/dialogueStore.ts`: hàng đợi thoại `say` / `next` / `skip` / `clear`, không lưu vào save.
- UI `ui/dialogue/`: `DialogueBox` (khung thoại cạnh dưới, gõ chữ dần, chuột trái / Space sang lượt), `Portrait`, `SpeakerLine`.
- Làm sai thì chân dung người phản ứng chuyển sang biểu cảm lo lắng, hiện cạnh lời giải thích.
- **Đồng hồ gợi ý của hải âu dừng khi khung thoại đang mở** (`systems/useIdleHint.ts`), đúng quy tắc thực nghiệm.
- Chưa có tranh thật nên chân dung đang vẽ tạm bằng SVG nét mực. Artist chỉ cần thả file `.webp` đúng tên vào `public/portraits/`, không phải sửa code (danh sách file ở ADR-0002).
- Chương 2–4 vẫn hiện lời dẫn trong bảng hoạt động như cũ.

### 4. Màn hình vào game (ADR-0003; GDD 4, 5, 6, 8, 9)
- `ui/title/TitleScreen.tsx`: **Bắt đầu** → **Hồ sơ thực tập sinh** (4 avatar, Chế độ Thư thả nếu chơi tự do) → trang nhật ký. Có tiến độ thì hiện **Chơi tiếp**.
- Chơi tự do có thêm **Chơi lại từ đầu** (`state/resetProgress.ts`) và ô **Tôi có mã người chơi**.
- Link thực nghiệm `?code=`: chỉ hiện mã, **không** có Thư thả, Chơi lại hay ô nhập mã khác.
- `state/profileStore.ts` lưu avatar theo mã người chơi và **không ghi log**.
- `ui/settings/SettingsPanel.tsx`: Cài đặt dùng chung giữa màn vào game và Sổ Hải Trình.
- Khi chạy dev, thêm `?notitle`, `?scene=`, `?activity=` hoặc `?nodiary` vào link để bỏ qua màn này.

### 5. HUD, phần thưởng, âm thanh
- Dòng nhắc nhiệm vụ ghim góc trên (`content/quests.ts`, `state/questStore.ts`), theo từng bước trong 1B.
- `ui/hud/Rewards.tsx`: "+N EXP" và thẻ mới hiện ngay khi nhận; tải lại save không bật thông báo cũ.
- `ui/notebook/cardImage.ts`: xuất Thẻ Di Sản thành ảnh PNG bằng canvas, **ẩn khi có `?code=`** (GDD 9 tắt chia sẻ).
- `systems/ambience.ts` + `content/audio.ts`: nền âm theo màn, tạm tổng hợp trong máy cho tới khi có file thu thật.
- 1A: bấm phao luồng trực tiếp trên sa bàn (`dioramaStore.pickChannel`).

## Cần nhóm duyệt

- [ ] **Hợp đồng** `src/contracts/activity.ts`, `src/contracts/dialogue.ts`: cần 2 người duyệt.
- [ ] **Chữ thoại** trong `content/narration.ts` là bản nháp, đánh dấu `TODO(su)`, cần duyệt văn phong trước buổi thực nghiệm. Không thêm dữ kiện lịch sử mới: con số, năm, tên chỉ nhắc lại những gì đã có trong `content/`.
- [ ] Chấp nhận ADR-0002 và ADR-0003.

## Kiểm tra

| Lệnh | Kết quả |
| --- | --- |
| `npm run lint` | Qua |
| `npm test` | 6 file, **73/73 test** qua |
| `npm run build` | Qua (Vite cảnh báo chunk `r3f` > 1500 kB, cảnh báo này đã có từ trước) |
| `npm run test:play` | Chưa chạy lại ngay trước khi tạo PR. Ảnh chụp từ các lượt chạy trong lúc làm nằm ở `production/qa/evidence/` |

Test mới: `state/ch1Store.test.ts` (7 ca: thứ tự nhận chỉ dụ → đặt → khắc → đóng cọc, tàu mắc cạn, nước dâng, bản lưu cũ), `state/dialogueStore.test.ts` (5 ca), cùng 14 ca thêm vào `content/content.test.ts` (đủ 6 nhân vật và biểu cảm, mỗi lượt thoại ≤ 40 từ, dòng nhắc ≤ 14 từ, NPC đúng chương theo GDD 4).

**Ảnh bằng chứng** (`production/qa/evidence/`): `ch1-hoan-thien/` là bản mới nhất, chạy hết luồng từ màn vào game tới hết Chương 4 và có thẻ chia sẻ. Ba thư mục `adr-0002-dialogue/`, `ch1-toan-dien/`, `dan-truyen-ch1/` là các lượt chạy trước. `fix-1c-do-ran/` là bản sửa đo rạn ở 1C.

## Không có trong PR

- `package-lock.json`: thay đổi trên máy chỉ là npm bản khác xóa trường `libc`. CLAUDE.md chỉ cho đổi lockfile qua PR `chore/deps`.
- `public/draco/*`: chỉ khác ký tự xuống dòng (LF/CRLF).

## Còn lại (PR sau)

- Cận cảnh 2B (mặt cắt mái `roof_` nhà trạm 48860), 3B, 4D.
- 4C: hai chân dung đối đầu, rung khung thoại.
- Dẫn truyện bằng khung thoại cho Chương 2–4.
- Tranh chân dung thật từ artist.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
